using RickAndMortyDomain.ENUMs.Character;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;

namespace RickAndMortyService.Validators
{
    public class CharacterValidatior : ICharacterValidator
    {
        public bool IdValidation(int id)
        {
            if (id <= 0)
            {
                return false;
            }
            return true;
        }
        public bool NameValidation(string? name)
        {
            if (string.IsNullOrEmpty(name) || name.Length <= 2)
            {
                return false;
            }
            return true;
        }
        public bool StatusValidation(string? status)
        {
            if (string.IsNullOrEmpty(status) || !Enum.IsDefined(typeof(EnumStatus), status))
            {
                return false;
            }
            return true;
        }
        public bool SpeciesValidation(string? specie)
        {
            if (string.IsNullOrEmpty(specie) || specie.Length <= 2)
            {
                return false;
            }
            return true;
        }
        public bool TypeValidation(string? type)
        {
            if (type == null)
            {
                return false;
            }
            return true;
        }
        public bool GenderValidation(string? gender)
        {
            if (string.IsNullOrEmpty(gender) || !Enum.IsDefined(typeof(EnumGenders), gender))
            {
                return false;
            }
            return true;
        }
        public bool ImageValidation(string? image)
        {
            if (string.IsNullOrEmpty(image) || image.Length <= 2)
            {
                return false;
            }
            return true;
        }

        public string FullValidation(CharacterRecord? record)
        {
            string prop = "valid";
            if (record == null) 
            {
                prop = "body";
                return prop;
            }
            if (!NameValidation(record.Name))
            {
                prop = "name";
                return prop;
            }
            if (!StatusValidation(record.Status))
            {
                prop = "status";
                return prop;
            }
            if (!SpeciesValidation(record.Species))
            {
                prop = "species";
                return prop;
            }
            if (!TypeValidation(record.Type))
            {
                prop = "type";
                return prop;
            }
            if (!GenderValidation(record.Gender))
            {
                prop = "gender";
                return prop;
            }
            if (!ImageValidation(record.Image))
            {
                prop = "image";
                return prop;
            }

            return prop;
        }
    }
}