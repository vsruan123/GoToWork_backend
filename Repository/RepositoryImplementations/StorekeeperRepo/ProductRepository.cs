using AutoMapper;
using BusinessLogic.DTO.ProductDTO;
using BusinessLogic.Repositories.Storekeeper;
using Repository;
using Repository.Domain.Storekeeper;

namespace BusinessLogic.RepositoryImplementations.StorekeeperRepo;

public class ProductRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Product>(context, mapper), IProductRepository
{

    public async Task<List<RepositoryProductDTO>> GetALLAsync(int? storekeeperId = null)
    {
        try
        {
            return [.. _GetAllAsync(el => storekeeperId.HasValue && storekeeperId == el.StorekeeperId || !storekeeperId.HasValue)
                    .Select(_mapper.Map<RepositoryProductDTO>)];
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RepositoryProductDTO> GetAsync(int? id = null, string? name = null, string? productNumber = null)
    {
        try
        {
            var el = _GetAsync(el => (id.HasValue && id == el.Id || !id.HasValue) &&
            (!string.IsNullOrEmpty(name) && name == el.Name || string.IsNullOrEmpty(name)) &&
            (!string.IsNullOrEmpty(productNumber) && productNumber == el.ProductNumber || string.IsNullOrEmpty(productNumber))
            );
            return _mapper.Map<RepositoryProductDTO>(el);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task CreateAsync(RepositoryProductDTO dto)
    {
        try
        {
            _AddAsync(_mapper.Map<Product>(dto));
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task UpdateAsync(RepositoryProductDTO dto)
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
