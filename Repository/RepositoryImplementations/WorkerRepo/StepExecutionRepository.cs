using AutoMapper;
using BusinessLogic.DTO.StepExecutionDTO;
using BusinessLogic.Repositories.Worker;
using Repository;
using Repository.Domain.Worker;

namespace BusinessLogic.RepositoryImplementations.WorkerRepo;

public class StepExecutionRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<StepExecution>(context, mapper), IStepExecutionRepository
{
    public async Task<List<RepositoryStepExecutionDTO>> GetALLAsync(int? workerId = null)
    {
        try
        {
            return [.. _GetAllAsync(el =>
                    workerId.HasValue && workerId == el.WorkerId || !workerId.HasValue
                )
                .Select(_mapper.Map<RepositoryStepExecutionDTO>)];
        }
        catch {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RepositoryStepExecutionDTO> GetAsync(int? id = null, string? name = null)
    {
        try
        {
            var el = _GetAsync(el =>
                    (id.HasValue && id == el.Id || !id.HasValue) &&
                    (!string.IsNullOrEmpty(name) && name == el.Name || string.IsNullOrEmpty(name))
                );
            return _mapper.Map<RepositoryStepExecutionDTO>(el);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task CreateAsync(RepositoryStepExecutionDTO dto)
    {
        try
        {
            _AddAsync(_mapper.Map<StepExecution>(dto));
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task UpdateAsync(RepositoryStepExecutionDTO dto)
    {
        try
        {
            var exist = _GetAsync(el => el.Id == dto.Id);
            _mapper.Map(dto, exist);
            _UpdateAsync(exist);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var exist = _GetAsync(el => el.Id == id);
            _DeleteAsync(exist);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }
}
