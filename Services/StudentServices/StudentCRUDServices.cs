using Microsoft.EntityFrameworkCore;
using StudentManagementApp.Data.Context;
using StudentManagementApp.Data.Entities;
using StudentManagementApp.Model;

namespace StudentManagementApp.Services.StudentServices
{
    public class StudentCRUDServices
    {
        private readonly StudentManagementAppDbContext _context;

        public StudentCRUDServices(StudentManagementAppDbContext context)
        {
            _context = context;
        }

        // Create: Add a new student using StudentModel
        public async Task<GetStudentModel> AddStudentAsync(StudentModel studentModel)
        {
            var student = new Student
            {
                FullName = studentModel.FullName,
                Class = studentModel.Class,
                Email = studentModel.Email,
                DateOfBirth = studentModel.DateOfBirth
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return new GetStudentModel(student.Id, student.FullName, student.Class, student.Email, student.DateOfBirth);
        }

        // Read: Get all students as StudentModel
        public async Task<List<StudentModel>> GetAllStudentsAsync()
        {
            var students = await _context.Students.ToListAsync();
            return students.Select(s => new StudentModel
            {
                FullName = s.FullName,
                Class = s.Class,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            }).ToList();
        }

        // Read: Get student by ID as StudentModel
        public async Task<GetStudentModel?> GetStudentByIdAsync(string id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return null;
            }
            return new GetStudentModel(student.Id, student.FullName, student.Class, student.Email, student.DateOfBirth);
        }

        // Update: Modify an existing student using StudentModel (requires ID in model or separate param)
        public async Task<bool> UpdateStudentAsync(string id, StudentModel studentModel)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return false;
            }
            student.FullName = studentModel.FullName;
            student.Class = studentModel.Class;
            student.Email = studentModel.Email;
            student.DateOfBirth = studentModel.DateOfBirth;
            _context.Students.Update(student);
            return await _context.SaveChangesAsync() > 0;
        }

        // Delete: Remove student by ID (unchanged, as it uses ID)
        public async Task<bool> DeleteStudentAsync(string id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return false;
            }
            _context.Students.Remove(student);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
