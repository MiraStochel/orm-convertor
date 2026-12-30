FILE: Country.java | JavaEntity

```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"Country\"", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "\"CountryId\"")
    private Integer countryId;

    @Column(name = "\"Name\"", nullable = false, length = 50)
    private String name;

    @Column(name = "\"IsoCode\"", nullable = false, length = 2)
    private String isoCode;

    public Integer getCountryId() {
        return countryId;
    }

    public void setCountryId(Integer countryId) {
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
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"Address\"", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "\"AddressId\"")
    private Integer addressId;

    @Column(name = "\"City\"", nullable = false, length = 50)
    private String city;

    @Column(name = "\"Country\"", nullable = false)
    private Integer country;

    public Integer getAddressId() {
        return addressId;
    }

    public void setAddressId(Integer addressId) {
        this.addressId = addressId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public Integer getCountry() {
        return country;
    }

    public void setCountry(Integer country) {
        this.country = country;
    }
}
```

FILE: Customer.java | JavaEntity

```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "\"Customer\"", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "\"CustomerId\"")
    private Integer customerId;

    @Column(name = "\"Name\"", nullable = false, length = 100)
    private String name;

    @Column(name = "\"Address\"")
    private Integer address;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"Invoice\"", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "\"InvoiceId\"")
    private Integer invoiceId;

    @Column(name = "\"Customer\"", nullable = false)
    private Integer customer;

    @Column(name = "\"IssuedAt\"", nullable = false)
    private LocalDateTime issuedAt;

    @Column(name = "\"PaidAt\"")
    private LocalDateTime paidAt;

    @Column(name = "\"Total\"", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    public Integer getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(Integer invoiceId) {
        this.invoiceId = invoiceId;
    }

    public Integer getCustomer() {
        return customer;
    }

    public void setCustomer(Integer customer) {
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
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    private static final String JPQL =
            "select a.addressId, a.city, co.name "
          + "from Address a, Country co "
          + "where co.countryId = a.country";

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery

```
select a.addressId, a.city, co.name from Address a, Country co where co.countryId = a.country
```

FILE: FindCustomerCities.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    private static final String JPQL =
            "select c.customerId, c.name, "
          + "(select a.city from Address a where a.addressId = c.address) "
          + "from Customer c";

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery

```
select c.customerId, c.name, (select a.city from Address a where a.addressId = c.address) from Customer c
```

FILE: FindRevenueByCountry.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    private static final String JPQL =
            "select co.name, sum(i.total) "
          + "from Invoice i, Customer c, Address a, Country co "
          + "where c.customerId = i.customer "
          + "and a.addressId = c.address "
          + "and co.countryId = a.country "
          + "group by co.name";

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery

```
select co.name, sum(i.total) from Invoice i, Customer c, Address a, Country co where c.customerId = i.customer and a.addressId = c.address and co.countryId = a.country group by co.name
```

FILE: FindCzechCustomers.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    private static final String JPQL =
            "select c.customerId, c.name "
          + "from Customer c "
          + "where c.address in (select a.addressId "
          +                     "from Address a, Country co "
          +                     "where co.countryId = a.country "
          +                     "and co.isoCode = 'CZ')";

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery

```
select c.customerId, c.name from Customer c where c.address in (select a.addressId from Address a, Country co where co.countryId = a.country and co.isoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    private static final String SQL =
            "SELECT i.InvoiceId AS InvoiceId, i.Total AS Total "
          + "FROM {{schema}}.Invoice AS i "
          + "WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL";

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: FindOpenInvoicesOf2025.sql | SqlQuery

```sql
SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
FROM {{schema}}.Invoice AS i
WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
```

FILE: FindInvoiceAges.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    private static final String SQL =
            "SELECT i.InvoiceId AS [Invoice], "
          + "DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay], "
          + "CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid] "
          + "FROM {{schema}}.Invoice AS i";

    public static Query FindInvoiceAges(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery

```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery

```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    private static final String JPQL =
            "select i.invoiceId, c.name, i.total "
          + "from Invoice i, Customer c "
          + "where c.customerId = i.customer "
          + "and i.paidAt is null";

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery

```
select i.invoiceId, c.name, i.total from Invoice i, Customer c where c.customerId = i.customer and i.paidAt is null
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not something I can state with certainty",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the task text names the package literally as 'Shop' but also says it is the namespace of the input where it has one; the input namespace is 'Billing', so all files use 'package Billing;'.",
    "C# property names were transliterated to Java camelCase attribute names (CountryId -> countryId, IsoCode -> isoCode, PaidAt -> paidAt, ...); the class names, file names, query names and the absence of query parameters are unchanged.",
    "Every identifier (table, schema-qualified table, column) in @Table/@Column is written quoted (\\\"Name\\\") so that Hibernate's default CamelCaseToUnderscores physical naming strategy cannot rewrite 'CountryId' to 'country_id'; the database collation is case-insensitive, so the exact case is not otherwise critical, but the inserted underscore would be.",
    "The schema is given unquoted as schema = \"{{schema}}\" and, in native SQL, as {{schema}}; it is assumed to be substituted with a plain, valid SQL Server schema name before compilation.",
    "Column types were mapped as: INT -> Integer, NVARCHAR/VARCHAR -> String, DATETIME2(0) -> java.time.LocalDateTime, DECIMAL(18,2) -> java.math.BigDecimal. Non-nullable C# value types are also boxed Integer for uniformity.",
    "No @ManyToOne/@OneToMany associations were added: the input classes are flat, so joins between Address/Country/Customer/Invoice are written in JPQL as implicit cross joins with the join predicate in the WHERE clause (equivalent to the source INNER JOIN because the foreign keys and primary keys make the joins one-to-one).",
    "FindCustomerCities uses a correlated scalar subquery for the optional Address instead of an unassociated LEFT JOIN; because Address.AddressId is the primary key it yields exactly the same rows, including NULL City for customers without an address.",
    "FindOpenInvoicesOf2025 and FindInvoiceAges are written as native T-SQL (em.createNativeQuery) because they need the T-SQL DATEDIFF(day, ...) function and a T-SQL date literal; JPQL has no portable, guaranteed equivalent, and the surrounding SQL text is kept as in the input with the {{schema}} placeholder.",
    "FindInvoiceAges: the source column label [Paid?] had to be shortened to [Paid]. Hibernate parses the text of a native query and treats a literal '?' as a positional parameter marker even inside a [...] delimited identifier, so the original text failed with QueryParameterException ('No argument for ordinal parameter ?1'), and the task allows no parameters to be bound. Only the label differs from the source; the select list, its order, its expressions and the returned values (InvoiceId, DATEDIFF(day, IssuedAt, PaidAt), 'no'/'yes') are exactly as in the input, and the caller compares row values.",
    "The JPQL/SQL text is repeated inside each Java file (as a constant) because the caller compiles the Java file on its own together with the entity classes; the .jpql/.sql files carry the same statement as required by the form.",
    "Query methods return jakarta.persistence.Query built with em.createQuery(jpql) / em.createNativeQuery(sql), never executed, with no parameters bound."
  ]
}
```