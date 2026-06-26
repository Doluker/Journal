using JournalWPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface IWindowSettingsService
    {
        void Initialize(IWindowControl windowControl);
    }
}
