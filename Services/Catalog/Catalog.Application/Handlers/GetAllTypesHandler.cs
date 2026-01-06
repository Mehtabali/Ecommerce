using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetAllTypesHandler(ITypesRepository typesRepository) 
    : IRequestHandler<GetAllTypesQuery, IList<TypesResponse>>
    {
        public ITypesRepository _typesRepository { get; } = typesRepository;

        public async Task<IList<TypesResponse>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
        {
            var typesList = await _typesRepository.GetAllTypes();
            var typesResponseList = ProductMapper.Mapper.Map<IList<TypesResponse>>(typesList);
            return typesResponseList;
        }
    }
}
