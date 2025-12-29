
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace herokuapp.Tests;

public class UnitTest1 : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly string _baseUrl = "https://the-internet.herokuapp.com/";

    public UnitTest1()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");

        _driver = new ChromeDriver(options);

        // Implicit Wait for stability
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
    }

    // 1. Checkboxes
    [Fact]
    public void Test_Checkboxes()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/checkboxes");

        var checkbox1 = _driver.FindElement(By.XPath("//form[@id='checkboxes']/input[1]"));

        if (!checkbox1.Selected)
        {
            checkbox1.Click();
        }

        Assert.True(checkbox1.Selected, "Перший чекбокс має бути вибраний");
    }

    // 2. Add/Remove Elements
    [Fact]
    public void Test_AddRemoveElements()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/add_remove_elements/");

        var addButton = _driver.FindElement(By.XPath("//button[text()='Add Element']"));
        addButton.Click();

        var deleteButton = _driver.FindElement(By.ClassName("added-manually"));
        Assert.True(deleteButton.Displayed);
        deleteButton.Click();

        var deleteButtons = _driver.FindElements(By.ClassName("added-manually"));
        Assert.Empty(deleteButtons);
    }

    // 3. Dropdown
    [Fact]
    public void Test_Dropdown()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/dropdown");

        var dropdownElement = _driver.FindElement(By.Id("dropdown"));
        var selectElement = new SelectElement(dropdownElement);

        selectElement.SelectByValue("2");

        var selectedOption = selectElement.SelectedOption;
        Assert.Equal("Option 2", selectedOption.Text);
    }

    // 4. Inputs
    [Fact]
    public void Test_Inputs()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/inputs");

        var inputField = _driver.FindElement(By.TagName("input"));
        inputField.SendKeys("12345");

        string value = inputField.GetAttribute("value") ?? string.Empty;
        Assert.Equal("12345", value);
    }

    // 5. Status Codes
    [Fact]
    public void Test_StatusCodes()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/status_codes");
        _driver.FindElement(By.LinkText("200")).Click();

        var content = _driver.FindElement(By.TagName("p")).Text;
        Assert.Contains("This page returned a 200 status code", content);
    }

    // 6. Nested Frames
    [Fact]
    public void Test_NestedFrames()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/nested_frames");

        _driver.SwitchTo().Frame("frame-top");
        _driver.SwitchTo().Frame("frame-left");

        var bodyText = _driver.FindElement(By.TagName("body")).Text;
        Assert.Contains("LEFT", bodyText);

        _driver.SwitchTo().DefaultContent();
    }

    // 7. Form Authentication
    [Fact]
    public void Test_FormAuthentication()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/login");

        _driver.FindElement(By.Id("username")).SendKeys("tomsmith");
        _driver.FindElement(By.Id("password")).SendKeys("SuperSecretPassword!");
        _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

        var flashMessage = _driver.FindElement(By.Id("flash")).Text;
        Assert.Contains("You logged into a secure area", flashMessage);
    }

    // 8. Dynamic Content
    [Fact]
    public void Test_DynamicContent()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/dynamic_content");

        var contentLocator = By.CssSelector("#content .row:nth-child(1) .large-10");
        string textBefore = _driver.FindElement(contentLocator).Text;

        _driver.Navigate().Refresh();
        string textAfter = _driver.FindElement(contentLocator).Text;

        Assert.False(string.IsNullOrEmpty(textAfter));
    }

    // 9. Disappearing Elements
    [Fact]
    public void Test_DisappearingElements()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/disappearing_elements");

        var homeButton = _driver.FindElements(By.LinkText("Home"));
        Assert.NotEmpty(homeButton);

        var menuItems = _driver.FindElements(By.TagName("li"));
        Assert.True(menuItems.Count > 0);
    }

    // 10. Hover
    [Fact]
    public void Test_Hover()
    {
        _driver.Navigate().GoToUrl($"{_baseUrl}/hovers");

        var firstAvatar = _driver.FindElement(By.XPath("(//div[@class='figure'])[1]"));

        Actions action = new Actions(_driver);
        action.MoveToElement(firstAvatar).Perform();

        var caption = _driver.FindElement(By.XPath("(//div[@class='figcaption'])[1]/h5"));

        Assert.True(caption.Displayed);
        Assert.Equal("name: user1", caption.Text);
    }

    // Clean up
    public void Dispose()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
