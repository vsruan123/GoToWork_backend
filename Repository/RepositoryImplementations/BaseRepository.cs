using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace BusinessLogic.RepositoryImplementations;

public class BaseRepository<T>(ApplicationDbContext dbContext, IMapper mapper)
    where T : class
{
    protected readonly ApplicationDbContext _dbContext = dbContext;
    protected readonly DbSet<T> _dbSet = dbContext.Set<T>();
    protected readonly IMapper _mapper = mapper;

    protected List<T> _GetAllAsync(Func<T, bool>? condifion = null)
    {
        if (condifion is not null)
            return _dbSet.Where(condifion).ToList();
        return _dbSet.ToList();
    }

    protected T? _GetAsync(Func<T, bool> condition)
    {
        return _dbSet.FirstOrDefault(condition);
    }

    protected void _AddAsync(T element)
    {
        _dbSet.Add(element);
        _dbContext.SaveChanges();
    }

    protected void _UpdateAsync(T element)
    {
        _dbSet.Update(element);
        _dbContext.SaveChanges();
    }

    protected void _DeleteAsync(T element)
    {
        _dbSet.Remove(element);
        _dbContext.SaveChanges();
    }
}
