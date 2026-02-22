using HexagonalShop.Application.Commands;
using HexagonalShop.Domain.Interfaces;
using MediatR;

namespace HexagonalShop.Application.Handlers;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id);
        if (product is null) return false;

        await _repository.DeleteAsync(request.Id);
        return true;
    }
}
