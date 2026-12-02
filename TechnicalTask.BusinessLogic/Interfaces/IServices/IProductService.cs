using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.ProductDtos;
using TechnicalTask.BusinessLogic.Utils;

namespace TechnicalTask.BusinessLogic.Interfaces.IServices
{
    public interface IProductService
    {
        Result<PagedProductsDto> GetPagedProducts(int page, int pageSize, string search = null);
        Result<DisplayProductDto> GetProductById(int id);
        Result<IEnumerable<DisplayProductDto>> GetAllProducts();
        Task<Result<DisplayProductDto>> Add(CreateProductDto productDto);
        Task<Result<DisplayProductDto>> Update(UpdateProductDto productDto);
        Task<Result<string>> Delete(int id);
    }
}
