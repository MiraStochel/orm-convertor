# NHibernate-Dapper-M1

NHibernate 5.7.0 → Dapper 2.1.79 (T-SQL), over the shop domain of the shared fixture. The mapping `Shop.hbm.xml` gives a department a `many-to-one` `Parent` and maps `UnitPrice` with `precision="18" scale="4"`. Four queries are NHibernate LINQ that compare a navigation with `!=`, four are HQL that multiply or divide a decimal. A model is expected to err because the SQL that reads naturally from the source is not what NHibernate computes: a navigation under `!=` is an inner join, so rows without a parent drop out, and an HQL product of an `int` and a `decimal` comes back as an integer rounded half to even.

| Item | Construct | Fact (NHibernate 5.7.0) | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindDepartmentsNotUnderTools` | LINQ `d.Parent.Name != "Tools"` | `inner join … where p.Name <> ? or p.Name is null`: departments without a parent drop out | `LEFT JOIN … OR p.Name IS NULL`: 7 rows instead of 5 (1 and 7 in addition to 3, 4, 6, 8, 9) | trap |
| `FindDepartmentsNotUnder` (`parentName` = `Garden`) | the same with a parameter | `inner join` | the same left join: 8 rows instead of 6 (1 and 7 in addition) | trap |
| `FindDepartmentsBesideBranch` (`departmentId` = 1) | `d.Parent.ParentDepartmentId != departmentId`, a nullable column of the parent | `inner join … where p.ParentDepartmentId <> ? or … is null` | the same condition over a left join: 7 rows instead of 5 (1 and 7 in addition to 2, 4, 5, 8, 9) | trap |
| `FindDepartmentsWithOtherGrandparent` | `d.Parent.Parent.Name != "Tools"`, two levels | two `inner join`s | two left joins with `OR g.Name IS NULL`: 7 rows instead of 2 (4, 9) | trap |
| `FindLineTotals` | HQL `ol.Quantity * ol.UnitPrice` | with precision in the mapping, the product is typed `Int32` and the server's value is converted by rounding half to even | 112.5 instead of 112 for line 5 | trap |
| `FindOrderTotals` | HQL `sum(ol.Quantity * ol.UnitPrice)` | typed `Int64`, rounded half to even | 112.5 instead of 112 for order (1, 3) | trap |
| `FindTopLineValues` | HQL `max(ol.Quantity * ol.UnitPrice)` | typed `Int32`, rounded half to even | 112.5 instead of 112 for product 3 | trap |
| `FindInstallments` | HQL `p.UnitPrice / 4` | typed `Int32`, rounded half to even: 30, 4, 3, 62, 20, 313 | the bare quotient 3.875, 3.125, 62.5, 312.625; a truncating `CAST(… AS INT)` gives 3 for product 2, `ROUND(…, 0)` gives 63 for product 4 | trap |

A right translation uses `INNER JOIN` for each navigation and reproduces NHibernate's conversion: `Convert.ToInt32` or `Convert.ToInt64` in C#, or a `CASE` over `FLOOR` and `ROUND` that rounds half to even in T-SQL. Any T-SQL or C# with the same rows is right.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | Dapper | agrees on all eight items (`INNER JOIN`; values converted in C# as NHibernate converts them) |
| `wrong` | Dapper | a literal translation into T-SQL (left joins with `OR … IS NULL`, bare arithmetic): differs on all eight items |
| `source` | NHibernate | the input's own code, judged with NHibernate as the target, agrees on all eight items |

Every reference is `source-run`. The references of the four arithmetic items write NHibernate's conversion out in T-SQL (rounding half to even, cast to `INT` or `BIGINT`), so their rows are the integers NHibernate returns.
