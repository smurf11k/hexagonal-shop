using HexagonalShop.Application.Commands;
using HexagonalShop.Domain.Entities;
using HexagonalShop.Domain.Interfaces;
using MediatR;

namespace HexagonalShop.Application.Handlers;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _repository;
    private static int _nextId = 1;

    public CreateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(_nextId++, request.Name, request.Price, request.Photo);
        await _repository.AddAsync(product);
        return product.Id;
    }
}
