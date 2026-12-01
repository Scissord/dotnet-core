using Api.Data;
using Api.Dtos;
using Api.Models;
using Api.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Api.Services;

public class OrderService(
    AppDbContext db,
    SessionService sessions,
    IOptions<StripeOptions> stripeOptions,
    ILogger<OrderService> logger) : IOrderService
{
    private readonly StripeOptions _stripe = stripeOptions.Value;

    public async Task<CreateOrderResponse?> CreateAsync(CreateOrderRequest request, CancellationToken ct)
    {
        var product = await db.Products.FindAsync([request.ProductId], ct);
        if (product is null) return null;

        // 1. Our record first, with the price snapshot. It needs an Id before Stripe is called,
        //    because that Id is what links the Stripe session back to this order.
        var order = new Order
        {
            ProductId = product.Id,
            Amount = product.Price,
            Currency = "usd",
            Status = OrderStatus.Pending,
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);

        // 2. Stripe Checkout Session
        var options = new SessionCreateOptions
        {
            Mode = "payment",
            // The webhook will find the order through these, not through StripeSessionId:
            // it can arrive before step 3 below has saved the session id (the stage 3 race).
            ClientReferenceId = order.Id.ToString(),
            Metadata = new Dictionary<string, string> { ["orderId"] = order.Id.ToString() },
            LineItems =
            [
                new SessionLineItemOptions
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = order.Currency,
                        UnitAmount = Money.ToMinorUnits(order.Amount),
                        ProductData = new SessionLineItemPriceDataProductDataOptions { Name = product.Name },
                    },
                },
            ],
            SuccessUrl = _stripe.SuccessUrl.Replace("{ORDER_ID}", order.Id.ToString()),
            CancelUrl = _stripe.CancelUrl.Replace("{ORDER_ID}", order.Id.ToString()),
        };

        // Same key for the same order: if this call is retried, Stripe returns
        // the session it already created instead of making a second one
        var requestOptions = new RequestOptions { IdempotencyKey = $"order-{order.Id}-checkout" };

        Session session;
        try
        {
            session = await sessions.CreateAsync(options, requestOptions, ct);
        }
        catch (StripeException ex)
        {
            logger.LogError(ex, "Stripe failed to create a checkout session for order {OrderId}", order.Id);
            // No session exists, so no money can ever be taken for this order
            order.Status = OrderStatus.Failed;
            await db.SaveChangesAsync(CancellationToken.None);
            throw;
        }

        // 3. Remember the session id. CancellationToken.None: the session already exists at Stripe,
        //    a client disconnect must not leave it unrecorded
        order.StripeSessionId = session.Id;
        await db.SaveChangesAsync(CancellationToken.None);

        return new CreateOrderResponse(OrderResponse.From(order), session.Url);
    }

    public async Task<Order?> GetByIdAsync(int id, CancellationToken ct) =>
        await db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id, ct);
}
