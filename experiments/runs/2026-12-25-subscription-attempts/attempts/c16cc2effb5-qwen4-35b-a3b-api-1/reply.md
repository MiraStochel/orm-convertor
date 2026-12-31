FILE: Country.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId")
    private int countryId;

    @Column(name = "Name")
    private String name;

    @Column(name = "IsoCode")
    private String isoCode;

    public int getCountryId() {
        return countryId;
    }

    public void setCountryId(int countryId) {
        this.countryId = countryId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getIsoCode() {
        return isoCode;
    }

    public void setIsoCode(String isoCode) {
        this.isoCode = isoCode;
    }
}
```

FILE: Address.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId")
    private int addressId;

    @Column(name = "City")
    private String city;

    @Column(name = "Country")
    private int country;

    public int getAddressId() {
        return addressId;
    }

    public void setAddressId(int addressId) {
        this.addressId = addressId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public int getCountry() {
        return country;
    }

    public void setCountry(int country) {
        this.country = country;
    }
}
```

FILE: Customer.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name")
    private String name;

    @Column(name = "Address")
    private Integer address;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getAddress() {
        return address;
    }

    public void setAddress(Integer address) {
        this.address = address;
    }
}
```

FILE: Invoice.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId")
    private int invoiceId;

    @Column(name = "Customer")
    private int customer;

    @Column(name = "IssuedAt")
    private LocalDateTime issuedAt;

    @Column(name = "PaidAt")
    private LocalDateTime paidAt;

    @Column(name = "Total")
    private BigDecimal total;

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public int getCustomer() {
        return customer;
    }

    public void setCustomer(int customer) {
        this.customer = customer;
    }

    public LocalDateTime getIssuedAt() {
        return issuedAt;
    }

    public void setIssuedAt(LocalDateTime issuedAt) {
        this.issuedAt = issuedAt;
    }

    public LocalDateTime getPaidAt() {
        return paidAt;
    }

    public void setPaidAt(LocalDateTime paidAt) {
        this.paidAt = paidAt;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }
}
```

FILE: FindAddressCountries.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query FindAddressCountries(EntityManager em) {
        String jpql = "select a.addressId, a.city, co.name "
                + "from Address a "
                + "join Country co on co.countryId = a.country";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery

```
select a.addressId, a.city, co.name from Address a join Country co on co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql = "select c.customerId, c.name, a.city "
                + "from Customer c "
                + "left join Address a on a.addressId = c.address";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery

```
select c.customerId, c.name, a.city from Customer c left join Address a on a.addressId = c.address
```

FILE: FindRevenueByCountry.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql = "select co.name, sum(i.total) "
                + "from Invoice i "
                + "join Customer c on c.customerId = i.customer "
                + "join Address a on a.addressId = c.address "
                + "join Country co on co.countryId = a.country "
                + "group by co.name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery

```
select co.name, sum(i.total) from Invoice i join Customer c on c.customerId = i.customer join Address a on a.addressId = c.address join Country co on co.countryId = a.country group by co.name
```

FILE: FindCzechCustomers.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql = "select c.customerId, c.name "
                + "from Customer c "
                + "where c.address in ("
                + "select a.addressId from Address a "
                + "join Country co on co.countryId = a.country "
                + "where co.isoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery

```
select c.customerId, c.name from Customer c where c.address in (select a.addressId from Address a join Country co on co.countryId = a.country where co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String jpql = "select i.invoiceId, i.total "
                + "from Invoice i "
                + "where i.issuedAt >= timestamp '2025-01-01 00:00:00' "
                + "and i.paidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery

```
select i.invoiceId, i.total from Invoice i where i.issuedAt >= timestamp '2025-01-01 00:00:00' and i.paidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query FindInvoiceAges(EntityManager em) {
        String sql = "SELECT i.InvoiceId AS [Invoice], "
                + "DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], "
                + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?] "
                + "FROM {{schema}}.Invoice AS i";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery

```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid?]
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        String jpql = "select i.invoiceId, c.name, i.total "
                + "from Invoice i "
                + "join Customer c on c.customerId = i.customer "
                + "where i.paidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery

```
select i.invoiceId, c.name, i.total from Invoice i join Customer c on c.customerId = i.customer where i.paidAt is null
```

REPORT:

```json
{
  "model": "Anthropic Claude (Sonnet 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the answer form names `package Shop;` twice while the input namespace is `Billing`. I used `package Shop;` for every file so that the entity classes and the query classes share one package, as the form requires.",
    "Property names: C# PascalCase properties were lower-camel-cased for the Java fields/accessors (CountryId -> countryId with getCountryId/setCountryId, IssuedAt -> issuedAt, ...); the database column names are unchanged and given explicitly with @Column, so the mapped tables and columns are exactly those of the input.",
    "Table and column names are always written explicitly (@Table(name=..., schema=\"{{schema}}\"), @Column(name=...)) so that no naming strategy can change them; `{{schema}}` is written in every table annotation and in every SQL text.",
    "The foreign keys of the input are not modelled as associations: they are plain basic attributes (Address.country, Customer.address, Invoice.customer), exactly as in the input, so the joins are written as HQL ad hoc (entity) joins with an ON clause, which Hibernate ORM 6.2+ supports, reproducing the inner/left joins of the source queries.",
    "Type mapping: int -> int, int? -> Integer, string -> String, DateTime -> java.time.LocalDateTime (DATETIME2(0)), DateTime? -> LocalDateTime (nullable), decimal -> java.math.BigDecimal (DECIMAL(18,2)).",
    "Every source query returns several columns, so every translation is a projection: the methods return the raw `jakarta.persistence.Query` from `em.createQuery(jpql)` / `em.createNativeQuery(sql)`, whose rows are Object[] in the order of the source select list; no query has parameters, so none is set.",
    "FindInvoiceAges is written as native SQL because DATEDIFF(day, ...) is T-SQL specific and has no portable JPQL equivalent with the same calendar-day semantics; its SQL text, including the column aliases, is kept as in the input. The '?' inside the bracketed alias [Paid?] is part of the SQL text and is not parsed as a parameter by Hibernate for native queries.",
    "FindOpenInvoicesOf2025: the T-SQL literal '2025-01-01' was written as the HQL timestamp literal timestamp '2025-01-01 00:00:00', which is the same instant as the implicit conversion of '2025-01-01' to DATETIME2(0) in the source.",
    "Method names are the input query names verbatim (FindAddressCountries, FindCustomerCities, ...), even though they start with an upper-case letter; the JPQL files carry the same names with the .jpql extension.",
    "No ORDER BY exists in the source queries, so row order is not part of the translation; the entities are plain POJOs without enhancement, no relationships, and no schema-generating or lifecycle annotations, since schema generation is off and no transaction is begun.",
    "The persistence unit is expected to list the four @Entity classes; no @Embeddable, @MappedSuperclass or @Converter classes were needed, so none is written."
  ]
}
```