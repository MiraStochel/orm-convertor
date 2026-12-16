public List<CardPayment> FindCardPayments(decimal minAmount)
{
    return ctx.CardPayments
        .Where(p => p.Amount >= minAmount)
        .ToList();
}
