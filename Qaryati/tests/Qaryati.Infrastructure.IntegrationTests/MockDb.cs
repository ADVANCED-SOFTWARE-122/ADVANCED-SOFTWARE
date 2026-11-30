#pragma warning disable EF1001

using System.Collections;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.IntegrationTests;

/// <summary>
/// Moq helpers that let repository tests run without a real database provider.
/// </summary>
internal static class MockDb
{
    public static Mock<DbSet<T>> Set<T>(List<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var set = new Mock<DbSet<T>>();

        set.As<IQueryable<T>>().Setup(s => s.Provider)
            .Returns(new TestAsyncQueryProvider<T>(queryable.Provider));
        set.As<IQueryable<T>>().Setup(s => s.Expression).Returns(queryable.Expression);
        set.As<IQueryable<T>>().Setup(s => s.ElementType).Returns(queryable.ElementType);
        set.As<IQueryable<T>>().Setup(s => s.GetEnumerator()).Returns(() => queryable.GetEnumerator());
        set.As<IAsyncEnumerable<T>>().Setup(s => s.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(() => new TestAsyncEnumerator<T>(queryable.GetEnumerator()));

        set.Setup(s => s.Add(It.IsAny<T>()))
            .Returns<T>(entity =>
            {
                data.Add(entity);
                return null!;
            });
        set.Setup(s => s.AddAsync(It.IsAny<T>(), It.IsAny<CancellationToken>()))
            .Callback<T, CancellationToken>((entity, _) => data.Add(entity))
            .Returns(new ValueTask<EntityEntry<T>>((EntityEntry<T>)null!));
        set.Setup(s => s.Remove(It.IsAny<T>()))
            .Returns<T>(entity =>
            {
                data.Remove(entity);
                return null!;
            });

        return set;
    }

    public static Mock<QaryatiDbContext> Context()
    {
        var context = new Mock<QaryatiDbContext>(new DbContextOptionsBuilder<QaryatiDbContext>().Options);
        context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        return context;
    }

    public static void Use<T>(this Mock<QaryatiDbContext> context, Mock<DbSet<T>> set) where T : class =>
        context.Setup(c => c.Set<T>()).Returns(set.Object);

    public static void UseRawSql(this Mock<QaryatiDbContext> context, Func<string, object?[], object?> execute)
    {
        var typeMappings = new Mock<ITypeMappingSource>();
        typeMappings.Setup(m => m.FindMapping(It.IsAny<Type>())).Returns(new BoolTypeMapping("boolean"));

        var dependencies = new Mock<IRelationalDatabaseFacadeDependencies>();
        dependencies.SetupGet(d => d.QueryProvider).Returns(new TestRawSqlQueryProvider(execute));
        dependencies.SetupGet(d => d.TypeMappingSource).Returns(typeMappings.Object);

        var services = new Mock<IServiceProvider>();
        services.Setup(s => s.GetService(typeof(IDatabaseFacadeDependencies))).Returns(dependencies.Object);

        context.As<IInfrastructure<IServiceProvider>>().SetupGet(c => c.Instance).Returns(services.Object);
        context.SetupGet(c => c.Database).Returns(new DatabaseFacade(context.Object));
    }
}

internal sealed class TestAsyncQueryProvider<T>(IQueryProvider inner) : IAsyncQueryProvider
{
    public IQueryable CreateQuery(Expression expression)
    {
        var elementType = expression.Type.GetGenericArguments().FirstOrDefault()
                          ?? expression.Type.GetElementType()
                          ?? typeof(object);
        return (IQueryable)Activator.CreateInstance(
            typeof(TestAsyncEnumerable<>).MakeGenericType(elementType), this, expression)!;
    }

    public IQueryable<TElement> CreateQuery<TElement>(Expression expression) =>
        new TestAsyncEnumerable<TElement>(new TestAsyncQueryProvider<TElement>(inner), expression);

    public object? Execute(Expression expression) => inner.Execute(expression);

    public TResult Execute<TResult>(Expression expression) => inner.Execute<TResult>(expression);

    public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
    {
        var resultType = typeof(TResult).GetGenericArguments().FirstOrDefault();
        if (resultType is null) return Execute<TResult>(expression);

        var execute = typeof(IQueryProvider).GetMethods()
            .Single(m => m.Name == nameof(IQueryProvider.Execute) && m.IsGenericMethodDefinition)
            .MakeGenericMethod(resultType);
        var result = execute.Invoke(this, [expression]);

        var fromResult = typeof(Task).GetMethods()
            .Single(m => m.Name == nameof(Task.FromResult) && m.IsGenericMethodDefinition)
            .MakeGenericMethod(resultType);
        return (TResult)fromResult.Invoke(null, [result])!;
    }
}

internal sealed class TestAsyncEnumerable<T> : IOrderedQueryable<T>, IAsyncEnumerable<T>
{
    private readonly TestAsyncQueryProvider<T> _provider;

    public TestAsyncEnumerable(IEnumerable<T> source)
    {
        var queryable = source.AsQueryable();
        _provider = new TestAsyncQueryProvider<T>(queryable.Provider);
        Expression = queryable.Expression;
    }

    public TestAsyncEnumerable(TestAsyncQueryProvider<T> provider, Expression expression)
    {
        _provider = provider;
        Expression = expression;
    }

    public Type ElementType => typeof(T);
    public Expression Expression { get; }
    public IQueryProvider Provider => _provider;

    public IEnumerator<T> GetEnumerator() =>
        _provider.Execute<IEnumerable<T>>(Expression).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
        new TestAsyncEnumerator<T>(GetEnumerator());
}

internal sealed class TestAsyncEnumerator<T>(IEnumerator<T> inner) : IAsyncEnumerator<T>
{
    public T Current => inner.Current;

    public ValueTask<bool> MoveNextAsync() => new(inner.MoveNext());

    public ValueTask DisposeAsync()
    {
        inner.Dispose();
        return ValueTask.CompletedTask;
    }
}

internal sealed class TestRawSqlQueryProvider(Func<string, object?[], object?> execute) : IAsyncQueryProvider
{
    public IQueryable CreateQuery(Expression expression) => throw new NotSupportedException();

    public IQueryable<TElement> CreateQuery<TElement>(Expression expression) =>
        new TestRawSqlQueryable<TElement>(this, expression);

    public object? Execute(Expression expression) => Resolve(expression);

    public TResult Execute<TResult>(Expression expression) => (TResult)Resolve(expression)!;

    public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
    {
        var result = Resolve(expression);
        var resultType = typeof(TResult).GetGenericArguments().FirstOrDefault();
        if (resultType is null) return (TResult)result!;

        var fromResult = typeof(Task).GetMethods()
            .Single(m => m.Name == nameof(Task.FromResult) && m.IsGenericMethodDefinition)
            .MakeGenericMethod(resultType);
        return (TResult)fromResult.Invoke(null, [result])!;
    }

    private object? Resolve(Expression expression)
    {
        var root = FindRoot(expression) ?? throw new NotSupportedException(expression.ToString());
        var args = (object?[])((ConstantExpression)root.Argument).Value!;
        return execute(root.Sql, args);
    }

    private static SqlQueryRootExpression? FindRoot(Expression expression) => expression switch
    {
        SqlQueryRootExpression root => root,
        MethodCallExpression call => call.Arguments.Select(FindRoot).FirstOrDefault(r => r is not null),
        UnaryExpression unary => FindRoot(unary.Operand),
        _ => null
    };
}

internal sealed class TestRawSqlQueryable<T>(IQueryProvider provider, Expression expression) : IQueryable<T>
{
    public Type ElementType => typeof(T);
    public Expression Expression => expression;
    public IQueryProvider Provider => provider;

    public IEnumerator<T> GetEnumerator() => throw new NotSupportedException();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
