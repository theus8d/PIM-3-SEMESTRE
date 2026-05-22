namespace PetConexaoAPI.Exceptions
{
    public class PetConexaoException : Exception
    {
        public string? ErrorCode { get; set; }
        public int? StatusCode { get; set; }

        public PetConexaoException(string message, string errorCode = "INTERNAL_ERROR", int statusCode = 500) 
            : base(message)
        {
            ErrorCode = errorCode;
            StatusCode = statusCode;
        }
    }

    public class NotFoundException : PetConexaoException
    {
        public NotFoundException(string message) 
            : base(message, "NOT_FOUND", 404) { }
    }

    public class UnauthorizedException : PetConexaoException
    {
        public UnauthorizedException(string message) 
            : base(message, "UNAUTHORIZED", 401) { }
    }

    public class BadRequestException : PetConexaoException
    {
        public BadRequestException(string message) 
            : base(message, "BAD_REQUEST", 400) { }
    }

    public class ConflictException : PetConexaoException
    {
        public ConflictException(string message) 
            : base(message, "CONFLICT", 409) { }
    }

    public class ValidationException : PetConexaoException
    {
        public Dictionary<string, string[]> Errors { get; set; }

        public ValidationException(Dictionary<string, string[]> errors) 
            : base("Validation failed", "VALIDATION_ERROR", 400)
        {
            Errors = errors;
        }
    }
}
