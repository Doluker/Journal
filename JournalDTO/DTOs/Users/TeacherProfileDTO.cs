namespace JournalDTO.DTOs.Users;

public class TeacherProfileDTO: BaseProfileDTO
{
    public string Post { get; set; } = null!;
    public decimal Salary { get; set; }
}