using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifications
{
    internal abstract class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Criteria
        public BaseSpecifications(Expression<Func<TEntity, bool>> criteriaExpression)
        {
            Criteria = criteriaExpression;
        }
        public Expression<Func<TEntity, bool>> Criteria { get; }


        #endregion



        #region Include Expressions
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];
        public void AddInclude(Expression<Func<TEntity, object>> includeExp)
        {
            IncludeExpressions.Add(includeExp);
        }
        #endregion


        #region Sorting

        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }


        public void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression) { 
            OrderBy = orderByExpression;
        
        }
        public void AddOrderByDescending(Expression<Func<TEntity, object>> OrderByDescendingExpression) {
            OrderByDescending = OrderByDescendingExpression;
        
        }


        #endregion
        #region Pagination

        public int Take { get; private set; }

        public int Skip {  get; private set; }

        public bool IsPaginated { get; private set; }

        protected void ApplyPagination(int pageSize , int pageIndex)
        {
            IsPaginated = true;
            Take = pageSize; 
            Skip = (pageIndex-1) * pageSize;

        }


        #endregion
    }
}
