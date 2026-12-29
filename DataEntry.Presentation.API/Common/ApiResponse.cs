using Microsoft.IdentityModel.Tokens.Experimental;

namespace DataEntry.Presentation.Common;

public class ApiResponse
{
    #region properties

    public bool Success { get; set; }
    
    public string Message { get; set; } = string.Empty;

    public IEnumerable<ValidationError> Errors { get; set; } = [];

    #endregion
}
