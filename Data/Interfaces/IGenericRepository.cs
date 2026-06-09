using ProLink.Application.Interfaces.Persistence;

namespace ProLink.Infrastructure.Repositories.Interfaces;

public interface IGenericRepository<T> : IRepository<T> where T : class
{
}
