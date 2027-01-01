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

    public static Query findAddressCountries(EntityManager em) {
        final String jpql = """
            select a.AddressId, a.City, co.Name
            from Address a
            join Country co on co.CountryId = a.Country
            """;
        return em.createQuery(jpql);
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
        final String jpql = """
            select c.CustomerId, c.Name, a.City
            from Customer c
            left join Address a on a.AddressId = c.Address
            """;
        return em.createQuery(jpql);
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
        final String jpql = """
            select co.Name, sum(i.Total)
            from Invoice i
            join Customer c on c.CustomerId = i.Customer
            join Address a on a.AddressId = c.Address
            join Country co on co.CountryId = a.Country
            group by co.Name
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
select co.Name, sum(i.Total)
from Invoice i
join Customer c on c.CustomerId = i.Customer
join Address a on a.AddressId = c.Address
join Country co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        final String jpql = """
            select c.CustomerId, c.Name
            from Customer c
            where c.Address in (
                select a.AddressId
                from Address a
                join Country co on co.CountryId = a.Country
                where co.IsoCode = 'CZ'
            )
            """;
        return em.createQuery(jpql);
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
        final String jpql = """
            select i.InvoiceId, i.Total
            from Invoice i
            where i.IssuedAt >= datetime 2025-01-01 00:00:00
              and i.PaidAt is null
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```text
select i.InvoiceId, i.Total
from Invoice i
where i.IssuedAt >= datetime 2025-01-01 00:00:00
  and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        final String sql = """
            SELECT i.InvoiceId AS [Invoice],
                   DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
                   CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS 'Paid?'
            FROM {{schema}}.Invoice AS i
            """;
        return em.createNativeQuery(sql);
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

    public static Query findOpenInvoices(EntityManager em) {
        final String jpql = """
            select i.InvoiceId, c.Name, i.Total
            from Invoice i
            join Customer c on c.CustomerId = i.Customer
            where i.PaidAt is null
            """;
        return em.createQuery(jpql);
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
  "model": "Claude (Anthropic large language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has namespace Billing, so the package of every Java file is Billing, not Shop; the example in the rules was read as a placeholder.",
    "Property and field names are kept exactly as the input spells them (PascalCase), with field access because @Id sits on the fields; getters and setters follow the same names.",
    "Address.Country, Customer.Address and Invoice.Customer are mapped as basic columns, not as associations, so the SQL join conditions and the query shapes stay the same as in the input.",
    "The primary keys are plain INT columns without IDENTITY, so @Id has no @GeneratedValue.",
    "NVARCHAR columns carry @Nationalized so that Hibernate maps them as nationalized; VARCHAR(2) does not. The mapping is not used for DDL here, so it only matters for binding.",
    "LocalDateTime is used for DATETIME2(0) and BigDecimal with precision 18 and scale 2 for DECIMAL(18,2).",
    "All seven queries return projections, so each returns a raw jakarta.persistence.Query and the Java files import Query and EntityManager; no TypedQuery is needed.",
    "FindOpenInvoicesOf2025 uses the HQL datetime literal 'datetime 2025-01-01 00:00:00' in place of the T-SQL string '2025-01-01'. Under SQL Server's implicit conversion both mean midnight of 2025-01-01 as datetime2, so the rows are the same.",
    "FindInvoiceAges is native SQL because DATEDIFF(day, ...) counts day boundaries, which HQL's duration arithmetic does not reproduce. Its SQL file is the same text as the input with the schema placeholder.",
    "In FindInvoiceAges the alias Paid? is written as the single-quoted T-SQL alias 'Paid?' so that Hibernate's native query parser does not read the question mark as a positional JDBC parameter. The column alias changes, but the row values do not.",
    "The source queries have no ORDER BY, so none is added; row order is not guaranteed by either side.",
    "The query methods take EntityManager only, since none of the queries has parameters.",
    "Each query method is the camel-cased form of its file name, and the JPQL text is the same in the Java text block and in the .jpql file."
  ]
}
```