namespace JournalApi.Interfaces;

public interface ICommonService
{
    Task<List<T>> GetAllAsync<T>() where T : class;
    Task<T> GetByIdAsync<T>(int id) where T : class;
    Task CreateAsync<T>(T entity) where T : class;
    Task DeleteAsync<T>(int id) where T : class;
    Task EditAsync<TEntity, TDto>(int id, TDto dto) where TEntity : class where TDto : class;
    Task LogEventAsync(string message, string type = "Info");
}