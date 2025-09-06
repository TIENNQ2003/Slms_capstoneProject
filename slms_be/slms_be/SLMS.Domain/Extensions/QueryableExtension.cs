using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Extensions
{
    public static class QueryableExtension
    {
        public static IQueryable<T> OrderByDynamic<T>(this IQueryable<T> query, string sortColumn, bool ascending)
        {
            if (string.IsNullOrWhiteSpace(sortColumn)) return query;

            var param = Expression.Parameter(typeof(T), "x");
            var property = Expression.PropertyOrField(param, sortColumn);
            var sortLambda = Expression.Lambda(property, param);

            string method = ascending ? "OrderBy" : "OrderByDescending";
            var call = Expression.Call(typeof(Queryable), method, new[] { typeof(T), property.Type },
                query.Expression, Expression.Quote(sortLambda));

            return query.Provider.CreateQuery<T>(call);
        }
    }
}
