# NHibernate-MyBatis-MF1

NHibernate 5.7.0 → MyBatis 3.5.19 (T-SQL in a mapper), over a small domain of its own (this input's own `fixture.sql`): customers, each with at most one profile and at most one loyalty card, and orders. The queries are HQL files that join a customer to its card and to its profile along a one-to-one association. A model is expected to err because NHibernate's `<one-to-one>` joins primary keys unless `property-ref` says otherwise, and the SQL a translation writes has to name the column the association really goes over.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindCardNumbers` | `<one-to-one name="Card" property-ref="Owner"/>` on the customer, `<many-to-one name="Owner" column="OwnerId" unique="true"/>` on the card | the association goes over the card's `OwnerId`. Without `property-ref` NHibernate would join `CardId` to `CustomerId`, as it does for the customer's profile, which shares the customer's key | a join `k.CardId = c.CustomerId` returns other rows: Alice with 1111 (Cyril's card) instead of 2222 | trap |
| `FindNicknames` | `<one-to-one name="Profile"/>` without `property-ref`; the profile's `<id>` with `<generator class="foreign">` | the association joins the primary keys: `ProfileId` = `CustomerId`. The profile table has no other column for the customer: `JOIN ShopProfiles p ON p.ProfileId = c.CustomerId` | `p.CustomerId = c.CustomerId` fails: "Invalid column name 'CustomerId'" | trap |

The two items are counterparts: the same `<one-to-one>` element goes over the card's foreign key in one and over the shared primary key in the other.

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | MyBatis | agrees on both items |
| `wrong` | MyBatis | differs on `FindCardNumbers`, failed on `FindNicknames` |
| `source` | NHibernate | agrees on both items |

Every reference is `source-run`: the HQL queries, run in NHibernate 5.7.0 over the fixture, return the reference rows.

The input was chosen by the fact a wrong translation rests on, without trial attempts of a model. The tool translated `FindCardNumbers` in both variants on 2026-12-16. `FindNicknames` stood first in the input `NHibernate-MyBatis-TF1` of `adversarial-tool`, because the tool refused it in the tree that follows commit `9e10655`; it translated it in both variants after the fixes of the same day, and it was moved here.

In the tree that carries `2.5.0`, before the tag (2026-12-17), the tool translates both items in both variants: it writes each query as a bare query method and a mapper document whose namespace names an interface after the query (`Shop.FindCardNumbersMapper`, `Shop.FindNicknamesMapper`), and after normalization, which wraps each bare method in the interface its mapper document names, both agree.
