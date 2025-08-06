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
    public class Category
    {
        [DisplayName("Category Id")]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        [MaxLength(20, ErrorMessage = "Maximum length is 20 characters")]
        [MinLength(3, ErrorMessage = "Minimum length is 3 characters")]
        [DisplayName("Category Name")]
        public string Name { get; set; }
        [MaxLength(200, ErrorMessage = "Maximum length is 200 characters")]
        public string? Description { get; set; }

        public virtual ICollection<Product>? Products { get; set; }=new HashSet<Product>();
    }
}
