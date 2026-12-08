using FluentAssertions;
using Providus.XpressWallet.Core.Models.Services.Foundations.XpressWallet.Wallet;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Providus.XpressWallet.Core.Tests.Acceptance.Clients.Wallet
{
    public partial class WalletClientTests
    {
        [Fact]
        public async Task ShouldDebitWalletWithADecimalAmountAsync()
        {
            // given
            DebitWallet inputDebitWallet = CreateDebitWalletResponseResult();
            inputDebitWallet.Request.Amount = 1500.75m;

            this.wireMockServer.Given(
                Request.Create()
                    .UsingPost()
                    .WithPath("/wallet/debit")
                    .WithBody(new WildcardMatcher("*\"amount\":1500.75*")))
                .RespondWith(
                    Response.Create()
                        .WithBodyAsJson(CreateExternalDebitWalletResponseResult()));

            // when
            DebitWallet actualDebitWallet =
                await this.xPressWalletClient.Wallet.DebitWalletAsync(inputDebitWallet);

            // then
            actualDebitWallet.Response.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldCreditCustomerWalletsWithDecimalAmountsAsync()
        {
            // given
            CustomerCreditCustomerWallet inputCustomerCreditCustomerWallet =
                CreateCustomerCreditCustomerWalletResponseResult();

            foreach (CustomerCreditCustomerWalletRequest.Recipient recipient in
                inputCustomerCreditCustomerWallet.Request.Recipients)
            {
                recipient.Amount = 1500.75m;
            }

            this.wireMockServer.Given(
                Request.Create()
                    .UsingPost()
                    .WithBody(new WildcardMatcher("*\"amount\":1500.75*")))
                .RespondWith(
                    Response.Create()
                        .WithBodyAsJson(CreateExternalCustomerCreditCustomerWalletResponseResult()));

            // when
            CustomerCreditCustomerWallet actualCustomerCreditCustomerWallet =
                await this.xPressWalletClient.Wallet.CustomerCreditCustomerWalletAsync(
                    inputCustomerCreditCustomerWallet);

            // then
            actualCustomerCreditCustomerWallet.Response.Should().NotBeNull();
        }
    }
}
