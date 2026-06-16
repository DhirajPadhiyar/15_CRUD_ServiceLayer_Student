using _15_CRUD_ServiceLayer_Student.Data;
using _15_CRUD_ServiceLayer_Student.Models;
namespace _15_CRUD_ServiceLayer_Student.Services
{
    public class StudentService
    {
        private readonly ApplicationDbContext _context;
        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAllStudents()
        {
            return _context.Students.ToList();
        }

        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public Student? GetStudentById(int id)
        {
            return _context.Students.Find(id);
        }
        public void DeletedStudent(Student student)
        {
            _context.Students.Remove(student);
            _context.SaveChanges();
        }

        public void UpdatedStudent(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }
    }
}
