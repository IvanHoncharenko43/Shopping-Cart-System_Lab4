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
    public class CartProperties
    {

        // P1 · ТУДИ Й НАЗАД
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P1_RoundTrip_add_then_remove_restores_cart_when_product_is_new(Product[] existing, Product product, int quantity)
        {
            var others = existing.Where(candidate => candidate.Id != product.Id).ToArray();
            var cart = new ShoppingCart();
            foreach (var other in others)
            {
                cart.Add(other, quantity);
            }
            var idsBefore = cart.Items.Select(item => item.Product.Id).ToHashSet();
            var unitsBefore = cart.Items.Sum(item => item.Quantity);

            cart.Add(product, quantity);
            cart.Remove(product.Id);
            var idsAfter = cart.Items.Select(item => item.Product.Id).ToHashSet();
            var unitsAfter = cart.Items.Sum(item => item.Quantity);

            idsAfter.SetEquals(idsBefore).Should().BeTrue();
            unitsAfter.Should().Be(unitsBefore);
        }

        // P2 · НЕЗМІННЕ (ІНВАРІАНТ)
         [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P2_Invariant_items_are_positive_and_unique(Product[] products, int quantity)
        {
            var cart = new ShoppingCart();
            foreach (var product in products)
            {
                cart.Add(product, quantity);
            }
            cart.Items.All(item => item.Quantity >= 1).Should().BeTrue();
            cart.Items.Select(item => item.Product.Id).Should().OnlyHaveUniqueItems();
        }

        // P4 · РІЗНІ ШЛЯХИ — ОДИН РЕЗУЛЬТАТ
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P4_DifferentPaths_two_adds_equal_one_combined_add(Product product, int a, int b)
        {
            var twoAdds = new ShoppingCart();
            var oneAdd = new ShoppingCart();
            twoAdds.Add(product, a);
            twoAdds.Add(product, b);
            oneAdd.Add(product, a + b);
            twoAdds.Items.Single().Quantity.Should().Be(oneAdd.Items.Single().Quantity);
        }

        // P6 · ПЕРЕДБАЧУВАНА ЗМІНА (МЕТАМОРФНА ВЛАСТИВІСТЬ)
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P6_Metamorphic_double_quantity_doubles_total(Product product, int quantity)
        {
            var single = new ShoppingCart();
            var doubled = new ShoppingCart();
            single.Add(product, quantity);
            doubled.Add(product, quantity * 2);
            doubled.TotalPrice().Should().Be(single.TotalPrice() * 2);
        }

        // ВИНЯТОК: товару немає в кошику
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void Remove_missing_product_throws(Product product)
        {
            var cart = new ShoppingCart();
            Action act = () => cart.Remove(product.Id);
            act.Should().Throw<InvalidOperationException>();
        }
    }
}
