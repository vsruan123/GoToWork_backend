using AutoMapper;
using BusinessLogic.DTO.WorkpieceDTO;
using BusinessLogic.Repositories.Worker;
using Repository;
using Repository.Domain.Worker;

namespace BusinessLogic.RepositoryImplementations.WorkerRepo;

public class WorkpieceRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Workpiece>(context, mapper), IWorkpieceRepository
{
    public async Task<List<RepositoryWorkpieceDTO>> GetALLAsync(int? workerId = null, int? material = null)
    {
        try
        {
            return [.. _GetAllAsync(el =>
                    (workerId.HasValue && workerId == el.WorkerId || !workerId.HasValue) &&
                    (material.HasValue && material == el.Material || !material.HasValue)
                )
                .Select(_mapper.Map<RepositoryWorkpieceDTO>)];
        }
        catch {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RepositoryWorkpieceDTO> GetAsync(int? id = null, string? name = null)
    {
        try
        {
            var el = _GetAsync(el =>
                    (id.HasValue && id == el.Id || !id.HasValue) &&
                    (!string.IsNullOrEmpty(name) && name == el.Name || string.IsNullOrEmpty(name))
                );
            return _mapper.Map<RepositoryWorkpieceDTO>(el);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task CreateAsync(RepositoryWorkpieceDTO dto)
    {
        try
        {
            _AddAsync(_mapper.Map<Workpiece>(dto));
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task UpdateAsync(RepositoryWorkpieceDTO dto)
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
