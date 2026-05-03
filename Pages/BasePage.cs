using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class BasePage
    {
        protected readonly IPage _page;

        public BasePage(IPage page)
        {
            _page = page;
        }

        public async Task HandleConsentOverlay()
        {
            var consentButton = _page.Locator("button.fc-cta-consent");
            if (await consentButton.IsVisibleAsync(new() { Timeout = 3000 }))
            {
                await consentButton.ClickAsync();
            }
        }
    }
}