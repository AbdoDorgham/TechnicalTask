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

        public Result<IEnumerable<AdminOrderSummaryDto>> GetAllOrders()
        {
            var result = new Result<IEnumerable<AdminOrderSummaryDto>>(isFail: false);
            try
            {
                var orders = unitOfWork.OrderRepo.GetAllWithDetails();
                var ordersDto = mapper.Map<IEnumerable<AdminOrderSummaryDto>>(orders);
                return result.Success(returnedObj: ordersDto);
            }
            catch (Exception ex)
            {
                return result.Fail(ex.Message);
            }
        }

        public Result<IEnumerable<AdminOrderSummaryDto>> GetOrdersByStatus(string status)
        {
            var result = new Result<IEnumerable<AdminOrderSummaryDto>>(isFail: false);
            try
            {
                var orders = unitOfWork.OrderRepo.GetAllWithDetails()
                    .Where(o => o.Status == status);
                var ordersDto = mapper.Map<IEnumerable<AdminOrderSummaryDto>>(orders);
                return result.Success(returnedObj: ordersDto);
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
