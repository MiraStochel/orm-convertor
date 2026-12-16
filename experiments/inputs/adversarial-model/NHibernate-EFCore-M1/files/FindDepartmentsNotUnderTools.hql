select d.DepartmentId as DepartmentId, d.Name as Name
from ShopDepartment d
where d.Parent.Name <> 'Tools'
