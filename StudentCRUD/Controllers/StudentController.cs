using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCRUD.Models;

namespace StudentCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private static readonly List<Student> students = [
            new Student { Id = 1, Name = "Yash", Age = 19, Email = "yashnarola2525@gmail.com" },
            new Student { Id = 2, Name = "Jeel", Age = 20, Email = "jeelmoti@gmail.com" },
            new Student { Id = 3, Name = "Zalak", Age = 16, Email = "zalaknarola@gmail.com"}
        ];


        #region Get All Students
        [HttpGet]
            public IActionResult GetAllStudents()
            {
                return Ok(students);
            }
        #endregion

        #region Get By id Student
        #endregion

        #region Create Student
        [HttpPost]
            public IActionResult creatStudent(Student stu)
            {
                stu.Id = students.Count == 0 ? 0 : students.Max(s => s.Id) + 1;

                students.Add(stu);
                return Ok(stu);
            }
        #endregion

        #region Update Student
        [HttpPut("{id}")]
            public IActionResult UpdateStudent(int id, Student updatedStu)
            {
                Student? stu = students.FirstOrDefault(s => s.Id == id);

                if (stu is null)
                    return NotFound();

                stu.Name = updatedStu.Name;
                stu.Age = updatedStu.Age;
                stu.Email = updatedStu.Email;

                return NoContent();
            }
        #endregion


        #region Delete Student
        [HttpDelete("{id" +
            "}")]
            public IActionResult DeleteStudent(int id)
            {
                Student? stu = students.FirstOrDefault(s => s.Id == id);

                if (stu is null) return NotFound();

                students.Remove(stu);
                return NoContent();
            }
        #endregion
    }
}
