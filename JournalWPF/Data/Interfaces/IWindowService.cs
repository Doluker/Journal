using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace JournalWPF.Data.Interfaces
{
    public interface IWindowControl
    {
        int CurrentWindowWidth { get; set; }
        int CurrentWindowHeight { get; set; }
        WindowState CurrentWindowState { get; set; }
        double WindowTop { get; set; }
        double WindowLeft { get; set; }
        string SidebarPosition { get; set; }
    }
}
