using JournalWPF.ViewModels.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace JournalWPF.Views.Components
{
    /// <summary>
    /// Логика взаимодействия для SettingsView.xaml
    /// </summary>
    public partial class SettingsView : UserControl
    {
        private string? _currentSidebarPosition = "Left";
        public SettingsView()
        {
            InitializeComponent();
            this.Loaded += (s, e) =>
            {
                if (DataContext is SettingsViewModel vm && !string.IsNullOrEmpty(vm.UserSettings.SidebarPosition))
                {
                    _currentSidebarPosition = vm.UserSettings.SidebarPosition;
                    UpdateVisualSelection(_currentSidebarPosition);
                }
            };
        }

        private void Sidebar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border windowType && windowType.Tag != null)
            {
                _currentSidebarPosition = windowType.Tag.ToString();
                UpdateVisualSelection(_currentSidebarPosition);
                if (this.DataContext is SettingsViewModel vm)
                {
                    vm.UserSettings.SidebarPosition = _currentSidebarPosition;
                }
            }
        }
        private void UpdateVisualSelection(string position)
        {
            var activeBrush = Brushes.Blue;
            var defaultBrush = Brushes.Gray;
            bLeftSidebar.BorderBrush = defaultBrush;
            bTopbar.BorderBrush = defaultBrush;
            bRightSidebar.BorderBrush = defaultBrush;
            switch (position)
            {
                case "Left": bLeftSidebar.BorderBrush = activeBrush; break;
                case "Top": bTopbar.BorderBrush = activeBrush; break;
                case "Right": bRightSidebar.BorderBrush = activeBrush; break;
            }
        }
    }
}
