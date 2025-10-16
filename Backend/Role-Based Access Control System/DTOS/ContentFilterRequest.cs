namespace Role_Based_Access_Control_System.DTOS
{
    public class ContentFilterRequest
    {
        public string? Search { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int total { get; set; }
    }
}
