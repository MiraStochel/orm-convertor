public void FindDepartmentsWithOtherGrandparent()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.Parent.Name != "Tools")
        .Select(d => new { DepartmentId = d.DepartmentId, Name = d.Name })
        .ToList();
}
