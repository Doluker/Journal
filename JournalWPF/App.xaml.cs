using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.Data.Services;
using JournalWPF.Data.Services.API;
using JournalWPF.ViewModels;
using JournalWPF.ViewModels.Admin;
using JournalWPF.ViewModels.Auth;
using JournalWPF.ViewModels.Components;
using JournalWPF.ViewModels.Handlers;
using JournalWPF.ViewModels.Student;
using JournalWPF.ViewModels.Teacher;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Wpf;
using System;
using System.Windows;

namespace JournalWPF
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            IServiceCollection services = new ServiceCollection();
            // Admin
            services.AddSingleton<GroupDirectoryViewModel>();
            services.AddSingleton<EditUserViewModel>();
            services.AddSingleton<EditGroupViewModel>();
            services.AddSingleton<EditSubjectViewModel>();
            services.AddSingleton<EditSpecialityViewModel>();
            services.AddSingleton<SubjectDirectoryViewModel>();
            services.AddSingleton<SystemLogsViewModel>();
            services.AddSingleton<UsersViewModel>();
            services.AddSingleton<ScheduleManagementViewModel>();
            services.AddSingleton<ScheduleEditorViewModel>();
            services.AddSingleton<ScheduleGeneratorViewModel>();
            services.AddSingleton<TeacherSubjectsViewModel>();
            services.AddSingleton<SpecialityDirectoryViewModel>();
            // Auth
            services.AddSingleton<LoginViewModel>();
            services.AddSingleton<RegisterViewModel>();
            // Components
            services.AddSingleton<HeaderBarViewModel>();
            services.AddSingleton<ProfileViewModel>();
            services.AddSingleton<SettingsViewModel>();
            services.AddSingleton<SidebarViewModel>();
            // Student
            services.AddSingleton<MyAcademicPerformanceViewModel>();
            services.AddSingleton<JournalViewModel>();
            services.AddSingleton<StudentScheduleViewModel>();
            // Teacher
            services.AddSingleton<TeacherJournalGroupsViewModel>();
            services.AddSingleton<CuratorJournalGroupsViewModel>();
            services.AddSingleton<TeacherScheduleViewModel>();
            // Основа
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
            // Сервисы и интерфейсы
            services.AddSingleton<IUserSession, UserSession>();
            services.AddTransient<JwtRefreshHandler>();
            services.AddHttpClient<IAuthService, ApiAuthService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>();
            services.AddHttpClient<IRegisterService, ApiRegisterService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>(); ;
            services.AddHttpClient<IAdminService, ApiAdminService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IWindowSettingsService, WindowSettingsService>();
            services.AddHttpClient<ICommonService, ApiCommonService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>();
            services.AddHttpClient<ICuratorService, ApiCuratorService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>();
            services.AddHttpClient<ILessonService, ApiLessonService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>();
            services.AddHttpClient<IScheduleService, ApiScheduleService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>();
            services.AddHttpClient<IJournalService, ApiJournalService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7113/");
            }).AddHttpMessageHandler<JwtRefreshHandler>();
            services.AddSingleton<INotificationManager, NotificationManager>();
            // Handlers
            services.AddSingleton<IEventHandler, AdminEventsHandler>();
            services.AddSingleton<IEventHandler, AuthEventsHandler>();
            services.AddSingleton<IEventHandler, SidebarEventsHandler>();
            services.AddSingleton<IEventHandler, SettingsEventsHandler>();
            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }
    }
}