using JournalDTO.DTOs.Common;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using Notifications.Wpf;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Admin
{
    public class GroupDirectoryViewModel : ObservableObject
    {
        private readonly IAdminService _adminService;
        private readonly INotificationManager _notificationManager;
        public ICommand AddGroupCommand { get; }
        public ICommand EditGroupCommand { get; }

        public event Action AddGroupEvent;
        public event Action<GroupDTO> EditGroupEvent;

        private ObservableCollection<GroupDTO> _groups = new();
        // Список всех групп для отображения в таблице (DataGrid) справочника
        public ObservableCollection<GroupDTO> Groups
        {
            get => _groups;
            set => SetProperty(ref _groups, value);
        }

        private GroupDTO _selectedGroup;
        // Выбранная пользователем строка (группа) в интерфейсе справочника
        public GroupDTO SelectedGroup
        {
            get => _selectedGroup;
            set => SetProperty(ref _selectedGroup, value);
        }

        public GroupDirectoryViewModel(IAdminService adminService, INotificationManager notificationManager)
        {
            _adminService = adminService;
            _notificationManager = notificationManager;
            AddGroupCommand = new RelayCommand(_ => AddGroupEvent?.Invoke());
            EditGroupCommand = new RelayCommand(_ =>
            {
                if (SelectedGroup != null)
                {
                    EditGroupEvent?.Invoke(SelectedGroup);
                }
            });
        }

        // Асинхронное получение полного списка групп с сервера и обновление коллекции
        public async Task LoadGroupsAsync()
        {
            try
            {
                var loadedGroups = await _adminService.GetGroupsAsync();
                Groups = loadedGroups != null
                    ? new ObservableCollection<GroupDTO>(loadedGroups)
                    : new ObservableCollection<GroupDTO>();
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Ошибка загрузки групп!",
                    Type = NotificationType.Error
                },
                expirationTime: TimeSpan.FromSeconds(5));
            }
        }
    }
}