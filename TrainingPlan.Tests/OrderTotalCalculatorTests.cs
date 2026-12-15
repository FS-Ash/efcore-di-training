using TrainingPlan.OrderPricing;

namespace TrainingPlan.Tests
{
    public class OrderTotalCalculatorTests
    {
        [Fact]
        public void CalculateTotal_SingleLine_AppliesDiscount()
        {
            var calculator = new OrderTotalCalculator();

            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", 100m, 2)
            };

            decimal result = calculator.CalculateTotal(lines, 10m);

            Assert.Equal(180m, result);
        }

        [Fact]
        public void CalculateTotal_MultipleLines_AppliesDiscount()
        {
            var calculator = new OrderTotalCalculator();
            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", 100m, 2),
                new OrderLine("ITEM-002", 50m, 3)
            };
            decimal result = calculator.CalculateTotal(lines, 20m);
            Assert.Equal(280m, result);
        }

        [Fact]
        public void CalculateTotal_ZeroDiscount_ReturnsSubtotal()
        {
            var calculator = new OrderTotalCalculator();
            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", 100m, 2),
                new OrderLine("ITEM-002", 50m, 3)
            };
            decimal result = calculator.CalculateTotal(lines, 0m);
            Assert.Equal(350m, result);
        }

        [Fact]
        public void CalculateTotal_EmptyLines_ReturnsZero()
        {
            var calculator = new OrderTotalCalculator();
            var lines = new List<OrderLine>();
            decimal result = calculator.CalculateTotal(lines, 10m);
            Assert.Equal(0m, result);
        }

        [Fact]
        public void CalculateTotal_NullLines_ReturnsZero()
        {
            var calculator = new OrderTotalCalculator();
            decimal result = calculator.CalculateTotal(null!, 10m);
            Assert.Equal(0m, result);
        }

        [Fact]
        public void CalculateTotal_FullDiscount_ReturnsZero()
        {
            var calculator = new OrderTotalCalculator();

            var lines = new List<OrderLine>
             {
                new OrderLine("ITEM-001", 100m, 2),
                new OrderLine("ITEM-002", 50m, 3)
             };

            decimal result = calculator.CalculateTotal(lines, 100m);

            Assert.Equal(0m, result);
        }

        // Characterization of a known validation gap,
        // not an approved pricing business rule.
        [Fact]
        public void CalculateTotal_DiscountAbove100_ReturnsNegativeTotal()
        {
            var calculator = new OrderTotalCalculator();

            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", 100m, 1)
            };

            decimal result = calculator.CalculateTotal(lines, 110m);

            Assert.Equal(-10m, result);
        }

        // Characterization of a known validation gap,
        // not an approved pricing business rule.
        [Fact]
        public void CalculateTotal_NegativeQuantity_ReturnsNegativeTotal()
        {
            var calculator = new OrderTotalCalculator();

            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", 100m, -2)
            };

            decimal result = calculator.CalculateTotal(lines, 0m);

            Assert.Equal(-200m, result);
        }

        [Fact]
        public void CalculateTotal_FractionalUnitPrice_ReturnsCorrectSubtotal()
        {
            var calculator = new OrderTotalCalculator();

            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", 19.99m, 3)
            };

            decimal result = calculator.CalculateTotal(lines, 0m);

            Assert.Equal(59.97m, result);
        }

        [Fact]
        public void CalculateTotal_DiscountProducesFraction_RoundsToTwoDecimalPlaces()
        {
            var calculator = new OrderTotalCalculator();

            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", 19.99m, 1)
            };

            decimal result = calculator.CalculateTotal(lines, 15m);

            Assert.Equal(16.99m, result);
        }

        // Characterizes the current default MidpointRounding.ToEven behavior.
        // This is not an established pricing business rule.
        // Any change to the rounding policy requires an explicit business decision.
        [Theory]
        [InlineData(2001, 1000)]
        [InlineData(2003, 1002)]
        public void CalculateTotal_MidpointValue_RoundsToEven(
            int unitPriceInCents,
            int expectedTotalInCents)
        {
            var calculator = new OrderTotalCalculator();

            var lines = new List<OrderLine>
            {
                new OrderLine("ITEM-001", unitPriceInCents / 100m, 1)
            };

            decimal result = calculator.CalculateTotal(lines, 50m);

            Assert.Equal(expectedTotalInCents / 100m, result);
        }
    }
}