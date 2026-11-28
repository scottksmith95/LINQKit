#if NOEF
using System;
using System.Linq.Expressions;
using JetBrains.Annotations;

namespace LinqKit
{
    /// <summary>
    /// Extensibility point: If you want to modify expanded queries before executing them
    /// set your own functionality to override default QueryOptimizer.
    /// </summary>
    public static class LinqKitExtension
    {
        /// <summary>
        /// Place to optimize your queries. Example: Add a reference to Nuget package Linq.Expression.Optimizer 
        /// and in your program initializers set LinqKitExtension.QueryOptimizer = ExpressionOptimizer.visit;
        /// </summary>
        [PublicAPI]
        public static Func<Expression, Expression> QueryOptimizer = e => e;

        /// <summary>
        /// When true (the default), LinqKit.Core's <c>AsExpandable()</c> throws a <see cref="NotSupportedException"/>
        /// if the query comes from an Entity Framework Core provider, because the returned query does not support
        /// EF Core's async operators (ToListAsync, FirstOrDefaultAsync, ...). Use the AsExpandable() from the
        /// LinqKit.Microsoft.EntityFrameworkCore package instead, or set this to false to keep the old behavior
        /// (synchronous execution only).
        /// </summary>
        [PublicAPI]
        public static bool ThrowOnEntityFrameworkCoreAsyncProvider = true;
    }
}
#endif