using API.API.BLL.DTOs;
using API.API.BLL.Interfaces;
using API.API.DAL.Repositories;
using API.Repository.Models;
using AutoMapper;

namespace API.API.BLL.Services
{
    public class AssignmentService : IAssigmentService
    {
        private readonly AssignmentRepository _repo;
        private readonly IMapper _mapper;
        private readonly ScoreRepository _scoreRepo;
        private readonly ChoreScheduleService _schedule;

        public AssignmentService(IMapper mapper, AssignmentRepository repo, ScoreRepository scoreRepo, ChoreScheduleService schedule)
        {
            _mapper = mapper;
            _repo = repo;
            _scoreRepo = scoreRepo;
            _schedule = schedule;
        }

        // The student says they did their chore: it now waits for a housemate to check it.
        // Returns an error message, or null when it worked.
        public async Task<string?> MarkDone(int id, int studentId)
        {
            Assignment? assignment = await _repo.GetById(id);
            if (assignment == null || assignment.StudentId != studentId)
            {
                return "This is not your chore.";
            }
            if (assignment.Done || assignment.WaitingForCheck)
            {
                return "This chore is already done.";
            }
            assignment.WaitingForCheck = true;
            await _repo.Update(assignment);
            return null;
        }

        // A housemate (from the same house, not the one who did it) approves the chore:
        // it is done and the chore's points go to the student who did it.
        public async Task<string?> Approve(int id, int checkerId)
        {
            Assignment? assignment = await _repo.GetWithChore(id);
            string? error = await CheckError(assignment, checkerId);
            if (error != null)
            {
                return error;
            }

            assignment.WaitingForCheck = false;
            assignment.Done = true;
            assignment.CheckedById = checkerId;
            await _repo.Update(assignment);

            Score? score = await _scoreRepo.GetByStudentId(assignment.StudentId);
            if (score == null)
            {
                await _scoreRepo.Create(new Score { StudentId = assignment.StudentId, Amount = assignment.ChoreNav.Point });
            }
            else
            {
                score.Amount += assignment.ChoreNav.Point;
                await _scoreRepo.Update(score);
            }
            return null;
        }

        // A housemate says it wasn't done (well): it goes back to the student's to-do list
        public async Task<string?> Reject(int id, int checkerId)
        {
            Assignment? assignment = await _repo.GetWithChore(id);
            string? error = await CheckError(assignment, checkerId);
            if (error != null)
            {
                return error;
            }

            assignment.WaitingForCheck = false;
            await _repo.Update(assignment);
            return null;
        }

        // Who may check: a housemate from the chore's house, not the student who did it
        private async Task<string?> CheckError(Assignment? assignment, int checkerId)
        {
            if (assignment == null || !assignment.WaitingForCheck)
            {
                return "This chore is not waiting for a check.";
            }
            if (assignment.StudentId == checkerId)
            {
                return "You can't check your own chore.";
            }
            if (await _schedule.HouseOf(checkerId) != assignment.ChoreNav.HouseId)
            {
                return "Only housemates can check this chore.";
            }
            return null;
        }

        public async Task Create(CreateAssignmentDto assignmentDto)
        {
            Assignment NewAssignment = _mapper.Map<Assignment>(assignmentDto);
            await _repo.Create(NewAssignment);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }

        public async Task<List<Assignment>> GetAll()
        {
            return await _repo.GetAll();
        }

        // As DTOs: the loaded chore and student would make the JSON loop
        public async Task<List<GetAssigmentDto>> GetByHouseId(int houseId)
        {
            return _mapper.Map<List<GetAssigmentDto>>(await _repo.GetByHouseId(houseId));
        }

        public async Task<Assignment> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task Update(GetAssigmentDto getAssigmentDto)
        {
            Assignment updateable = _mapper.Map<Assignment>(getAssigmentDto);
            await _repo.Update(updateable);
        }
    }
}
