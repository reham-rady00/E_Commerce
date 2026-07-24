using E_Commerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        // [1] Include
        ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; }

        // [2] Filter
        Expression<Func<TEntity, bool>> Criteria {  get; }

        // [3] Sorting
        Expression<Func<TEntity, object>>? Orderby { get; }
        Expression<Func<TEntity, object>>? OrderbyDescending { get; }

        // [4] Pagination
        int Take { get; }
        int Skip { get; }
        bool IsPaginated { get; }


    }
}
