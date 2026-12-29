using FluentValidation.Results;

namespace DataEntry.Presentation.Common;

public class ValidationError
{
    #region constructors

    public ValidationError() { }

    public ValidationError(string id, string message)
    {
        Id = id;
        Message = message;
    }

    #endregion

    #region methods

    public static explicit operator ValidationError(ValidationFailure validationFailure)
    {
        var validationFailureExtentions = validationFailure.CustomState;

        return new ValidationError
        {
            Id = validationFailure.ErrorCode,
            Message = validationFailure.ErrorMessage ?? string.Empty
        };
    }

    #endregion

    #region properties

    public string Id { get; private set; } = string.Empty;
    
    public string Message { get; private set; } = string.Empty;

    #endregion
}