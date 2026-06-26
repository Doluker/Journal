using JournalWPF.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface INavigationService
    {
        object CurrentView { get; }
        void NavigateTo<T>() where T : class;
        event Action OnViewChanged;
    }
}
