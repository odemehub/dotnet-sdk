using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Odemehub.Requests;
using Odemehub.Responses;

namespace Odemehub;

/// <summary>
/// The gateway, as the merchant's application talks to it. Every request
/// leaves signed with the team's secret and every answer is checked against
/// it, so both sides can tell the other is really who it says it is.
/// </summary>
/// <remarks>
/// There is one method per endpoint, named after it: <c>create-order</c> is
/// <c>CreateOrderAsync</c>, and takes a <c>Requests.CreateOrder</c>.
///
/// A client holds no state beyond its options, so one can be shared across
/// the application for its whole life, e.g. registered as a singleton.
/// </remarks>
public sealed class Client
{
    private readonly Transport _transport;

    /// <param name="options">The address and the credentials.</param>
    /// <param name="http">
    /// The HTTP client the requests go through, for a merchant that already
    /// configures one (IHttpClientFactory, a proxy). Left out, one shared
    /// client is used.
    /// </param>
    public Client(Options options, HttpClient? http = null)
    {
        _transport = new Transport(options.BaseUrl, options.Path, options.ApiKey, options.ApiSecret, options.Timeout, http);
    }

    /// <summary>
    /// Start a payment the customer confirms with their bank. A successful
    /// answer is not a settled payment: the customer is still to be sent to
    /// the address it comes back with, and <see cref="RetrievePaymentsAsync"/>
    /// says what became of it once they are back.
    /// </summary>
    public async Task<Responses.SecurePayment> SecurePaymentAsync(Requests.SecurePayment payment, CancellationToken cancellationToken = default)
    {
        return new Responses.SecurePayment(await SendAsync(payment, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Charge a payment straight to the card. A successful answer is a
    /// settled payment.
    /// </summary>
    public async Task<Responses.RegularPayment> RegularPaymentAsync(Requests.RegularPayment payment, CancellationToken cancellationToken = default)
    {
        return new Responses.RegularPayment(await SendAsync(payment, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Give money back out of a payment the provider has settled, whole or in
    /// part. A refund that names no amount gives back everything the payment
    /// has left in it.
    /// </summary>
    public async Task<GiveBack> RefundPaymentAsync(RefundPayment refund, CancellationToken cancellationToken = default)
    {
        return new GiveBack(await SendAsync(refund, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Take back the whole of a payment the provider has not settled yet.
    /// Anything less than the whole of it goes back as a refund instead.
    /// </summary>
    public async Task<GiveBack> CancelPaymentAsync(CancelPayment cancel, CancellationToken cancellationToken = default)
    {
        return new GiveBack(await SendAsync(cancel, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Payments as they stand — by token, every attempt under one of the
    /// merchant's own references, or the ones made between two days; the
    /// refused ones included, oldest first.
    /// </summary>
    public async Task<PaymentList> RetrievePaymentsAsync(RetrievePayments payments, CancellationToken cancellationToken = default)
    {
        return new PaymentList(await SendAsync(payments, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Ask what is known about a card from the head of its number, and how an
    /// amount may be paid off on it. Nothing is charged and nothing is written
    /// down.
    /// </summary>
    public async Task<Bin> RetrieveBinAsync(RetrieveBin retrieveBin, CancellationToken cancellationToken = default)
    {
        return new Bin(await SendAsync(retrieveBin, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Open an order to be paid on the gateway's own page: a new one under a
    /// new token on every call, even under a reference already sent. Nothing
    /// is charged here; the customer is sent to the address that comes back
    /// and pays there.
    /// </summary>
    public async Task<OrderDetails> CreateOrderAsync(CreateOrder order, CancellationToken cancellationToken = default)
    {
        return new OrderDetails(await SendAsync(order, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Orders as they stand, each with its customer.
    /// </summary>
    public async Task<OrderList> RetrieveOrdersAsync(RetrieveOrders orders, CancellationToken cancellationToken = default)
    {
        return new OrderList(await SendAsync(orders, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Change an open order. Only what is sent is written.
    /// </summary>
    public async Task<OrderDetails> UpdateOrderAsync(UpdateOrder order, CancellationToken cancellationToken = default)
    {
        return new OrderDetails(await SendAsync(order, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Open a payment link: a new one under a new token on every call, even
    /// under a reference already sent. The address that comes back is the
    /// link itself.
    /// </summary>
    public async Task<PaymentLinkDetails> CreatePaymentLinkAsync(CreatePaymentLink link, CancellationToken cancellationToken = default)
    {
        return new PaymentLinkDetails(await SendAsync(link, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Payment links as they stand, each with the latest fifty payment attempts
    /// made on it and how many there have been in all.
    /// </summary>
    public async Task<PaymentLinkList> RetrievePaymentLinksAsync(RetrievePaymentLinks links, CancellationToken cancellationToken = default)
    {
        return new PaymentLinkList(await SendAsync(links, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Change a payment link: its lines or the amounts the payer may pick, its
    /// money, its last day, whether it takes payments. Only what is sent is
    /// written.
    /// </summary>
    public async Task<PaymentLinkDetails> UpdatePaymentLinkAsync(UpdatePaymentLink link, CancellationToken cancellationToken = default)
    {
        return new PaymentLinkDetails(await SendAsync(link, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// The payments made at the team's links as they stand — what was paid,
    /// at which link, by whom, and the payment that paid it once it went
    /// through. They are opened by the payers, so they are only asked after.
    /// </summary>
    public async Task<LinkPaymentList> RetrieveLinkPaymentsAsync(RetrieveLinkPayments linkPayments, CancellationToken cancellationToken = default)
    {
        return new LinkPaymentList(await SendAsync(linkPayments, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Open a subscription, its first renewal to be paid on the gateway's own
    /// page and the rest taken from the card kept then: a new one under a new
    /// token on every call, even under a reference already sent.
    /// </summary>
    public async Task<SubscriptionDetails> CreateSubscriptionAsync(CreateSubscription subscription, CancellationToken cancellationToken = default)
    {
        return new SubscriptionDetails(await SendAsync(subscription, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Subscriptions as they stand, each with its customer and the renewal it
    /// is on.
    /// </summary>
    public async Task<SubscriptionList> RetrieveSubscriptionsAsync(RetrieveSubscriptions subscriptions, CancellationToken cancellationToken = default)
    {
        return new SubscriptionList(await SendAsync(subscriptions, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Change a subscription, or call it off with the status <c>cancelled</c>.
    /// Only what is sent is written. Nothing is given back on a cancellation:
    /// the customer is served to the end of what they paid for, and nothing
    /// is charged after that.
    /// </summary>
    public async Task<SubscriptionDetails> UpdateSubscriptionAsync(UpdateSubscription subscription, CancellationToken cancellationToken = default)
    {
        return new SubscriptionDetails(await SendAsync(subscription, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Keep a card for a customer without making a payment on it.
    /// </summary>
    public async Task<SavedCardDetails> CreateSavedCardAsync(CreateSavedCard savedCard, CancellationToken cancellationToken = default)
    {
        return new SavedCardDetails(await SendAsync(savedCard, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Kept cards — by token, every card of a customer by their reference, or
    /// the ones kept between two days — each with its customer, the default
    /// first.
    /// </summary>
    public async Task<SavedCardList> RetrieveSavedCardsAsync(RetrieveSavedCards savedCards, CancellationToken cancellationToken = default)
    {
        return new SavedCardList(await SendAsync(savedCards, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Make one of a customer's kept cards the one they pay with unless they
    /// say otherwise.
    /// </summary>
    public async Task<SavedCardDetails> UpdateSavedCardAsync(UpdateSavedCard savedCard, CancellationToken cancellationToken = default)
    {
        return new SavedCardDetails(await SendAsync(savedCard, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Let go of a kept card, at the provider and here.
    /// </summary>
    public async Task<DeletedSavedCard> DeleteSavedCardAsync(DeleteSavedCard savedCard, CancellationToken cancellationToken = default)
    {
        return new DeletedSavedCard(await SendAsync(savedCard, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// The banks whose accounts may be added, each with the credentials it
    /// asks for.
    /// </summary>
    public async Task<BankList> RetrieveBanksAsync(RetrieveBanks banks, CancellationToken cancellationToken = default)
    {
        return new BankList(await SendAsync(banks, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Add a bank account whose movements are to be read. The bank is asked
    /// first: an account it turns the credentials down for is not added, and
    /// the answer says why rather than throwing.
    /// </summary>
    public async Task<BankAccountDetails> CreateBankAccountAsync(CreateBankAccount bankAccount, CancellationToken cancellationToken = default)
    {
        return new BankAccountDetails(await SendAsync(bankAccount, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Bank accounts — by token, or every one of the team's — oldest first.
    /// </summary>
    public async Task<BankAccountList> RetrieveBankAccountsAsync(RetrieveBankAccounts bankAccounts, CancellationToken cancellationToken = default)
    {
        return new BankAccountList(await SendAsync(bankAccounts, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Rename a bank account or replace its credentials. Only what is sent is
    /// written; new credentials are kept only if the bank lets them read the
    /// account.
    /// </summary>
    public async Task<BankAccountDetails> UpdateBankAccountAsync(UpdateBankAccount bankAccount, CancellationToken cancellationToken = default)
    {
        return new BankAccountDetails(await SendAsync(bankAccount, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Remove a bank account and every movement read off it.
    /// </summary>
    public async Task<DeletedBankAccount> DeleteBankAccountAsync(DeleteBankAccount bankAccount, CancellationToken cancellationToken = default)
    {
        return new DeletedBankAccount(await SendAsync(bankAccount, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// The movements on bank accounts named by their tokens, booked between
    /// two days, a page at a time, oldest first. They are read from what the
    /// gateway keeps, which it reads from the bank within the hour.
    /// </summary>
    public async Task<BankTransactionList> RetrieveBankTransactionsAsync(RetrieveBankTransactions bankTransactions, CancellationToken cancellationToken = default)
    {
        return new BankTransactionList(await SendAsync(bankTransactions, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Send a sale to one of the team's POS devices under the merchant's own
    /// reference. The answer comes at once, the sale queued; the device waits
    /// up to a minute for the card, and <see cref="RetrievePOSSalesAsync"/>
    /// says what became of it. The same reference sent again never charges
    /// twice.
    /// </summary>
    public async Task<POSSaleDetails> CreatePOSSaleAsync(CreatePOSSale posSale, CancellationToken cancellationToken = default)
    {
        return new POSSaleDetails(await SendAsync(posSale, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// POS sales as they stand — by token, under one of the merchant's own
    /// references, or the ones made between two days; Shopify POS sales
    /// included, oldest first.
    /// </summary>
    public async Task<POSSaleList> RetrievePOSSalesAsync(RetrievePOSSales posSales, CancellationToken cancellationToken = default)
    {
        return new POSSaleList(await SendAsync(posSales, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Give up on a sale sent through the gateway that failed. A device that
    /// refuses the step is not thrown for: the answer says why and the sale
    /// stays as it was. A split sale gives its cards back one call at a time.
    /// </summary>
    public async Task<POSSaleDetails> CancelPOSSaleAsync(CancelPOSSale posSale, CancellationToken cancellationToken = default)
    {
        return new POSSaleDetails(await SendAsync(posSale, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// The providers a payment account may be added for, each with the
    /// settings it asks for. Open only to a team a partner opened.
    /// </summary>
    public async Task<ProviderList> RetrieveProvidersAsync(RetrieveProviders? providers = null, CancellationToken cancellationToken = default)
    {
        return new ProviderList(await SendAsync(providers ?? new RetrieveProviders(), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Add a payment account. Whether the provider takes its settings is not
    /// asked here. Open only to a team a partner opened.
    /// </summary>
    public async Task<PaymentProviderDetails> CreatePaymentProviderAsync(CreatePaymentProvider paymentProvider, CancellationToken cancellationToken = default)
    {
        return new PaymentProviderDetails(await SendAsync(paymentProvider, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Payment accounts — by token, or every one of the team's — oldest
    /// first, in one answer. Open only to a team a partner opened.
    /// </summary>
    public async Task<PaymentProviderList> RetrievePaymentProvidersAsync(RetrievePaymentProviders? paymentProviders = null, CancellationToken cancellationToken = default)
    {
        return new PaymentProviderList(await SendAsync(paymentProviders ?? new RetrievePaymentProviders(), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Rename a payment account, replace any of its settings or make it the
    /// team's default. Only what is sent is written. Open only to a team a
    /// partner opened.
    /// </summary>
    public async Task<PaymentProviderDetails> UpdatePaymentProviderAsync(UpdatePaymentProvider paymentProvider, CancellationToken cancellationToken = default)
    {
        return new PaymentProviderDetails(await SendAsync(paymentProvider, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Remove a payment account. Open only to a team a partner opened.
    /// </summary>
    public async Task<DeletedPaymentProvider> DeletePaymentProviderAsync(DeletePaymentProvider paymentProvider, CancellationToken cancellationToken = default)
    {
        return new DeletedPaymentProvider(await SendAsync(paymentProvider, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Put down an address the gateway posts webhooks to. Open only to a team
    /// a partner opened.
    /// </summary>
    public async Task<WebhookEndpointDetails> CreateWebhookEndpointAsync(CreateWebhookEndpoint webhookEndpoint, CancellationToken cancellationToken = default)
    {
        return new WebhookEndpointDetails(await SendAsync(webhookEndpoint, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Webhook addresses — by token, or every one of the team's — oldest
    /// first, in one answer. Open only to a team a partner opened.
    /// </summary>
    public async Task<WebhookEndpointList> RetrieveWebhookEndpointsAsync(RetrieveWebhookEndpoints? webhookEndpoints = null, CancellationToken cancellationToken = default)
    {
        return new WebhookEndpointList(await SendAsync(webhookEndpoints ?? new RetrieveWebhookEndpoints(), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Change a webhook address, the events it hears or whether it is on.
    /// Only what is sent is written. Open only to a team a partner opened.
    /// </summary>
    public async Task<WebhookEndpointDetails> UpdateWebhookEndpointAsync(UpdateWebhookEndpoint webhookEndpoint, CancellationToken cancellationToken = default)
    {
        return new WebhookEndpointDetails(await SendAsync(webhookEndpoint, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Take a webhook address away. Open only to a team a partner opened.
    /// </summary>
    public async Task<DeletedWebhookEndpoint> DeleteWebhookEndpointAsync(DeleteWebhookEndpoint webhookEndpoint, CancellationToken cancellationToken = default)
    {
        return new DeletedWebhookEndpoint(await SendAsync(webhookEndpoint, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Rename the team or give it another timezone. Only what is sent is
    /// written. Open only to a team a partner opened.
    /// </summary>
    public async Task<TeamDetails> UpdateTeamAsync(UpdateTeam team, CancellationToken cancellationToken = default)
    {
        return new TeamDetails(await SendAsync(team, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// How the team's checkout page is dressed. Open only to a team a partner
    /// opened.
    /// </summary>
    public async Task<CheckoutDesignDetails> RetrieveCheckoutDesignAsync(RetrieveCheckoutDesign? checkoutDesign = null, CancellationToken cancellationToken = default)
    {
        return new CheckoutDesignDetails(await SendAsync(checkoutDesign ?? new RetrieveCheckoutDesign(), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Change how the team's checkout page is dressed; every payer sees it
    /// from the next page they open. Only what is sent is written. Open only
    /// to a team a partner opened.
    /// </summary>
    public async Task<CheckoutDesignDetails> UpdateCheckoutDesignAsync(UpdateCheckoutDesign checkoutDesign, CancellationToken cancellationToken = default)
    {
        return new CheckoutDesignDetails(await SendAsync(checkoutDesign, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Keep a logo and learn the address it is kept at, which
    /// <see cref="UpdateCheckoutDesignAsync"/> then names it by. Open only to
    /// a team a partner opened.
    /// </summary>
    public async Task<LogoDetails> CreateLogoAsync(CreateLogo logo, CancellationToken cancellationToken = default)
    {
        return new LogoDetails(await SendAsync(logo, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Read a word the gateway posted to one of the merchant's webhook
    /// addresses. Hand it the request exactly as it arrived — the method, the
    /// path of the address it came to (without the query string), the raw body
    /// byte for byte and the two headers — and nothing in it is believed until
    /// the signature is checked against the secret.
    /// </summary>
    /// <remarks>
    /// The word only names what it is about; ask the gateway what became of it
    /// before acting on it. Answer with any 2xx once the word is taken; the
    /// gateway tries again, up to five times, until it hears one.
    /// </remarks>
    /// <exception cref="SignatureException">When the signature does not hold.</exception>
    public Responses.Webhook Webhook(string method, string path, byte[] payload, string? timestamp, string? signature)
    {
        if (!VerifyWebhook(method, path, payload, timestamp, signature))
        {
            throw new SignatureException("Bildirimin imzası doğrulanamadı; bildirim ödeme geçidinden gelmemiş olabilir.");
        }

        return new Responses.Webhook(Transport.Decode(payload, 0));
    }

    public Responses.Webhook Webhook(string method, string path, string payload, string? timestamp, string? signature)
    {
        return Webhook(method, path, Encoding.UTF8.GetBytes(payload), timestamp, signature);
    }

    /// <summary>
    /// Whether a word that arrived at a webhook address was signed by the
    /// gateway with this team's secret, recently enough to be taken. The path
    /// is the address's own, with its leading slash and without the query
    /// string; the body is the raw bytes as they arrived.
    /// </summary>
    public bool VerifyWebhook(string method, string path, byte[] payload, string? timestamp, string? signature)
    {
        return _transport.Signature.Verify(method, path, payload, timestamp, signature);
    }

    public bool VerifyWebhook(string method, string path, string payload, string? timestamp, string? signature)
    {
        return VerifyWebhook(method, path, Encoding.UTF8.GetBytes(payload), timestamp, signature);
    }

    /// <summary>
    /// Hand a message to this team's gateway and read the answer back.
    /// </summary>
    private Task<JsonElement> SendAsync(Message message, CancellationToken cancellationToken)
    {
        return _transport.SendAsync(message, cancellationToken);
    }
}
