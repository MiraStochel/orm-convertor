public void Query()
{
    var q = ctx.ShopDepartments
        .Where(d => d.ParentDepartmentId.GetValueOrDefault() <= 1)
        .ToList();
}
