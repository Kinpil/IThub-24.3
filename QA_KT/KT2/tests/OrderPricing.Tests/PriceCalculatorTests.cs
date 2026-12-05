using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrderPricing;
using System;

namespace OrderPricing.Tests;

[TestClass]
public class PriceCalculatorTests
{
    // Демонстрационный тест (уже был)
    [TestMethod]
    public void RegularOrder_1000WithoutLoyalty_TotalIs1300()
    {
        Assert.AreEqual(1300m, PriceCalculator.CalculateTotal(1000m, false, false));
    }

    // R1: Допустимые границы (0 и 100 000)
    [TestMethod]
    public void MinBoundary_Zero_TotalIs300()
    {
        Assert.AreEqual(300m, PriceCalculator.CalculateTotal(0m, false, false));
    }

    [TestMethod]
    public void MaxBoundary_100000_TotalIs95000()
    {
        // 100 000 - 5% = 95 000. Доставка бесплатная (т.к. > 4000)
        Assert.AreEqual(95000m, PriceCalculator.CalculateTotal(100000m, false, false));
    }

    // R1: Значения за пределами (Исключения)
    [TestMethod]
    public void BelowZero_ThrowsException()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => 
            PriceCalculator.CalculateTotal(-1m, false, false));
    }

    [TestMethod]
    public void AboveMax_ThrowsException()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => 
            PriceCalculator.CalculateTotal(100001m, false, false));
    }

    // R2: Граница скидки 5% (4999 и 5000)
    [TestMethod]
    public void DiscountBoundary_4999_NoDiscount()
    {
        // 4999 без скидки. Доставка бесплатная (т.к. >= 4000). Итог: 4999.
        Assert.AreEqual(4999m, PriceCalculator.CalculateTotal(4999m, false, false));
    }

    [TestMethod]
    public void DiscountBoundary_5000_HasDiscount()
    {
        // Ожидание по правилу: 5000 - 5% = 4750. Доставка 0. Итог: 4750.
        // Код выдаст 5000 (из-за бага > 5000). Тест упадет, фиксируя баг!
        Assert.AreEqual(4750m, PriceCalculator.CalculateTotal(5000m, false, false));
    }

    // R3: Только карта лояльности (10%)
    [TestMethod]
    public void LoyaltyOnly_1000_TotalIs1200()
    {
        // 1000 - 10% = 900 + 300 = 1200
        Assert.AreEqual(1200m, PriceCalculator.CalculateTotal(1000m, true, false));
    }

    // R3: Складывание скидок (БАГ)
    [TestMethod]
    public void LoyaltyAndDiscount_6000_DoesNotStack()
    {
        // Ожидание: 10% (большая скидка). 6000 - 10% = 5400. Доставка 0.
        // Код сложит 5% + 10% = 15%. 6000 - 15% = 5100. Тест упадет!
        Assert.AreEqual(5400m, PriceCalculator.CalculateTotal(6000m, true, false));
    }

    // R4: Бесплатная доставка от 4000 (до скидки)
    [TestMethod]
    public void FreeDelivery_At4000_TotalIs4000()
    {
        // Скидки нет (т.к. < 5000). Доставка бесплатна (т.к. >= 4000). Итог: 4000.
        Assert.AreEqual(4000m, PriceCalculator.CalculateTotal(4000m, false, false));
    }

    // R5: Экспресс-доставка (заменяет обычную)
    [TestMethod]
    public void ExpressDelivery_1000_TotalIs1500()
    {
        // 1000 + 500 = 1500
        Assert.AreEqual(1500m, PriceCalculator.CalculateTotal(1000m, false, true));
    }

    // R6: Округление дробных сумм
    [TestMethod]
    public void Rounding_FractionalSubtotal_RoundsCorrectly()
    {
        // 5000.5 - 5% = 4750.475. Округление AwayFromZero = 4750.48. Доставка 0.
        Assert.AreEqual(4750.48m, PriceCalculator.CalculateTotal(5000.5m, false, false));
    }
}