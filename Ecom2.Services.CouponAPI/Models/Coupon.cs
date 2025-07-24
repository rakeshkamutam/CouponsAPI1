using System.ComponentModel.DataAnnotations;

namespace Ecom2.Services.CouponAPI.Models
{
    public class Coupon
    {
        //Coupon Model
        [Key]
        public int CouponId { get; set; }
        [Required]
        public string CouponCode { get; set; }
        [Required]
        public double DiscountAmount { get; set; }
        public int MinAmount { get; set; }
    }
}
