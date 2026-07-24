using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class BasketRepository : IBasketRepository
    {
        // IDatabase              = Uses that connection to read, write, and delete data in Redis.
        // IDistributedCache      = Simple cache interface that can use Redis or another provider.
        // IConnectionMultiplexer = Direct Redis connection with full Redis features (works with Redis only).
        //                          install package "StackExchange.Redis"

        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }

        public async Task<CustomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _database.StringGetAsync(basketId);
            return basket.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(basket!);
        }

        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var value = JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(basket.Id, value, timeToLive ?? TimeSpan.FromDays(7));
            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            return await  _database.KeyDeleteAsync(basketId);
        }

    }
}




/*
     * IConnectionMultiplexer
     * ----------------------
     * Comes from the StackExchange.Redis package.
     *
     * Use it when you need direct access to Redis features, such as:
     * - Hashes
     * - Lists
     * - Sets
     * - Sorted Sets
     * - Transactions
     * - Pub/Sub
     * - Redis commands
     *
     * It gives you more control over Redis.
     *
     * Example:
     * IDatabase database = connection.GetDatabase();
     * await database.StringSetAsync("key", "value");
     *
     *
     * IDistributedCache
     * -----------------
     * Comes from Microsoft.Extensions.Caching.Distributed.
     *
     * It is a general caching abstraction.
     * It can work with Redis, SQL Server, memory, or another cache provider.
     *
     * It supports only basic operations:
     * - Get
     * - Set
     * - Remove
     * - Refresh
     *
     * It normally stores values as byte arrays or strings.
     *
     * Example:
     * await cache.SetStringAsync("key", "value");
     *
     *
     * Main Difference
     * ---------------
     * IConnectionMultiplexer:
     * - Redis-specific
     * - More Redis features
     * - More control
     * - Better for repositories that directly work with Redis data structures
     *
     * IDistributedCache:
     * - General cache interface
     * - Easier to use
     * - Not tied directly to Redis
     * - Limited to basic cache operations
     *
     *
     * For BasketRepository
     * --------------------
     * Use IDistributedCache when the basket is stored as one serialized JSON value.
     *
     * Use IConnectionMultiplexer when you need advanced Redis operations
     * or want to store the basket using Redis hashes, sets, or other Redis types.
     * 
     * 
     * * IDatabase
     * ---------
     * Represents a Redis database.
     *
     * It is used to execute Redis commands such as:
     * - StringGetAsync
     * - StringSetAsync
     * - KeyDeleteAsync
     * - HashGetAsync
     * - HashSetAsync
     *
     * IDatabase does not create a new physical connection.
     * It uses the existing connection managed by IConnectionMultiplexer.
     * 
     */