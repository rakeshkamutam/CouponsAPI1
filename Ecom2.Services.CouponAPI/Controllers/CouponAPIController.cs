using AutoMapper;
using Ecom2.Services.CouponAPI.Data;
using Ecom2.Services.CouponAPI.Models;
using Ecom2.Services.CouponAPI.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Linq;

namespace Ecom2.Services.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class CouponAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;
        private IMemoryCache _cache;  //16 ms without cache
        private const string CouponCacheKey = "CouponsList";
        private ILogger<CouponAPIController> _logger;
        public CouponAPIController(AppDbContext db, IMapper mapper, IMemoryCache cache, ILogger<CouponAPIController> logger)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
            _cache = cache;
            _logger = logger;
        }
        [HttpGet]
        public ResponseDto Get([FromQuery] int? pageNumber, int? pageSize)
        {
            try
            {
                if (_cache.TryGetValue(CouponCacheKey, out IEnumerable<Coupon> coupons))
                {
                    _logger.LogInformation("Found in cache");
                }
                else
                {
                    _logger.LogInformation("Fetching from database");
                    // If not in cache, fetch from DB
                    coupons = _db.Coupons.ToList();

                    // Set cache options (optional: set expiration)
                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(30)); // Adjust as needed

                    // Save data in cache
                    _cache.Set(CouponCacheKey, coupons, cacheEntryOptions);

                }
                IEnumerable<Coupon> objList = _db.Coupons.ToList();

                //pagination
                if (pageNumber.HasValue && pageSize.HasValue)
                {
                    var skip = (pageNumber - 1) * pageSize;
                    var objList1 = _db.Coupons.Skip((int)skip).Take((int)pageSize).ToList();
                    _response.Result = _mapper.Map<IEnumerable<CouponDto>>(objList1);
                }
                else
                {
                    _response.Result = _mapper.Map<IEnumerable<CouponDto>>(objList);
                }

                

            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;

            }
            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        public ResponseDto Get(int id)
        {
            try
            {
                Coupon obj = _db.Coupons.FirstOrDefault(u => u.CouponId == id);
                _response.Result = _mapper.Map<CouponDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet]
        [Route("GetByCode/{code}")]
        public ResponseDto Get(string code)
        {
            try
            {
                Coupon obj = _db.Coupons.First(u => u.CouponCode.ToLower() == code.ToLower());
                _response.Result = _mapper.Map<CouponDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet]
        [Route("GetByDiscountAmount/{DiscAmount}")]
        public ResponseDto Get(double DiscAmount)
        {
            try
            {
                Coupon obj = _db.Coupons.First(predicate: u => u.DiscountAmount == DiscAmount);
                _response.Result = _mapper.Map<CouponDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost]
        public ResponseDto Post([FromBody] CouponDto couponDto)
        {
            try
            {
                Coupon obj = _mapper.Map<Coupon>(couponDto);
                _db.Coupons.Add(obj);
                _db.SaveChanges();
                _response.Result = _mapper.Map<CouponDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPut]
        public ResponseDto Put([FromBody] CouponDto couponDto)
        {
            try
            {
                Coupon obj = _mapper.Map<Coupon>(couponDto);
                _db.Coupons.Update(obj);
                _db.SaveChanges();
                _response.Result = _mapper.Map<CouponDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpDelete]
        public ResponseDto Delete([FromBody] CouponDto couponDto)
        {
            try
            {
                Coupon obj = _mapper.Map<Coupon>(couponDto);
                _db.Coupons.Remove(obj);
                _db.SaveChanges();
                _response.Result = _mapper.Map<CouponDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    }
}
