using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class CartPage : BasePage
    {
        public CartPage(IPage page) : base(page) { }

        public ILocator CartRows => _page.Locator("#cart_info_table tbody tr");
        public ILocator FirstProductQuantity => _page.Locator(".cart_quantity button").First;

        public async Task NavigateToCart()
        {
            await _page.GotoAsync("https://automationexercise.com/view_cart");
        }
    }
}