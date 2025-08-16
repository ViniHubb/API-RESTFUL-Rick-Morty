using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;

namespace RickAndMortyService.Validators
{
    public class UserValidator : IUserValidator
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
        public string FullValidation(UserRecord? record)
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

            return prop;
        }
    }
}
