using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Presistence_Layer.Data;


namespace Presistence_Layer.Repositories
{
    internal class GenericRepository<TEntity, Tkey>(StoreDbContext _storeContext): IGenericRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        public async Task AddAsync(TEntity entity)
        {
            await _storeContext.Set<TEntity>().AddAsync(entity);
        }

        public void Remove(TEntity entity)
        {
             _storeContext.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()        
         => await _storeContext.Set<TEntity>().ToListAsync();
        

        public async Task<TEntity?> GetByIdAsync(Tkey id)  
         => await _storeContext.Set<TEntity>().FindAsync(id);
        

        public void Update(TEntity entity)
        {
            _storeContext.Set<TEntity>().Update(entity);
        }
    }
}
