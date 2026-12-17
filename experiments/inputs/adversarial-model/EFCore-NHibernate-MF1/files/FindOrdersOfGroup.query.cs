public void FindOrdersOfGroup()
{
    var q = ctx.Orders
        .Where(o => o.User.Group.Name == groupName)
        .Select(o => new { o.OrderId, o.User.Login })
        .ToList();
}
