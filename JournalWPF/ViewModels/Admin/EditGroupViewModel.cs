using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Admin
{
    public class EditGroupViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly INotificationManager _notificationManager;

        public event Action<GroupDTO> SaveEvent;
        public event Action<int> DeleteEvent;
        public event Action CancelEvent;

        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }

        // Увеличение номера курса группы (ограничено 4 курсом)
        public ICommand IncreaseCourseCommand => new RelayCommand(_ =>
        {
            if (Group != null && Group.Course < 4)
            {
                Group.Course++;
                OnPropertyChanged(nameof(Group));
                CommandManager.InvalidateRequerySuggested();
            }
        });

        // Уменьшение номера курса группы (ограничено 1 курсом)
        public ICommand DecreaseCourseCommand => new RelayCommand(_ =>
        {
            if (Group != null && Group.Course > 1)
            {
                Group.Course--;
                OnPropertyChanged(nameof(Group));
                CommandManager.InvalidateRequerySuggested();
            }
        });

        private string _title;
        // Заголовок окна (динамически меняется: создание/редактирование)
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private Visibility _deleteButtonVisibility = Visibility.Collapsed;
        // Видимость кнопки удаления (скрыта при создании новой группы)
        public Visibility DeleteButtonVisibility
        {
            get => _deleteButtonVisibility;
            set => SetProperty(ref _deleteButtonVisibility, value);
        }

        private GroupDTO _startGroup;
        private GroupDTO _group;
        public GroupDTO Group
        {
            get => _group;
            set => SetProperty(ref _group, value);
        }

        private ObservableCollection<SpecialityDTO> _specialities;
        public ObservableCollection<SpecialityDTO> Specialities
        {
            get => _specialities;
            set => SetProperty(ref _specialities, value);
        }

        private ObservableCollection<CuratorProfileDTO> _teachers;
        public ObservableCollection<CuratorProfileDTO> Teachers
        {
            get => _teachers;
            set => SetProperty(ref _teachers, value);
        }

        private CuratorProfileDTO _selectedTeacher;
        // Выбранный в интерфейсе куратор с автоматической привязкой ID к группе
        public CuratorProfileDTO SelectedTeacher
        {
            get => _selectedTeacher;
            set
            {
                if (SetProperty(ref _selectedTeacher, value))
                {
                    if (Group != null && value != null)
                    {
                        Group.CuratorId = value.Id;
                        OnPropertyChanged(nameof(Group));
                    }
                }
            }
        }

        public EditGroupViewModel(ICommonService commonService, INotificationManager notificationManager)
        {
            _commonService = commonService;
            _notificationManager = notificationManager;
            SaveCommand = new RelayCommand(_ => SaveEvent?.Invoke(Group), CanExecuteSave);
            DeleteCommand = new RelayCommand(_ => DeleteConfirm());
            CancelCommand = new RelayCommand(_ => CancelEvent?.Invoke());
        }

        // Первоначальная настройка формы в зависимости от режима (создание или редактирование)
        public void Initialize(GroupDTO group = null)
        {
            if (group == null)
            {
                Group = new GroupDTO { Course = 1 };
                Title = "Добавление новой группы";
                DeleteButtonVisibility = Visibility.Collapsed;
                _startGroup = null;
            }
            else
            {
                Group = group;
                Title = "Редактирование группы";
                DeleteButtonVisibility = Visibility.Visible;
                GetStartGroup();
            }
        }

        // Асинхронная загрузка справочников специальностей и кураторов для выпадающих списков
        public async Task LoadDataAsync()
        {
            try
            {
                var loadedSpecialites = await _commonService.GetSpecialitiesAsync() ?? new List<SpecialityDTO>();
                Specialities = new ObservableCollection<SpecialityDTO>(loadedSpecialites);

                var loadedCurators = await _commonService.GetCuratorsAsync() ?? new List<CuratorProfileDTO>();
                Teachers = new ObservableCollection<CuratorProfileDTO>(loadedCurators);

                if (Group != null && Teachers != null)
                {
                    SelectedTeacher = Teachers.FirstOrDefault(t => t.Id == Group.CuratorId);
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить списки специальностей и кураторов!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Запрос подтверждения перед безвозвратным удалением группы
        private void DeleteConfirm()
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить группу \"{Group.Code}\"?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                DeleteEvent?.Invoke(Group.Id);
            }
        }

        // Валидация формы: проверка заполнения обязательных полей и наличия изменений при редактировании
        private bool CanExecuteSave(object parameter)
        {
            if (Group == null) return false;

            bool hasCode = !string.IsNullOrWhiteSpace(Group.Code);
            if (!hasCode) return false;

            if (Group.SpecialityId == 0) return false;

            if (_startGroup == null) return true;

            return Group.Code != _startGroup.Code ||
                   Group.Course != _startGroup.Course ||
                   Group.SpecialityId != _startGroup.SpecialityId ||
                   Group.CuratorId != _startGroup.CuratorId;
        }

        // Фиксация исходного состояния группы для отслеживания изменений при редактировании
        public void GetStartGroup() => _startGroup = Group != null ? new GroupDTO()
        {
            Code = Group.Code,
            Course = Group.Course,
            SpecialityId = Group.SpecialityId,
            CuratorId = Group.CuratorId,
        } : throw new NullReferenceException(nameof(Group));
    }
}