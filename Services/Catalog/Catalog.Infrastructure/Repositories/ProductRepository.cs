using Amazon.Util.Internal;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Catalog.Core.Specs;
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
        async Task<Pagination<Product>> IProductRepository.GetProducts(CatalogSpecParams catalogSpecParams)
        {
            var builder = Builders<Product>.Filter;
            var filter = builder.Empty;
            if (!string.IsNullOrEmpty(catalogSpecParams.Search))
            {
                filter = filter & builder.Where(p => p.Name.ToLower().Contains(catalogSpecParams.Search.ToLower()));
            }
            if (!string.IsNullOrEmpty(catalogSpecParams.BrandId))
            {
                filter &= builder.Eq(p => p.Brands.Id, catalogSpecParams.BrandId);
            }
            if (!string.IsNullOrEmpty(catalogSpecParams.TypeId))
            {
                filter &= builder.Eq(p => p.Types.Id, catalogSpecParams.TypeId);
            }
            var totalItems = await _context.Products.CountDocumentsAsync(filter);
            var data = await _context.Products
                .Find(filter)
                .Skip((catalogSpecParams.PageIndex - 1) *catalogSpecParams.PageSize)
                .Limit(catalogSpecParams.PageSize)
                .ToListAsync();

            return new Pagination<Product>(
                catalogSpecParams.PageIndex,
                catalogSpecParams.PageSize,
                (int)totalItems,
                data);
        }
        private async Task<IReadOnlyList<Product>> DataFilter(CatalogSpecParams catalogSpecParams, FilterDefinition<Product> filter)
        {
            var sortDefn = Builders<Product>.Sort.Ascending("Name");
            if (string.IsNullOrEmpty(catalogSpecParams.Sort))
            {
                switch (catalogSpecParams.Sort)
                {
                    case "priceAsc":
                        sortDefn = Builders<Product>.Sort.Ascending(p => p.Price);
                        break;
                    case "priceDesc":
                        sortDefn = Builders<Product>.Sort.Descending(p => p.Price);
                        break;
                    default:
                        sortDefn = Builders<Product>.Sort.Ascending(p => p.Price);
                        break;
                }
            }
            return await _context.Products
                .Find(filter)
                .Sort(sortDefn)
                .Skip(catalogSpecParams.PageSize * (catalogSpecParams.PageIndex - 1))
                .Limit(catalogSpecParams.PageSize)
                .ToListAsync();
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
