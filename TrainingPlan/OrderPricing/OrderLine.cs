namespace TrainingPlan.OrderPricing
{
    public record OrderLine(string Sku, decimal UnitPrice, int Quantity);
}