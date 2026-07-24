using E_Commerce.API.Attributes;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    #region : ControllerBase
    //public class ProductsController : ControllerBase
    //{
    //    private readonly IProductService _productService;
    //    public ProductsController(IProductService productService)
    //    {
    //        _productService = productService;
    //    }

    //    [HttpGet]
    //    public async Task<ActionResult<Result<IReadOnlyList<ProductDto>>>> GetAllProducts(CancellationToken ct)
    //    {
    //        var result = await _productService.GetAllProductsAsync(ct);
    //        return Ok(result);
    //    }

    //    // Get Product By Id
    //    [HttpGet("{id}")]
    //    public async Task<ActionResult<Result<ProductDto>>> GetProduct(int id, CancellationToken ct)
    //    {
    //        var result = await _productService.GetProductByIdAsync(id, ct);
    //        return Ok(result);
    //    }

    //    // Get All types
    //    [HttpGet("types")]
    //    public async Task<ActionResult<Result<IReadOnlyList<TypeDto>>>> GetAllTypes(CancellationToken ct)
    //    {
    //        var result = await _productService.GetAllTypesAsync(ct);
    //        if (result.IsSuccess)
    //            return Ok(result.data);
    //        else
    //            return new ProblemDetails()
    //            {
    //                Status = 404,
    //                Title = "Product Not Found"
    //            }
    //    }

    //    // Get All Brands
    //    [HttpGet("brands")]
    //    public async Task<ActionResult<Result<IReadOnlyList<BrandDto>>>> GetAllBrands(CancellationToken ct)
    //    {
    //        return Ok(await _productService.GetAllBrandsAsync(ct));
    //    }
    //}
    #endregion

    #region : ApiBaseController
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // Get All Products
        [HttpGet]
        [RedisCache(90)]
        //public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(CancellationToken ct)
        //public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(int? BrandId, int? TypeId, string? SearchValue, CancellationToken ct)

        //public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParams queryParams, CancellationToken ct)
        public async Task<ActionResult<PaginationResult<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParams queryParams, CancellationToken ct)
        {
            //var result = await _productService.GetAllProductsAsync(ct);
            //var result = await _productService.GetAllProductsAsync(BrandId, TypeId, SearchValue, ct);
            var result = await _productService.GetAllProductsAsync(queryParams, ct);
            return ToActionResult(result);
        }

        // Get Product By Id
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [RedisCache(90)]
        [Authorize]
        public async Task<ActionResult<ProductDto>> GetProduct(int id, CancellationToken ct)
        {
            var result = await _productService.GetProductByIdAsync(id, ct);
            return ToActionResult(result);
        }

        // Get All types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var result = await _productService.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }

        // Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var result = await _productService.GetAllBrandsAsync(ct);
            return ToActionResult(result);

        }
    }
    #endregion
}
