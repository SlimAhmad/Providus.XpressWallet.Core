using FluentAssertions;
using Providus.XpressWallet.Core.Models.Services.Foundations.XpressWallet.Transfers;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Providus.XpressWallet.Core.Tests.Acceptance.Clients.Transfers
{
    public partial class TransfersClientTests
    {
        [Fact]
        public async Task ShouldSendCustomerBankTransferWithADecimalAmountAsync()
        {
            // given
            CustomerBankTransfer inputCustomerBankTransfer = CreateCustomerBankTransferResponseResult();
            inputCustomerBankTransfer.Request.Amount = 1500.75m;

            this.wireMockServer.Given(
                Request.Create()
                    .UsingPost()
                    .WithBody(new WildcardMatcher("*\"amount\":1500.75*")))
                .RespondWith(
                    Response.Create()
                        .WithBodyAsJson(CreateExternalCustomerBankTransferResponseResult()));

            // when
            CustomerBankTransfer actualCustomerBankTransfer =
                await this.xPressWalletClient.Transfers.CustomerBankTransferAsync(inputCustomerBankTransfer);

            // then
            actualCustomerBankTransfer.Response.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldSendCustomerToCustomerWalletTransferWithADecimalAmountAsync()
        {
            // given
            CustomerToCustomerWalletTransfer inputCustomerToCustomerWalletTransfer =
                CreateCustomerToCustomerWalletTransferResponseResult();

            inputCustomerToCustomerWalletTransfer.Request.Amount = 1500.75m;

            this.wireMockServer.Given(
                Request.Create()
                    .UsingPost()
                    .WithBody(new WildcardMatcher("*\"amount\":1500.75*")))
                .RespondWith(
                    Response.Create()
                        .WithBodyAsJson(CreateExternalCustomerToCustomerWalletTransferResponseResult()));

            // when
            CustomerToCustomerWalletTransfer actualCustomerToCustomerWalletTransfer =
                await this.xPressWalletClient.Transfers.CustomerToCustomerWalletTransferAsync(
                    inputCustomerToCustomerWalletTransfer);

            // then
            actualCustomerToCustomerWalletTransfer.Response.Should().NotBeNull();
        }
    }
}
