SELECT d.Name, SUM(d.ParentDepartmentId) FROM {{schema}}.ShopDepartments d GROUP BY d.Name
