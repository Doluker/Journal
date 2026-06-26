using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.ViewModels.Handlers
{
    public interface IEventHandler
    {
        void Subscribe(MainViewModel mainVM);
    }
}
