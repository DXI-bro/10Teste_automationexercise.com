using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class ProductsPage : BasePage
    {
        public ProductsPage(IPage page) : base(page) { }

        public ILocator AllProductsTitle => _page.Locator("text=All Products");
        private ILocator FirstProductViewDetails => _page.Locator(".choose > ul > li > a").First;
        public ILocator ProductNameDetails => _page.Locator(".product-information h2");

        private ILocator SearchInput => _page.Locator("#search_product");
        private ILocator SearchButton => _page.Locator("#submit_search");
        public ILocator SearchedProductsTitle => _page.Locator("text=Searched Products");

        private ILocator FirstProductAddToCart => _page.Locator(".add-to-cart").First;
        private ILocator ContinueShoppingButton => _page.Locator("button:has-text('Continue Shopping')");
        private ILocator QuantityInput => _page.Locator("#quantity");
        private ILocator AddToCartFromDetailsButton => _page.Locator("button.cart");

        public async Task SearchForProduct(string productName)
        {
            await SearchInput.FillAsync(productName);
            await SearchButton.ClickAsync();
        }

        public async Task AddFirstProductToCart()
        {
            await FirstProductAddToCart.ClickAsync();
            await ContinueShoppingButton.ClickAsync();
        }

        public async Task ViewFirstProductDetails() => await FirstProductViewDetails.ClickAsync();

        public async Task SetQuantityAndAddToCart(string quantity)
        {
            await QuantityInput.FillAsync(quantity);
            await AddToCartFromDetailsButton.ClickAsync();
            await ContinueShoppingButton.ClickAsync();
        }
    }
}