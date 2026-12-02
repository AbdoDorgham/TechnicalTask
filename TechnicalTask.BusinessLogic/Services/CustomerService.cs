using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.CustomerDtos;
using TechnicalTask.BusinessLogic.DTOs.DashboardDtos;
using TechnicalTask.BusinessLogic.Interfaces.IServices;
using TechnicalTask.BusinessLogic.Interfaces.IUnitOfWorks;
using TechnicalTask.BusinessLogic.Utils;

namespace TechnicalTask.BusinessLogic.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public CustomerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;

        }
        public Result<DisplayCustomerDto> GetCustomerById(int id)
        {
            var result = new Result<DisplayCustomerDto>(isFail: false);
            try
            {
                var customer = unitOfWork.CustomerRepo.GetById(id);
                if (customer == null)
                    return result.Fail("Customer not found");
                var customerDto = mapper.Map<DisplayCustomerDto>(customer);
                return result.Success(returnedObj: customerDto);
            }
            catch (Exception ex)
            {

                return result.Fail(ex.Message);
            }
        }

        public Result<IEnumerable<DisplayCustomerDto>> GetAllCustomers()
        {
            var result = new Result<IEnumerable<DisplayCustomerDto>>(isFail: false);
            try
            {
                var customers = unitOfWork.CustomerRepo.GetAllWithUser();
                var customersDto = mapper.Map<IEnumerable<DisplayCustomerDto>>(customers);
                return result.Success(returnedObj: customersDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public Result<PagedCustomersDto> GetPagedCustomers(int page, int pageSize, string filter = null, string search = null)
        {
            var result = new Result<PagedCustomersDto>(isFail: false);
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 10;

                var allCustomers = unitOfWork.CustomerRepo.GetAllWithUser().AsEnumerable();

                if (filter == "Banned")
                    allCustomers = allCustomers.Where(c => c.BannedUntil > DateTime.Now);
                else if (filter == "Active")
                    allCustomers = allCustomers.Where(c => c.BannedUntil <= DateTime.Now);

                if (!string.IsNullOrEmpty(search))
                {
                    var searchLower = search.ToLower();
                    allCustomers = allCustomers.Where(c =>
                        c.FullName.ToLower().Contains(searchLower) ||
                        (c.User != null && c.User.UserName.ToLower().Contains(searchLower)) ||
                        (c.User != null && c.User.Email != null && c.User.Email.ToLower().Contains(searchLower)) ||
                        (c.User != null && c.User.PhoneNumber != null && c.User.PhoneNumber.Contains(search))
                    );
                }

                var totalCount = allCustomers.Count();
                var pagedCustomers = allCustomers.Skip((page - 1) * pageSize).Take(pageSize);

                var dto = new PagedCustomersDto
                {
                    Customers = mapper.Map<List<DisplayCustomerDto>>(pagedCustomers),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };

                return result.Success(returnedObj: dto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public Result<DisplayCustomerDto> GetCustomerDetails(int id)
        {
            var result = new Result<DisplayCustomerDto>(isFail: false);
            try
            {
                var customer = unitOfWork.CustomerRepo.GetByIdWithUser(id);
                if (customer == null)
                    return result.Fail("Customer not found");
                var customerDto = mapper.Map<DisplayCustomerDto>(customer);
                return result.Success(returnedObj: customerDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public async Task<Result<UpdateCustomerDto>> Update(UpdateCustomerDto customerDto)
        {
            var result = new Result<UpdateCustomerDto>(isFail: false);
            try
            {
                var customer = unitOfWork.CustomerRepo.GetById(customerDto.Id);
                if (customer == null)
                    return result.Fail("Customer not found");
                mapper.Map(customerDto, customer);
                unitOfWork.CustomerRepo.Update(customer);
                await unitOfWork.SaveChangesAsync();
                return result.Success("Customer updated successfully", customerDto);
            }
            catch (Exception ex)
            {

                return result.Fail(ex.Message);
            }

        }

        public async Task<Result<string>> BanCustomer(int id, int hours)
        {
            var result = new Result<string>(isFail: false);
            try
            {
                var customer = unitOfWork.CustomerRepo.GetById(id);
                if (customer == null)
                    return result.Fail("Customer not found");

                customer.BannedUntil = DateTime.Now.AddHours(hours);
                customer.BannedCount++;
                unitOfWork.CustomerRepo.Update(customer);
                await unitOfWork.SaveChangesAsync();

                return result.Success($"Customer banned for {hours} hours");
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public async Task<Result<string>> UnbanCustomer(int id)
        {
            var result = new Result<string>(isFail: false);
            try
            {
                var customer = unitOfWork.CustomerRepo.GetById(id);
                if (customer == null)
                    return result.Fail("Customer not found");

                customer.BannedUntil = DateTime.MinValue;
                unitOfWork.CustomerRepo.Update(customer);
                await unitOfWork.SaveChangesAsync();

                return result.Success("Customer unbanned successfully");
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }
    }
}
