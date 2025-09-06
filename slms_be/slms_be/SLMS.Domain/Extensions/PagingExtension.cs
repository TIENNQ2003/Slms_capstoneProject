using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Extensions
{
    public static class PagingExtension
    {
        //public static async Task<PaginationSet<T>> Pagination<T>(this IQueryable<T> source, int pageIndex, int pageSize, SearchObjForCondition sortExpressions)
        public static async Task<PaginationSet<T>> Pagination<T>(this IQueryable<T> source, int pageIndex, int pageSize)
        {
            var totalCount = source.Count();
            var param = Expression.Parameter(typeof(T), "item");
            //var sortExpression = Expression.Lambda<Func<T, object>>
            //    (Expression.Convert(Expression.Property(param, sortExpressions.Field), typeof(object)), param);
            //if (sortExpressions == null || sortExpressions.Value != "asc")
            //{
            //    source = source.OrderByDescending(sortExpression);
            //}
            //else
            //{
            //    source = source.OrderBy(sortExpression);
            //}
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            var result = new PaginationSet<T>
            {
                PageIndex = pageIndex,
                Count = items?.Count() ?? 0,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = items
            };
            return result;
        }

        // Synchronous version for unit testing
        public static PaginationSet<T> PaginationSync<T>(this IQueryable<T> source, int pageIndex, int pageSize)
        {
            var totalCount = source.Count();
            var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            var result = new PaginationSet<T>
            {
                PageIndex = pageIndex,
                Count = items?.Count() ?? 0,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = items
            };
            return result;
        }
    }
}
