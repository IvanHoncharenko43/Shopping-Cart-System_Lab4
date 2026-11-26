using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsCheck.Xunit;
using Shopping_Cart_System.Domain;
using Shopping_Cart_System.Tests.Arbitraries;
using Xunit;
using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;

namespace Shopping_Cart_System.Tests.Properties
{


    public class ItemProperties
    {
        // P1 · ТУДИ Й НАЗАД
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P1_RoundTrip_increase_then_decrease_restores_quantity(CartItem item, int amount)
        {
            var before = item.Quantity;
            item.Increase(amount);
            item.Decrease(amount);
            item.Quantity.Should().Be(before);
        }

        // P2 · НЕЗМІННЕ (ІНВАРІАНТ)
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public Property P2_Invariant_decrease_keeps_quantity_positive_when_less_than_quantity(CartItem item, int amount)
        {
            bool applicable = amount < item.Quantity;
            bool ok = true;
            if (applicable)
            {
                item.Decrease(amount);

                ok = item.Quantity >= 1;
            }
            return ok.When(applicable);
        }

        // ВИНЯТОК: кількість 0 або менше
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Constructor_nonpositive_quantity_throws(Product product, NonNegativeInt zeroOrLess)
        {
            Action act = () => new CartItem(product, -zeroOrLess.Get);
            act.Should().Throw<ArgumentException>();
        }

        // ВИНЯТОК: зменшення до нуля або нижче
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Decrease_to_zero_or_below_throws(CartItem item, PositiveInt extra)
        {
            Action act = () => item.Decrease(item.Quantity + extra.Get);
            act.Should().Throw<InvalidOperationException>();
        }
    }

}
