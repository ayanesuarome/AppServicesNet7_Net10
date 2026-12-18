using Microsoft.EntityFrameworkCore;
using Northwind.GraphQL;
using Packt.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNorthwindContext();
builder.Services.AddDbContextFactory<NorthwindContext>(lifetime: ServiceLifetime.Scoped);

builder.Services
    .AddGraphQLServer()
    .RegisterDbContextFactory<NorthwindContext>()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

var app = builder.Build();

app.MapGet("/", () => "Navigate to: https://localhost:5111/graphql");

app.MapGraphQL();

app.Run();
