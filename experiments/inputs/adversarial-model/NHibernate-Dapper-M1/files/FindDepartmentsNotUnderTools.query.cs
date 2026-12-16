public void Query()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.Name != "Tools")
        .Select(d => new { DepartmentId = d.DepartmentId })
        .ToList();
}
