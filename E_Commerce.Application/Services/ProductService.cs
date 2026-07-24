using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using System.Buffers;
using System.Collections.Generic;


namespace E_Commerce.Application.Services
{
    #region before Specifications

    //internal class ProductService : IProductService
    //{
    //    private readonly IUnitOfWork _unitOfWork; 
    //    private readonly IMapper _mapper; 
    //    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _mapper = mapper;
    //    }

    //    public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
    //    {
    //        var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);

    //        var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);

    //        return Result<IReadOnlyList<BrandDto>>.Ok(data); 
    //    }


    //    public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
    //    {
    //        var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);

    //        var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);

    //        return Result<IReadOnlyList<TypeDto>>.Ok(data);
    //    }

    //    public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken ct = default)
    //    {
    //        var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(ct);

    //        var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);

    //        return Result<IReadOnlyList<ProductDto>>.Ok(data);
    //    }


    //    public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
    //    {
    //        var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(id, ct);
    //        if (product == null)
    //            //return Result<ProductDto>.Fail(Error.NotFound("Product not found", $"Product with Id {id} not found"));
    //            return Error.NotFound("Product not found", $"Product with Id {id} not found");

    //        var data = _mapper.Map<ProductDto>(product);
    //        // return Result<ProductDto>.Ok(data);
    //        return data;

    //    }
    //}
    
    #endregion

    #region After Specifications
    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);

            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);

            return Result<IReadOnlyList<BrandDto>>.Ok(data);
        }


        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);

            var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);

            return Result<IReadOnlyList<TypeDto>>.Ok(data);
        }

        //public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken ct = default)
        //{
        //    var spec = new ProductWithTypeAndBrandSpec();
        //    var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec, ct);

        //    var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);

        //    return Result<IReadOnlyList<ProductDto>>.Ok(data);
        //}

        //public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(int? BrandId, int? TyprId, string? SearchValue, CancellationToken ct = default)
        //public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        public async Task<Result<PaginationResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default) // using PaginationResult
        {
            //var spec = new ProductWithTypeAndBrandSpec(BrandId, TyprId, SearchValue);
            var spec = new ProductWithTypeAndBrandSpec(queryParams);
            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec, ct);

            var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);
          
            var countSpec = new ProductCountSpec(queryParams);
            var countOfAllProducts = await _unitOfWork.GetRepository<Product, int>().CountAsync(countSpec, ct);

            // return Result<IReadOnlyList<ProductDto>>.Ok(data);
            var result = new PaginationResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, countOfAllProducts, data);
            return Result<PaginationResult<ProductDto>>.Ok(result);
        }


        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec, ct);
            if (product == null)
                //return Result<ProductDto>.Fail(Error.NotFound("Product not found", $"Product with Id {id} not found"));
                return Error.NotFound("Product not found", $"Product with Id {id} not found");

            var data = _mapper.Map<ProductDto>(product);
            // return Result<ProductDto>.Ok(data);
            return data;

        }
    }
    #endregion
}
