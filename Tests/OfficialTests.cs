using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using TestProject1.Pages;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace TestProject1.Tests
{
    public class OfficialTests : PageTest
    {
        private HomePage _homePage;
        private LoginPage _loginPage;
        private SignupPage _signupPage;
        private ContactUsPage _contactUsPage;
        private ProductsPage _productsPage;
        private CartPage _cartPage;
        private CheckoutPage _checkoutPage;
        private PaymentPage _paymentPage;

        [SetUp]
        public async Task Setup()
        {
            _homePage = new HomePage(Page);
            _loginPage = new LoginPage(Page);
            _signupPage = new SignupPage(Page); 
            _contactUsPage = new ContactUsPage(Page);
            _productsPage = new ProductsPage(Page);
            _cartPage = new CartPage(Page);
            _checkoutPage = new CheckoutPage(Page);
            _paymentPage = new PaymentPage(Page);
            await _homePage.NavigateTo();
        }

        [Test]
        public async Task TC2_LoginUserWithCorrectEmailAndPassword()
        {
            await _homePage.ClickSignupLogin();
            await _loginPage.Login("contact@test.com", "parola123");

            Assert.IsTrue(await _homePage.IsUserLoggedIn(), "Utilizatorul ar trebui să fie logat!");
        }

        [Test]
        public async Task TC4_LogoutUser()
        {
            await _homePage.ClickSignupLogin();
            await _loginPage.Login("contact@test.com", "parola123");
            await _homePage.ClickLogout();
            await Expect(Page).ToHaveURLAsync(new Regex(".*login"));
        }
        [Test]
        public async Task TC1_RegisterUser()
        {
            string uniqueEmail = $"specialist{System.DateTime.Now.Ticks}@test.com";

            await _homePage.ClickSignupLogin();
            await _loginPage.StartSignup("QA Specialist", uniqueEmail);
            await _signupPage.FillFullRegistrationForm(
                password: "SuperSecretPassword123!",
                firstName: "QA",
                lastName: "Specialist",
                address: "Strada Automatizării nr. 1",
                state: "California",
                city: "San Francisco",
                zipcode: "90210",
                mobile: "0712345678"
            );
            await Expect(_signupPage.AccountCreatedMessage).ToBeVisibleAsync();
        }
        [Test]
        public async Task TC6_ContactUsForm()
        {
            await _homePage.ClickContactUs();

            await _contactUsPage.FillAndSubmitContactForm(
                "Inginer QA",
                "qa@specialist.com",
                "Găsit un Bug",
                "Aici este descrierea bug-ului. Vă rog rezolvați."
            );

            await Expect(_contactUsPage.SuccessMessage)
                .ToHaveTextAsync("Success! Your details have been submitted successfully.");
        }

        [Test]
        public async Task TC8_VerifyAllProductsAndProductDetailPage()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await Expect(_productsPage.AllProductsTitle).ToBeVisibleAsync();
            await _productsPage.ViewFirstProductDetails();
            await Expect(_productsPage.ProductNameDetails).ToBeVisibleAsync();
        }
        [Test]
        public async Task TC9_SearchProduct()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await _productsPage.SearchForProduct("Dress");
            await Expect(_productsPage.SearchedProductsTitle).ToBeVisibleAsync();
        }

        [Test]
        public async Task TC12_AddProductsInCart()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await _productsPage.AddFirstProductToCart();
            await _cartPage.NavigateToCart();
            await Expect(_cartPage.CartRows).ToHaveCountAsync(1);
        }

        [Test]
        public async Task TC13_VerifyProductQuantityInCart()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await _productsPage.ViewFirstProductDetails();
            await _productsPage.SetQuantityAndAddToCart("4");
            await _cartPage.NavigateToCart();
            await Expect(_cartPage.FirstProductQuantity).ToHaveTextAsync("4");
        }
        [Test]
        public async Task TC23_VerifyAddressDetailsInCheckout()
        {
            string uniqueEmail = $"user{System.DateTime.Now.Ticks}@test.com";
            await _homePage.ClickSignupLogin();
            await _loginPage.StartSignup("Ion Popescu", uniqueEmail);
            await _signupPage.FillFullRegistrationForm("Parola123!", "Ion", "Popescu", "Str. Test nr 1", "Bucuresti", "Sector 1", "010101", "0700000000");
            await Page.GotoAsync("https://automationexercise.com/products");
            await _productsPage.AddFirstProductToCart();
            await _cartPage.NavigateToCart();
            await _checkoutPage.ClickProceedToCheckout();
            await Expect(_checkoutPage.DeliveryAddressName).ToContainTextAsync("Ion Popescu");
        }

        [Test]
        public async Task TC15_PlaceOrder_RegisterBeforeCheckout()
        {
            string uniqueEmail = $"buyer{System.DateTime.Now.Ticks}@test.com";
            await _homePage.ClickSignupLogin();
            await _loginPage.StartSignup("Maria Pop", uniqueEmail);
            await _signupPage.FillFullRegistrationForm("Parola123!", "Maria", "Pop", "Adresa 2", "Cluj", "Cluj", "400000", "0722222222");
            await Page.GotoAsync("https://automationexercise.com/products");
            await _productsPage.AddFirstProductToCart();
            await _cartPage.NavigateToCart()
            await _checkoutPage.ClickProceedToCheckout();
            await _checkoutPage.EnterCommentAndPlaceOrder("Vă rog să livrați dimineața.");
            await _paymentPage.FillPaymentAndSubmit("Maria Pop", "4111111111111111", "123", "12", "2026");
            await Expect(_paymentPage.SuccessMessage).ToBeVisibleAsync();
        }

    }
}