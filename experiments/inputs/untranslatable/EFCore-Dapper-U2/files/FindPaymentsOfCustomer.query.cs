public List<Payment> FindPaymentsOfCustomer(int customerId)
{
    return ctx.Payments
        .Where(p => p.CustomerId == customerId)
        .OrderBy(p => p.PaidAt)
        .ToList();
}
