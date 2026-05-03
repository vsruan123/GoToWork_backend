using AutoMapper;
using BusinessLogic.DTO.RequirementDTO;
using BusinessLogic.Repositories.Storekeeper;
using Repository;
using Repository.Domain.Storekeeper;

namespace BusinessLogic.RepositoryImplementations.StorekeeperRepo;

public class RequirementRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Requirement>(context, mapper), IRequirementRepository
{
    public async Task<List<RepositoryRequirementDTO>> GetALLAsync(int? storekeeperId = null, int? productId = null, int? typeExecution = null, DateTime? startDateAccept = null, DateTime? endDateAccept = null)
    {
        try
        {
            return [.. _GetAllAsync(el =>
                    (storekeeperId.HasValue && storekeeperId == el.StorekeeperId || !storekeeperId.HasValue) &&
                    (productId.HasValue && productId == el.ProductId || !productId.HasValue) &&
                    (typeExecution.HasValue && typeExecution == el.ProductId || !typeExecution.HasValue) &&
                    (startDateAccept.HasValue && startDateAccept >= el.DateAccepted || !startDateAccept.HasValue) &&
                    (endDateAccept.HasValue && endDateAccept <= el.DateAccepted || !endDateAccept.HasValue)
                )
                .Select(_mapper.Map<RepositoryRequirementDTO>)];
        }
        catch {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RepositoryRequirementDTO> GetAsync(int? id = null, string? title = null)
    {
        try
        {
            var el = _GetAsync(el =>
                    (id.HasValue && id == el.Id || !id.HasValue) &&
                    (!string.IsNullOrEmpty(title) && title == el.Title || string.IsNullOrEmpty(title))
                );
            return _mapper.Map<RepositoryRequirementDTO>(el);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task CreateAsync(RepositoryRequirementDTO dto)
    {
        try
        {
            _AddAsync(_mapper.Map<Requirement>(dto));
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task UpdateAsync(RepositoryRequirementDTO dto)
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
