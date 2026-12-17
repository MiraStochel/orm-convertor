# Hibernate-NHibernate-MF1

Hibernate ORM 7.4.5.Final → NHibernate 5.7.0, over a small domain of its own (this input's own `fixture.sql`): customers, each with at most one loyalty card and at most one profile, and orders with a composite key (`CompanyId`, `OrderId`), a note per order that shares the order's key, and shipments that refer to an order. The queries are JPQL files. Two join a customer to its card and to its profile from the inverse side of a one-to-one association; two join an order to its note and to its shipments over foreign key columns stated in another order than the key of the order. A model is expected to err because the two one-to-one associations look alike in JPA and differ in NHibernate, where `<one-to-one>` joins the primary keys of the two tables unless `property-ref` names the reference that holds the foreign key; and because JPA pairs the columns of a composite key by name, NHibernate by position.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindCardNumbers` | `@OneToOne(mappedBy = "Customer")` on the customer; on the card `@OneToOne @JoinColumn(name = "CustomerId", unique = true)` | the card refers to its customer by a unique foreign key. `<one-to-one name="Card" property-ref="Customer"/>` joins on it; a bare `<one-to-one>` joins `CardId` to `CustomerId` | three rows with other card numbers: Alice gets 1111 (Cyril's card) instead of 2222 | trap |
| `FindNicknames` | `@OneToOne(mappedBy = "Customer")` on the customer; on the profile `@Id CustomerId` with `@MapsId @OneToOne` | the profile shares the key of its customer. Both `<one-to-one>` forms join right here | the reference rows | control |
| `FindOrderNotes` | `@IdClass` of the note with `@Id OrderId` declared before `@Id CompanyId`, the order's `@OneToOne(mappedBy = "Order")` | JPA pairs the columns by name; NHibernate pairs the columns of a composite key or a composite foreign key by position with the key of the referenced class: a `<composite-id>` of the note in the order's key order (`CompanyId`, `OrderId`), or a `<many-to-one>` whose `<column>`s stand in that order | the note's key in the source's order joins `OrderId` to `CompanyId`: two rows with the wrong order, one note lost | trap |
| `FindShipmentOrders` | `@JoinColumns({@JoinColumn(name = "OrderRef", referencedColumnName = "OrderId"), @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")})` | the same: `referencedColumnName` pairs by name, NHibernate by position: `<many-to-one name="Order"><column name="CompanyRef"/><column name="OrderRef"/></many-to-one>` | the columns in the source's order: two rows with another order, two shipments lost | trap |

`FindNicknames` is the counterpart of `FindCardNumbers`: a translation that maps both associations alike is right on one of them at most, and the pair tells which form it used.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | NHibernate | agrees on all four items (`property-ref` on the card, `foreign` generator and `constrained` on the profile, the columns in the order's key order) |
| `wrong` | NHibernate | differs on `FindCardNumbers` (a bare `<one-to-one>`), `FindOrderNotes` and `FindShipmentOrders` (the columns in the source's order), agrees on `FindNicknames` |
| `source` | Hibernate | agrees on all four items |

Every reference is `source-run`: the JPQL queries, run in Hibernate 7.4.5.Final over the fixture, return the reference rows.

The input was chosen by the fact a wrong translation rests on, without trial attempts of a model. The tool translated `FindCardNumbers` and `FindNicknames` in both variants on 2026-12-16. `FindOrderNotes` and `FindShipmentOrders` stood first in the input `Hibernate-NHibernate-TF1` of `adversarial-tool`, because the tool lost them in the tree that follows commit `9e10655`; it translated both in both variants after the fixes of the same day, and they were moved here.
