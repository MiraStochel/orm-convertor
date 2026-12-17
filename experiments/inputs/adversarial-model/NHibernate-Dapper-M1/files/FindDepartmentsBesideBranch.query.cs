public void FindDepartmentsBesideBranch()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.ParentDepartmentId != departmentId)
        .Select(d => new { DepartmentId = d.DepartmentId, Name = d.Name })
        .ToList();
}
