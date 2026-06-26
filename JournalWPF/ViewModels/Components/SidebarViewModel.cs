using JournalWPF.Core;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Components
{
    public class SidebarViewModel : ObservableObject
    {
        public ICommand GroupCommand { get; }
        public ICommand ProfileCommand { get; }
        public ICommand SettingsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand StudentScheduleCommand { get; }
        public ICommand TeacherScheduleCommand { get; }
        public ICommand MyGroupCommand { get; }
        public ICommand UsersCommand { get; }
        public ICommand GroupDirectoryCommand { get; }
        public ICommand SubjectDirectoryCommand { get; }
        public ICommand SystemSettingsCommand { get; }
        public ICommand MyAcademicPerfomanceCommand { get; }
        public ICommand SystemLogsCommand { get; }
        public ICommand ScheduleManagementCommand { get; }
        public ICommand ScheduleEditorCommand { get; }
        public ICommand TeacherSubjectsCommand { get; }
        public ICommand SpecialityDirectoryCommand { get; }

        public event Action GroupEvent;
        public event Action ProfileEvent;
        public event Action SettingsEvent;
        public event Action LogoutEvent;
        public event Action StudentScheduleEvent;
        public event Action TeacherScheduleEvent;
        public event Action MyGroupEvent;
        public event Action UsersEvent;
        public event Action GroupDirectoryEvent;
        public event Action SubjectDirectoryEvent;
        public event Action SystemSettingsEvent;
        public event Action MyAcademicPerfomanceEvent;
        public event Action SystemLogsEvent;
        public event Action ScheduleManagementEvent;
        public event Action ScheduleEditorEvent;
        public event Action TeacherSubjectsEvent;
        public event Action SpecialityDirectoryEvent;

        private string _role;
        // Строковое представление роли (пересчитывает булевые свойства прав доступа при изменении)
        public string Role
        {
            get => _role;
            set
            {
                if (SetProperty(ref _role, value))
                {
                    OnPropertyChanged(nameof(IsTeacher));
                    OnPropertyChanged(nameof(IsCurator));
                    OnPropertyChanged(nameof(IsAdmin));
                    OnPropertyChanged(nameof(IsStudent));
                }
            }
        }

        private string _surnameInitial;
        // Первая буква фамилии пользователя для круглой аватарки-заглушки в меню
        public string SurnameInitial
        {
            get => _surnameInitial;
            set => SetProperty(ref _surnameInitial, value);
        }

        private string _userName;
        // Отображаемое имя пользователя формата "Фамилия Имя" для шапки сайдбара
        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        private string _sidebarPosition;
        // Конфигурация размещения панели ("Left" / "Right") для динамического изменения макета View
        public string SidebarPosition
        {
            get => _sidebarPosition;
            set => SetProperty(ref _sidebarPosition, value);
        }

        public bool IsTeacher => Role == "Преподаватель" || Role == "Куратор";
        public bool IsCurator => Role == "Куратор";
        public bool IsAdmin => Role == "Администратор";
        public bool IsStudent => Role == "Студент";

        public SidebarViewModel()
        {
            GroupCommand = new RelayCommand(_ => GroupEvent?.Invoke());
            ProfileCommand = new RelayCommand(_ => ProfileEvent?.Invoke());
            SettingsCommand = new RelayCommand(_ => SettingsEvent?.Invoke());
            LogoutCommand = new RelayCommand(_ => LogoutEvent?.Invoke());
            StudentScheduleCommand = new RelayCommand(_ => StudentScheduleEvent?.Invoke());
            TeacherScheduleCommand = new RelayCommand(_ => TeacherScheduleEvent?.Invoke());
            MyGroupCommand = new RelayCommand(_ => MyGroupEvent?.Invoke());
            UsersCommand = new RelayCommand(_ => UsersEvent?.Invoke());
            GroupDirectoryCommand = new RelayCommand(_ => GroupDirectoryEvent?.Invoke());
            SubjectDirectoryCommand = new RelayCommand(_ => SubjectDirectoryEvent?.Invoke());
            SystemSettingsCommand = new RelayCommand(_ => SystemSettingsEvent?.Invoke());
            MyAcademicPerfomanceCommand = new RelayCommand(_ => MyAcademicPerfomanceEvent?.Invoke());
            SystemLogsCommand = new RelayCommand(_ => SystemLogsEvent?.Invoke());
            ScheduleEditorCommand = new RelayCommand(_ => ScheduleEditorEvent?.Invoke());
            ScheduleManagementCommand = new RelayCommand(_ => ScheduleManagementEvent?.Invoke());
            TeacherSubjectsCommand = new RelayCommand(_ => TeacherSubjectsEvent?.Invoke());
            SpecialityDirectoryCommand = new RelayCommand(_ => SpecialityDirectoryEvent?.Invoke());
        }

        // Извлечение и форматирование персональных данных профиля для элементов визуализации меню
        public void GetProfileData(BaseProfileDTO profile)
        {
            SurnameInitial = !string.IsNullOrEmpty(profile.Surname) ? profile.Surname[0].ToString().ToUpper() : "?";
            string Fullname = $"{profile.Surname} {profile.Name}";
            UserName = !string.IsNullOrEmpty(Fullname) ? Fullname : "Неизвестный пользователь";
        }
    }
}