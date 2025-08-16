using AutoMapper;
using RickAndMortyData.Interfaces;
using RickAndMortyDomain.Character;
using RickAndMortyDomain.DTOs;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;
using RickAndMortyDomain.ENUMs.Character;

namespace RickAndMortyService.Services
{
    public class CharacterService : ICharacterService
    {
        private readonly ICharacterRepository _characterRepository;
        private readonly ICharacterValidator _characterValidator;
        private readonly IAllServices _allServices;
        private readonly IMapper _mapper;

        public CharacterService(
            ICharacterRepository characterRepository,
            ICharacterValidator characterValidator,
            IAllServices allServices,
            IMapper mapper)
        {
            _characterRepository = characterRepository;
            _characterValidator = characterValidator;
            _allServices = allServices;
            _mapper = mapper;

        }

        public async Task<CharacterResponseDTO> GetAllCharacters()
        {
            CharacterResponseDTO response = new()
            {
                Error = false,
                CharacterDTOs = _mapper.Map<List<CharacterDTO>>(await _characterRepository.GetAllCharacters())
            };
            if (response.CharacterDTOs is { Count: 0 })
            {
                response.Error = true;
                response.Message = "Não existe nenhum personagem cadastrado";
                return response;
            }
            return response;
        }
        public virtual async Task<CharacterResponseDTO> GetCharacterById(int id)
        {
            CharacterResponseDTO response = new();
            if (!_characterValidator.IdValidation(id))
            {
                response.Error = true;
                response.Message = "O ID é inválido";
                return response;
            }
            CharacterDTO? character = _mapper.Map<CharacterDTO>(await _characterRepository.GetCharacterById(id));
            if (character == null)
            {
                response.Error = true;
                response.Message = "Personagem não encontrado para o id: " + id;
                return response;
            }
            response.Error = false;
            response.CharacterDTOs.Add(character);
            return response;
        }
        public async Task<CharacterResponseDTO> DeleteCharacter(int id)
        {
            CharacterResponseDTO response = await GetCharacterById(id);
            if (response.Error)
            {
                return response;
            }

            await _characterRepository.DeleteCharacter(id);
            
            response.Message = "Personagem deletado";
            return response;
        }
        public async Task<CharacterResponseDTO> CreateCharacter(CharacterRecord? characterNew)
        {
            CharacterResponseDTO response = new();
            string prop = _characterValidator.FullValidation(characterNew);
            if (prop != "valid")
            {
                response.Error = true;
                response.Message = "A propriedade " + prop + " é inválida";
                return response;
            }

            response = await _allServices.GetCharacterByName(characterNew?.Name);
            if (!response.Error)
            {
                response.Error = true;
                response.Message = "O personagem " + characterNew?.Name + " já existe";
                return response;
            }

            try
            {
                CharacterSchema character = _mapper.Map<CharacterSchema>(characterNew);
                await _characterRepository.CreateCharacter(character);
                response.CharacterDTOs.Add(_mapper.Map<CharacterDTO>(character));
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                throw;
            }
            response.Error = false;
            response.Message = "";
            return response;
        }
        public async Task<CharacterResponseDTO> UpdateCharacter(CharacterRecord characterNew)
        {
            CharacterResponseDTO response = new();
            string prop = _characterValidator.FullValidation(characterNew);
            if (prop != "valid")
            {
                response.Error = true;
                response.Message = "A propriedade " + prop + " é inválida";
                return response;
            }
            CharacterSchema? characterOld = await _characterRepository.GetCharacterById(characterNew.Id);
            if (characterOld == null)
            {
                response.Error = true;
                response.Message = "O personagem de id" + characterNew.Id + " não existe";
                return response;
            }

            try
            {
                characterOld.Name = characterNew.Name ?? characterOld.Name;
                characterOld.Status = Enum.TryParse(characterNew.Status, out EnumStatus parsedStatus) ? parsedStatus : characterOld.Status;
                characterOld.Species = characterNew.Species ?? characterOld.Species;
                characterOld.Type = characterNew.Type ?? characterOld.Type;
                characterOld.Gender = Enum.TryParse(characterNew.Status, out EnumGenders parsedGender) ? parsedGender : characterOld.Gender;
                characterOld.Image = characterNew.Image ?? characterOld.Image;
                characterOld.LocationId = characterNew.LocationId;
                characterOld.Location = null;

                characterOld = await _characterRepository.UpdateCharacter(characterOld);
                response.CharacterDTOs.Add(_mapper.Map<CharacterDTO>(characterOld));
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                throw;
            }
            return response;
        }
    }
}