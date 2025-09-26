using Logistics.Application.DTOs;
using Logistics.Application.Interfaces;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Services
{
    public class TransporterService : ITransporterService
    {
        private readonly LogisticsDbContext _context;
        private readonly IMapper _mapper;

        public TransporterService(LogisticsDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TransporterDto>> GetAllAsync()
        {
            var entities = await _context.Transporters.ToListAsync();
            return _mapper.Map<List<TransporterDto>>(entities);
        }

        public async Task<TransporterDto> GetByIdAsync(Guid id)
        {
            var entity = await _context.Transporters.FindAsync(id);
            return _mapper.Map<TransporterDto>(entity);
        }

        public async Task CreateAsync(TransporterDto dto)
        {
            var entity = _mapper.Map<Transporter>(dto);
            entity.Id = Guid.NewGuid();
            _context.Transporters.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TransporterDto dto)
        {
            var entity = await _context.Transporters.FindAsync(dto.Id);
            if (entity == null) return;

            _mapper.Map(dto, entity);
            _context.Transporters.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Transporters.FindAsync(id);
            if (entity == null) return;

            _context.Transporters.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
