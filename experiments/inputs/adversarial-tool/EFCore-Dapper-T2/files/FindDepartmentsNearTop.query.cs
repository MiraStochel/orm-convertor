public void FindDepartmentsNearTop()
{
    var q = ctx.ShopDepartments
        .Where(d => d.ParentDepartmentId.GetValueOrDefault() <= 1)
        .ToList();
}
