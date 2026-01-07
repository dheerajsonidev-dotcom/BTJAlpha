namespace BTJAlpha.Application.Requests.Common
{
    public class FilterPagedRequest
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string StringSearch { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
        public DateTime? From { get; set; } = null;
        public virtual DateTime? To { get; set; } = null;

    }
}
