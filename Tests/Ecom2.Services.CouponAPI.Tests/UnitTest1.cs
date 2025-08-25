using Xunit;
using Ecom2.Services.CouponAPI.Models;

namespace Ecom2.Services.CouponAPI.Tests
{
    public class CouponTests
    {
        [Fact]
        public void Coupon_DiscountAmount_ShouldBeCorrect()
        {
            var coupon = new Coupon { DiscountAmount = 10.5 };
            Assert.Equal(10.5, coupon.DiscountAmount);
        }

        [Fact]
        public void Coupon_Code_ShouldNotBeNull()
        {
            var coupon = new Coupon { CouponCode = "TESTCODE" };
            Assert.NotNull(coupon.CouponCode);
        }
    }

    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {

        }
    }
}
