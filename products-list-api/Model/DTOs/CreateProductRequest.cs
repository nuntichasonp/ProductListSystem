using System.ComponentModel.DataAnnotations;

namespace products_list_api.Model.DTOs
{
    public class CreateProductRequest
    {
        [Required(ErrorMessage = "Product code is required")]
        [StringLength(35, ErrorMessage = "Product code must be 35 characters")]
        [RegularExpression(@"^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$",
            ErrorMessage = "Product code must be in format: XXXXX-XXXXX-XXXXX-XXXXX-XXXXX-XXXXX")]
        public string Code { get; set; } = string.Empty;
    }
}
