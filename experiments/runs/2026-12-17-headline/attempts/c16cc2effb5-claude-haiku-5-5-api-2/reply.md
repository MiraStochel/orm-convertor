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

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "IsoCode", nullable = false)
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

    @Column(name = "City", nullable = false)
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

    @Column(name = "Name", nullable = false)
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

    private static final String JPQL = """
        select a.AddressId, a.City, co.Name
        from Address a
        join Country co on co.CountryId = a.Country
        """;

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL = """
        select c.CustomerId, c.Name, a.City
        from Customer c
        left join Address a on a.AddressId = c.Address
        """;

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL = """
        select co.Name, sum(i.Total)
        from Invoice i
        join Customer c on c.CustomerId = i.Customer
        join Address a on a.AddressId = c.Address
        join Country co on co.CountryId = a.Country
        group by co.Name
        """;

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL = """
        select c.CustomerId, c.Name
        from Customer c
        where c.Address in (
            select a.AddressId
            from Address a
            join Country co on co.CountryId = a.Country
            where co.IsoCode = 'CZ')
        """;

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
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
    where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    private static final String JPQL = """
        select i.InvoiceId, i.Total
        from Invoice i
        where i.IssuedAt >= local datetime 2025-01-01T00:00:00
          and i.PaidAt is null
        """;

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```text
select i.InvoiceId, i.Total
from Invoice i
where i.IssuedAt >= local datetime 2025-01-01T00:00:00
  and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    private static final String SQL = """
        SELECT i.InvoiceId AS [Invoice],
               DATEDIFF(day, i.IssuedAt, i.PaidAt) AS [Days to pay],
               CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
        FROM [{{schema}}].[Invoice] AS i
        """;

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
FROM [{{schema}}].[Invoice] AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    private static final String JPQL = """
        select i.InvoiceId, c.Name, i.Total
        from Invoice i
        join Customer c on c.CustomerId = i.Customer
        where i.PaidAt is null
        """;

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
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
  "model": "Claude (Anthropic); exact version not reported by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Billing, the namespace of the input.",
    "Entities map scalar columns only; no Hibernate associations are declared, and every join is written as an explicit entity join with an ON clause.",
    "Nullable columns (Customer.Address, Invoice.PaidAt) map to Integer and LocalDateTime; NOT NULL columns map to primitive int or non-null types. Total maps to BigDecimal with precision 18 and scale 2.",
    "Entity names are the class names (Country, Address, Customer, Invoice); the table annotations name the tables in schema {{schema}}.",
    "Method names equal the query names, so each Java method has the same name as its class and file; the JPQL text is embedded as a constant and also written to its .jpql file.",
    "FindOpenInvoicesOf2025 compares IssuedAt with the JPQL temporal literal local datetime 2025-01-01T00:00:00, which equals the SQL string literal '2025-01-01' under datetime2 conversion.",
    "FindInvoiceAges is written as native SQL because DATEDIFF with a datepart keyword has no clean JPQL form; its alias [Paid?] is renamed to [Paid] because a question mark inside a native query can be read as a positional parameter. Column aliases are not part of the projection values, so the rows are unchanged.",
    "No ORDER BY is added to any query, because the source SQL has none; row order is therefore left to the database, as in the source.",
    "Sums in FindRevenueByCountry are returned as BigDecimal, which keeps the scale of DECIMAL(18,2).",
    "Length, nationalized-character and other column type details are left to Hibernate defaults, since no DDL is generated and the queries only read data.",
    "The query methods return the raw jakarta.persistence.Query, because every query returns a projection of Object[] rows."
  ]
}
```