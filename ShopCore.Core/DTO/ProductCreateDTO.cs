using ShopCore.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.DTO
{
    public class ProductCreateDTO
    {
        [Required(ErrorMessage = "اسم کالا نمیتواند خالی باشد")]
        [StringLength(100,MinimumLength = 2)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "توضیحات کالا نمیتواند خالی باشد")]
        [StringLength(1000, MinimumLength = 2)]
        public string ProductDescription { get; set; }

        [Required(ErrorMessage = "قیمت کالا نمیتواند خالی باشد")]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal ProductPrice { get; set; }
        [Required(ErrorMessage = "تعداد موجودی کالا نمیتواند خالی باشد")]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "آیدی دسته بندی نمیتواند خالی باشد")]
        [Range(1,int.MaxValue)]     
        public int CategoryId { get; set; }

       
 
    }
}
