using JournalWPF.Core;
using JournalWPF.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Components
{
    public class HeaderBarViewModel : ObservableObject
    {
        public ICommand SwapViewCommand { get; }

        public event Action SwapSuccessful;

        private string _btContent = "Регистрация";
        public string btContent
        {
            get => _btContent;
            set => SetProperty(ref _btContent, value);
        }

        public HeaderBarViewModel()
        {
            SwapViewCommand = new RelayCommand(_ => SwapSuccessful?.Invoke());
        }
    }
}