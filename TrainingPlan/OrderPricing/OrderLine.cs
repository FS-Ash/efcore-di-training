// Day 6 — Automated Testing baseline (EM Rubric D), supporting type.
// Fresh domain (order-pricing) — not reused from any real Wyrlo project or
// from his mock-interview material.

namespace TrainingPlan.OrderPricing
{
    public record OrderLine(string Sku, decimal UnitPrice, int Quantity);
}
