using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Tms.Api.Dtos;
using TmsApi.Services;
namespace Tms.Api.Controllers;

// 1. Automatic 400 from Data Annotations (no manual ModelState checks)
// 2. Automatic binding from body/route/query

[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService) : ControllerBase
{

    //Session 1 Exercise 1: GET single course 

    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);
        return course is not null ? Ok(course) : NotFound();
    }
    // Session 2 Exercise 4 Part B
    [HttpGet]
public async Task<IActionResult> GetCourses(
[FromQuery] PagedRequest request, CancellationToken ct)
{
var result = await courseService.GetCoursesAsync(request, ct);
return Ok(result);
}

     // ── Exercise 2 + 3: POST create course

    [HttpPost]
    public async Task<IActionResult> CreateCourse(CreateCourseRequest request, CancellationToken ct)
    {
    // Exercise 3: check BEFORE hitting the database
    // Without this, a duplicate code crashes SaveChangesAsync with 500

    if (await courseService.CodeExistsAsync(request.Code, ct))
    {
        return Conflict(new ProblemDetails
        {
            Title = "Course code already exists",
            Detail = $"A course with code '{request.Code}' is already registered.",
            Status = StatusCodes.Status409Conflict
        });
    }

    var result = await courseService.CreateAsync(request, ct);
    
    // CreatedAtAction → 201 + Location: /api/courses/{id}
    return CreatedAtAction(nameof(GetCourseById), new { id = result.Id }, result);
}
}
