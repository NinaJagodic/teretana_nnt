using MediatR;

namespace Teretana.Application.Uplate.Queries;

public record GetUplataQuery(int Id) : IRequest<UplataDto?>;