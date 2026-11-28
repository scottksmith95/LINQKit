using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using FluentAssertions;
using LinqKit;
using LinqKit.Core;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query
{
    /// <summary>
    /// Stand-in for EF Core's IAsyncQueryProvider: LinqKit.Core detects it by name, without referencing EF Core.
    /// </summary>
    public interface IAsyncQueryProvider : IQueryProvider
    {
    }
}

namespace LinqKitCoreTests
{
    public class AsExpandableEfCoreProviderTests
    {
        [Fact]
        public void AsExpandable_Throws_NotSupportedException_For_EfCore_Async_Provider()
        {
            var query = new FakeEfCoreQueryable<int>(new[] { 1, 2, 3 });

            Action act = () => query.AsExpandable();

            act.Should().Throw<NotSupportedException>()
                .Which.Message.Should().Contain("LinqKit.Microsoft.EntityFrameworkCore");
        }

        [Fact]
        public void AsExpandable_With_Optimizer_Throws_NotSupportedException_For_EfCore_Async_Provider()
        {
            var query = new FakeEfCoreQueryable<int>(new[] { 1, 2, 3 });

            Action act = () => query.AsExpandable(e => e);

            act.Should().Throw<NotSupportedException>();
        }

        [Fact]
        public void AsExpandable_Does_Not_Throw_For_EfCore_Async_Provider_When_Check_Is_Disabled()
        {
            var query = new FakeEfCoreQueryable<int>(new[] { 1, 2, 3 });

            LinqKitExtension.ThrowOnEntityFrameworkCoreAsyncProvider = false;
            try
            {
                query.AsExpandable().Where(i => i > 1).ToList().Should().Equal(2, 3);
            }
            finally
            {
                LinqKitExtension.ThrowOnEntityFrameworkCoreAsyncProvider = true;
            }
        }

        [Fact]
        public void AsExpandable_Does_Not_Throw_For_Other_Providers()
        {
            new[] { 1, 2, 3 }.AsQueryable().AsExpandable().Where(i => i > 1).ToList().Should().Equal(2, 3);
        }

        private sealed class FakeEfCoreQueryable<T> : IQueryable<T>
        {
            private readonly IQueryable<T> _inner;

            public FakeEfCoreQueryable(IEnumerable<T> items)
            {
                _inner = items.AsQueryable();
                Provider = new FakeEfCoreProvider(_inner.Provider);
            }

            public Type ElementType => typeof(T);

            public Expression Expression => _inner.Expression;

            public IQueryProvider Provider { get; }

            public IEnumerator<T> GetEnumerator() => _inner.GetEnumerator();

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        private sealed class FakeEfCoreProvider : Microsoft.EntityFrameworkCore.Query.IAsyncQueryProvider
        {
            private readonly IQueryProvider _inner;

            public FakeEfCoreProvider(IQueryProvider inner) => _inner = inner;

            public IQueryable CreateQuery(Expression expression) => _inner.CreateQuery(expression);

            public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => _inner.CreateQuery<TElement>(expression);

            public object Execute(Expression expression) => _inner.Execute(expression);

            public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(expression);
        }
    }
}
