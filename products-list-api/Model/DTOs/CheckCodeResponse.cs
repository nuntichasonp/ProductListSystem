namespace products_list_api.Model.DTOs
{
    public class CheckCodeResponse
    {
        public bool Exists { get; set; }
        public string Code { get; set; } = string.Empty;
    }
}
