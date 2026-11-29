using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Domain.Exceptions;

namespace Sofra.DomainTests;

public class TransactionTests
{
    [Fact]
    public void A_transaction_amount_must_be_greater_than_zero()
    {
        Action create = () => Debit(amount: 0m);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_new_transaction_is_completed_by_default()
    {
        var transaction = Credit();

        transaction.Status.Should().Be(TransactionStatus.Completed);
    }

    [Fact]
    public void A_reversed_transaction_cannot_be_marked_failed()
    {
        var transaction = Debit();
        transaction.Reverse();

        Action markFailed = () => transaction.MarkFailed();

        markFailed.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_failed_transaction_cannot_be_marked_failed_again()
    {
        var transaction = Debit();
        transaction.MarkFailed();

        Action markFailedAgain = () => transaction.MarkFailed();

        markFailedAgain.Should().Throw<DomainException>();
    }

    [Fact]
    public void Only_a_completed_transaction_can_be_reversed()
    {
        var transaction = Debit();
        transaction.MarkFailed();

        Action reverse = () => transaction.Reverse();

        reverse.Should().Throw<DomainException>();
    }

    private static Transaction Debit(decimal amount = 100m) =>
        Transaction.Create(TransactionType.Debit, amount);

    private static Transaction Credit(decimal amount = 100m) =>
        Transaction.Create(TransactionType.Credit, amount);
}
