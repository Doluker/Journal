using JournalWPF.Data.Interfaces;
using JournalWPF.ViewModels.Admin;
using JournalWPF.ViewModels.Auth;
using JournalWPF.ViewModels.Components;
using JournalWPF.ViewModels.Student;
using JournalWPF.ViewModels.Teacher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.ViewModels.Handlers
{
    public class SidebarEventsHandler : IEventHandler
    {
        private readonly SidebarViewModel _sidebarVM;
        private readonly TeacherJournalGroupsViewModel _teacherJournalGroupsVM;
        private readonly CuratorJournalGroupsViewModel _curatorJournalGroupsVM;
        private readonly MyAcademicPerformanceViewModel _myAcademicPerformanceVM;
        private readonly StudentScheduleViewModel _studentScheduleVM;
        private readonly TeacherScheduleViewModel _teacherScheduleVM;
        private readonly TeacherSubjectsViewModel _teacherSubjectsVM;
        private readonly SpecialityDirectoryViewModel _specialityDirectoryVM;
        private readonly UsersViewModel _usersVM;
        private readonly ScheduleManagementViewModel _scheduleManagementVM;
        private readonly GroupDirectoryViewModel _groupDirectoryVM;
        private readonly SubjectDirectoryViewModel _subjectDirVM;
        private readonly JournalViewModel _journalVM;
        private readonly INavigationService _navService;
        private readonly IUserSession _userSession;

        public SidebarEventsHandler(
            SidebarViewModel sidebarVM,
            TeacherJournalGroupsViewModel teacherJournalGroupsVM,
            CuratorJournalGroupsViewModel curatorJournalGroupsVM,
            MyAcademicPerformanceViewModel myAcademicPerformanceVM,
            StudentScheduleViewModel studentScheduleVM,
            TeacherScheduleViewModel teacherScheduleVM,
            TeacherSubjectsViewModel teacherSubjectsVM,
            SpecialityDirectoryViewModel specialityDirectoryVM,
            GroupDirectoryViewModel groupDirectoryVM,
            UsersViewModel usersVM,
            ScheduleManagementViewModel scheduleManagementVM,
            SubjectDirectoryViewModel subjectDirVM,
            JournalViewModel journalVM,
            INavigationService navService,
            IUserSession userSession)
        {
            _sidebarVM = sidebarVM;
            _teacherJournalGroupsVM = teacherJournalGroupsVM;
            _curatorJournalGroupsVM = curatorJournalGroupsVM;
            _myAcademicPerformanceVM = myAcademicPerformanceVM;
            _studentScheduleVM = studentScheduleVM;
            _teacherScheduleVM = teacherScheduleVM;
            _teacherSubjectsVM = teacherSubjectsVM;
            _specialityDirectoryVM = specialityDirectoryVM;
            _groupDirectoryVM = groupDirectoryVM;
            _usersVM = usersVM;
            _scheduleManagementVM = scheduleManagementVM;
            _subjectDirVM = subjectDirVM;
            _journalVM = journalVM;
            _navService = navService;
            _userSession = userSession;
        }

        // Подписка на клики элементов меню для маршрутизации, смены экранов и предварительной загрузки данных
        public void Subscribe(MainViewModel mainVM)
        {
            // --- Переходы из меню преподавателя ---
            _sidebarVM.GroupEvent += async () =>
            {
                await _teacherJournalGroupsVM.LoadGroupsAsync();
                _navService.NavigateTo<TeacherJournalGroupsViewModel>();
            };

            _teacherJournalGroupsVM.OpenJournalEvent += (group) =>
            {
                _journalVM.SetGroup(group);
                _navService.NavigateTo<JournalViewModel>();
            };

            _curatorJournalGroupsVM.OpenJournalEvent += (group) =>
            {
                _journalVM.SetGroup(group);
                _navService.NavigateTo<JournalViewModel>();
            };

            _sidebarVM.MyGroupEvent += async () => {
                await _curatorJournalGroupsVM.LoadGroupsAsync();
                _navService.NavigateTo<CuratorJournalGroupsViewModel>();
            };

            // --- Переходы общих UI-компонентов ---
            _sidebarVM.ProfileEvent += () => _navService.NavigateTo<ProfileViewModel>();
            _sidebarVM.SettingsEvent += () => _navService.NavigateTo<SettingsViewModel>();
            _sidebarVM.StudentScheduleEvent += async () =>
            {
                _navService.NavigateTo<StudentScheduleViewModel>();
                await _studentScheduleVM.LoadScheduleAsync();
            };
            _sidebarVM.TeacherScheduleEvent += async () =>
            {
                _navService.NavigateTo<TeacherScheduleViewModel>();
                await _teacherScheduleVM.LoadScheduleAsync();
            };

            // --- Переходы из меню администратора ---
            _sidebarVM.UsersEvent += async () => 
            {
                _navService.NavigateTo<UsersViewModel>();
                await _usersVM.LoadUsersAsync();
            };
            _sidebarVM.GroupDirectoryEvent += async () =>
            {
                _navService.NavigateTo<GroupDirectoryViewModel>();
                await _groupDirectoryVM.LoadGroupsAsync();
            };
            _sidebarVM.SubjectDirectoryEvent += async () =>
            {
                _navService.NavigateTo<SubjectDirectoryViewModel>();
                await _subjectDirVM.LoadSubjectsAsync(); // <-- Перенесено из Code-Behind
            };
            _sidebarVM.SystemLogsEvent += () => _navService.NavigateTo<SystemLogsViewModel>();
            _sidebarVM.ScheduleManagementEvent += async () =>
            {
                _navService.NavigateTo<ScheduleManagementViewModel>();
                await _scheduleManagementVM.LoadInitialDataAsync();
            }
            ;
            _sidebarVM.ScheduleEditorEvent += () => _navService.NavigateTo<ScheduleEditorViewModel>();
            _sidebarVM.TeacherSubjectsEvent += async () =>
            {
                _navService.NavigateTo<TeacherSubjectsViewModel>();
                await _teacherSubjectsVM.InitializeDataAsync();
            };
            _sidebarVM.SpecialityDirectoryEvent += async () =>
            {
                _navService.NavigateTo<SpecialityDirectoryViewModel>();
                await _specialityDirectoryVM.LoadSpecialitiesAsync();
            };
            // --- Переходы из меню студента ---
            _sidebarVM.MyAcademicPerfomanceEvent += async () =>
            {
                _navService.NavigateTo<MyAcademicPerformanceViewModel>();
                await _myAcademicPerformanceVM.LoadPerformanceAsync();
            };

            // --- Сброс текущей авторизованной сессии ---
            _sidebarVM.LogoutEvent += () => {
                _userSession.Clear();
                _navService.NavigateTo<LoginViewModel>();
            };
        }
    }
}