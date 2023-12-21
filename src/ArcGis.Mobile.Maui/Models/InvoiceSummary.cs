namespace ArcGis.Mobile.Maui.Models;

public record InvoiceSummary(string InvoiceNumber, string ClientReference, decimal Total, string Status, DateOnly DueOn);
