using System.ComponentModel.DataAnnotations;
using ArcGis.Billing.Api.Models;

namespace ArcGis.Billing.Api.Dtos;

public record InvoiceDraftDto(
    Guid? Id,
    [Required] Guid ClientId,
    [Required] string InvoiceNumber,
    DateOnly? IssuedOn,
    DateOnly? DueOn,
    InvoiceStatus Status,
    [Required] IReadOnlyList<InvoiceDraftDetailDto> Details);

public record InvoiceDraftDetailDto(
    Guid? Id,
    [Required] Guid ProductId,
    [Range(1, int.MaxValue)] int Quantity,
    [Range(0, double.MaxValue)] decimal? UnitPrice);
