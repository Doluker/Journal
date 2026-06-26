using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace JournalWPF.Views.Components
{
    public partial class SidebarView : UserControl
    {
        // Регистрируем Dependency Property, чтобы биндиться к нему напрямую
        public static readonly DependencyProperty PositionProperty =
            DependencyProperty.Register(
                nameof(Position),
                typeof(string),
                typeof(SidebarView),
                new PropertyMetadata("Left"));

        public string Position
        {
            get => (string)GetValue(PositionProperty);
            set => SetValue(PositionProperty, value);
        }

        public SidebarView()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            var toggle = this.Template.FindName("ProfileToggle", this) as ToggleButton;
            if (toggle != null)
            {
                toggle.IsChecked = false;
            }
        }
    }
}