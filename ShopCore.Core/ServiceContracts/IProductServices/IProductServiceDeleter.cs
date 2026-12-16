using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.ProductServices
{
    public interface IProductServiceDeleter
    {
        /// <summary>
        /// Delete Product From DataBase
        /// </summary>
        /// <param name="id">Will Delete Product That Id is Matched</param>
        /// <returns>If Deletes Successfully Return True Other Wise is false</returns>
        public Task<bool> DeleteProductService(Guid id);
    }
}
