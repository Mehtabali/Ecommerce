using Catalog.Application.Commands;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class UpdateProductCommandHandler(IProductRepository productRepository) 
    : IRequestHandler<UpdateProductCommand, bool>
    {
        public IProductRepository _productRepository { get; } = productRepository;

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
           var productEntity = await _productRepository.UpdateProduct(new Product 
            { 
               Id = request.Id,
               Name = request.Name,
               Description = request.Description,
               ImageFile = request.ImageFile,
               Price = request.Price,
               Summary = request.Summary,
               Brands = request.Brands,
               Types = request.Types
            });
            return true;
        }
    }
}
