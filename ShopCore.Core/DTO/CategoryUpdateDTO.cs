using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.DTO
{
    public class CategoryUpdateDTO
    {
        [Required(ErrorMessage = "لطفا اسم دسته بندی رو وارد کنید")]
        [StringLength(100, ErrorMessage = "طول کلمه نباید بیشتر از 100 کاراکتر باشد")]
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "لطفا توضیحات دسته بندی رو وارد کنید")]
        [StringLength(100, ErrorMessage = "طول کلمه نباید بیشتر از 500 کاراکتر باشد")]
        public string CategoryDescription { get; set; }


    }
}
