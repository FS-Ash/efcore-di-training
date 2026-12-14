namespace TrainingPlan.OrderPricing
{
    public class OrderTotalCalculator
    {
        public decimal CalculateTotal(List<OrderLine> lines, decimal discountPercent)
        {
            if (lines == null || lines.Count == 0)
            {
                return 0m;
            }

            decimal subtotal = lines.Sum(l => l.UnitPrice * l.Quantity);
            decimal discountMultiplier = 1 - (discountPercent / 100m);

            return decimal.Round(subtotal * discountMultiplier, 2);
        }
    }
}