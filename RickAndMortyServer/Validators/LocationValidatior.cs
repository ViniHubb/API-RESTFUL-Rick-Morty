using System.Reflection;
using System.Reflection.Metadata;
using System.Xml.Linq;
using RickAndMortyDomain.Records;
using RickAndMortyService.Interfaces;

namespace RickAndMortyService.Validators
{
    public class LocationValidatior : ILocationValidator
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
        public bool TypeValidation(string? type)
        {
            if (string.IsNullOrEmpty(type) || type.Length <= 2)
            {
                return false;
            }
            return true;
        }
        public bool DimensionValidation(string? dimension)
        {
            if (string.IsNullOrEmpty(dimension) || dimension.Length <= 2)
            {
                return false;
            }
            return true;
        }

        public string FullValidation(LocationRecord? record)
        {
            string prop = "valid";
            if (record == null) { 
                prop = "body";
                return prop;
            }
            if (!NameValidation(record.Name))
            {
                prop = "name";
                return prop;
            }
            if (!TypeValidation(record.Type))
            {
                prop = "type";
                return prop;
            }
            if (!DimensionValidation(record.Dimension))
            {
                prop = "dimension";
                return prop;
            }

            return prop;
        }
    }
}