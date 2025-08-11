namespace nShop.IntegrationTests;

public partial class IntegrationTest
{
	[Fact]
	public async Task Get_WebShop_Shop_Root_Returns_Ok_Status_Code()
	{
		// Arrange

		// Act
		var httpClient = App.CreateHttpClient("webshop-shop");
		var response = await httpClient.GetAsync("/");

		// Assert
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}
}
