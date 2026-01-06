using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Catalog.Infrastructure.Data;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Repositories
{
    public class ProductRepository(ICatalogContext context) : IProductRepository, IBrandRepository, ITypesRepository
    {
        public ICatalogContext _context { get; } = context;

        async Task<Product> IProductRepository.GetProduct(string id)
        {
           return await _context.Products.Find(p => p.Id == id).FirstOrDefaultAsync();
        }
        async Task<IEnumerable<Product>> IProductRepository.GetProducts()
        {
           return await _context.Products.Find(x => true).ToListAsync();
        }
        async Task<IEnumerable<Product>> IProductRepository.GetProductsByBrand(string brandName)
        {
           return await _context.Products.Find(x=>x.Brands.Name.Equals(brandName, StringComparison.CurrentCultureIgnoreCase)).ToListAsync();
        }
        async Task<IEnumerable<Product>> IProductRepository.GetProductsByName(string name)
        {
            return await _context.Products.Find(x => x.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase)).ToListAsync();
        }
        async Task<Product> IProductRepository.CreateProduct(Product product)
        {
             await _context.Products.InsertOneAsync(product);
            return product;
        }
        async Task<bool> IProductRepository.DeleteProduct(string id)
        {
            var deletedProduct = await _context.Products.DeleteOneAsync(x => x.Id == id);
            return deletedProduct != null && deletedProduct.IsAcknowledged && deletedProduct.DeletedCount > 0;
        }
        async Task<bool> IProductRepository.UpdateProduct(Product product)
        {
            var updateProduct = await _context.Products.ReplaceOneAsync(x=>x.Id == product.Id, product);
            return updateProduct != null && updateProduct.IsAcknowledged && updateProduct.ModifiedCount > 0;
        }
        async Task<IEnumerable<ProductBrand>> IBrandRepository.GetAllBrands()
        {
           return await _context.Brands.Find(x => true).ToListAsync();
        }
        async Task<IEnumerable<ProductType>> ITypesRepository.GetAllTypes()
        {
           return await _context.Types.Find(x => true).ToListAsync();
        }
    }
}
