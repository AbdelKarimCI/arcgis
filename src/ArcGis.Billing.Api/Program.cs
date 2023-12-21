using ArcGis.Billing.Api.Dtos;
using ArcGis.Billing.Api.Hubs;
using ArcGis.Billing.Api.Models;
using ArcGis.Billing.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithOrigins("http://localhost:5173", "https://localhost:5173", "https://localhost:5001"));
});
builder.Services.AddSingleton<BillingRepository>();
builder.Services.AddHttpClient<LogisticsService>();
builder.Services.AddSignalR();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();

MapBillingEndpoints(app);
MapProductEndpoints(app);
MapInvoiceEndpoints(app);
MapLogisticsEndpoints(app);

app.MapHub<VehicleHub>("/hubs/vehicles");

app.Run();

static void MapBillingEndpoints(WebApplication app)
{
    var group = app.MapGroup("/api/clients").WithTags("Clients");

    group.MapGet("/", (BillingRepository repository) =>
    {
        return Results.Ok(repository.GetClients());
    });

    group.MapGet("/{id:guid}", (BillingRepository repository, Guid id) =>
    {
        var client = repository.GetClient(id);
        return client is null ? Results.NotFound() : Results.Ok(client);
    });

    group.MapPost("/", (BillingRepository repository, Client client) =>
    {
        var entity = client with { Id = client.Id == Guid.Empty ? Guid.NewGuid() : client.Id };
        repository.UpsertClient(entity);
        return Results.Created($"/api/clients/{entity.Id}", entity);
    });

    group.MapPut("/{id:guid}", (BillingRepository repository, Guid id, Client client) =>
    {
        if (repository.GetClient(id) is null)
        {
            return Results.NotFound();
        }

        var entity = client with { Id = id };
        repository.UpsertClient(entity);
        return Results.Ok(entity);
    });

    group.MapDelete("/{id:guid}", (BillingRepository repository, Guid id) =>
    {
        return repository.DeleteClient(id) ? Results.NoContent() : Results.NotFound();
    });
}

static void MapProductEndpoints(WebApplication app)
{
    var group = app.MapGroup("/api/products").WithTags("Produits");

    group.MapGet("/", (BillingRepository repository) => Results.Ok(repository.GetProducts()));

    group.MapPost("/", (BillingRepository repository, Product product) =>
    {
        var entity = product with { Id = product.Id == Guid.Empty ? Guid.NewGuid() : product.Id };
        repository.UpsertProduct(entity);
        return Results.Created($"/api/products/{entity.Id}", entity);
    });

    group.MapPut("/{id:guid}", (BillingRepository repository, Guid id, Product product) =>
    {
        if (repository.GetProduct(id) is null)
        {
            return Results.NotFound();
        }

        var entity = product with { Id = id };
        repository.UpsertProduct(entity);
        return Results.Ok(entity);
    });

    group.MapDelete("/{id:guid}", (BillingRepository repository, Guid id) =>
    {
        return repository.DeleteProduct(id) ? Results.NoContent() : Results.NotFound();
    });
}

static void MapInvoiceEndpoints(WebApplication app)
{
    var group = app.MapGroup("/api/invoices").WithTags("Factures");

    group.MapGet("/", (BillingRepository repository) => Results.Ok(repository.GetInvoices()));

    group.MapGet("/{id:guid}", (BillingRepository repository, Guid id) =>
    {
        var invoice = repository.GetInvoice(id);
        return invoice is null ? Results.NotFound() : Results.Ok(invoice);
    });

    group.MapPost("/", (BillingRepository repository, InvoiceDraftDto draft) =>
    {
        var invoice = ToInvoice(draft);
        repository.UpsertInvoice(invoice);
        return Results.Created($"/api/invoices/{invoice.Id}", invoice);
    });

    group.MapPut("/{id:guid}", (BillingRepository repository, Guid id, InvoiceDraftDto draft) =>
    {
        if (repository.GetInvoice(id) is null)
        {
            return Results.NotFound();
        }

        var invoice = ToInvoice(draft with { Id = id });
        repository.UpsertInvoice(invoice);
        return Results.Ok(invoice);
    });

    group.MapDelete("/{id:guid}", (BillingRepository repository, Guid id) =>
    {
        return repository.DeleteInvoice(id) ? Results.NoContent() : Results.NotFound();
    });
}

static void MapLogisticsEndpoints(WebApplication app)
{
    var group = app.MapGroup("/api/logistics").WithTags("Logistique");

    group.MapPost("/optimized-route", async (OptimizeRouteRequest request, LogisticsService logistics, CancellationToken cancellationToken) =>
    {
        var result = await logistics.OptimizeRouteAsync(request, cancellationToken);
        return Results.Ok(result);
    });

    group.MapGet("/vehicle-stream/{vehicleId:guid}", (Guid vehicleId, LogisticsService logistics, CancellationToken cancellationToken) =>
    {
        var depot = new GeoCoordinate(48.8566, 2.3522);
        var destination = new GeoCoordinate(48.8606, 2.3376);
        return logistics.StreamVehiclePingsAsync(vehicleId, depot, destination, cancellationToken);
    }).Produces<IAsyncEnumerable<VehiclePing>>();
}

static Invoice ToInvoice(InvoiceDraftDto draft)
{
    var invoiceId = draft.Id ?? Guid.NewGuid();
    var issuedOn = draft.IssuedOn ?? DateOnly.FromDateTime(DateTime.Today);
    var dueOn = draft.DueOn ?? DateOnly.FromDateTime(DateTime.Today.AddDays(30));

    var details = draft.Details.Select(detail =>
        new InvoiceDetail(
            detail.Id ?? Guid.NewGuid(),
            invoiceId,
            detail.ProductId,
            detail.Quantity,
            detail.UnitPrice ?? 0m)).ToList();

    return new Invoice(
        invoiceId,
        draft.ClientId,
        draft.InvoiceNumber,
        issuedOn,
        dueOn,
        draft.Status,
        details);
}
