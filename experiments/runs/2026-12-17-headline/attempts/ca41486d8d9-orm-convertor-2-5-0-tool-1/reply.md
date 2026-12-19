REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Failure (ShopPriceHistory): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (ShopCoupon): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Incompleteness (query FindCoupon, unit FindCoupon.sql): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.ShopCoupons' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Failure (query FindCoupon, unit FindCoupon.sql, artifact JavaQuery): The scalar of the parameter 'code' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated.",
    "Failure: No source unit yielded an entity or a query to generate from; check that each unit's content is written in the language the unit declares."
  ]
}
```
