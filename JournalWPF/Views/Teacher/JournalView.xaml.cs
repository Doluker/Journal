using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using JournalDTO.DTOs.Grades;
using JournalWPF.ViewModels.Teacher;

namespace JournalWPF.Views.Teacher
{
    public partial class JournalView : UserControl
    {
        public JournalView()
        {
            InitializeComponent();
            MainDataGrid.PreviewKeyDown += MainDataGrid_PreviewKeyDown;
        }

        private async void MainDataGrid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Tab)
            {
                var cellInfo = MainDataGrid.CurrentCell;
                if (cellInfo.IsValid && cellInfo.Item is StudentGradeDTO student)
                {
                    var cellContent = cellInfo.Column.GetCellContent(cellInfo.Item);
                    TextBox textBox = cellContent as TextBox;
                    if (textBox == null && cellContent != null)
                    {
                        textBox = FindVisualChild<TextBox>(cellContent);
                    }
                    if (textBox != null)
                    {
                        DateTime columnDate = DateTime.MinValue;
                        bool isDateValid = false;
                        if (cellInfo.Column.Header is DateTime dateValue)
                        {
                            columnDate = dateValue;
                            isDateValid = true;
                        }
                        else if (cellInfo.Column.Header is string stringDate)
                        {
                            stringDate = stringDate.Trim();
                            if (DateTime.TryParseExact(stringDate, "dd.MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                            {
                                columnDate = new DateTime(DateTime.Now.Year, parsedDate.Month, parsedDate.Day);
                                isDateValid = true;
                            }
                            else if (DateTime.TryParse(stringDate, out var fallbackDate))
                            {
                                columnDate = fallbackDate;
                                isDateValid = true;
                            }
                        }
                        if (isDateValid && DataContext is JournalViewModel viewModel)
                        {
                            string newValue = textBox.Text;
                            await viewModel.SaveStudentGradeAsync(student.StudentId, columnDate, newValue);
                        }
                    }
                }
            }
        }
        private T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            if (obj == null) return null;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T variable) return variable;
                T childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null) return childOfChild;
            }
            return null;
        }
    }
}