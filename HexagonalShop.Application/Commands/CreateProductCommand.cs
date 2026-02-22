using MediatR;

namespace HexagonalShop.Application.Commands;

public record CreateProductCommand(string Name, decimal Price, string Photo) : IRequest<int>;
