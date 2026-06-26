using JournalDTO.DTOs.Common;
using JournalWPF.Data.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Teacher
{
    public class CuratorJournalGroupsViewModel : BaseJournalGroupsViewModel
    {
        private readonly ICuratorService _service;

        public CuratorJournalGroupsViewModel(ICuratorService service, INotificationManager notificationManager)
            : base(notificationManager)
        {
            _service = service;
        }

        // Запрос списка курируемых учебных групп через специализированный сервис куратора
        protected override async Task<List<GroupDTO>> FetchGroupsAsync()
        {
            return await _service.GetMyGroupsAsync();
        }
    }
}