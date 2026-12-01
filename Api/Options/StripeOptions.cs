using System.ComponentModel.DataAnnotations;

namespace Api.Options;

public class StripeOptions
{
    public const string SectionName = "Stripe";

    // Secret: comes from user-secrets locally, never from appsettings.json
    [Required]
    public string SecretKey { get; set; } = "";

    // Config, not secret: where Stripe sends the buyer after checkout. {ORDER_ID} is substituted
    [Required]
    public string SuccessUrl { get; set; } = "";

    [Required]
    public string CancelUrl { get; set; } = "";
}
