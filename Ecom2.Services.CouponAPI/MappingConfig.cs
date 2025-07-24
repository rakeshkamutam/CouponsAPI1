using AutoMapper;
using Ecom2.Services.CouponAPI.Models;
using Ecom2.Services.CouponAPI.Models.Dto;

namespace Ecom2.Services.CouponAPI
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<CouponDto, Coupon>();
                config.CreateMap<Coupon, CouponDto>();
            });
            return mappingConfig;
        }
    }
}
