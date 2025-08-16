namespace RickAndMortyExternalApi.ResultPattern
{
    public class Error
    {
        private Error(
        string code,
        string description,
        ErrorType errorType
        )
        {
            Code = code;
            Description = description;
            ErrorType = errorType;
        }
        public string Code { get; }
        public string Description { get; }
        public ErrorType ErrorType { get; }

        public static Error RequestFalied(string code, string description) =>
            new(code, description, ErrorType.RequestFalied);

        public static Error ErrorWhileDeserializing(string code, string description) =>
            new(code, description, ErrorType.ErrorWhileDeserializing);

    }
    public enum ErrorType
    {
        RequestFalied = 1,
        ErrorWhileDeserializing = 2
    }
}
