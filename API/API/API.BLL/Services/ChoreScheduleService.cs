using API.API.BLL.DTOs;
using API.API.DAL.Repositories;
using API.Repository.Models;
using System.Globalization;

namespace API.API.BLL.Services
{
    // Plans who does which chore on which day, for the next 30 days of one house.
    // Timefold does the assigning; chores that are already planned are sent "pinned" so they stay put.
    public class ChoreScheduleService
    {
        public const int Days = 30;
        private const string Skill = "chore";

        private readonly ChoreRepository _choreRepo;
        private readonly AssignmentRepository _assignmentRepo;
        private readonly RoomRepository _roomRepo;
        private readonly AvailabilityRepository _availabilityRepo;
        private readonly TimefoldClient _timefold;

        public ChoreScheduleService(ChoreRepository choreRepo, AssignmentRepository assignmentRepo,
            RoomRepository roomRepo, AvailabilityRepository availabilityRepo, TimefoldClient timefold)
        {
            _choreRepo = choreRepo;
            _assignmentRepo = assignmentRepo;
            _roomRepo = roomRepo;
            _availabilityRepo = availabilityRepo;
            _timefold = timefold;
        }

        // The house a student lives in, or null when they have no room
        public async Task<int?> HouseOf(int studentId)
        {
            Room? room = await _roomRepo.GetByStudentIdAsync(studentId);
            return room?.HouseId;
        }

        // The planned chores of a house between "from" and "to", for the calendar
        public async Task<List<ScheduleItemDto>> Get(int houseId, DateTime from, DateTime to)
        {
            List<Assignment> assignments = await _assignmentRepo.GetByHouseId(houseId, from, to);
            return assignments
                .OrderBy(a => a.Date)
                .Select(a => new ScheduleItemDto
                {
                    AssignmentId = a.Id,
                    Date = a.Date,
                    ChoreId = a.ChoreId,
                    ChoreName = a.ChoreNav.Name,
                    StudentId = a.StudentId,
                    StudentName = a.StudentNav.FirstName,
                    WaitingForCheck = a.WaitingForCheck,
                    Done = a.Done
                })
                .ToList();
        }

        // Schedule, but never throws: used after a chore, availability or tenant change,
        // which should still succeed when Timefold is down. Returns whether the planning worked.
        public async Task<bool> TrySchedule(int? houseId)
        {
            if (houseId == null)
            {
                return false;
            }
            try
            {
                return await Schedule(houseId.Value);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Scheduling chores of house {houseId} failed: {e.Message}");
                return false;
            }
        }

        // Returns false when Timefold could not be reached (nothing is changed then).
        public async Task<bool> Schedule(int houseId)
        {
            DateTime from = DateTime.Today;
            DateTime to = from.AddDays(Days);

            List<int> studentIds = (await _roomRepo.GetByHouseId(houseId))
                .Where(r => r.StudentId != null)
                .Select(r => r.StudentId.Value)
                .ToList();
            List<Chore> chores = await _choreRepo.GetByHouseId(houseId);
            List<Availability> availability = await _availabilityRepo.GetForStudents(studentIds, from, to);
            List<Assignment> existing = await _assignmentRepo.GetByHouseId(houseId, from, to);

            // Every chore on every day it has to be done, e.g. "5-2026-12-14"
            Dictionary<string, (Chore Chore, DateTime Date)> occurrences = new Dictionary<string, (Chore, DateTime)>();
            foreach (Chore chore in chores)
            {
                foreach (DateTime date in Dates(chore, from, to))
                {
                    occurrences[ShiftId(chore.Id, date)] = (chore, date);
                }
            }

            // Planned chores that no longer happen (chore deleted, frequency changed, student moved out)
            List<Assignment> removed = existing
                .Where(a => !a.Done && !a.WaitingForCheck && (!occurrences.ContainsKey(ShiftId(a.ChoreId, a.Date)) || !studentIds.Contains(a.StudentId)))
                .ToList();
            Dictionary<string, Assignment> kept = existing
                .Where(a => !removed.Contains(a) && studentIds.Contains(a.StudentId))
                .GroupBy(a => ShiftId(a.ChoreId, a.Date))
                .ToDictionary(g => g.Key, g => g.First());

            if (studentIds.Count == 0 || occurrences.Count == 0)
            {
                await _assignmentRepo.SaveSchedule(new List<Assignment>(), removed);
                return true;
            }

            // The students as Timefold "employees", named by their id
            Dictionary<int, TimefoldEmployee> employees = new Dictionary<int, TimefoldEmployee>();
            foreach (int studentId in studentIds)
            {
                List<Availability> days = availability.Where(a => a.StudentId == studentId).ToList();
                employees[studentId] = new TimefoldEmployee
                {
                    Name = studentId.ToString(),
                    Skills = new List<string> { Skill },
                    UnavailableDates = DatesOfType(days, "Unavailable"),
                    UndesiredDates = DatesOfType(days, "Undesired"),
                    DesiredDates = DatesOfType(days, "Desired")
                };
            }

            // Every chore occurrence as a Timefold "shift" from 18:00 to 19:00
            TimefoldSchedule problem = new TimefoldSchedule { Employees = employees.Values.ToList() };
            foreach (var occurrence in occurrences)
            {
                TimefoldShift shift = new TimefoldShift
                {
                    Id = occurrence.Key,
                    Start = occurrence.Value.Date.AddHours(18).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
                    End = occurrence.Value.Date.AddHours(19).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
                    Location = occurrence.Value.Chore.Name,
                    RequiredSkill = Skill
                };

                if (kept.TryGetValue(occurrence.Key, out Assignment assignment))
                {
                    // Already planned: keep it, unless the student has since said they can't that day
                    bool nowUnavailable = employees[assignment.StudentId].UnavailableDates.Contains(Day(assignment.Date));
                    shift.Employee = employees[assignment.StudentId];
                    // done or waiting for a check: the work is done, so it never moves
                    shift.Pinned = assignment.Done || assignment.WaitingForCheck || !nowUnavailable;
                }
                problem.Shifts.Add(shift);
            }

            TimefoldSchedule? solved = await _timefold.SolveAsync(problem);
            if (solved == null)
            {
                return false;
            }

            // Save Timefold's answer: new assignments for new occurrences, moved ones get their new student
            List<Assignment> added = new List<Assignment>();
            foreach (TimefoldShift shift in solved.Shifts)
            {
                if (shift.Employee == null || !occurrences.ContainsKey(shift.Id))
                {
                    continue;
                }
                int studentId = int.Parse(shift.Employee.Name);

                if (kept.TryGetValue(shift.Id, out Assignment assignment))
                {
                    assignment.StudentId = studentId;
                }
                else
                {
                    added.Add(new Assignment
                    {
                        ChoreId = occurrences[shift.Id].Chore.Id,
                        StudentId = studentId,
                        Date = occurrences[shift.Id].Date,
                        Done = false
                    });
                }
            }

            await _assignmentRepo.SaveSchedule(added, removed);
            return true;
        }

        // The days between "from" and "to" on which this chore has to be done.
        // TimesPerWeek days are spread over the week (1x = Mon, 2x = Mon/Thu, 3x = Mon/Wed/Fri ...),
        // and with EveryWeeks = 2 or 4 only every 2nd or 4th week, counted from the week the chore was made.
        public static List<DateTime> Dates(Chore chore, DateTime from, DateTime to)
        {
            List<DateTime> dates = new List<DateTime>();
            int times = Math.Clamp(chore.TimesPerWeek, 1, 7);
            int everyWeeks = Math.Max(chore.EveryWeeks, 1);
            List<int> weekDays = Enumerable.Range(0, times).Select(i => i * 7 / times).ToList();
            DateTime firstMonday = Monday(chore.CreatedAt.Date);

            for (DateTime date = from; date < to; date = date.AddDays(1))
            {
                DateTime monday = Monday(date);
                int week = (int)((monday - firstMonday).TotalDays / 7);
                if (week >= 0 && week % everyWeeks == 0 && weekDays.Contains((date - monday).Days))
                {
                    dates.Add(date);
                }
            }
            return dates;
        }

        private static DateTime Monday(DateTime date)
        {
            int sinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-sinceMonday);
        }

        private static string ShiftId(int choreId, DateTime date)
        {
            return $"{choreId}-{Day(date)}";
        }

        private static string Day(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static List<string> DatesOfType(List<Availability> days, string type)
        {
            return days.Where(d => d.Type == type).Select(d => Day(d.Date)).ToList();
        }
    }
}
