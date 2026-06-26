using AutoMapper;
using JournalApi.Interfaces;
using JournalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JournalApi.Services;

public class CommonService(DataBaseContext context, IMapper mapper) : ICommonService
{
    private readonly DataBaseContext _context = context;
    private readonly IMapper _mapper = mapper;
    public async Task<List<T>> GetAllAsync<T>() where T : class
    {
        return await _context.Set<T>().ToListAsync();
    }
    public async Task<T> GetByIdAsync<T>(int id) where T : class
    {
        return await _context.Set<T>().FindAsync(id)
            ?? throw new KeyNotFoundException($"Запись типа {typeof(T).Name} с Id {id} не найдена.");
    }
    public async Task CreateAsync<T>(T entity) where T : class
    {
        try
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
            await LogEventAsync($"Успешно создана запись типа {typeof(T).Name}.", "Info");
        }
        catch (Exception ex)
        {
            await LogEventAsync($"Ошибка при создании записи типа {typeof(T).Name}: {ex.Message}", "Error");
            throw;
        }
    }
    public async Task DeleteAsync<T>(int id) where T : class
    {
        try
        {
            var entity = await _context.Set<T>().FindAsync(id) ?? throw new KeyNotFoundException($"Не удалось удалить. Запись с Id {id} не найдена.");
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
            await LogEventAsync($"Успешно удалена запись типа {typeof(T).Name} с Id {id}.", "Info");
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(ex.Message,ex);
        }
        catch (Exception ex)
        {
            await LogEventAsync($"Ошибка при удалении записи типа {typeof(T).Name} с Id {id}: {ex.Message}", "Error");
            throw;
        }
    }

    public async Task EditAsync<TEntity, TDto>(int id, TDto dto) where TEntity : class where TDto : class
    {
        try
        {
            var entity = await _context.Set<TEntity>().FindAsync(id) ?? throw new KeyNotFoundException($"Не удалось обновить. Запись с Id {id} не найдена.");
            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();
            await LogEventAsync($"Успешно изменена запись типа {typeof(TEntity).Name} с Id {id}.", "Info");
        }
        catch (Exception ex)
        {
            await LogEventAsync($"Ошибка при изменении записи типа {typeof(TEntity).Name} с Id {id}: {ex.Message}", "Error");
            throw;
        }
    }
    public async Task LogEventAsync(string message, string type = "Info")
    {
        try
        {
            var log = new Log
            {
                Date = DateTime.UtcNow,
                Message = message,
                Type = type
            };
            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            return;
        }
    }
}