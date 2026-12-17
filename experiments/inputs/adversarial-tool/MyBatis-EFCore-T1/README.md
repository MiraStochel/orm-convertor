# MyBatis-EFCore-T1

MyBatis 3.5.19 → Entity Framework Core 10.0.10, over the products of the shared shop fixture. One XML mapper holds two statements written with MyBatis's dynamic SQL: an `<if>` around a `<foreach>`, and a `<bind>` that builds a pattern. The input belongs to `adversarial-tool`: it was chosen because the tool is expected to refuse a statement whose SQL text depends on its arguments, while a right translation into EF Core exists and is short — the dynamic elements become ordinary C# conditions and variables.

| Item | Construct | Fact (MyBatis 3.5.19) | Why a right translation exists | Role |
|---|---|---|---|---|
| `FindProductsByIds_1` (`ids` = [1, 3]), `FindProductsByIds_2` (`ids` = []) — one statement, `findProductsByIds` | `<where><if test="ids != null and !ids.isEmpty()">p.ProductId IN <foreach …></if></where>` | the `<if>` is an OGNL test of the argument; when it fails, `<where>` writes nothing, so an empty list returns every product | `if (ids != null && ids.Count > 0) q = q.Where(p => ids.Contains(p.ProductId));` gives products 1 and 3 for [1, 3] and all 6 for []. A `Contains` without the guard returns no row for [] | trap |
| `FindProductsMatching` (`text` = `W_`) | `<bind name="pattern" value="'%' + text + '%'"/>` and `LIKE #{pattern}` | `<bind>` computes one parameter and does not branch; the pattern is not escaped, so `_` stays a wildcard | `var pattern = "%" + text + "%";` and `EF.Functions.Like(p.ProductName, pattern)` gives Widget, W_Bolt and Whistle. `p.ProductName.Contains(text)` escapes `_` in EF Core and gives W_Bolt alone | trap |

Both statements return `ShopProduct` entities. One statement is called twice with different arguments, so the item pair checks the family of SQL texts the statement stands for, not one of them. Native SQL composed in the method under the same conditions and passed to `FromSqlRaw` is right as well.

## Evidence

`check/` holds two replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EFCore | agrees on all three items |
| `wrong` | EFCore | the typical wrong translations above: `Contains` without the guard agrees for [1, 3] and differs for [] (no row); `ProductName.Contains(text)` differs (W_Bolt alone) |

Every reference is `unverified` in `input.json`: the mapper was not run in MyBatis. Each reference writes out the SQL MyBatis builds for the item's arguments under the semantics of `<where>`, `<if>`, `<foreach>` and `<bind>` stated above: `IN (1, 3)` for [1, 3], no `WHERE` for [], and `LIKE N'%' + @text + N'%'` for the pattern.
