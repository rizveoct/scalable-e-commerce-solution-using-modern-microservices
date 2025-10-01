using System.Text.Json;
using Basket.Application.DTOs;
using Basket.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.Infrastructure.Repositories;

public sealed class RedisBasketRepository : IBasketRepository
{
    private readonly IDistributedCache _cache;

    public RedisBasketRepository(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<BasketDto?> GetAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var data = await _cache.GetStringAsync(GetKey(customerId), cancellationToken);
        return data is null ? null : JsonSerializer.Deserialize<BasketDto>(data);
    }

    public async Task<BasketDto> UpdateAsync(BasketDto dto, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(dto);
        await _cache.SetStringAsync(GetKey(dto.CustomerId), payload, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(12)
        }, cancellationToken);
        return dto;
    }

    public Task DeleteAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return _cache.RemoveAsync(GetKey(customerId), cancellationToken);
    }

    private static string GetKey(Guid customerId) => $"basket::{customerId}";
}
