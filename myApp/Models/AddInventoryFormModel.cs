using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace myApp.Models
{
    internal class AddInventoryFormModel
    {
        [Display(Name = "Code", Prompt = "1234")]
        [Required(ErrorMessage = "Enter a code")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Name", Prompt = "Product name")]
        [Required(ErrorMessage = "Enter the name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Description", Prompt = "Product description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Price", Prompt = "Product price")]
        [Required(ErrorMessage = "Enter the price")]
        public double Price { get; set; } = 0;

        [Display(Name = "Quantity", Prompt = "Product quantity")]
        [Required(ErrorMessage = "Enter the quantity")]
        public int Quantity { get; set; } = 0;
    }
}
