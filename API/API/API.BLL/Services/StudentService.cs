using API.API.BLL.DTOs;
using API.API.BLL.Interfaces;
using API.API.DAL.Repositories;
using API.Repository.Models;
using AutoMapper;

namespace API.API.BLL.Services
{
    public class StudentService : IStudentService
    {
        private readonly StudentRepository _repo;
        private readonly IMapper _mapper;
        private readonly AuthenticationService _auth;
        private readonly RoomRepository _roomRepo;
        private readonly HouseRepository _houseRepo;
        private readonly EmailService _email;
        private readonly IConfiguration _config;
        private readonly ChoreScheduleService _schedule;

        public StudentService(StudentRepository repo, IMapper mapper, AuthenticationService auth,
            RoomRepository roomRepo, HouseRepository houseRepo, EmailService email, IConfiguration config,
            ChoreScheduleService schedule)
        {
            _schedule = schedule;
            _repo = repo;
            _mapper = mapper;
            _auth = auth;
            _roomRepo = roomRepo;
            _houseRepo = houseRepo;
            _email = email;
            _config = config;
        }

        // Creates the student in a free room and emails them a temporary password.
        // Returns false when the email could not be sent (the account still exists,
        // and the password is in Created-Students.csv).
        public async Task<bool> Create(CreateStudentDto student)
        {
            Student createable = _mapper.Map<Student>(student);
            string password = _auth.GeneratePassword();
            createable.PasswordHash = _auth.HashPassword(password);
            createable.MustChangePassword = true;
            await _repo.Create(createable);

            Room room = await _roomRepo.GetById(student.RoomId);
            room.StudentId = createable.Id;
            room.Available = false;
            await _roomRepo.Update(room);

            House house = await _houseRepo.GetById(room.HouseId);
            house.RoomsAvailable--;
            await _houseRepo.Update(house);

            // the new housemate shares the not yet planned chores from now on
            await _schedule.TrySchedule(house.Id);

            if (!File.Exists("Created-Students.csv"))
            {
                File.WriteAllText("Created-Students.csv", "Email,Password" + Environment.NewLine);
            }
            File.AppendAllText("Created-Students.csv", $"{createable.Email},{password}" + Environment.NewLine);

            string body =
                $"Hi {createable.FirstName},\n\n" +
                "An account has been made for you on Housemates.\n\n" +
                $"Email: {createable.Email}\n" +
                $"Temporary password: {password}\n\n" +
                $"Log in at {_config["API_BASE_URL"]}/login.html\n" +
                "You will be asked to choose your own password after your first login.\n";

            try
            {
                await _email.Send(createable.Email, "Your Housemates account", body);
                return true;
            }
            catch (Exception e)
            {
                // shows up in the container logs (Dokploy → Logs), e.g. wrong app password
                Console.WriteLine($"Email to {createable.Email} failed: {e.Message}");
                return false;
            }
        }

        public async Task ChangePassword(int id, string password)
        {
            Student student = await _repo.GetById(id);
            student.PasswordHash = _auth.HashPassword(password);
            student.MustChangePassword = false;
            await _repo.Update(student);
        }

        public async Task CreateWithId(Student student)
        {
            await _repo.Create(student);
        }

        // Frees the student's room first (the opposite of Create), because the
        // database does not let a student be deleted while a room still points to them.
        public async Task Delete(int id)
        {
            Room? room = await _roomRepo.GetByStudentIdAsync(id);
            if (room != null)
            {
                room.StudentId = null;
                room.Available = true;
                await _roomRepo.Update(room);

                House house = await _houseRepo.GetById(room.HouseId);
                house.RoomsAvailable++;
                await _houseRepo.Update(house);
            }

            await _repo.Delete(id);

            // their planned chores were deleted with them: give those days to the others
            await _schedule.TrySchedule(room?.HouseId);
        }

        public async Task<List<Student>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Student> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task Update(GetStudentDto student)
        {
            Student updateable = _mapper.Map<Student>(student);
            await _repo.Update(updateable);
        }
    }
}
