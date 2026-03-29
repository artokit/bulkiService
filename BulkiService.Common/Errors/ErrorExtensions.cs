using FluentResults;

namespace BulkiService.Common.Errors;

public static class ErrorExtensions
{
    public const string MetadataKeyErrorType = "ErrorType";
    
    public static Error AddMetadataErrorType(this Error error, ErrorType errorType)
    {
        error.WithMetadata(MetadataKeyErrorType, errorType);
        return error;
    }
}