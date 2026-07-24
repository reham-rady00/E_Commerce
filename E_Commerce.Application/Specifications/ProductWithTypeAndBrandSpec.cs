using E_Commerce.Application.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    internal class ProductWithTypeAndBrandSpec : BaseSpecification<Product, int>
    {
        // Get All
        //public ProductWithTypeAndBrandSpec() : base(null)  // without operators 
        
        //public ProductWithTypeAndBrandSpec(int? BrandId, int? TypeId) : base(p => (BrandId == null || p.BrandId == BrandId) && (TypeId == null || p.TypeId == TypeId)) // way1
        
        //public ProductWithTypeAndBrandSpec(int? BrandId, int? TypeId, string? SearchValue ) 
        //    : base(p => (!BrandId.HasValue || p.BrandId == BrandId.Value) && 
        //                (!TypeId.HasValue || p.TypeId == TypeId.Value) &&
        //                (!string.IsNullOrWhiteSpace(SearchValue) || p.Name.Contains(SearchValue))) // way2

        public ProductWithTypeAndBrandSpec(ProductQueryParams queryParams)
           : base(p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId.Value) &&
                       (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId.Value) &&
                       (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower()))) 
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);

            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(P => P.Name);
                    break;

                case ProductSortingOptions.NameDesc:
                    AddOrderByDesc(P => P.Name);
                    break;

                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(P => P.Price);
                    break;

                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesc(P => P.Price);
                    break;

                default:
                    AddOrderBy(P => P.Id);
                    break;
            }

            ApplyPagination(queryParams.pageSize, queryParams.PageIndex);
        }

        // Get By Id
        public ProductWithTypeAndBrandSpec(int id) : base(x=>x.Id ==id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
    }
}
