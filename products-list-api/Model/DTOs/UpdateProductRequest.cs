using System.ComponentModel.DataAnnotations;

namespace products_list_api.Model.DTOs
{
    public class UpdateProductRequest
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(35)]
        [RegularExpression(@"^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$")]
        public string Code { get; set; } = string.Empty;
    }
}
