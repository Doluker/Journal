namespace JournalDTO.DTOs.Users;

public class CuratorProfileDTO:BaseProfileDTO
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }
    public string Post { get; set; } = null!;
    public decimal Salary { get; set; }
    public string GroupCode { get; set; } = null!;
}