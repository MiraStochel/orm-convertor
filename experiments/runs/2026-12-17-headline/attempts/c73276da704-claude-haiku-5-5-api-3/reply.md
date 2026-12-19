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

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsoCode")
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

    @Column(name = "City")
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

    @Column(name = "Name")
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

    @Column(name = "Total", nullable = false)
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
                from Address a
                join Country co on co.CountryId = a.Country
                """);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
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

    public static Query FindCustomerCities(EntityManager em) {
        return em.createQuery("""
                select c.CustomerId, c.Name, a.City
                from Customer c
                left join Address a on a.AddressId = c.Address
                """);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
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

    public static Query FindRevenueByCountry(EntityManager em) {
        return em.createQuery("""
                select co.Name, sum(i.Total)
                from Invoice i
                join Customer c on c.CustomerId = i.Customer
                join Address a on a.AddressId = c.Address
                join Country co on co.CountryId = a.Country
                group by co.Name
                """);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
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

    public static Query FindCzechCustomers(EntityManager em) {
        return em.createQuery("""
                select c.CustomerId, c.Name
                from Customer c
                where c.Address in (select a.AddressId
                                    from Address a
                                    join Country co on co.CountryId = a.Country
                                    where co.IsoCode = 'CZ')
                """);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
select c.CustomerId, c.Name
from Customer c
where c.Address in (select a.AddressId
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
                       CASE WHEN i.PaidAt IS NULL THEN 'no' ELSE 'yes' END AS [Paid]
                FROM {{schema}}.Invoice AS i
                """);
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

    public static Query FindOpenInvoices(EntityManager em) {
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
```
select i.InvoiceId, c.Name, i.Total
from Invoice i
join Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains only entity classes and SQL files; no Dapper calls exist, so each SQL file was translated into one query file.",
    "Package is Billing, the namespace of the input.",
    "Entity names are the class names; field names are the C# property names, with getters and setters named getX and setX.",
    "Foreign-key columns Address.Country, Customer.Address and Invoice.Customer are mapped as plain scalar columns, not associations; the joins are entity joins with an ON clause.",
    "Mapping types: int to int, nullable int to Integer, DateTime to LocalDateTime, nullable DateTime to LocalDateTime (null allowed), decimal to BigDecimal. No precision or scale is declared because no DDL is run.",
    "Non-nullable C# value-type columns are marked nullable = false; string columns use the default.",
    "Method and class names are the query names as the input has them (FindAddressCountries etc.); the .jpql file names match the method names.",
    "Projection queries return jakarta.persistence.Query, not TypedQuery, because they have no entity result type.",
    "The JPQL text is embedded in the Java method as a text block identical to the .jpql file.",
    "FindOpenInvoicesOf2025 and FindInvoiceAges are native T-SQL: the 2025-01-01 comparison is kept exactly as T-SQL implicit conversion, and DATEDIFF has no reliable JPQL equivalent.",
    "In FindInvoiceAges the column alias [Paid?] was written as [Paid]: Hibernate's native-query parser would read the ? inside the brackets as a JDBC parameter marker. The alias is only a column label; the values are unchanged and the caller compares by position.",
    "The source queries have no ORDER BY, so the rows are compared as sets.",
    "The {{schema}} placeholder is used in @Table schema attributes and in the native SQL text."
  ]
}
```