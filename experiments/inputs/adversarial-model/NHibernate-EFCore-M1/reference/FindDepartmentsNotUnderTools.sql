SELECT d.DepartmentId, d.Name FROM {{schema}}.ShopDepartments d INNER JOIN {{schema}}.ShopDepartments p ON p.DepartmentId = d.ParentDepartmentId WHERE p.Name <> N'Tools'
