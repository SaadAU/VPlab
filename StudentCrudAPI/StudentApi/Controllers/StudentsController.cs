using Microsoft.AspNetCore.Mvc;
using StudentApi.DL;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]   // api/students
public class StudentsController : ControllerBase
{
    private readonly StudentDL _studentDL;

    public StudentsController(StudentDL studentDL)
    {
        _studentDL = studentDL;
    }

    // GET api/students
    [HttpGet]
    public ActionResult<List<Student>> GetAll()
    {
        return Ok(_studentDL.GetAll());
    }

    // GET api/students/5
    [HttpGet("{id}")]
    public ActionResult<Student> GetById(int id)
    {
        Student? student = _studentDL.GetById(id);

        if (student == null)
            return NotFound();

        return Ok(student);
    }

    // POST api/students  (add)
    [HttpPost]
    public IActionResult Add(Student student)
    {
        _studentDL.Add(student);
        return Ok();
    }

    // PUT api/students/5  (replace the whole record)
    [HttpPut("{id}")]
    public IActionResult Update(int id, Student student)
    {
        if (_studentDL.GetById(id) == null)
            return NotFound();

        student.Id = id;
        _studentDL.Update(student);
        return NoContent();
    }

    // PATCH api/students/5  (change only the fields that were sent)
    [HttpPatch("{id}")]
    public IActionResult Patch(int id, StudentPatch patch)
    {
        Student? student = _studentDL.GetById(id);

        if (student == null)
            return NotFound();

        student.Name = patch.Name ?? student.Name;
        student.Email = patch.Email ?? student.Email;
        student.Age = patch.Age ?? student.Age;
        student.DepartmentId = patch.DepartmentId ?? student.DepartmentId;

        _studentDL.Update(student);
        return NoContent();
    }

    // DELETE api/students/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_studentDL.GetById(id) == null)
            return NotFound();

        _studentDL.Delete(id);
        return NoContent();
    }
}
