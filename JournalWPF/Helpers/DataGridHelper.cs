using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace JournalWPF.Helpers
{
    public static class DataGridHelper
    {
        public static readonly DependencyProperty DynamicColumnsProperty =
            DependencyProperty.RegisterAttached("DynamicColumns", typeof(IEnumerable<DateTime>), typeof(DataGridHelper),
                new PropertyMetadata(OnDynamicColumnsChanged));

        public static void SetDynamicColumns(DependencyObject element, IEnumerable<DateTime> value) => element.SetValue(DynamicColumnsProperty, value);
        public static IEnumerable<DateTime> GetDynamicColumns(DependencyObject element) => (IEnumerable<DateTime>)element.GetValue(DynamicColumnsProperty);

        private static void OnDynamicColumnsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var grid = d as DataGrid;
            if (grid == null || e.NewValue == null) return;

            var dates = (IEnumerable<DateTime>)e.NewValue;

            var firstColumn = grid.Columns[0];
            var lastColumn = grid.Columns[grid.Columns.Count - 1];
            grid.Columns.Clear();
            grid.Columns.Add(firstColumn);

            int index = 0;
            foreach (var date in dates)
            {
                var column = new DataGridTemplateColumn
                {
                    Header = date.ToString("dd.MM"),
                    Width = 55,
                    MinWidth = 55,
                    CellTemplate = CreateTemplate(index++)
                };
                grid.Columns.Add(column);
            }
            var spacerColumn = new DataGridTextColumn
            {
                Header = "",
                Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                Visibility = Visibility.Collapsed,
                IsReadOnly = true,
                CanUserReorder = false,
                CanUserSort = false,
                CanUserResize = false
            };
            var headerStyle = new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader));
            headerStyle.Setters.Add(new Setter(UIElement.IsHitTestVisibleProperty, false));
            headerStyle.Setters.Add(new Setter(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent));
            spacerColumn.HeaderStyle = headerStyle;

            grid.Columns.Add(spacerColumn);
            grid.Columns.Add(lastColumn);
            EmptyColumnVisability(grid, spacerColumn, dates);
            grid.SizeChanged -= (s, args) => EmptyColumnVisability(grid, spacerColumn, dates);
            grid.SizeChanged += (s, args) => EmptyColumnVisability(grid, spacerColumn, dates);
        }

        private static DataTemplate CreateTemplate(int index)
        {
            string xaml = $@"
    <DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
            <TextBox Text='{{Binding Grades[{index}], Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}}' 
                     VerticalAlignment='Center' 
                     HorizontalAlignment='Center' 
                     FontWeight='Bold' 
                     Foreground='#475569'
                     Background='Transparent'
                     BorderThickness='0'
                     TextAlignment='Center'
                     Width='30'
                     MaxLength='1'/>
    </DataTemplate>";
            return (DataTemplate)System.Windows.Markup.XamlReader.Parse(xaml);
        }
        private static void EmptyColumnVisability(DataGrid grid, DataGridTextColumn column, IEnumerable<DateTime>? dates)
        {
            column.Visibility = grid.ActualWidth < (220 + (dates.Count() * 55 + 50) + 100) ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
