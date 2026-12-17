# Hibernate-EFCore-MF1

Hibernate ORM 7.4.5.Final → Entity Framework Core 10.0.10, over a small domain of its own (this input's own `fixture.sql`): clients, carriers, purchases over a composite key (`CompanyId`, `PurchaseId`) and shipments, which refer to a carrier and, by two columns listed out of key order, to a purchase. The queries are JPQL files. A model is expected to err because the source states neither a column of a foreign key, nor how a stored enumeration is read, nor the name of a table, and JPA's defaults for all three differ from EF Core's; and because JPA pairs the columns of a composite foreign key by name, EF Core by position.

| Item | Construct | Fact | A typical wrong translation returns | Role |
|---|---|---|---|---|
| `FindShipmentCarriers` | `@ManyToOne(optional = false) private ShopCarrier Carrier;` without `@JoinColumn` | the default join column of JPA is `<attribute>_<referenced primary key column>`: `Carrier_CarrierId`. EF Core's own conventions name it `CarrierId` or `CarrierCarrierId` | a foreign key property `CarrierId` fails: "Invalid column name 'CarrierId'" | trap |
| `FindPurchasesInState` (`state` = `SHIPPED`) | `@Enumerated(EnumType.STRING)` over `State`, a `varchar` column | the column holds the name of the constant. EF Core stores an enumeration as its number unless the property is given a string column type (`[Column(TypeName = "varchar(16)")]`), and then converts by name | a plain enumeration property fails: "Conversion failed when converting the varchar value 'OPEN' to data type int" | trap |
| `FindClients` | `@Entity(name = "Client")` with `@Table(schema = …)` and no table name; JPQL `from Client c` | the default table name of JPA is the entity name, `Client`; JPQL names the entity, not the class. EF Core needs `[Table("Client")]` on the class | a table named after the class, `ShopClient`, fails: "Invalid object name" | trap |
| `FindShipmentPurchases` | `@JoinColumns({@JoinColumn(name = "PurchaseRef", referencedColumnName = "PurchaseId"), @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")})` | JPA pairs the columns by name; EF Core pairs the properties of `[ForeignKey("…,…")]` by position with the principal key: `[ForeignKey("CompanyRef,PurchaseRef")]` | `[ForeignKey("PurchaseRef,CompanyRef")]`: two rows with another purchase, two shipments lost | trap |

## Evidence

`check/` holds three replies, and `check/expected.tsv` records:

| Reply | Target | Status |
|---|---|---|
| `right` | EFCore | agrees on all four items |
| `wrong` | EFCore | failed on `FindShipmentCarriers`, `FindPurchasesInState` and `FindClients`, differs on `FindShipmentPurchases` |
| `source` | Hibernate | agrees on all four items |

Every reference is `source-run`: the JPQL queries, run in Hibernate 7.4.5.Final over the fixture, return the reference rows. The SQL Hibernate emitted joins on `Carrier_CarrierId`, binds the name of the constant, reads the table `Client` and joins a purchase on `CompanyRef` and `PurchaseRef`.

The input was chosen by the fact a wrong translation rests on, without trial attempts of a model. The tool translated `FindShipmentCarriers` and `FindPurchasesInState` in both variants on 2026-12-16; it types `State` as a string and says so in a diagnostic record. `FindClients` and `FindShipmentPurchases` stood first in the input `Hibernate-EFCore-TF1` of `adversarial-tool`, because the tool lost them in the tree that follows commit `9e10655`; it translated both in both variants after the fixes of the same day, and they were moved here.
