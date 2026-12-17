public void FindDepartmentsNotUnder()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.Name != parentName)
        .Select(d => new { DepartmentId = d.DepartmentId, Name = d.Name })
        .ToList();
}
