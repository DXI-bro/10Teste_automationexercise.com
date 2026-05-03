using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class CheckoutPage : BasePage
    {
        public CheckoutPage(IPage page) : base(page) { }

        private ILocator ProceedToCheckoutButton => _page.Locator(".check_out");
        public ILocator DeliveryAddressName => _page.Locator("#address_delivery .address_firstname");
        private ILocator CommentInput => _page.Locator("textarea[name='message']");
        private ILocator PlaceOrderButton => _page.Locator("a[href='/payment']");

        public async Task ClickProceedToCheckout() => await ProceedToCheckoutButton.ClickAsync();

        public async Task EnterCommentAndPlaceOrder(string comment)
        {
            await CommentInput.FillAsync(comment);
            await PlaceOrderButton.ClickAsync();
        }
    }
}