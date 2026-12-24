using System.Linq.Expressions;
using Core.DataAccess;
using Core.Entities;
using Core.Entities.Concrete;
using DataAccess.Abstract;
using Entities.Concrete;

namespace WebAPI.Tests;

/// <summary>Replaces the database, so the tests need no SQL Server.</summary>
public class InMemoryRepository<T>(Func<T, int> getId, Action<T, int> setId) : IEntityRepository<T>
    where T : class, IEntity, new()
{
    private readonly List<T> _items = [];

    public T Get(Expression<Func<T, bool>>? filter = null) => _items.SingleOrDefault(filter!.Compile())!;

    public IList<T> GetList(Expression<Func<T, bool>>? filter = null) =>
        filter is null ? _items.ToList() : _items.Where(filter.Compile()).ToList();

    public void Add(T entity)
    {
        setId(entity, _items.Count == 0 ? 1 : _items.Max(getId) + 1);
        _items.Add(entity);
    }

    public void Update(T entity) => _items[_items.FindIndex(i => getId(i) == getId(entity))] = entity;

    public void Delete(T entity) => _items.RemoveAll(i => getId(i) == getId(entity));
}

public class InMemoryProducts() : InMemoryRepository<Product>(p => p.ProductID, (p, id) => p.ProductID = id), IProductDal;

public class InMemoryUsers() : InMemoryRepository<User>(u => u.Id, (u, id) => u.Id = id), IUserDal
{
    public Dictionary<string, string[]> RolesByEmail { get; } = [];

    public List<OperationClaim> GetClaims(User user) =>
        RolesByEmail.GetValueOrDefault(user.Email, []).Select(name => new OperationClaim { Name = name }).ToList();
}
