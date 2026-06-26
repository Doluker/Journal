using JournalDTO.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.Data.Interfaces
{
    public interface ICuratorService
    {
        Task<List<GroupDTO>> GetMyGroupsAsync();
    }
}
