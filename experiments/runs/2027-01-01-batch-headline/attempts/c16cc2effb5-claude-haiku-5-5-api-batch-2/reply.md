FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Country", schema = "{{schema}}")
public class Country {

    @Id
    @Column(name = "CountryId", nullable = false)
    private int CountryId;

    @Nationalized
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private int AddressId;

    @Nationalized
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address")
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
    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "Customer", nullable = false)
    private int Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt")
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

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery("""
            select a.AddressId, a.City, co.Name
            from Address a
            join Country co on co.CountryId = a.Country
            """);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
select a.AddressId, a.City, co.Name
from Address a
join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery("""
            select c.CustomerId, c.Name, a.City
            from Customer c
            left join Address a on a.AddressId = c.Address
            """);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
select c.CustomerId, c.Name, a.City
from Customer c
left join Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createNativeQuery("""
            SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
            FROM {{schema}}.Invoice AS i
            INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
            INNER JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
            INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
            GROUP BY co.Name
            """);
    }
}
```

FILE: FindRevenueByCountry.sql | SqlQuery
```sql
SELECT co.Name AS CountryName, SUM(i.Total) AS Revenue
FROM {{schema}}.Invoice AS i
INNER JOIN {{schema}}.Customer AS c ON c.CustomerId = i.Customer
INNER JOIN {{schema}}.Address AS a ON a.AddressId = c.Address
INNER JOIN {{schema}}.Country AS co ON co.CountryId = a.Country
GROUP BY co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery("""
            select c.CustomerId, c.Name
            from Customer c
            where c.Address in (
                select a.AddressId
                from Address a
                join Country co on co.CountryId = a.Country
                where co.IsoCode = 'CZ'
            )
            """);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
select c.CustomerId, c.Name
from Customer c
where c.Address in (
    select a.AddressId
    from Address a
    join Country co on co.CountryId = a.Country
    where co.IsoCode = 'CZ'
)
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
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

    public static Query findInvoiceAges(EntityManager em) {
        return em.createNativeQuery("""
            SELECT i.InvoiceId AS [Invoice],
                   DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                   CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS "Paid?"
            FROM {{schema}}.Invoice AS i
            """);
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS [Invoice],
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS "Paid?"
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery("""
            select i.InvoiceId, c.Name, i.Total
            from Invoice i
            join Customer c on c.CustomerId = i.Customer
            where i.PaidAt is null
            """);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
select i.InvoiceId, c.Name, i.Total
from Invoice i
join Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input.",
    "Entities map the foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) as plain scalar columns, not as associations, so the joins stay as explicit ON-clause joins that match the source SQL.",
    "Java field and property names keep the input spelling (CountryId, Name, ...), with getters and setters named from them; the query classes are named after the source files and their methods use the lower-camel form of the query name.",
    "Types: INT as int (Integer where nullable), NVARCHAR with @Nationalized, VARCHAR as String, DATETIME2(0) as LocalDateTime, DECIMAL(18,2) as BigDecimal with precision 18 and scale 2. Length and nullable attributes are informational only, since the caller runs no schema validation.",
    "FindAddressCountries, FindCustomerCities, FindCzechCustomers and FindOpenInvoices are JPQL queries, run with createQuery, using entity joins with ON clauses and no associations.",
    "FindRevenueByCountry, FindOpenInvoicesOf2025 and FindInvoiceAges are native SQL queries, run with createNativeQuery and written with the source SQL, so that SUM, DATEDIFF, CASE and the date literal keep SQL Server's own types and semantics.",
    "In FindInvoiceAges the alias Paid? is written in double quotes instead of brackets, so that Hibernate's native-SQL parser does not read the ? as a parameter marker. It is valid T-SQL with QUOTED_IDENTIFIER on, and only the column label changes.",
    "The source queries have no ORDER BY, so the row order is unspecified; the rows are assumed to be compared as a multiset, or in the order the database returns them.",
    "The query text is embedded in each Java file as a text block and also given as its own .jpql or .sql file; the two copies are identical apart from the surrounding Java.",
    "{{schema}} is written unbracketed in the native SQL, as in the input, and inside the @Table schema attribute.",
    "Entity ids are assigned by the application, so no generation strategy is declared.",
    "No configuration, persistence.xml or connection string is provided, as the rules require."
  ]
}
```