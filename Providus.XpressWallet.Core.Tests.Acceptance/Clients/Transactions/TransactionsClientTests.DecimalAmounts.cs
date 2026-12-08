using FluentAssertions;
using Providus.XpressWallet.Core.Models.Services.Foundations.XpressWallet.Transactions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Providus.XpressWallet.Core.Tests.Acceptance.Clients.Transactions
{
    public partial class TransactionsClientTests
    {
        [Fact]
        public async Task ShouldRetrieveCustomerTransactionsWithDecimalAmountsAsync()
        {
            // given
            string inputCustomerId = GetRandomString();
            int inputPage = GetRandomNumber();
            string inputType = GetRandomString();
            int inputPerPage = GetRandomNumber();
            decimal expectedAmount = 1500.75m;
            decimal expectedBalanceBefore = 200.25m;
            decimal expectedBalanceAfter = 1701.00m;

            string responseBody =
                "{\"status\":true,\"transactions\":[{\"id\":\"t-1\",\"category\":\"BANK_TRANSFER\","
                + "\"currency\":\"NGN\",\"amount\":1500.75,\"balance_before\":200.25,"
                + "\"balance_after\":1701.00,\"reference\":\"ref-1\",\"type\":\"CREDIT\","
                + "\"completed\":true}],\"metadata\":{\"page\":1,\"totalRecords\":1,\"totalPages\":1}}";

            this.wireMockServer.Given(
                Request.Create()
                    .UsingGet()
                    .WithPath("/transaction/customer")
                    .WithParam("customerId", inputCustomerId))
                .RespondWith(
                    Response.Create()
                        .WithHeader("Content-Type", "application/json")
                        .WithBody(responseBody));

            // when
            CustomerTransactions actualCustomerTransactions =
                await this.xPressWalletClient.Transactions.RetrieveCustomerTransactionAsync(
                    inputCustomerId,
                    inputPage,
                    inputType,
                    inputPerPage);

            // then
            CustomerTransactionsResponse.Transaction actualTransaction =
                actualCustomerTransactions.Response.Transactions.Single();

            decimal actualAmount = actualTransaction.Amount;
            decimal actualBalanceBefore = (decimal)actualTransaction.BalanceBefore;
            decimal actualBalanceAfter = (decimal)actualTransaction.BalanceAfter;
            actualAmount.Should().Be(expectedAmount);
            actualBalanceBefore.Should().Be(expectedBalanceBefore);
            actualBalanceAfter.Should().Be(expectedBalanceAfter);
        }

        [Fact]
        public async Task ShouldRetrieveTransactionDetailsWithDecimalAmountsAsync()
        {
            // given
            string inputTransactionReference = GetRandomString();
            decimal expectedAmount = 1500.75m;
            decimal expectedBalanceBefore = 200.25m;
            decimal expectedBalanceAfter = 1701.00m;

            string responseBody =
                "{\"status\":true,\"transaction\":{\"id\":\"t-1\",\"category\":\"BANK_TRANSFER\","
                + "\"currency\":\"NGN\",\"amount\":1500.75,\"balance_before\":200.25,"
                + "\"balance_after\":1701.00,\"reference\":\"ref-1\",\"type\":\"CREDIT\","
                + "\"completed\":true}}";

            this.wireMockServer.Given(
                Request.Create()
                    .UsingGet()
                    .WithPath($"/merchant/transaction/{inputTransactionReference}"))
                .RespondWith(
                    Response.Create()
                        .WithHeader("Content-Type", "application/json")
                        .WithBody(responseBody));

            // when
            TransactionDetails actualTransactionDetails =
                await this.xPressWalletClient.Transactions.RetrieveTransactionDetailsAsync(
                    inputTransactionReference);

            // then
            decimal actualAmount = actualTransactionDetails.Response.Transaction.Amount;
            decimal actualBalanceBefore = actualTransactionDetails.Response.Transaction.BalanceBefore;
            decimal actualBalanceAfter = actualTransactionDetails.Response.Transaction.BalanceAfter;
            actualAmount.Should().Be(expectedAmount);
            actualBalanceBefore.Should().Be(expectedBalanceBefore);
            actualBalanceAfter.Should().Be(expectedBalanceAfter);
        }

        [Fact]
        public async Task ShouldRetrieveMerchantTransactionsWithDecimalAmountsAsync()
        {
            // given
            int inputPage = GetRandomNumber();
            string inputType = GetRandomString();
            string inputStatus = GetRandomString();
            decimal expectedAmount = 1500.75m;
            decimal expectedBalanceBefore = 200.25m;
            decimal expectedBalanceAfter = 1701.00m;

            string responseBody =
                "{\"status\":true,\"transactions\":[{\"id\":\"t-1\",\"category\":\"BANK_TRANSFER\","
                + "\"currency\":\"NGN\",\"amount\":1500.75,\"balance_before\":200.25,"
                + "\"balance_after\":1701.00,\"reference\":\"ref-1\",\"type\":\"CREDIT\","
                + "\"completed\":true,\"metadata\":{}}],"
                + "\"metadata\":{\"page\":1,\"totalRecords\":1,\"totalPages\":1}}";

            this.wireMockServer.Given(
                Request.Create()
                    .UsingGet()
                    .WithPath("/merchant/transactions"))
                .RespondWith(
                    Response.Create()
                        .WithHeader("Content-Type", "application/json")
                        .WithBody(responseBody));

            // when
            MerchantTransactions actualMerchantTransactions =
                await this.xPressWalletClient.Transactions.RetrieveMerchantTransactionsAsync(
                    inputPage,
                    inputType,
                    inputStatus);

            // then
            MerchantTransactionsResponse.Transaction actualTransaction =
                actualMerchantTransactions.Response.Transactions.Single();

            decimal actualAmount = actualTransaction.Amount;
            decimal actualBalanceBefore = (decimal)actualTransaction.BalanceBefore;
            decimal actualBalanceAfter = (decimal)actualTransaction.BalanceAfter;
            actualAmount.Should().Be(expectedAmount);
            actualBalanceBefore.Should().Be(expectedBalanceBefore);
            actualBalanceAfter.Should().Be(expectedBalanceAfter);
        }
    }
}
