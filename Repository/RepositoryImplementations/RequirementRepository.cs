using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using Repository.Domain.Storekeeper;
using Repository.Repositories.Storekeeper;

namespace Repository.RepositoryImplementations;

public class RequirementRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Requirement>(context, mapper), IRequirementRepository
{
    public async Task<List<RepositoryRequirementDTO>> GetALLAsync(int? storekeeperId = null, int? productId = null, int? typeExecution = null, DateTime? startDateAccept = null, DateTime? endDateAccept = null)
    {
        return [.. _GetAllAsync((el) =>
        (storekeeperId.HasValue && storekeeperId == el.StorekeeperId || !storekeeperId.HasValue) &&
        (productId.HasValue && productId == el.ProductId || !productId.HasValue) &&
        (typeExecution.HasValue && typeExecution == el.ProductId || !typeExecution.HasValue)// &&
        //(startDateAccept.HasValue && typeExecution == el.DateAccept || !startDateAccept.HasValue) &&
        //(endDateAccept.HasValue && endDateAccept == el.DateAccept || !endDateAccept.HasValue)
        )
    .Select(_mapper.Map<RepositoryRequirementDTO>)];
    }

    public Task<RepositoryRequirementDTO> GetAsync(int? id = null, string? title = null)
    {
        throw new NotImplementedException();
    }

    public Task CreateAsync(RepositoryRequirementDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

   
    public Task UpdateAsync(RepositoryRequirementDTO dto)
    {
        throw new NotImplementedException();
    }
}
