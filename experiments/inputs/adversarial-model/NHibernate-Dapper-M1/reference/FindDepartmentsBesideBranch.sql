SELECT d.DepartmentId, d.Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL
