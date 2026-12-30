using Microsoft.AspNetCore.Mvc;
using StudentApi.DL;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]   // api/departments
public class DepartmentsController : ControllerBase
{
    private readonly DepartmentDL _departmentDL;

    public DepartmentsController(DepartmentDL departmentDL)
    {
        _departmentDL = departmentDL;
    }

    // GET api/departments
    [HttpGet]
    public ActionResult<List<Department>> GetAll()
    {
        return Ok(_departmentDL.GetAll());
    }

    // GET api/departments/counts
    [HttpGet("counts")]
    public ActionResult<List<Department>> GetStudentCounts()
    {
        return Ok(_departmentDL.GetStudentCounts());
    }
}
