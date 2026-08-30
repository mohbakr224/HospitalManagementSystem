namespace HospitalManagementSystem.Pagination
{
    public class PageResult<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }

        public int TotalPages =>
            (int)Math.Ceiling((double)TotalItems / PageSize);

        public bool HaveNextPage =>
            PageNumber < TotalPages;

        public bool HavePrevPage =>
            PageNumber > 1;
    }
}