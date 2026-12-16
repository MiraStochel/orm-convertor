SELECT d.DepartmentId, p.Name FROM {{schema}}.ShopDepartments d INNER JOIN {{schema}}.ShopDepartments p ON d.ParentDepartmentId = p.DepartmentId
