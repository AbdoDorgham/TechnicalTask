using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.DashboardDtos;
using TechnicalTask.BusinessLogic.Interfaces.IServices;
using TechnicalTask.BusinessLogic.Interfaces.IUnitOfWorks;
using TechnicalTask.BusinessLogic.Utils;

namespace TechnicalTask.BusinessLogic.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public AdminDashboardService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public Result<DashboardStatsDto> GetDashboardStats()
        {
            var result = new Result<DashboardStatsDto>(isFail: false);
            try
            {
                var allOrders = unitOfWork.OrderRepo.GetAllWithDetails();

                var stats = new DashboardStatsDto
                {
                    TotalOrders = allOrders.Count(),
                    PendingOrders = allOrders.Count(o => o.Status == "Pending"),
                    ContactedOrders = allOrders.Count(o => o.Status == "Contacted"),
                    MemberOrders = allOrders.Count(o => o.CustomerId != null),
                    GuestOrders = allOrders.Count(o => o.CustomerId == null),
                    TotalCustomers = unitOfWork.CustomerRepo.GetAll().Count(),
                    TotalProducts = unitOfWork.ProductRepo.GetTotalCount(),
                    TotalRevenue = allOrders.Sum(o => o.Price),
                    OrdersToday = allOrders.Count(o => o.CreatedAt.HasValue && o.CreatedAt.Value.Date == DateTime.Today),
                    RecentOrders = mapper.Map<List<AdminOrderSummaryDto>>(allOrders.Take(10))
                };

                return result.Success(returnedObj: stats);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public Result<PagedOrdersDto> GetPagedOrders(int page, int pageSize, string status = null, string type = null, string search = null)
        {
            var result = new Result<PagedOrdersDto>(isFail: false);
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 10;

                var allOrders = unitOfWork.OrderRepo.GetAllWithDetails().AsEnumerable();

                if (!string.IsNullOrEmpty(status))
                    allOrders = allOrders.Where(o => o.Status == status);

                if (type == "Member")
                    allOrders = allOrders.Where(o => o.CustomerId != null);
                else if (type == "Guest")
                    allOrders = allOrders.Where(o => o.CustomerId == null);

                var totalCount = allOrders.Count();
                var pagedOrders = allOrders.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                var orderDtos = mapper.Map<List<AdminOrderSummaryDto>>(pagedOrders);

                if (!string.IsNullOrEmpty(search))
                {
                    var searchLower = search.ToLower();
                    orderDtos = orderDtos.Where(o =>
                        o.Title.ToLower().Contains(searchLower) ||
                        (o.CustomerName != null && o.CustomerName.ToLower().Contains(searchLower)) ||
                        (o.CustomerEmail != null && o.CustomerEmail.ToLower().Contains(searchLower)) ||
                        (o.CustomerPhone != null && o.CustomerPhone.Contains(search))
                    ).ToList();

                    totalCount = orderDtos.Count;
                }

                var dto = new PagedOrdersDto
                {
                    Orders = orderDtos,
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

        public Result<AdminOrderDetailDto> GetOrderDetails(int orderId)
        {
            var result = new Result<AdminOrderDetailDto>(isFail: false);
            try
            {
                var order = unitOfWork.OrderRepo.GetByIdWithDetails(orderId);
                if (order == null)
                    return result.Fail("Order not found");

                var orderDto = mapper.Map<AdminOrderDetailDto>(order);
                return result.Success(returnedObj: orderDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public async Task<Result<string>> UpdateOrderStatus(int orderId, string status)
        {
            var result = new Result<string>(isFail: false);
            try
            {
                var order = unitOfWork.OrderRepo.GetById(orderId);
                if (order == null)
                    return result.Fail("Order not found");

                order.Status = status;
                unitOfWork.OrderRepo.Update(order);
                await unitOfWork.SaveChangesAsync();

                return result.Success($"Order status updated to {status}");
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }
    }
}
