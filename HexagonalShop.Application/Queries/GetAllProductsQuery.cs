using HexagonalShop.Domain.Entities;
using MediatR;

namespace HexagonalShop.Application.Queries;

public record GetAllProductsQuery() : IRequest<IEnumerable<Product>>;
