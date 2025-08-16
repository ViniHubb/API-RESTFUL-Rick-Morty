using AutoMapper;
using RickAndMortyDomain.Character;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.ExternalApi;
using RickAndMortyDomain.Location;
using RickAndMortyDomain.Records;
using RickAndMortyDomain.User;

namespace RickAndMortyService.AutoMapper
{
    public class EntitiesProfile : Profile
    {
        public EntitiesProfile()
        {
            CreateMap<LocationRecord, LocationSchema>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<LocationSchema, LocationDTO>()
                .ForMember(dest => dest.Inhabitants, opt => opt.MapFrom(src => src.Residents));
            CreateMap<LocationDTO, LocationRecord>();

            CreateMap<CharacterRecord, CharacterSchema>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.LocationId, opt => opt.MapFrom(src =>
                    src.LocationId == null ? null : src.LocationId))
                .ReverseMap();
            CreateMap<CharacterSchema, CharacterDTO>()
                .ForMember(dest => dest.Localization, opt => opt.MapFrom(src => src.Location));
            CreateMap<CharacterDTO, CharacterRecord>();

            CreateMap<CharacterUrl, CharacterDTO>();
            CreateMap<ExternalApiCharacterDeserialize, ExternalApiCharacterResponse>();

            CreateMap<LocationUrl, LocationDTO>();
            CreateMap<ExternalApiLocationDeserialize, ExternalApiLocationResponse>();

            CreateMap<UserSchema, UserDTO>();
            CreateMap<UserRecord, UserSchema>();
        }
    }
}