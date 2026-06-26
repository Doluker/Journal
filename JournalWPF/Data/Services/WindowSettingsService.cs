using JournalWPF.Data.Interfaces;
using JournalWPF.Models;
using JournalWPF.ViewModels;
using System.Windows;

namespace JournalWPF.Data.Services
{
    public class WindowSettingsService : IWindowSettingsService
    {
        public void Initialize(IWindowControl window)
        {
            var settings = SettingsService.Load();
            var res = settings.Resolution.Split('x');
            if (res.Length == 2 && int.TryParse(res[0], out int w) && int.TryParse(res[1], out int h))
            {
                window.CurrentWindowWidth = w;
                window.CurrentWindowHeight = h;
            }
            else
            {
                window.CurrentWindowWidth = 1280;
                window.CurrentWindowHeight = 720;
            }
            window.CurrentWindowState = settings.WindowMode == "Полный экран" ? WindowState.Maximized : WindowState.Normal;
            window.SidebarPosition = settings.SidebarPosition;
            EnsureBounds(window);
        }

        private void EnsureBounds(IWindowControl window)
        {
            var screenW = SystemParameters.PrimaryScreenWidth;
            var screenH = SystemParameters.PrimaryScreenHeight;

            if (window.WindowLeft + window.CurrentWindowWidth > screenW) window.WindowLeft = screenW - window.CurrentWindowWidth;
            if (window.WindowTop + window.CurrentWindowHeight > screenH) window.WindowTop = screenH - window.CurrentWindowHeight;

            if (window.WindowLeft < 0) window.WindowLeft = 0;
            if (window.WindowTop < 0) window.WindowTop = 0;
        }
    }
}