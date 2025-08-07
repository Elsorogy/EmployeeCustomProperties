using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pioneers.Core.IRepositories
{
    public interface IRepository<T>
    {
        IQueryable<T> GetAll();
        Task AddAsync(T entity);
    }
}
