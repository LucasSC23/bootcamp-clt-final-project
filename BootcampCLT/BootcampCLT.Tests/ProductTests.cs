using BootcampCLT.Application.Commands;
using BootcampCLT.Application.Interfaces;
using BootcampCLT.Application.Policies;
using BootcampCLT.Application.Validation;
using BootcampCLT.Domain.Entities;
using BootcampCLT.Domain.Exceptions;
using Xunit;

namespace BootcampCLT.Tests;

public sealed class ProductTests
{
    [Theory]
    [InlineData(5, 4)]
    [InlineData(10, 9)]
    public void StockBelowConfiguredMinimumIsRejected(int minimum, int stock)
    {
        Assert.Throws<DomainException>(() => new StockPolicy(minimum).Validate(stock));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(10)]
    public void StockEqualToMinimumIsAccepted(int minimum) =>
        new StockPolicy(minimum).Validate(minimum);

    [Fact]
    public void NegativeConfigurationIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new StockPolicy(-1));

    [Fact]
    public void DomainRejectsInvalidPriceWithoutPartiallyUpdating()
    {
        var product = new Product("Original", null, 10m, 5);
        Assert.Throws<DomainException>(() => product.Update("Changed", "", 1.001m, 5));
        Assert.Equal("Original", product.Name);
        Assert.Equal(10m, product.Price);
    }

    [Fact]
    public void DomainRejectsLongNameAndDescription()
    {
        Assert.Throws<DomainException>(() => new Product(new string('x', 121), "", 10m, 5));
        Assert.Throws<DomainException>(() => new Product("Name", new string('x', 1001), 10m, 5));
    }

    [Fact]
    public async Task CreateDependsOnlyOnContracts()
    {
        var store = new FakeStore();
        var handler = new CreateProductCommandHandler(store, store, new StockPolicy(5));
        var created = await handler.Handle(new(" Monitor ", "Test", 10m, 5), default);
        Assert.Equal("Monitor", created.Name);
        Assert.Equal(1, store.Saves);
    }

    [Fact]
    public async Task InvalidCreateDoesNotPersist()
    {
        var store = new FakeStore();
        var handler = new CreateProductCommandHandler(store, store, new StockPolicy(5));
        await Assert.ThrowsAsync<DomainException>(() => handler.Handle(new("Monitor", "", 10m, 4), default));
        Assert.Null(store.Product);
        Assert.Equal(0, store.Saves);
    }

    [Fact]
    public async Task PatchPreservesUnspecifiedFieldsAndAllowsExistingLowStock()
    {
        var store = new FakeStore { Product = new("Monitor", "Initial", 100m, 5) };
        var handler = new PatchProductCommandHandler(store, store, new StockPolicy(10));
        var result = await handler.Handle(new(store.Product.Id, null, "Changed", null, null), default);
        Assert.NotNull(result);
        Assert.Equal("Monitor", result.Name);
        Assert.Equal("Changed", result.Description);
        Assert.Equal(100m, result.Price);
        Assert.Equal(5, result.Stock);
        Assert.Equal(1, store.Saves);
    }

    [Fact]
    public async Task PatchRejectsInvalidStockWithoutSaving()
    {
        var store = new FakeStore { Product = new("Monitor", "", 10m, 10) };
        var handler = new PatchProductCommandHandler(store, store, new StockPolicy(10));
        await Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(new(store.Product.Id, null, null, null, 9), default));
        Assert.Equal(10, store.Product.Stock);
        Assert.Equal(0, store.Saves);
    }

    [Fact]
    public async Task PatchOfMissingProductReturnsNull()
    {
        var store = new FakeStore();
        var handler = new PatchProductCommandHandler(store, store, new StockPolicy(5));
        Assert.Null(await handler.Handle(new(Guid.NewGuid(), "New", null, null, null), default));
        Assert.Equal(0, store.Saves);
    }

    [Fact]
    public void EmptyPatchIsRejectedByValidator() =>
        Assert.False(new PatchProductValidator().Validate(new PatchProductCommand(Guid.NewGuid(), null, null, null, null)).IsValid);

    [Fact]
    public void SoftDeletePersistsDeactivation()
    {
        var product = new Product("Monitor", null, 10m, 5);
        product.Deactivate();
        Assert.False(product.IsActive);
        Assert.NotNull(product.UpdatedAt);
    }

    private sealed class FakeStore : IProductWriter, IUnitOfWork
    {
        public Product? Product { get; set; }
        public int Saves { get; private set; }
        public Task<Product?> FindForUpdateAsync(Guid id, CancellationToken ct) =>
            Task.FromResult(Product?.Id == id && Product.IsActive ? Product : null);
        public Task AddAsync(Product product, CancellationToken ct)
        {
            Product = product;
            return Task.CompletedTask;
        }
        public Task SaveChangesAsync(CancellationToken ct)
        {
            Saves++;
            return Task.CompletedTask;
        }
    }
}
