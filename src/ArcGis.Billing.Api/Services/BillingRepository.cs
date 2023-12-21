using System.Collections.Concurrent;
using ArcGis.Billing.Api.Models;

namespace ArcGis.Billing.Api.Services;

public class BillingRepository
{
    private readonly ConcurrentDictionary<Guid, Client> _clients = new();
    private readonly ConcurrentDictionary<Guid, Product> _products = new();
    private readonly ConcurrentDictionary<Guid, Invoice> _invoices = new();

    public BillingRepository()
    {
        Seed();
    }

    public IEnumerable<Client> GetClients() => _clients.Values.OrderBy(c => c.Name);

    public Client? GetClient(Guid id) => _clients.TryGetValue(id, out var client) ? client : null;

    public Client UpsertClient(Client client)
    {
        _clients[client.Id] = client;
        return client;
    }

    public bool DeleteClient(Guid id) => _clients.TryRemove(id, out _);

    public IEnumerable<Product> GetProducts() => _products.Values.OrderBy(p => p.Name);

    public Product? GetProduct(Guid id) => _products.TryGetValue(id, out var product) ? product : null;

    public Product UpsertProduct(Product product)
    {
        _products[product.Id] = product;
        return product;
    }

    public bool DeleteProduct(Guid id) => _products.TryRemove(id, out _);

    public IEnumerable<Invoice> GetInvoices() => _invoices.Values.OrderByDescending(i => i.IssuedOn);

    public Invoice? GetInvoice(Guid id) => _invoices.TryGetValue(id, out var invoice) ? invoice : null;

    public Invoice UpsertInvoice(Invoice invoice)
    {
        _invoices[invoice.Id] = invoice;
        return invoice;
    }

    public bool DeleteInvoice(Guid id) => _invoices.TryRemove(id, out _);

    private void Seed()
    {
        var client = new Client(
            Id: Guid.NewGuid(),
            Reference: "CLI-0001",
            Name: "Arc Logistics",
            Email: "ops@arc-logistics.io",
            Phone: "+33 1 83 75 00 00",
            Address: "5 Rue de la Cartographie, Paris");
        _clients[client.Id] = client;

        var productA = new Product(Guid.NewGuid(), "SKU-1000", "Capteur Température", 89.90m, 0.350);
        var productB = new Product(Guid.NewGuid(), "SKU-1001", "Palette intelligente", 299.00m, 10.000);
        _products[productA.Id] = productA;
        _products[productB.Id] = productB;

        var invoiceId = Guid.NewGuid();
        var detailA = new InvoiceDetail(Guid.NewGuid(), invoiceId, productA.Id, 10, productA.UnitPrice);
        var detailB = new InvoiceDetail(Guid.NewGuid(), invoiceId, productB.Id, 2, productB.UnitPrice);
        var invoice = new Invoice(
            invoiceId,
            client.Id,
            "INV-2024-0001",
            DateOnly.FromDateTime(DateTime.Today.AddDays(-3)),
            DateOnly.FromDateTime(DateTime.Today.AddDays(27)),
            InvoiceStatus.Sent,
            new[] { detailA, detailB });
        _invoices[invoice.Id] = invoice;
    }
}
