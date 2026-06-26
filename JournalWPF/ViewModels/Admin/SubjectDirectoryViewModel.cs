using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Admin
{
    public class SubjectDirectoryViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly INotificationManager _notificationManager;

        public ICommand AddSubjectCommand { get; }
        public ICommand EditSubjectCommand { get; }
        public event Action AddSubjectEvent;
        public event Action<SubjectDTO> EditSubjectEvent;

        private List<SubjectDTO> _subjects;
        // Список всех дисциплин для отображения в DataGrid справочника
        public List<SubjectDTO> Subjects
        {
            get => _subjects ?? (_subjects = new List<SubjectDTO>());
            set => SetProperty(ref _subjects, value);
        }

        private SubjectDTO _selectedSubject;
        // Текущая выбранная пользователем строка (дисциплина) в интерфейсе
        public SubjectDTO SelectedSubject
        {
            get => _selectedSubject;
            set => SetProperty(ref _selectedSubject, value);
        }

        public SubjectDirectoryViewModel(ICommonService commonService, INotificationManager notificationManager)
        {
            _commonService = commonService;
            _notificationManager = notificationManager;

            AddSubjectCommand = new RelayCommand(_ => AddSubjectEvent?.Invoke());
            EditSubjectCommand = new RelayCommand(_ => {
                if (SelectedSubject != null)
                {
                    EditSubjectEvent?.Invoke(SelectedSubject);
                }
            });
        }

        // Асинхронное скачивание полного списка предметов с сервера через API
        public async Task LoadSubjectsAsync()
        {
            try
            {
                Subjects = await _commonService.GetSubjectsAsync() ?? new();
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить список дисциплин!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }
    }
}