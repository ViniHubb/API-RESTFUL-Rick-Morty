using Microsoft.Extensions.Caching.Memory;
using RickAndMortyCache.Interfaces;
using RickAndMortyExternalApi.Interfaces;
using System.Text.Json.Serialization;
using System.Text.Json;
using RickAndMortyDomain.ExternalApi;

namespace RickAndMortyCache.Cache
{
    public class LocationCache(IMemoryCache cache, IExternalApiConection externalApiConection) : ILocationCache
    {
        private readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        public async Task<bool> AlreadyExistLocation(string name)
        {
            string cacheKey = $"location_exists_{name.ToLower()}";

            if (cache.TryGetValue(cacheKey, out _))
            {
                return true;
            }

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            };

            HttpResponseMessage httpResponse = await externalApiConection.GetExternalApi($"https://rickandmortyapi.com/api/location?name={name}");
            if (httpResponse.IsSuccessStatusCode)
            {
                cache.Set(cacheKey, true, cacheOptions);
                return true;
            }

            return false;
        }
        public async Task<ExternalApiLocationDeserialize> Earth()
        {
            string cacheKey = $"location_earth";

            ExternalApiLocationDeserialize? response = new();

            if (cache.TryGetValue(cacheKey, out LocationUrl? earth))
            {
                if (earth == null) 
                {
                    response.Error = true;
                    return response;
                }
                response.Results?.Add(earth);
                return response;
            }

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            };

            HttpResponseMessage httpResponse = await externalApiConection.GetExternalApi($"https://rickandmortyapi.com/api/location?name=earth");
            if (httpResponse.IsSuccessStatusCode)
            {
                string result = await httpResponse.Content.ReadAsStringAsync();
                response = JsonSerializer.Deserialize<ExternalApiLocationDeserialize>(result, options);

                if (response == null)
                {
                    response = new()
                    {
                        Error = true
                    };
                }
                cache.Set(cacheKey, response, cacheOptions);
            }

            return response;
        }

    }
}