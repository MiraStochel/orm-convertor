public List<ShopCustomer> FindCustomersByName(string name)
{
    return ctx.ShopCustomers
        .Where(c => c.Name == name)
        .ToList();
}
