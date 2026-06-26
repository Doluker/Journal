using JournalDTO.DTOs.Common;
using JournalWPF.Core;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Admin
{
    public class EditSpecialityViewModel : ObservableObject
    {
        public event Action<int, string, string> SaveSuccess;
        public event Action<int> DeleteSuccess;
        public event Action CancelEvent;

        private int _id;
        private string _value;
        private string _description;
        private string _titleText = "Добавление специальности";
        private Visibility _deleteButtonVisibility = Visibility.Collapsed;

        public string TitleText
        {
            get => _titleText;
            set => SetProperty(ref _titleText, value);
        }

        // Код специальности (например, 09.02.07)
        public string Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        // Наименование (например, Информационные системы...)
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public Visibility DeleteButtonVisibility
        {
            get => _deleteButtonVisibility;
            set => SetProperty(ref _deleteButtonVisibility, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }

        public EditSpecialityViewModel()
        {
            SaveCommand = new RelayCommand(_ => SaveSuccess?.Invoke(_id, Value, Description));
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync());
            CancelCommand = new RelayCommand(_ => CancelEvent?.Invoke());
        }

        public void Initialize(SpecialityDTO speciality = null)
        {
            if (speciality == null)
            {
                _id = 0;
                Value = string.Empty;
                Description = string.Empty;
                TitleText = "Добавление новой специальности";
                DeleteButtonVisibility = Visibility.Collapsed;
            }
            else
            {
                _id = speciality.Id;
                Value = speciality.Value;
                Description = speciality.Description;
                TitleText = "Редактирование специальности";
                DeleteButtonVisibility = Visibility.Visible;
            }
        }

        private async Task DeleteAsync()
        {
            var result = MessageBox.Show($"Вы уверены, что хотите удалить специальность \"{Value}\"? Все связанные группы могут пострадать!",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                DeleteSuccess?.Invoke(_id);
            }
        }
    }
}