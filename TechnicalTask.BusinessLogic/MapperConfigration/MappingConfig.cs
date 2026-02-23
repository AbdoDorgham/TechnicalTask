using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.AccountDtos;
using TechnicalTask.BusinessLogic.DTOs.CustomerDtos;
using TechnicalTask.BusinessLogic.DTOs.DashboardDtos;
using TechnicalTask.BusinessLogic.DTOs.OrderDtos;
using TechnicalTask.BusinessLogic.DTOs.ProductDtos;
using TechnicalTask.BusinessLogic.Entities.Buiseness;
using TechnicalTask.BusinessLogic.Entities.General;

namespace TechnicalTask.BusinessLogic.MapperConfigration
{
    public class MappingConfig: Profile
    {

        public MappingConfig()
        {
            CreateMap<RegisterUserDto, ApplicationUser>().ReverseMap();
            
            // Map RegisterCustomerDto to ApplicationUser
            CreateMap<RegisterCustomerDto, ApplicationUser>()
                .IncludeBase<RegisterUserDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ReverseMap();
            
            // Map RegisterCustomerDto to Customer - FullName field
            CreateMap<RegisterCustomerDto, Customer>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ReverseMap();
            
            CreateMap<DisplayOrderDto, Order>().ReverseMap();
            CreateMap<CreateOrderDto, Order>().ReverseMap();

            CreateMap<Customer, DisplayCustomerDto>().AfterMap((src, dist) =>
            {
                dist.Email = src.User?.Email;
                dist.UserName = src.User?.UserName;
                dist.PhoneNumber = src.User?.PhoneNumber;
                dist.OrderCount = src.Orders != null ? src.Orders.Count(o => !o.IsDeleted) : 0;
            }).ReverseMap();
            
            CreateMap<Customer, UpdateCustomerDto>().ReverseMap();
            CreateMap<DisplayCustomerDto, UpdateCustomerDto>().ReverseMap();

            // Product mappings
            CreateMap<Product, DisplayProductDto>().ReverseMap();
            CreateMap<CreateProductDto, Product>().ReverseMap();
            CreateMap<UpdateProductDto, Product>().ReverseMap();

            // Order placement mappings
            CreateMap<BasketItemDto, OrderItem>().ReverseMap();
            CreateMap<PlaceOrderDto, Order>()
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.Items))
                .ReverseMap();

            // Admin dashboard mappings
            CreateMap<Order, AdminOrderSummaryDto>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.FullName : ""))
                .ForMember(dest => dest.CustomerEmail, opt => opt.MapFrom(src => src.Customer != null && src.Customer.User != null ? src.Customer.User.Email : ""))
                .ForMember(dest => dest.CustomerPhone, opt => opt.MapFrom(src => src.Customer != null && src.Customer.User != null ? src.Customer.User.PhoneNumber : ""))
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.OrderItems != null ? src.OrderItems.Count : 0))
                .ReverseMap();

            CreateMap<Order, AdminOrderDetailDto>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.FullName : ""))
                .ForMember(dest => dest.CustomerEmail, opt => opt.MapFrom(src => src.Customer != null && src.Customer.User != null ? src.Customer.User.Email : ""))
                .ForMember(dest => dest.CustomerPhone, opt => opt.MapFrom(src => src.Customer != null && src.Customer.User != null ? src.Customer.User.PhoneNumber : ""))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems))
                .ReverseMap();

            CreateMap<OrderItem, AdminOrderItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : ""))
                .ForMember(dest => dest.ProductImageUrl, opt => opt.MapFrom(src => src.Product != null ? src.Product.ImageUrl : ""))
                .ReverseMap();
        }

    }
}
