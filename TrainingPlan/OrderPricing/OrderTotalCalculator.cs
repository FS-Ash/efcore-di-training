// Day 6 — Automated Testing baseline (EM Rubric D)
// Write xUnit tests for this class. It is intentionally simple and correct —
// the exercise is about test design (happy path + edge cases), not bug-
// hunting. Cover at minimum: an empty line list, a single line, multiple
// lines, and a discount percent of 0 and of 100.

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
