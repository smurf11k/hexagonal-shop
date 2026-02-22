using MediatR;

namespace HexagonalShop.Application.Commands;

public record DeleteProductCommand(int Id) : IRequest<bool>;
