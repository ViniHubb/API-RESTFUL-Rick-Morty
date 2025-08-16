using AutoMapper;
using RickAndMortyExternalApi.ResultPattern;
using RickAndMortyDomain.ExternalApi;
using RickAndMortyDomain.Records;
using RickAndMortyExternalApi.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RickAndMortyExternalApi.Services
{
    public class ExternalApiService(IExternalApiConection externalApiConection, IMapper mapper) : IExternalApiService
    {
        private readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public async Task<ExternalApiCharacterResponse> GetCharacter(string? name = null, int page = 1, bool expand = false)
        {
            HttpResponseMessage httpResponse = await externalApiConection.GetExternalApi($"https://rickandmortyapi.com/api/character?name={name}&page={page}");

            ExternalApiCharacterResponse responseFinal = new()
            {
                Error = !httpResponse.IsSuccessStatusCode
            };
            if (responseFinal.Error)
            {
                return responseFinal;
            }

            string result = await httpResponse.Content.ReadAsStringAsync();
            ExternalApiCharacterDeserialize? response = JsonSerializer.Deserialize<ExternalApiCharacterDeserialize>(result, options);

            if (expand && response != null)
            {
                response = await ExpandLocation(response);
            }

            responseFinal = mapper.Map<ExternalApiCharacterResponse>(response);
            return responseFinal;
        }
        public async Task<ExternalApiLocationResponse> GetLocation(string? name = null, int page = 1, bool expand = false)
        {
            HttpResponseMessage httpResponse;

            httpResponse = await externalApiConection.GetExternalApi($"https://rickandmortyapi.com/api/location?name={name}&page={page}");
            
            ExternalApiLocationResponse responseFinal = new()
            {
                Error = !httpResponse.IsSuccessStatusCode
            };
            if (responseFinal.Error) 
            {
                return responseFinal;
            }
            
            string result = await httpResponse.Content.ReadAsStringAsync();
            ExternalApiLocationDeserialize? response = JsonSerializer.Deserialize<ExternalApiLocationDeserialize>(result, options);

            if (expand && response != null)
            {
                response = await ExpandResidents(response);
            }

            responseFinal = mapper.Map<ExternalApiLocationResponse>(response);
            return responseFinal;
        }

        private async Task<ExternalApiCharacterDeserialize> ExpandLocation(ExternalApiCharacterDeserialize response)
        {

            if (response.Results == null)
            {
                response.Error = true;
                return response;
            }

            foreach (CharacterUrl charactenResult in response.Results)
            {
                if (charactenResult.location != null && !string.IsNullOrEmpty(charactenResult.location.Url))
                {
                    ResultT<LocationRecord> location = await GetOneLocation(charactenResult.location.Url);
                    if (location.IsSuccess)
                    {
                        response.Results.SingleOrDefault(character => character.Id == charactenResult.Id)!.Localization = location.Value;
                        response.Results.SingleOrDefault(character => character.Id == charactenResult.Id)!.LocationId = location.Value.Id;
                    }
                    else
                    {
                        LocationRecord locationError = new()
                        {
                            Name = location.Error!.Description
                        };
                        response.Results.SingleOrDefault(character => character.Id == charactenResult.Id)!.Localization = locationError;
                    }
                }
            }

            return response;
        }
        private async Task<ExternalApiLocationDeserialize> ExpandResidents(ExternalApiLocationDeserialize response)
        {
            if (response.Results == null)
            {
                response.Error = true;
                return response;
            }

            foreach (LocationUrl LocationResult in response.Results)
            {
                if (LocationResult.Residents != null && LocationResult.Residents.Count != 0)
                {
                    List<CharacterRecord> characteres = [];
                    foreach (string url in LocationResult.Residents)
                    {
                        ResultT<CharacterRecord> character = await GetOneCharacter(url);
                        if (character.IsSuccess)
                        {
                            character.Value.Id = LocationResult.Id;
                            characteres.Add(character.Value);
                        }
                        else 
                        {
                            CharacterRecord characterError = new()
                            {
                                Name = character.Error!.Description
                            };
                            characteres.Add(characterError);
                        }
                    }
                    response.Results.SingleOrDefault(location => location.Id == LocationResult.Id)!.Inhabitants = characteres;
                }
            }

            return response;
        }

        private async Task<ResultT<LocationRecord>> GetOneLocation(string url)
        {
            HttpResponseMessage httpResponse = await externalApiConection.GetExternalApi(url);

            if (!httpResponse.IsSuccessStatusCode)
            {
                return ResultT<LocationRecord>.Failure(Error.RequestFalied("1", "Request falied"));
            }

            string result = await httpResponse.Content.ReadAsStringAsync();
            LocationRecord? location = JsonSerializer.Deserialize<LocationRecord>(result, options);

            if (location == null)
            {
                return ResultT<LocationRecord>.Failure(Error.ErrorWhileDeserializing("2", "Error while deserializing"));
            }

            return ResultT<LocationRecord>.Success(location);
        }
        private async Task<ResultT<CharacterRecord>> GetOneCharacter(string url)
        {
            HttpResponseMessage httpResponse = await externalApiConection.GetExternalApi(url);
            
            if (!httpResponse.IsSuccessStatusCode)
            {
                return ResultT<CharacterRecord>.Failure(Error.RequestFalied("1", "Request falied"));
            }

            string result = await httpResponse.Content.ReadAsStringAsync();
            CharacterRecord? character = JsonSerializer.Deserialize<CharacterRecord>(result, options);

            if (character == null)
            {
                return ResultT<CharacterRecord>.Failure(Error.ErrorWhileDeserializing("2", "Error while deserializing"));
            }

            return ResultT<CharacterRecord>.Success(character);
        }
    }
}