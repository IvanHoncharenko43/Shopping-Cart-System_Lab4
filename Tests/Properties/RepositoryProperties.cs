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

namespace Shopping_Cart_System.Tests.Properties
{


    public class RepositoryProperties
    {
        // P5 · ПОРІВНЯННЯ З ЕТАЛОНОМ (ТЕСТОВИЙ ОРАКУЛ): сервіс дає той самий результат, що прямий виклик репозиторію
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P5_Oracle_service_save_equals_repository_save(Product[] products, int quantity)
        {
            var viaService = new InMemoryCartRepository();
            var direct = new InMemoryCartRepository();
            var cartForService = BuildCart(products, quantity);
            var cartForDirect = BuildCart(products, quantity);

            new CartService(viaService).SaveCart(cartForService);
            direct.Save(cartForDirect);
            viaService.All().Count.Should().Be(direct.All().Count);
            viaService.All().Single().Items.Count.Should().Be(direct.All().Single().Items.Count);
        }

        // P7 · ЛЕГКО ПЕРЕВІРИТИ: після N збережень у репозиторії рівно N кошиків
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P7_EasyToVerify_saving_n_carts_stores_n_carts(NonNegativeInt count)
        {
            var repository = new InMemoryCartRepository();
            for (int i = 0; i < count.Get; i++)
            {
                repository.Save(new ShoppingCart());
            }
            repository.All().Count.Should().Be(count.Get);
        }

        // P8 · ПРОСТО НЕ ПАДАЄ
        [Property(Arbitrary = new[] { typeof(ShopArbitraries) })]
        public void P8_NoException_saving_any_cart_never_throws(Product[] products, int quantity)
        {
            var service = new CartService(new InMemoryCartRepository());
            var cart = BuildCart(products, quantity);
            Action act = () => service.SaveCart(cart);
            act.Should().NotThrow();
        }

        private static ShoppingCart BuildCart(Product[] products, int quantity)
        {
            var cart = new ShoppingCart();
            foreach (var product in products)
            {
                cart.Add(product, quantity);
            }
            return cart;
        }
    }

}
