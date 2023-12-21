using System.ComponentModel.DataAnnotations;
using ArcGis.Billing.Api.Models;

namespace ArcGis.Billing.Api.Dtos;

public record DeliveryStopDto(
    [Required] string Name,
    [Required] GeoCoordinate Location,
    decimal? PayloadKg,
    Guid? InvoiceId);
