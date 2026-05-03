using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class PaymentPage : BasePage
    {
        public PaymentPage(IPage page) : base(page) { }

        private ILocator NameOnCard => _page.Locator("data-qa=name-on-card");
        private ILocator CardNumber => _page.Locator("data-qa=card-number");
        private ILocator Cvc => _page.Locator("data-qa=cvc");
        private ILocator ExpiryMonth => _page.Locator("data-qa=expiry-month");
        private ILocator ExpiryYear => _page.Locator("data-qa=expiry-year");
        private ILocator PayButton => _page.Locator("data-qa=pay-button");

        public ILocator SuccessMessage => _page.Locator("data-qa=order-placed");

        public async Task FillPaymentAndSubmit(string name, string card, string cvc, string month, string year)
        {
            await NameOnCard.FillAsync(name);
            await CardNumber.FillAsync(card);
            await Cvc.FillAsync(cvc);
            await ExpiryMonth.FillAsync(month);
            await ExpiryYear.FillAsync(year);
            await PayButton.ClickAsync();
        }
    }
}