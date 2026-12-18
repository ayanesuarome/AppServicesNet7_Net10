using Microsoft.Extensions.DependencyInjection; // ServiceCollection
using Northwind.GraphQL.Client.Console; // INorthwindClient
using StrawberryShake; // EnsureNoErrors extension method

ServiceCollection serviceCollection = new();
serviceCollection
    .AddNorthwindClient()
    .ConfigureHttpClient(client => client.BaseAddress = new Uri("https://localhost:5111/graphql"));

IServiceProvider services = serviceCollection.BuildServiceProvider();

INorthwindClient client = services.GetRequiredService<INorthwindClient>();

IOperationResult<ISeafoodProductsResult> result = await client.SeafoodProducts.ExecuteAsync();

result.EnsureNoErrors();

if (result.Data is null)
{
    Console.WriteLine("No data!");
    return;
}

foreach (ISeafoodProducts_ProductsInCategory product in result.Data.ProductsInCategory)
{
    Console.WriteLine("{0}: {1}",
        product.ProductId,
        product.ProductName);
}