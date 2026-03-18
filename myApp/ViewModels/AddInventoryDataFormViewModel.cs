using myApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace myApp.ViewModels
{
    internal class AddInventoryDataFormViewModel
    {
        public AddInventoryDataFormViewModel()
        {
            this.AddInventoryFormModel = new AddInventoryFormModel();
        }
        public AddInventoryFormModel AddInventoryFormModel { get; set; }
    }
}
