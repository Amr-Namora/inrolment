using AutoMapper;
using SIS.Application.DTOs;
using SIS.Application.Services.Interfaces;
using SIS.Domain.Common.Interfaces;
using SIS.Domain;

namespace SIS.Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILoggingClient _logger; // ← add this

        public StudentService(IUnitOfWork uow, IMapper mapper, ILoggingClient logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger; // ← add this
        }

        public async Task<IEnumerable<StudentListDto>> GetAllAsync()
        {
            var students = await _uow.Students.GetAllAsync();
            /*return students.Select(s => new StudentListDto
            {
                Id = s.Id,
                FullName = $"{s.FirstName} {s.LastName}",
                StudentNumber = s.StudentNumber,
                CourseNames = s.StudentCourses?.Select(sc => sc.Course.Name).ToList() ?? new List<string>()
            });*/
            return _mapper.Map<IEnumerable<StudentListDto>>(students);
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id)
        {
            var student = await _uow.Students.GetStudentWithCoursesAsync(id);
            if (student == null) return null;

            /*return new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                PhoneNumber = student.PhoneNumber,
                Age = student.Age,
                IsActive = student.IsActive,
                StudentNumber = student.StudentNumber,
                CourseIds = student.StudentCourses?.Select(sc => sc.CourseId).ToList() ?? new List<int>(),
                CourseNames = student.StudentCourses?.Select(sc => sc.Course.Name).ToList() ?? new List<string>()
            };*/
            return _mapper.Map<StudentDto>(student);
        }
        public async Task<StudentDto> CreateAsync(StudentCreateDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            await _uow.Students.AddAsync(student);

            foreach (var courseId in dto.CourseIds)
            {
                var sc = new StudentCourse { Student = student, CourseId = courseId };
                await _uow.StudentCourses.AddAsync(sc);
            }

            await _uow.CompleteAsync();

            // ← log after saving
            await _logger.LogAsync(
                $"Student {dto.FirstName} {dto.LastName} was created",
                "System"
            );

            return _mapper.Map<StudentDto>(student);
        }

        public async Task UpdateAsync(StudentUpdateDto dto)
        {
            var student = await _uow.Students.GetStudentWithCoursesAsync(dto.Id);
            if (student == null) return;

            _mapper.Map(dto, student);
            _uow.Students.Update(student);

            var existing = student.StudentCourses ?? new List<StudentCourse>();
            foreach (var sc in existing.ToList())
                _uow.StudentCourses.Delete(sc);

            foreach (var cid in dto.CourseIds)
            {
                var sc = new StudentCourse { StudentId = dto.Id, CourseId = cid };
                await _uow.StudentCourses.AddAsync(sc);
            }

            await _uow.CompleteAsync();

            // ← log after updating
            await _logger.LogAsync(
                $"Student with ID {dto.Id} was updated",
                "System"
            );
        }
        public async Task DeleteAsync(Guid id)
        {
            var student = await _uow.Students.GetStudentWithCoursesAsync(id);
            if (student == null) return;

            // remove related studentcourses first
            var existing = student.StudentCourses ?? new List<StudentCourse>();
            foreach(var sc in existing.ToList())
            {
                _uow.StudentCourses.Delete(sc);
            }

            _uow.Students.Delete(student);
            await _uow.CompleteAsync();
            // ← log after deleting
            await _logger.LogAsync(
                $"Student with ID {id} was deleted",
                "System"
            );
        }

        public async Task<StudentDto?> GetByStudentNumberAsync(string studentNumber)
        {
            var student = await _uow.Students.GetByStudentNumberAsync(studentNumber);
            if (student == null) return null;

            /*return new StudentDto
                        {
                            Id = student.Id,
                            FirstName = student.FirstName,
                            LastName = student.LastName,
                            PhoneNumber = student.PhoneNumber,
                            Age = student.Age,
                            IsActive = student.IsActive,
                            StudentNumber = student.StudentNumber
                        };*/
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<int> GetActiveStudentCountAsync()
        {
            var students = await _uow.Students.GetAllAsync();
            return students.Count(s => s.IsActive);
        }

        public async Task<IEnumerable<StudentListDto>> GetActiveStudentsAsync()
        {
            // 1. Get Data
            var students = await _uow.Students.GetAllAsync();

            // 2. Apply Business Logic
            var activeStudents = students.Where(s => s.IsActive);

            // 3. AutoMapper handles the manual mapping in one single line!
            return _mapper.Map<IEnumerable<StudentListDto>>(activeStudents);
        }
    }
}