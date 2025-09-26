using Logistics.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logistics.Application.Interfaces
{
    public interface ITransporterService
    {
        Task<IEnumerable<TransporterDto>> GetAllAsync();
        Task<TransporterDto> GetByIdAsync(Guid id);
        Task CreateAsync(TransporterDto transporter);
        Task UpdateAsync(TransporterDto transporter);
        Task DeleteAsync(Guid id);
    }
}
