using Microsoft.Extensions.Caching.Memory;
using RickAndMortyCache.Interfaces;
using RickAndMortyDomain.ExternalApi;
using RickAndMortyExternalApi.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RickAndMortyCache.Cache
{
    public class CharacterCache(IMemoryCache cache, IExternalApiConection externalApiConection) : ICharacterCache
    {
        private readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        public async Task<bool> AlreadyExistCharacter(string name)
        {
            string cacheKey = $"character_exists_{name.ToLower()}";

            if (cache.TryGetValue(cacheKey, out _))
            {
                return true;
            }

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            };

            HttpResponseMessage httpResponse = await externalApiConection.GetExternalApi($"https://rickandmortyapi.com/api/character?name={name}");
            if (httpResponse.IsSuccessStatusCode)
            {
                cache.Set(cacheKey, true, cacheOptions);
                return true;
            }

            return false;
        }
        public async Task<ExternalApiCharacterDeserialize> Ricks()
        {
            string cacheKey = $"character_ricks";

            ExternalApiCharacterDeserialize? response = new();


            if (cache.TryGetValue(cacheKey, out CharacterUrl? ricks))
            {
                if (ricks == null)
                {
                    response.Error = true;
                    return response;
                }
                response.Results?.Add(ricks);
                return response;
            }

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            };

            HttpResponseMessage httpResponse = await externalApiConection.GetExternalApi($"https://rickandmortyapi.com/api/character?name=rick");
            if (httpResponse.IsSuccessStatusCode)
            {
                string result = await httpResponse.Content.ReadAsStringAsync();
                response = JsonSerializer.Deserialize<ExternalApiCharacterDeserialize>(result, options);

                if (response == null)
                {
                    response = new()
                    {
                        Error = true
                    };
                    return response;
                }

                cache.Set(cacheKey, response, cacheOptions);
            }

            return response;
        }
    }
}