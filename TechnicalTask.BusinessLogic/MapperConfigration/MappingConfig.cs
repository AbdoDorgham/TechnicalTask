using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.AccountDtos;
using TechnicalTask.BusinessLogic.DTOs.CustomerDtos;
using TechnicalTask.BusinessLogic.DTOs.OrderDtos;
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
            }).ReverseMap();
            
            CreateMap<Customer, UpdateCustomerDto>().ReverseMap();
            CreateMap<DisplayCustomerDto, UpdateCustomerDto>().ReverseMap();
        }

    }
}
