using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.ProductDtos;
using TechnicalTask.BusinessLogic.Entities.Buiseness;
using TechnicalTask.BusinessLogic.Interfaces.IServices;
using TechnicalTask.BusinessLogic.Interfaces.IUnitOfWorks;
using TechnicalTask.BusinessLogic.Utils;

namespace TechnicalTask.BusinessLogic.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public Result<PagedProductsDto> GetPagedProducts(int page, int pageSize, string search = null)
        {
            var result = new Result<PagedProductsDto>(isFail: false);
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 8;

                var allProducts = unitOfWork.ProductRepo.GetAll().AsEnumerable();

                if (!string.IsNullOrEmpty(search))
                {
                    var searchLower = search.ToLower();
                    allProducts = allProducts.Where(p => 
                        p.Name.ToLower().Contains(searchLower) ||
                        (p.Description != null && p.Description.ToLower().Contains(searchLower))
                    );
                }

                var totalCount = allProducts.Count();
                var pagedProducts = allProducts.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                var pagedDto = new PagedProductsDto
                {
                    Products = mapper.Map<List<DisplayProductDto>>(pagedProducts),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };

                return result.Success(returnedObj: pagedDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public Result<DisplayProductDto> GetProductById(int id)
        {
            var result = new Result<DisplayProductDto>(isFail: false);
            try
            {
                var product = unitOfWork.ProductRepo.GetById(id);
                if (product == null)
                    return result.Fail("Product not found");

                var productDto = mapper.Map<DisplayProductDto>(product);
                return result.Success(returnedObj: productDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public Result<IEnumerable<DisplayProductDto>> GetAllProducts()
        {
            var result = new Result<IEnumerable<DisplayProductDto>>(isFail: false);
            try
            {
                var products = unitOfWork.ProductRepo.GetAll();
                var productDtos = mapper.Map<IEnumerable<DisplayProductDto>>(products);
                return result.Success(returnedObj: productDtos);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public async Task<Result<DisplayProductDto>> Add(CreateProductDto productDto)
        {
            var result = new Result<DisplayProductDto>(isFail: false);
            try
            {
                var product = mapper.Map<Product>(productDto);
                unitOfWork.ProductRepo.Add(product);
                await unitOfWork.SaveChangesAsync();
                var displayDto = mapper.Map<DisplayProductDto>(product);
                return result.Success("Product added successfully", displayDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public async Task<Result<DisplayProductDto>> Update(UpdateProductDto productDto)
        {
            var result = new Result<DisplayProductDto>(isFail: false);
            try
            {
                var product = unitOfWork.ProductRepo.GetById(productDto.Id);
                if (product == null)
                    return result.Fail("Product not found");

                mapper.Map(productDto, product);
                unitOfWork.ProductRepo.Update(product);
                await unitOfWork.SaveChangesAsync();
                var displayDto = mapper.Map<DisplayProductDto>(product);
                return result.Success("Product updated successfully", displayDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public async Task<Result<string>> Delete(int id)
        {
            var result = new Result<string>(isFail: false);
            try
            {
                var product = unitOfWork.ProductRepo.GetById(id);
                if (product == null)
                    return result.Fail("Product not found");

                unitOfWork.ProductRepo.Delete(id);
                await unitOfWork.SaveChangesAsync();
                return result.Success("Product deleted successfully");
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }
    }
}
