using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StackExchange.Redis;
using System.Text;

namespace E_Commerce.API.Attributes
{
    #region IActionFilter

    // IActionFilter => is used when all filter operations are synchronous.
    // It provides two separate methods:
    //      1. OnActionExecuting => runs BEFORE the controller action.
    //      2. OnActionExecuted  => runs AFTER the controller action.


    //public class RedisCacheAttribute : IActionFilter
    //{
    //    public void OnActionExecuting(ActionExecutingContext context)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public void OnActionExecuted(ActionExecutedContext context)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    #endregion

    #region IAsyncActionFilter


    // IAsyncActionFilter => is an asynchronous action filter.
    // This is recommended for Redis caching because accessing Redis usually involves asynchronous I/O operations.

    // The filter can:
    //      1. Check Redis before executing the controller action.
    //      2. Return cached data if it exists.
    //      3. Execute the controller action when cache data does not exist.
    //      4. Save the controller result in Redis after the action finishes.


    //public class RedisCacheAttribute : IAsyncActionFilter
    //{
    //    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    #endregion


    #region ActionFilterAttribute

    // ActionFilterAttribute => already implements these filter interfaces:
    //      IActionFilter
    //      IAsyncActionFilter
    //      IResultFilter
    //      IAsyncResultFilter
    //      IOrderedFilter

    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSec;
        public RedisCacheAttribute(int durationInSec = 60)
        {
            _durationInSec = durationInSec;
        }

        // [ 1 ] OnActionExecuting =>  Runs "synchronously" before the controller action.
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
        }

        // [ 2 ] OnActionExecuted =>  Runs "synchronously" after the controller action.
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
        }

        // [ 3 ] OnActionExecutionAsync =>  Runs "asynchronously" around the controller action.
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Code before "await next()" runs BEFORE the action.
            // Code after  "await next()" runs AFTER the action.


            // Get Cache Service from Container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            var cachedData = await cacheService.GetDataAsync(cacheKey, context.HttpContext.RequestAborted);

            // If data exists in cache => Get data from Cache + Skip EndPoint.
            if (!string.IsNullOrEmpty(cachedData))
            { 
                context.Result = new ContentResult
                {
                    Content = cachedData,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            else
            {
                // If data does not exist in cache => Execute EndPoint + Store result in cache if 200 + Data
                var executedContext = await next.Invoke();
                if(executedContext.Result is OkObjectResult ok)
                {
                    var resultData = ok.Value;
                    if(resultData != null)
                    {
                        await cacheService.SetDataAsync(cacheKey, resultData, TimeSpan.FromSeconds(_durationInSec));
                    }
                }
            }

            // await base.OnActionExecutionAsync(context, next);

            //var executedContext = await next();


        }

        private static string CreateCacheKey(HttpRequest request)
        {
            var keyBuilder = new StringBuilder();
            keyBuilder.Append(request.Path.ToString().ToLower());

            if(request.Query.Any())
            {
                keyBuilder.Append('?');
                foreach (var (k, v) in request.Query.OrderBy(x=>x.Key))
                {
                    //keyBuilder.Append($"|{k}-{v}");
                    keyBuilder.Append(k).Append('=').Append(v).Append('&');
                }
            }

            
            return keyBuilder.ToString();
        }


    }
    #endregion
}

// Note: 
// Cannot use "ICacheService" in constructor injection
// because the attribute is "instantiated" by the framework, not by the DI container.
// Hence, we use. "context.HttpContext.RequestServices.GetRequiredService<ICacheService>()" to resolve it at runtime.