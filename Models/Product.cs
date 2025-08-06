using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Product
    {
        [DisplayName("Product Id")]
        public int ProductId { get; set; }
        [DisplayName("Name")]
        [Required(ErrorMessage = "Please Enter Name")]
        [MaxLength(20, ErrorMessage = "Maximum length is 20 characters")]
        [MinLength(3, ErrorMessage = "Minimum length is 3 characters")]
        public string Title { get; set; }
        public decimal Price { get; set; }
        [MaxLength(200, ErrorMessage = "Maximum length is 200 characters")]
        public string Description { get; set; }
        public int Quantity { get; set; }
        [DisplayName("Image")]
        [ValidateNever]
        public string ImagePath { get; set; }

        public int CategoryId {  get; set; }
        public virtual Category? Category { get; set; }
    }
}
