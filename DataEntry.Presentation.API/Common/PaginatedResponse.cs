namespace DataEntry.Presentation.Common;

public class PaginatedResponse<T> : ApiResponseWithData<IEnumerable<T>>
{
    #region properties

    public int CurrentPage { get; set; }
    
    public int TotalPages { get; set; }
    
    public int TotalCount { get; set; }

    #endregion
}