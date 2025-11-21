using E_Commerce.Domain.Entities.ProductModule;
using ECommerce.Shared;


namespace ECommerce.Services.Specifications
{
    internal class ProductCountSpecification : BaseSpecifications<Product , int>
    {
        public ProductCountSpecification(ProductQueryParams queryParams)
            :base(ProductSpecificationHelper.GetProductCriteria(queryParams))     {
        
        }
    }
}
