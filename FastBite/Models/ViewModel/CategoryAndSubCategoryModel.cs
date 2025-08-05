using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FastBite.Models.Viewmodel
{
    public class CategoryAndSubCategoryModel
    {
        public IEnumerable<Category> categoryList { get; set; }
        public SubCategory subCategory { get; set; }
        public List<string> subCategoryList { get; set; }
        public string errorMessage { get; set; }
        [Display(Name = "Category")]
        public int SelectedCategoryId { get; set; }
    }
}