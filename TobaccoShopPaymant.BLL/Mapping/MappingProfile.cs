using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.BLL.DTOs;
using TobaccoShopPaymant.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TobaccoShopPaymant.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Client, ClientDto>();
            CreateMap<ClientCreateDto, Client>();
            
            CreateMap<ClientUpdateDto, Client>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); // Ігнорувати null-поля

            CreateMap<Order, OrderDto>();
          
            CreateMap<OrderItem, OrderItemDto>();
            CreateMap<OrderItemCreateDto, OrderItem>();

            CreateMap<OrderPayment, OrderPaymentDto>();
        }
    }
}
