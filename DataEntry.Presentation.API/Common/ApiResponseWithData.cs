namespace DataEntry.Presentation.Common;

public class ApiResponseWithData<T> : ApiResponse
{
    #region properties

    public T Data { get; set; } = default!;

    #endregion
}
