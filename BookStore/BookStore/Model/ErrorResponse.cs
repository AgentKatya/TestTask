namespace BookStore.Model
{
    public class ErrorResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public string ErrorCode { get; set; }

        public object? Details { get; set; }
    }
}
