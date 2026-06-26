using ClosedXML.Excel;
using JournalDTO.DTOs.Reports;
using JournalDTO.DTOs.Grades;
using System.IO;

namespace JournalApi.Helpers;

public static class ExcelExporter
{
    public static byte[] ExportMonthlyReportToExcel(string groupCode, DateTime month, List<StudentMonthlyReportDTO> students)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Посещаемость");
        worksheet.Cell(1, 1).Value = $"Группа: {groupCode}";
        worksheet.Cell(2, 1).Value = $"Месяц: {month:MMMM yyyy}";
        worksheet.Range(1, 1, 1, 3).Merge().Style.Font.SetBold();
        worksheet.Cell(4, 1).Value = "ФИО Студента";
        worksheet.Cell(4, 2).Value = "Пропуски (Н)";
        worksheet.Cell(4, 3).Value = "Опоздания (О)";
        var headerRow = worksheet.Row(4);
        headerRow.Style.Font.SetBold();
        headerRow.Style.Fill.SetBackgroundColor(XLColor.LightGray);
        for (int i = 0; i < students.Count; i++)
        {
            var student = students[i];
            var currentRow = i + 5;
            worksheet.Cell(currentRow, 1).Value = $"{student.Surname} {student.Name} {student.Patronymic}";
            worksheet.Cell(currentRow, 2).Value = student.TotalAbsences;
            worksheet.Cell(currentRow, 3).Value = student.TotalLateness;
        }

        worksheet.Columns().AdjustToContents();
        return SaveToBytes(workbook);
    }
    public static byte[] ExportMonthlyGradesReportToExcel(int subjectId, DateTime month, List<StudentGradeDTO> studentGrades)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Оценки");
        worksheet.Cell(1, 1).Value = $"Ведомость по предмету ID: {subjectId}";
        worksheet.Cell(2, 1).Value = $"Период: {month:MMMM yyyy}";
        worksheet.Cell(4, 1).Value = "Студент";
        worksheet.Cell(4, 2).Value = "Оценки";
        worksheet.Row(4).Style.Font.SetBold();
        for (int i = 0; i < studentGrades.Count; i++)
        {
            var item = studentGrades[i];
            worksheet.Cell(i + 5, 1).Value = $"{item.StudentSurname} {item.StudentName}";
            worksheet.Cell(i + 5, 2).Value = string.Join(", ", item.Grades);
        }

        worksheet.Columns().AdjustToContents();
        return SaveToBytes(workbook);
    }
    public static byte[] ExportSessionReportToExcel(string groupCode, int semesterNumber, int year, List<StudentSessionReportDTO> students)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Сессия");
        worksheet.Cell(1, 1).Value = $"Итоговая ведомость группы: {groupCode}";
        worksheet.Cell(2, 1).Value = $"Семестр: {semesterNumber}, Учебный год: {year}";
        var allSubjects = students
            .SelectMany(s => s.FinalGrades.Keys)
            .Distinct()
            .OrderBy(s => s)
            .ToList();
        worksheet.Cell(4, 1).Value = "ФИО Студента";
        for (int j = 0; j < allSubjects.Count; j++)
        {
            worksheet.Cell(4, j + 2).Value = allSubjects[j];
        }
        worksheet.Cell(4, allSubjects.Count + 2).Value = "Задолженность";
        worksheet.Row(4).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        for (int i = 0; i < students.Count; i++)
        {
            var student = students[i];
            var rowNum = i + 5;
            worksheet.Cell(rowNum, 1).Value = $"{student.Surname} {student.Name}";
            for (int j = 0; j < allSubjects.Count; j++)
            {
                var subjectName = allSubjects[j];
                if (student.FinalGrades.TryGetValue(subjectName, out var grade))
                {
                    worksheet.Cell(rowNum, j + 2).Value = grade;
                }
                else
                {
                    worksheet.Cell(rowNum, j + 2).Value = "-";
                }
            }
            var debtCell = worksheet.Cell(rowNum, allSubjects.Count + 2);
            debtCell.Value = student.IsAcademicProbation ? "Есть" : "Нет";
            if (student.IsAcademicProbation)
            {
                debtCell.Style.Font.SetFontColor(XLColor.Red);
            }
        }

        worksheet.Columns().AdjustToContents();
        return SaveToBytes(workbook);
    }

    private static byte[] SaveToBytes(XLWorkbook workbook)
    {
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}