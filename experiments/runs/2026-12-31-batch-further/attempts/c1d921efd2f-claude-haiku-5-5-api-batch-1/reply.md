FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId", nullable = false)
    private int CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public int getCountryId() {
        return CountryId;
    }

    public void setCountryId(int CountryId) {
        this.CountryId = CountryId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String IsoCode) {
        this.IsoCode = IsoCode;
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
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private int Country;

    public int getAddressId() {
        return AddressId;
    }

    public void setAddressId(int AddressId) {
        this.AddressId = AddressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int Country) {
        this.Country = Country;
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
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer Address) {
        this.Address = Address;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Billing;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true)
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int Customer) {
        this.Customer = Customer;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime IssuedAt) {
        this.IssuedAt = IssuedAt;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime PaidAt) {
        this.PaidAt = PaidAt;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
    }
}
```

FILE: FindAddressCountries.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery("""
            select a.AddressId, a.City, co.Name
            from Address a, Country co
            where co.CountryId = a.Country
            """);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
select a.AddressId, a.City, co.Name
from Address a, Country co
where co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery("""
            select c.CustomerId, c.Name, (select a.City from Address a where a.AddressId = c.Address)
            from Customer c
            """);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
select c.CustomerId, c.Name, (select a.City from Address a where a.AddressId = c.Address)
from Customer c
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery("""
            select co.Name, sum(i.Total)
            from Invoice i, Customer c, Address a, Country co
            where c.CustomerId = i.Customer
              and a.AddressId = c.Address
              and co.CountryId = a.Country
            group by co.Name
            """);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
select co.Name, sum(i.Total)
from Invoice i, Customer c, Address a, Country co
where c.CustomerId = i.Customer
  and a.AddressId = c.Address
  and co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery("""
            select c.CustomerId, c.Name
            from Customer c
            where c.Address in (
                select a.AddressId
                from Address a, Country co
                where co.CountryId = a.Country and co.IsoCode = 'CZ'
            )
            """);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
select c.CustomerId, c.Name
from Customer c
where c.Address in (
    select a.AddressId
    from Address a, Country co
    where co.CountryId = a.Country and co.IsoCode = 'CZ'
)
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        return em.createNativeQuery("""
            SELECT i.InvoiceId AS InvoiceId, i.Total AS Total
            FROM {{schema}}.Invoice AS i
            WHERE i.IssuedAt >= '2025-01-01' AND i.PaidAt IS NULL
            """);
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

    public static Query FindInvoiceAges(EntityManager em) {
        return em.createNativeQuery("""
            SELECT i.InvoiceId AS [Invoice],
                   DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                   CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS 'Paid?'
            FROM {{schema}}.Invoice AS i
            """);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS 'Paid?'
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery("""
            select i.InvoiceId, c.Name, i.Total
            from Invoice i, Customer c
            where c.CustomerId = i.Customer
              and i.PaidAt is null
            """);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
select i.InvoiceId, c.Name, i.Total
from Invoice i, Customer c
where c.CustomerId = i.Customer
  and i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input file.",
    "Entities map the foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) as plain basic columns, not as associations.",
    "The check showed that Hibernate resolves the target of an explicit join first as an attribute of the alias on its left, because Address.Country, Customer.Address and Invoice.Customer have the names of the joined entities. Therefore the inner joins are written as entity roots in the from clause (comma-separated), with the join condition in the where clause; this gives the same inner-join rows as the source SQL.",
    "The left join of FindCustomerCities is written as a correlated scalar subquery in the select list, returning a.City for the Address whose AddressId equals c.Address. AddressId is the primary key, so the subquery yields at most one value, and it yields null when c.Address is null or has no match, as the left join does.",
    "FindCzechCustomers uses the same comma-separated form for its inner join inside the IN subquery; the IN semantics are unchanged.",
    "Field and property names keep the input spelling (e.g. CountryId, Name, PaidAt); getters and setters follow that spelling (getCountryId, setPaidAt). Entity names are the default unqualified class names.",
    "Column mapping: INT to int or Integer (nullable columns), NVARCHAR and VARCHAR to String, DATETIME2(0) to java.time.LocalDateTime, DECIMAL(18,2) to java.math.BigDecimal. No generated ids, since the tables assign no identity.",
    "Each query method is named after its query and returns jakarta.persistence.Query, since every query returns a projection; each row is an Object[] in select-list order.",
    "FindOpenInvoicesOf2025 is native SQL, because a string literal compared with a DATETIME2 column is not a valid JPQL comparison; the SQL text is the source text with {{schema}} kept on the Invoice table. The check reported that its rows agree with the source query.",
    "FindInvoiceAges is native SQL, because DATEDIFF(day, ...) has no reliable JPQL counterpart; the alias of the third column is written as the single-quoted string alias 'Paid?', so that the question mark is not taken for a positional parameter by Hibernate's native SQL parser. The check reported that its rows agree with the source query.",
    "The native queries are expected to return Integer for INT and DATEDIFF results, BigDecimal for DECIMAL, and String for text and CASE results; the native SQL result types are not verified by running the code.",
    "FindRevenueByCountry returns SUM(Total) as a BigDecimal, with the scale that SQL Server returns for SUM of DECIMAL(18,2).",
    "The JPQL text in each JavaQuery file is identical to its JpqlQuery file, apart from the indentation of the Java text block.",
    "No query uses a parameter, and no query is run by the translation; the translation only builds the Query objects.",
    "The {{schema}} placeholder is written in the @Table annotations and in the native SQL text; the JPQL texts contain no schema, because the entities carry it."
  ]
}
```