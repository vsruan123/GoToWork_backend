using AutoMapper;
using BusinessLogic.DTO.StorekeeperDTO;
using BusinessLogic.Domain.Storekeeper;
using BusinessLogic.Repositories.Storekeeper;

namespace BusinessLogic.RepositoryImplementations.StorekeeperRepo;

public class StorekeeperRepository(ApplicationDbContext context, IMapper mapper) : BaseRepository<Storekeeper>(context, mapper), IStorekeeperRepository
{
    public async Task<List<RepositoryStorekeeperDTO>> GetALLAsync(bool isDelete = false)
    {
        try
        {
            return [.. _GetAllAsync(el => el.IsDelete == isDelete)
                .Select(_mapper.Map<RepositoryStorekeeperDTO>)];
        }
        catch {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RepositoryStorekeeperDTO> GetAsync(int? id = null, string? login = null, string? email = null)
    {
        try
        {
            var el = _GetAsync(el =>
                    (id.HasValue && id == el.Id || !id.HasValue) &&
                    (!string.IsNullOrEmpty(login) && login == el.Login || string.IsNullOrEmpty(login)) &&
                    (!string.IsNullOrEmpty(email) && email == el.Email || string.IsNullOrEmpty(email))
                    );
            return _mapper.Map<RepositoryStorekeeperDTO>(el);
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<bool> LoginAsync(string login, string pass)
    {
        throw new NotImplementedException();
        //доделать
    }

    public async Task CreateAsync(RepositoryStorekeeperDTO dto)
    {
        try
        {
            _AddAsync(_mapper.Map<Storekeeper>(dto));
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task UpdateAsync(RepositoryStorekeeperDTO dto)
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
            exist.IsDelete = true;
            _dbContext.SaveChanges();
        }
        catch
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
    }
}
