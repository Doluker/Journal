using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using JournalDTO.DTOs.Reports;
using JournalDTO.DTOs.Grades;

namespace JournalApi.Helpers;

public static class PdfGenerator
{
    static PdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }
    public static byte[] GenerateMonthlyReportPdf(string groupCode, DateTime month, List<StudentMonthlyReportDTO> students)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10));
                page.Header().Text($"Отчет по посещаемости: Группа {groupCode} ({month:MMMM yyyy})").SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);
                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Студент");
                        header.Cell().Element(CellStyle).Text("Пропуски");
                        header.Cell().Element(CellStyle).Text("Опоздания");
                    });
                    foreach (var student in students)
                    {
                        table.Cell().Element(CellContentStyle).Text($"{student.Surname} {student.Name}");
                        table.Cell().Element(CellContentStyle).AlignCenter().Text(student.TotalAbsences.ToString());
                        table.Cell().Element(CellContentStyle).AlignCenter().Text(student.TotalLateness.ToString());
                    }
                });
            });
        }).GeneratePdf();
    }
    public static byte[] GenerateMonthlyGradesReportPdf(int subjectId, DateTime month, List<StudentGradeDTO> studentGrades)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);

                page.Header().Text($"Ведомость оценок (ID предмета: {subjectId}) - {month:MMMM yyyy}")
                    .SemiBold().FontSize(14);

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2); // ФИО
                        columns.RelativeColumn(3); // Оценки
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Студент");
                        header.Cell().Element(CellStyle).Text("Оценки за месяц");
                    });

                    foreach (var grade in studentGrades)
                    {
                        table.Cell().Element(CellContentStyle).Text($"{grade.StudentSurname} {grade.StudentName}");
                        table.Cell().Element(CellContentStyle).Text(string.Join(", ", grade.Grades));
                    }
                });
            });
        }).GeneratePdf();
    }
    public static byte[] GenerateSessionReportPdf(string groupCode, int semesterNumber, int year, List<StudentSessionReportDTO> students)
    {
        var subjects = students.SelectMany(s => s.FinalGrades.Keys).Distinct().OrderBy(x => x).ToList();
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.Header().Text($"Сессионная ведомость: {groupCode} | Семестр: {semesterNumber} | Год: {year}").SemiBold().FontSize(14);
                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);
                        foreach (var sub in subjects) columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Студент");
                        foreach (var sub in subjects) header.Cell().Element(CellStyle).Text(sub);
                        header.Cell().Element(CellStyle).Text("Долги");
                    });
                    foreach (var student in students)
                    {
                        table.Cell().Element(CellContentStyle).Text($"{student.Surname} {student.Name}");
                        foreach (var sub in subjects)
                        {
                            student.FinalGrades.TryGetValue(sub, out var grade);
                            table.Cell().Element(CellContentStyle).AlignCenter().Text(grade ?? "-");
                        }
                        var debtText = student.IsAcademicProbation ? "Есть" : "Нет";
                        table.Cell().Element(CellContentStyle).AlignCenter().Text(debtText).FontColor(student.IsAcademicProbation ? Colors.Red.Medium : Colors.Black);
                    }
                });
            });
        }).GeneratePdf();
    }
    private static IContainer CellStyle(IContainer container)
    {
        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
    }

    private static IContainer CellContentStyle(IContainer container)
    {
        return container.PaddingVertical(5).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
    }
}