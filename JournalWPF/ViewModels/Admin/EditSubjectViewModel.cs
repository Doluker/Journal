using JournalDTO.DTOs.Common;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using Notifications.Wpf;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Admin
{
    public class EditSubjectViewModel : ObservableObject
    {

        public event Action<int,string,string> SaveSuccess;
        public event Action<int> DeleteSuccess;
        public event Action CancelEvent;

        private int _id;
        private string _value;
        private string _description;
        private string _titleText = "Добавление дисциплины";
        private Visibility _deleteButtonVisibility = Visibility.Collapsed;

        // Заголовок окна (динамически меняется: добавление/редактирование)
        public string TitleText
        {
            get => _titleText;
            set => SetProperty(ref _titleText, value);
        }

        // Название дисциплины
        public string Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        // Описание или аннотация к дисциплине
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        // Видимость кнопки удаления (скрыта, если создается новая дисциплина)
        public Visibility DeleteButtonVisibility
        {
            get => _deleteButtonVisibility;
            set => SetProperty(ref _deleteButtonVisibility, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }

        public EditSubjectViewModel()
        {
            SaveCommand = new RelayCommand(_ => SaveSuccess?.Invoke(_id,Value,Description));
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync());
            CancelCommand = new RelayCommand(_ => CancelEvent?.Invoke());
        }

        // Первоначальная инициализация полей формы при открытии экрана
        public void Initialize(SubjectDTO subject = null)
        {
            if (subject == null)
            {
                _id = 0;
                Value = string.Empty;
                Description = string.Empty;
                TitleText = "Добавление новой дисциплины";
                DeleteButtonVisibility = Visibility.Collapsed;
            }
            else
            {
                _id = subject.Id;
                Value = subject.Value;
                Description = subject.Description;
                TitleText = "Редактирование дисциплины";
                DeleteButtonVisibility = Visibility.Visible;
            }
        }

        // Безопасное удаление дисциплины
        private async Task DeleteAsync()
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить дисциплину \"{Value}\"?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                DeleteSuccess?.Invoke(_id);
            }
        }
    }
}