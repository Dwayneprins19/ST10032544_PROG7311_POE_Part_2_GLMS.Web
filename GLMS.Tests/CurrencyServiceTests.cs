using GLMS.Web.Services;

namespace GLMS.Tests
{
    public class CurrencyServiceTests
    {
        [Fact]
        public void ConvertUsdToZar_GivenKnowRateAndAmount_ReturnsCorrectZarValue()
        {
            decimal usdAmount = 100m;
            decimal rate = 18.50m;

            decimal result = CurrencyService.ConvertUsdToZar(usdAmount, rate);

            Assert.Equal(1850.00m, result);

        }

        [Fact]
        public void ConvertUsdToZar_SmallAmount_RoundtoTwoDecimalPlaces()
        {
            decimal usdAmount = 1m;
            decimal rate = 18.577m;

            decimal result = CurrencyService.ConvertUsdToZar(usdAmount, rate);

            Assert.Equal(18.58m, result);
        }

        [Fact]
        public void ConvertUsdToZar_ZeroAmount_ReturnsZero()
        {
            decimal result = CurrencyService.ConvertUsdToZar(0m, 18.50m);
            Assert.Equal(0.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_NegativeAmount_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CurrencyService.ConvertUsdToZar(-50m, 18.50m));
        }

        [Fact]
        public void ConvertUsdToZar_ZeroRate_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CurrencyService.ConvertUsdToZar(100m, 0m));
        }

        [Fact]
        public void ConvertUsdToZar_Negative_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CurrencyService.ConvertUsdToZar(100m, -1m));
        }

        [Fact]
        public void ConvertUsdToZar_LargeInvoice_HandlesCorrectly()
        {
            decimal result = CurrencyService.ConvertUsdToZar(500_000m, 18.50m);
            Assert.Equal(9_250_000.00m, result);
        }
    }        
}
