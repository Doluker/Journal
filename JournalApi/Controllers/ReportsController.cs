using JournalDTO.DTOs.Grades;
using JournalDTO.DTOs.Reports;
using JournalApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Teacher,Curator")]
public class ReportController(ReportService _reportService) : ControllerBase
{
    [HttpGet("attendance/monthly")]
    public async Task<ActionResult<MonthlyReportDTO>> GetMonthlyAttendance([FromQuery] int groupId, [FromQuery] DateTime month)
    {
        var report = await _reportService.GetMonthlyAttendanceReportAsync(groupId, month);
        if (report == null)
            return NotFound(new { message = $"Группа с Id {groupId} не найдена или нет данных за указанный месяц." });

        return Ok(report);
    }

    [HttpGet("grades/monthly")]
    public async Task<ActionResult<MonthlyGradeDTO>> GetMonthlyGrades([FromQuery] int subjectId, [FromQuery] DateTime month)
    {
        var report = await _reportService.GetMonthlyGradesReportAsync(subjectId, month);
        if (report == null)
            return NotFound(new { message = $"Занятия по предмету с Id {subjectId} за указанный месяц отсутствуют." });

        return Ok(report);
    }

    [HttpGet("session")]
    public async Task<ActionResult<SessionReportDTO>> GetSessionReport([FromQuery] int groupId, [FromQuery] int semesterNumber, [FromQuery] int year)
    {
        var report = await _reportService.GetSessionReportAsync(groupId, semesterNumber, year);
        if (report == null)
            return BadRequest(new { message = "Не удалось сформировать отчет. Проверьте правильность ID группы и номера семестра (1 или 2)." });

        return Ok(report);
    }

    [HttpGet("statistics/grades")]
    public async Task<ActionResult<Dictionary<string, object>>> GetGradeStatistics(
        [FromQuery] int? subjectId,
        [FromQuery] int? groupId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var stats = await _reportService.GetGradeStatisticsAsync(subjectId, groupId, startDate, endDate);
        return Ok(stats);
    }

    [HttpGet("attendance/monthly/export/excel")]
    public async Task<IActionResult> ExportMonthlyAttendanceExcel([FromQuery] int groupId, [FromQuery] DateTime month)
    {
        try
        {
            var fileBytes = await _reportService.ExportMonthlyAttendanceReportToExcelAsync(groupId, month);
            string fileName = $"Attendance_Group_{groupId}_{month:MM_yyyy}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("grades/monthly/export/excel")]
    public async Task<IActionResult> ExportMonthlyGradesExcel([FromQuery] int subjectId, [FromQuery] DateTime month)
    {
        try
        {
            var fileBytes = await _reportService.ExportMonthlyGradesReportToExcelAsync(subjectId, month);
            string fileName = $"Grades_Subject_{subjectId}_{month:MM_yyyy}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("session/export/excel")]
    public async Task<IActionResult> ExportSessionExcel([FromQuery] int groupId, [FromQuery] int semesterNumber, [FromQuery] int year)
    {
        try
        {
            var fileBytes = await _reportService.ExportSessionReportToExcelAsync(groupId, semesterNumber, year);
            string fileName = $"Session_Group_{groupId}_Semester_{semesterNumber}_{year}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }


    [HttpGet("attendance/monthly/export/pdf")]
    public async Task<IActionResult> ExportMonthlyAttendancePdf([FromQuery] int groupId, [FromQuery] DateTime month)
    {
        try
        {
            var fileBytes = await _reportService.ExportMonthlyAttendanceReportToPdfAsync(groupId, month);
            string fileName = $"Attendance_Group_{groupId}_{month:MM_yyyy}.pdf";
            return File(fileBytes, "application/pdf", fileName);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("grades/monthly/export/pdf")]
    public async Task<IActionResult> ExportMonthlyGradesPdf([FromQuery] int subjectId, [FromQuery] DateTime month)
    {
        try
        {
            var fileBytes = await _reportService.ExportMonthlyGradesReportToPdfAsync(subjectId, month);
            string fileName = $"Grades_Subject_{subjectId}_{month:MM_yyyy}.pdf";
            return File(fileBytes, "application/pdf", fileName);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("session/export/pdf")]
    public async Task<IActionResult> ExportSessionPdf([FromQuery] int groupId, [FromQuery] int semesterNumber, [FromQuery] int year)
    {
        try
        {
            var fileBytes = await _reportService.ExportSessionReportToPdfAsync(groupId, semesterNumber, year);
            string fileName = $"Session_Group_{groupId}_Semester_{semesterNumber}_{year}.pdf";
            return File(fileBytes, "application/pdf", fileName);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}