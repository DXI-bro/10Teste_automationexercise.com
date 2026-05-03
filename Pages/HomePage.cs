using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IPage page) : base(page) { }

        private ILocator SignupLoginButton => _page.Locator("a[href='/login']");
        private ILocator LogoutButton => _page.Locator("a[href='/logout']");
        private ILocator ContactUsButton => _page.Locator("a[href='/contact_us']");
        private ILocator LoggedInAsText => _page.Locator("text=Logged in as");

        public async Task NavigateTo()
        {
            await _page.GotoAsync("https://automationexercise.com/");
            await HandleConsentOverlay(); 
        }

        public async Task ClickSignupLogin() => await SignupLoginButton.ClickAsync();
        public async Task ClickLogout() => await LogoutButton.ClickAsync();
        public async Task ClickContactUs() => await ContactUsButton.ClickAsync();

        public async Task<bool> IsUserLoggedIn() => await LoggedInAsText.IsVisibleAsync();
    }
}