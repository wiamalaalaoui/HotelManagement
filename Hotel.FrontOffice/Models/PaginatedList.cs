namespace Hotel.FrontOffice.Models
{
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }

        public int TotalPages { get; private set; }

        public int TotalCount { get; private set; }

        public PaginatedList(
            List<T> items,
            int count,
            int pageIndex,
            int pageSize)
        {
            PageIndex = pageIndex;

            TotalCount = count;

            TotalPages = Math.Max(
                1,
                (int)Math.Ceiling(count / (double)pageSize));

            AddRange(items);
        }

        public bool HasPreviousPage =>
            PageIndex > 1;

        public bool HasNextPage =>
            PageIndex < TotalPages;

        public static PaginatedList<T> Create(
            List<T> source,
            int pageIndex,
            int pageSize)
        {
            pageSize = Math.Max(1, pageSize);

            int count = source.Count;

            int totalPages = Math.Max(
                1,
                (int)Math.Ceiling(count / (double)pageSize));

            pageIndex = Math.Clamp(
                pageIndex,
                1,
                totalPages);

            var items = source
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PaginatedList<T>(
                items,
                count,
                pageIndex,
                pageSize);
        }
    }
}