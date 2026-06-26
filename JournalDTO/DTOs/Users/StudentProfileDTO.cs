namespace JournalDTO.DTOs.Users
{
    public class StudentProfileDTO: BaseProfileDTO
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }
        public string GroupCode { get; set; } = null!;
        public string Speciality { get; set; } = null!;

    }
}
