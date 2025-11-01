using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entitys;

namespace Domain.Contracts
{
    public interface IGenericRepository <TEntity,Tkey> where TEntity : BaseEntity<Tkey>
    {
        Task<IEnumerable<TEntity>>GetAllAsync();
        Task<TEntity?> GetByIdAsync(Tkey id);
        Task AddAsync(TEntity entity);
        void Update(TEntity entity); //Dont have Update async method in implementation so we use void here
        void Remove(TEntity entity);//Dont have removed async method in implementation so we use void here
    }
}
