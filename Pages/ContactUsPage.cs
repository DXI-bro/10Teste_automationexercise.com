using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestProject1.Pages
{
    public class ContactUsPage : BasePage
    {
        public ContactUsPage(IPage page) : base(page) { }

        private ILocator NameInput => _page.Locator("data-qa=name");
        private ILocator EmailInput => _page.Locator("data-qa=email");
        private ILocator SubjectInput => _page.Locator("data-qa=subject");
        private ILocator MessageInput => _page.Locator("data-qa=message");
        private ILocator SubmitButton => _page.Locator("data-qa=submit-button");

        public ILocator SuccessMessage => _page.Locator(".status.alert.alert-success");

        public async Task FillAndSubmitContactForm(string name, string email, string subject, string message)
        {
            await NameInput.FillAsync(name);
            await EmailInput.FillAsync(email);
            await SubjectInput.FillAsync(subject);
            await MessageInput.FillAsync(message);

            _page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

            await SubmitButton.ClickAsync();
        }
    }
}