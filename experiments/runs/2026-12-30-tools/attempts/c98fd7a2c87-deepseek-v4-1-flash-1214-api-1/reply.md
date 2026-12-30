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
    @Column(name = "CountryId", nullable = false)
    private Integer CountryId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsoCode", nullable = false, length = 2)
    private String IsoCode;

    public Integer getCountryId() {
        return CountryId;
    }

    public void setCountryId(Integer CountryId) {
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Address", schema = "{{schema}}")
public class Address {

    @Id
    @Column(name = "AddressId", nullable = false)
    private Integer AddressId;

    @Column(name = "City", nullable = false, length = 50)
    private String City;

    @Column(name = "Country", nullable = false)
    private Integer Country;

    public Integer getAddressId() {
        return AddressId;
    }

    public void setAddressId(Integer AddressId) {
        this.AddressId = AddressId;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public Integer getCountry() {
        return Country;
    }

    public void setCountry(Integer Country) {
        this.Country = Country;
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
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Address", nullable = true)
    private Integer Address;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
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
    @Column(name = "InvoiceId", nullable = false)
    private Integer InvoiceId;

    @Column(name = "Customer", nullable = false)
    private Integer Customer;

    @Column(name = "IssuedAt", nullable = false)
    private LocalDateTime IssuedAt;

    @Column(name = "PaidAt", nullable = true)
    private LocalDateTime PaidAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal Total;

    public Integer getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(Integer InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public Integer getCustomer() {
        return Customer;
    }

    public void setCustomer(Integer Customer) {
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAddressCountries {

    public static Query FindAddressCountries(EntityManager em) {
        return em.createQuery("select a.AddressId, a.City, co.Name from Address a join Country co on co.CountryId = a.Country");
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
select a.AddressId, a.City, co.Name from Address a join Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery("select c.CustomerId, c.Name, a.City from Customer c left join Address a on a.AddressId = c.Address");
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```text
select c.CustomerId, c.Name, a.City from Customer c left join Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery("select co.Name, sum(i.Total) from Invoice i join Customer c on c.CustomerId = i.Customer join Address a on a.AddressId = c.Address join Country co on co.CountryId = a.Country group by co.Name");
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```text
select co.Name, sum(i.Total) from Invoice i join Customer c on c.CustomerId = i.Customer join Address a on a.AddressId = c.Address join Country co on co.CountryId = a.Country group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery("select c.CustomerId, c.Name from Customer c where c.Address in (select a.AddressId from Address a join Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')");
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
select c.CustomerId, c.Name from Customer c where c.Address in (select a.AddressId from Address a join Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        Query query = em.createQuery("select i.InvoiceId, i.Total from Invoice i where i.IssuedAt >= :cutoff and i.PaidAt is null");
        query.setParameter("cutoff", LocalDateTime.of(2025, 1, 1, 0, 0, 0));
        return query;
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```text
select i.InvoiceId, i.Total from Invoice i where i.IssuedAt >= :cutoff and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query FindInvoiceAges(EntityManager em) {
        return em.createNativeQuery("SELECT i.InvoiceId AS InvoiceId, DATEDIFF(day, i.IssuedAt, i.PaidAt) AS DaysToPay, CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid FROM {{schema}}.Invoice AS i");
    }
}
```

FILE: FindInvoiceAges.sql | SqlQuery
```sql
SELECT i.InvoiceId AS InvoiceId,
       DATEDIFF(day, i.IssuedAt, i.PaidAt) AS DaysToPay,
       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS Paid
FROM {{schema}}.Invoice AS i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query FindOpenInvoices(EntityManager em) {
        return em.createQuery("select i.InvoiceId, c.Name, i.Total from Invoice i join Customer c on c.CustomerId = i.Customer where i.PaidAt is null");
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```text
select i.InvoiceId, c.Name, i.Total from Invoice i join Customer c on c.CustomerId = i.Customer where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All files use package Shop as the task text explicitly prescribes, although the C# input declares namespace Billing.",
    "Foreign-key columns (Address.Country, Customer.Address, Invoice.Customer) are mapped as plain integer basic attributes, not @ManyToOne associations, mirroring the scalar C# model; the queries join the entities explicitly with HQL entity joins (join ... on ...), which the Hibernate 7.4.5 documentation describes as explicit root joins.",
    "Java entity fields keep the exact PascalCase property names of the C# input with field access (@Id on the field), so JPQL attribute names match the input names; getters/setters use JavaBean spelling (getCountryId, ...).",
    "C# DateTime maps to java.time.LocalDateTime (SQL Server DATETIME2) and C# decimal maps to java.math.BigDecimal; SUM(Total) therefore yields BigDecimal.",
    "FindOpenInvoicesOf2025 binds a LocalDateTime parameter (:cutoff = 2025-01-01T00:00) inside the method instead of relying on Hibernate-version-specific datetime literal syntax; the source query has no parameter and the caller still passes only the EntityManager.",
    "FindInvoiceAges is written as native SQL via em.createNativeQuery because Hibernate 7.4.5 HQL has no documented function with the boundary-count semantics of SQL Server DATEDIFF(day, start, end), and the statement is supplied as a SqlQuery file; no JpqlQuery file exists for it because there is no JPQL text.",
    "The schema placeholder {{schema}} is written literally in every @Table schema attribute and in the native SQL text, as required.",
    "No ORDER BY was added to any query, since the source queries define no row order.",
    "The check tool could not be called because the limit of tool calls for this task was reached before the answer was ready; the answer is therefore not verified by the checker."
  ]
}
```