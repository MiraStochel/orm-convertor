SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
FROM {{schema}}.ShopDepartments AS d
WHERE COALESCE(d.ParentDepartmentId, 0) <= 1
