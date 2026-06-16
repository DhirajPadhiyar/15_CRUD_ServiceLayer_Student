using _15_CRUD_ServiceLayer_Student.Models;
using _15_CRUD_ServiceLayer_Student.Services;
using Microsoft.AspNetCore.Mvc;

namespace _15_CRUD_ServiceLayer_Student.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentService _studentService;
        public StudentsController(StudentService studentService)
        {
            _studentService = studentService;
        }
        public IActionResult StudentList()
        {
            var students = _studentService.GetAllStudents();
            return View(students);
        }

        public IActionResult AddStudent()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            _studentService.AddStudent(student);
            return RedirectToAction("StudentList");
        }

        public IActionResult DeleteStudent(int id)
        {
            var student = _studentService.GetStudentById(id);

            if(student==null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost,ActionName("DeleteStudent")]
        public IActionResult DeleteConfirmed(Student student)
        {
            if (student == null)
            {
                return NotFound();
            }
            _studentService.DeletedStudent(student);
            return RedirectToAction("StudentList");
        }

        public IActionResult UpdateStudent(int id) 
        {
            var student = _studentService.GetStudentById(id);

            if(student==null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost, ActionName("UpdateStudent")]
        public IActionResult UpdateConfirmed(Student student)
        {

            if(student==null)
            {
                return NotFound();
            }
            _studentService.UpdatedStudent(student);

            return RedirectToAction("StudentList");
        }
    }
}
