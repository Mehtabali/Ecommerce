using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetProductByNameQueryHandler(IProductRepository productRepository) 
    : IRequestHandler<GetProductByNameQuery, IList<ProductResponse>>
    {
        public IProductRepository _productRepository { get; } = productRepository;

        public async Task<IList<ProductResponse>> Handle(GetProductByNameQuery request, CancellationToken cancellationToken)
        {
           var products = await _productRepository.GetProductsByName(request.Name);
           var productResponseList = ProductMapper.Mapper.Map<IList<ProductResponse>>(products);
           return productResponseList;
        }
    }
}
