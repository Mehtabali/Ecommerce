using Catalog.Application.Commands;
using Catalog.Core.Repositories;
using MediatR;


namespace Catalog.Application.Handlers
{
    public class DeleteProductByIDCommandHandler(IProductRepository productRepository) 
    : IRequestHandler<DeleteProductByIdCommand,bool>
    {
        IProductRepository _productRepository { get; } = productRepository;

        public async Task<bool> Handle(DeleteProductByIdCommand request, CancellationToken cancellationToken)
        {
            return await _productRepository.DeleteProduct(request.Id);
        }
    }
}
