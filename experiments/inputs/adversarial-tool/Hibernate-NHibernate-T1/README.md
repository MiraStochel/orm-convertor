# Hibernate-NHibernate-T1

Hibernate ORM 7.4.5.Final → NHibernate 5.7.0, over a shop domain of its own (this input's own `fixture.sql`): parties in a single-table hierarchy of buyers and vendors, customers with an embedded shipping address, invoices that refer to a customer by an alternate key, products with a collection of tags and a permanent restriction. The queries are JPQL files. The input belongs to `adversarial-tool`: it was chosen because the tool is expected to refuse or lose these mapping constructs — each lies outside a translation that carries entities, columns and plain relations — while NHibernate has a mapping element for every one of them.

| Item | Construct | Fact (JPA, Hibernate) | Why a right translation exists | Role |
|---|---|---|---|---|
| `FindBuyers` | `@Inheritance(SINGLE_TABLE)`, `@DiscriminatorColumn(name = "PartyType")`, `@DiscriminatorValue("B")` / `("V")` | a query over a subclass reads only the rows of its discriminator value: 2 buyers of 4 parties | `<discriminator column="PartyType"/>` with `<subclass name="ShopBuyer" discriminator-value="B">`, or a flat class with `where="PartyType = 'B'"`. A separate class over the table without the discriminator also returns the two vendors | trap |
| `FindCustomersInCity` (`city` = `Brno`) | `@Embedded` / `@Embeddable` with `@Column` names | the embedded attributes map to `ShipStreet` and `ShipCity` | `<component name="ShipTo" class="ShopAddress">` with the two column names. Columns named after the properties fail with "Invalid column name" | trap |
| `FindInvoicesWithCustomer` | `@JoinColumn(name = "CustomerNumber", referencedColumnName = "CustomerNumber")`, a reference to an alternate key | the foreign key points at the named column, not at the primary key | `<many-to-one name="Customer" column="CustomerNumber" property-ref="CustomerNumber"/>`. Without `property-ref` the join goes to `CustomerId` and four of five invoices get another customer | trap |
| `FindProductsTagged` (`tag` = `eco`) | `@ElementCollection` with `@CollectionTable`, a `Set<String>` | the tags are values in `ShopProductTags`, not entities | `<set name="Tags" table="ShopProductTags">` with `<element column="Tag"/>`, and HQL `join p.Tags t where t = :tag` or `:tag in elements(p.Tags)` | trap |
| `FindProductsAbovePrice` (`minPrice` = 100) | `@SQLRestriction("IsDiscontinued = 0")` on the entity | Hibernate adds the restriction to every query over the entity | `<class … where="IsDiscontinued = 0">`, or the condition written into the HQL. Without it the discontinued product 4 (Drill) is returned as well | trap |

The data keep the items independent: the discontinued product has no tag `eco`, so `FindProductsTagged` returns the same rows with the restriction and without it. A LINQ or native SQL query with the same rows is right as well.

`FindProductsTagged` is a limit of the tool, which refuses the element collection; no typical wrong translation of it by a model is shown, and the `wrong` reply writes it as `right` does. The input shows for it only that it is translatable (`../../../METHODOLOGY.md` 3.2).

## Evidence

`check/` holds two replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | NHibernate | agrees on all five items (one `Shop.hbm.xml`, HQL) |
| `wrong` | NHibernate | the typical wrong translations above: `ShopBuyer` mapped over the table without the discriminator, the vendors returned as well (differs); the component columns named after the properties (fails, "Invalid column name"); the invoice joined without `property-ref` (differs); the class without its `where` (differs). `FindProductsTagged` is written as in `right` and agrees: the data keep it independent of the restriction |

Every reference is `unverified` in `input.json`: the source was not run in Hibernate. The references state the semantics of the JPA specification and, for `@SQLRestriction`, of the Hibernate documentation, in T-SQL.
