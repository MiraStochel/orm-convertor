public List<ShopCustomer> FindCustomersWithNotes()
{
    return ctx.ShopCustomers
        .Where(c => c.Notes != null)
        .ToList();
}
