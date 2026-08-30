public class PageParams
{
    public int Page { get; set; } = 1;

    private int _pageSize = 10;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 50 ? 50 : value;
    }

    public string Search { get; set; } = string.Empty;

    public string SortBy { get; set; } = "name";

    public bool IsDescending { get; set; } = false;

    public string Department { get; set; } = string.Empty;
}