using JournalDTO.DTOs.Common;
using JournalWPF.Data.Interfaces;
using Notifications.Wpf;
namespace JournalWPF.ViewModels.Teacher
{
    public class TeacherJournalGroupsViewModel : BaseJournalGroupsViewModel
    {
        private readonly ICommonService _service;
        public TeacherJournalGroupsViewModel(ICommonService service, INotificationManager notificationManager) : base(notificationManager) => _service = service;
        protected override async Task<List<GroupDTO>> FetchGroupsAsync()
        {
            // Вызываем обычный метод
            return await _service.GetGroupsAsync();
        }
    }
}