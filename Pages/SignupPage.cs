using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class SignupPage : BasePage
    {
        public SignupPage(IPage page) : base(page) { }

        private ILocator TitleMrRadio => _page.Locator("#id_gender1");
        private ILocator PasswordInput => _page.Locator("data-qa=password");
        private ILocator DaySelect => _page.Locator("data-qa=days");
        private ILocator MonthSelect => _page.Locator("data-qa=months");
        private ILocator YearSelect => _page.Locator("data-qa=years");
        private ILocator NewsletterCheckbox => _page.Locator("#newsletter");
        private ILocator SpecialOffersCheckbox => _page.Locator("#optin");

        private ILocator FirstNameInput => _page.Locator("data-qa=first_name");
        private ILocator LastNameInput => _page.Locator("data-qa=last_name");
        private ILocator CompanyInput => _page.Locator("data-qa=company");
        private ILocator AddressInput => _page.Locator("data-qa=address");
        private ILocator CountrySelect => _page.Locator("data-qa=country");
        private ILocator StateInput => _page.Locator("data-qa=state");
        private ILocator CityInput => _page.Locator("data-qa=city");
        private ILocator ZipcodeInput => _page.Locator("data-qa=zipcode");
        private ILocator MobileNumberInput => _page.Locator("data-qa=mobile_number");

        private ILocator CreateAccountButton => _page.Locator("data-qa=create-account");

        public ILocator AccountCreatedMessage => _page.Locator("data-qa=account-created");

        public async Task FillFullRegistrationForm(string password, string firstName, string lastName, string address, string state, string city, string zipcode, string mobile)
        {
            await TitleMrRadio.CheckAsync();
            await PasswordInput.FillAsync(password);

            await DaySelect.SelectOptionAsync(new[] { "10" });
            await MonthSelect.SelectOptionAsync(new[] { "5" });
            await YearSelect.SelectOptionAsync(new[] { "1990" });

            await NewsletterCheckbox.CheckAsync();
            await SpecialOffersCheckbox.CheckAsync();

            await FirstNameInput.FillAsync(firstName);
            await LastNameInput.FillAsync(lastName);
            await CompanyInput.FillAsync("Tech Corp");
            await AddressInput.FillAsync(address);
            await CountrySelect.SelectOptionAsync(new[] { "United States" });
            await StateInput.FillAsync(state);
            await CityInput.FillAsync(city);
            await ZipcodeInput.FillAsync(zipcode);
            await MobileNumberInput.FillAsync(mobile);

            await CreateAccountButton.ClickAsync();
        }
    }
}