using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Northwind.OData.Client.Mvc.Models;
using System.Threading.Tasks;

namespace Northwind.OData.Client.Mvc.Controllers;

public class HomeController : Controller
{
    protected readonly IHttpClientFactory _httpClientFactory;
    protected readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger,
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string startsWith = "Cha")
    {
        try
        {
            HttpClient client = _httpClientFactory.CreateClient(name:"Northwind.OData");

            HttpRequestMessage request = new(
                method: HttpMethod.Get,
                requestUri: "catalog/products/?$filter=startswith(ProductName, " +
                            $"'{startsWith}')&$select=ProductId,ProductName,UnitPrice");

            HttpResponseMessage response = await client.SendAsync(request);

            response.EnsureSuccessStatusCode();

            ViewData["StartsWith"] = startsWith;
            ViewData["Products"] = (await response.Content.ReadFromJsonAsync<ODataProducts>())?.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching products");
        }
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
