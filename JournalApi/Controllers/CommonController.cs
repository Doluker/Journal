using AutoMapper;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalApi.Interfaces;
using Microsoft.AspNetCore.Mvc;
using JournalDTO.DTOs.Users;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommonController(ICommonService _commonService, IMapper _mapper) : ControllerBase
{
    [HttpGet("subjects")]
    public async Task<ActionResult<List<SubjectDTO>>> GetSubjects()
    {
        var data = await _commonService.GetAllAsync<Subject>();
        return Ok(_mapper.Map<List<SubjectDTO>>(data));
    }

    [HttpGet("specialities")]
    public async Task<ActionResult<List<SpecialityDTO>>> GetSpecialities()
    {
        var data = await _commonService.GetAllAsync<Speciality>();
        return Ok(_mapper.Map<List<SpecialityDTO>>(data));
    }

    [HttpGet("lesson-types")]
    public async Task<ActionResult<List<LessonTypeDTO>>> GetLessonTypes()
    {
        var data = await _commonService.GetAllAsync<LessonType>();
        return Ok(_mapper.Map<List<LessonTypeDTO>>(data));
    }

    [HttpGet("grades")]
    public async Task<ActionResult<List<GradeDTO>>> GetGrades()
    {
        var data = await _commonService.GetAllAsync<Grade>();
        return Ok(_mapper.Map<List<GradeDTO>>(data));
    }
    [HttpGet("groups")]
    public async Task<ActionResult<List<GroupDTO>>> GetGroups()
    {
        var data = await _commonService.GetAllAsync<Group>();
        return Ok(_mapper.Map<List<GroupDTO>>(data));
    }
    [HttpGet("users/students")]
    public async Task<ActionResult<List<BaseProfileDTO>>> GetStudents()
    {
        var students = await _commonService.GetAllAsync<Student>();
        var studentsdto = _mapper.Map<List<BaseProfileDTO>>(students);
        studentsdto.ForEach(sd => sd.Role = "Student");
        return Ok(studentsdto);
    }
    [HttpGet("users/employees")]
    public async Task<ActionResult<List<BaseProfileDTO>>> GetEmployees()
    {
        var employees = await _commonService.GetAllAsync<Employee>();
        var employeesdto = _mapper.Map<List<BaseProfileDTO>>(employees);
        for (int i = 0; i < employees.Count; i++)
        {
            employeesdto[i].Role = employees[i].PostId switch
            {
                1 => "Admin",
                2 => "Teacher",
                3 => "Curator",
                _ => "Teacher"
            };
        }
        return Ok(employeesdto);
    }
    [HttpGet("users/employees/teachers")]
    public async Task<ActionResult<List<TeacherProfileDTO>>> GetTeacher()
    {
        var employees = await _commonService.GetAllAsync<Employee>();
        var teachers = employees.Where(e => e.PostId == 2);
        var employeesdto = _mapper.Map<List<TeacherProfileDTO>>(teachers);
        for (int i = 0; i < employeesdto.Count; i++)
        {
            employeesdto[i].Role = "Teacher";
        }
        return Ok(employeesdto);
    }
    [HttpGet("users/employees/curators")]
    public async Task<ActionResult<List<CuratorProfileDTO>>> GetCurators()
    {
        var employees = await _commonService.GetAllAsync<Employee>();
        var curators = employees.Where(e => e.PostId == 3);
        var employeesdto = _mapper.Map<List<CuratorProfileDTO>>(curators);
        for (int i = 0; i < employeesdto.Count; i++)
        {
            employeesdto[i].Role = "Curator";
        }

        return Ok(employeesdto);
    }
    [HttpGet("users/employees/admins")]
    public async Task<ActionResult<List<BaseProfileDTO>>> GetAdmins()
    {
        var employees = await _commonService.GetAllAsync<Employee>();
        var admins = employees.Where(e => e.PostId == 1).ToList();
        var employeesdto = _mapper.Map<List<BaseProfileDTO>>(admins);
        for (int i = 0; i < employeesdto.Count; i++)
        {
            employeesdto[i].Role = "Admin";
        }

        return Ok(employeesdto);
    }
}