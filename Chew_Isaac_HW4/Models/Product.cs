using System.ComponentModel.DataAnnotations;
using Chew_Isaac_HW4.Models;

namespace Chew_Isaac_HW4.Models
{
    // Enum for book formats
    public enum ProductType { Hardhat, pants, sweatshirt, tank, [Display(Name = "T-Shirt")] TShirt, other }

    // Represents a book with details and genre association
    public class Product
    {
        // Primary key
        public Int32 ProductID { get; set; }


        // Scalar properties

        [Required(ErrorMessage = "Product name is required")]
        public String ProductName { get; set; }
        public String ProductDesc { get; set; }
        
        [Required(ErrorMessage = "Price is required")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public Decimal Price { get; set; }
        public ProductType ProductType {get; set;}
    }
}
