select d.Name as Name, sum(d.ParentDepartmentId) as ParentSum
from ShopDepartment d
group by d.Name
