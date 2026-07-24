using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class Repository<TEntity, TKey>(StoreDbContext dbContext) : IRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public void Add(TEntity entity)
        {
            dbContext.Set<TEntity>().Add(entity);
        }


        public void Update(TEntity entity)
        {
            dbContext.Set<TEntity>().Update(entity);
        }


        public void Delete(TEntity entity)
        {
            dbContext.Set<TEntity>().Remove(entity);
        }


        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), Spec);
            return await query.FirstOrDefaultAsync(ct);
        }


        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().ToListAsync(ct);
        }

        // using Specifications
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken ct = default)
        {
            // used many times, so separate it as helper method
            //IQueryable<TEntity> query = dbContext.Set<TEntity>();
            //if(Spec != null)
            //{
            //    if (Spec.IncludeExpressions.Any())
            //    {
            //        foreach (var expression in Spec.IncludeExpressions)
            //        {
            //            query = query.Include(expression);
            //        }
            //    }
            //}
            //return await query.ToListAsync(ct);

            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), Spec);
            return await query.ToListAsync(ct);

        }

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken ct = default)
        {
            return await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), Spec).CountAsync(ct);
        }


    }
}
