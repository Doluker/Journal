namespace JournalDTO.DTOs.Auth
{
    public class ChangePasswordRequestDTO
    {
        public string Login { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}