using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IPage page) : base(page) { }

        private ILocator LoginEmailInput => _page.Locator("data-qa=login-email");
        private ILocator LoginPasswordInput => _page.Locator("data-qa=login-password");
        private ILocator LoginButton => _page.Locator("data-qa=login-button");
        private ILocator LoginErrorMessage => _page.Locator("p[style*='color: red']");

        private ILocator SignupNameInput => _page.Locator("data-qa=signup-name");
        private ILocator SignupEmailInput => _page.Locator("data-qa=signup-email");
        private ILocator SignupButton => _page.Locator("data-qa=signup-button");

        public async Task Login(string email, string password)
        {
            await LoginEmailInput.FillAsync(email);
            await LoginPasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task StartSignup(string name, string email)
        {
            await SignupNameInput.FillAsync(name);
            await SignupEmailInput.FillAsync(email);
            await SignupButton.ClickAsync();
        }
    }
}