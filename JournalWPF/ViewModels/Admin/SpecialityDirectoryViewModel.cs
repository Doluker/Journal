using JournalDTO.DTOs.Common;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Admin
{
    public class SpecialityDirectoryViewModel : ObservableObject
    {
        private readonly IAdminService _adminService;
        private readonly ICommonService _commonService;// Используем AdminService для CRUD
        private readonly INotificationManager _notificationManager;

        public ICommand AddSpecialityCommand { get; }
        public ICommand EditSpecialityCommand { get; }

        public event Action AddSpecialityEvent;
        public event Action<SpecialityDTO> EditSpecialityEvent;

        private List<SpecialityDTO> _specialities;
        public List<SpecialityDTO> Specialities
        {
            get => _specialities ?? (_specialities = new List<SpecialityDTO>());
            set => SetProperty(ref _specialities, value);
        }

        private SpecialityDTO _selectedSpeciality;
        public SpecialityDTO SelectedSpeciality
        {
            get => _selectedSpeciality;
            set => SetProperty(ref _selectedSpeciality, value);
        }

        public SpecialityDirectoryViewModel(IAdminService adminService,ICommonService commonService, INotificationManager notificationManager)
        {
            _adminService = adminService;
            _commonService = commonService;
            _notificationManager = notificationManager;

            AddSpecialityCommand = new RelayCommand(_ => AddSpecialityEvent?.Invoke());
            EditSpecialityCommand = new RelayCommand(_ => {
                if (SelectedSpeciality != null)
                {
                    EditSpecialityEvent?.Invoke(SelectedSpeciality);
                }
            });
        }

        public async Task LoadSpecialitiesAsync()
        {
            try
            {
                Specialities = await _commonService.GetSpecialitiesAsync() ?? new();
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить список специальностей!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }
    }
}