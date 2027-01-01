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

    public void setCountryId(int value) {
        this.CountryId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getIsoCode() {
        return IsoCode;
    }

    public void setIsoCode(String value) {
        this.IsoCode = value;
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

    public void setAddressId(int value) {
        this.AddressId = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public int getCountry() {
        return Country;
    }

    public void setCountry(int value) {
        this.Country = value;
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

    @Column(name = "Address")
    private Integer Address;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAddress() {
        return Address;
    }

    public void setAddress(Integer value) {
        this.Address = value;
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

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getCustomer() {
        return Customer;
    }

    public void setCustomer(int value) {
        this.Customer = value;
    }

    public LocalDateTime getIssuedAt() {
        return IssuedAt;
    }

    public void setIssuedAt(LocalDateTime value) {
        this.IssuedAt = value;
    }

    public LocalDateTime getPaidAt() {
        return PaidAt;
    }

    public void setPaidAt(LocalDateTime value) {
        this.PaidAt = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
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
        String jpql = """
                select a.AddressId as AddressId, a.City as City, co.Name as CountryName
                from Address a
                join Billing.Country co on co.CountryId = a.Country
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
from Address a
join Billing.Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query findCustomerCities(EntityManager em) {
        String jpql = """
                select c.CustomerId as CustomerId, c.Name as Name, a.City as City
                from Customer c
                left join Billing.Address a on a.AddressId = c.Address
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City
from Customer c
left join Billing.Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = """
                select co.Name as CountryName, sum(i.Total) as Revenue
                from Invoice i
                join Billing.Customer c on c.CustomerId = i.Customer
                join Billing.Address a on a.AddressId = c.Address
                join Billing.Country co on co.CountryId = a.Country
                group by co.Name
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
select co.Name as CountryName, sum(i.Total) as Revenue
from Invoice i
join Billing.Customer c on c.CustomerId = i.Customer
join Billing.Address a on a.AddressId = c.Address
join Billing.Country co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = """
                select c.CustomerId as CustomerId, c.Name as Name
                from Customer c
                where c.Address in (select a.AddressId
                                    from Address a
                                    join Billing.Country co on co.CountryId = a.Country
                                    where co.IsoCode = 'CZ')
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.Address in (select a.AddressId
                    from Address a
                    join Billing.Country co on co.CountryId = a.Country
                    where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
                select i.InvoiceId as InvoiceId, i.Total as Total
                from Invoice i
                where i.IssuedAt >= local datetime 2025-01-01 00:00:00 and i.PaidAt is null
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total
from Invoice i
where i.IssuedAt >= local datetime 2025-01-01 00:00:00 and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    public static Query findInvoiceAges(EntityManager em) {
        String jpql = """
                select i.InvoiceId as Invoice,
                       cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer) as DaysToPay,
                       case when i.PaidAt is null then 'no' else 'yes' end as Paid
                from Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
select i.InvoiceId as Invoice,
       cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer) as DaysToPay,
       case when i.PaidAt is null then 'no' else 'yes' end as Paid
from Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    public static Query findOpenInvoices(EntityManager em) {
        String jpql = """
                select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
                from Invoice i
                join Billing.Customer c on c.CustomerId = i.Customer
                where i.PaidAt is null
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Invoice i
join Billing.Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "I did not compile or run this code; it is written from knowledge of Hibernate ORM 7 and from the check result given in the message.",
    "The package is Billing, the namespace of the input.",
    "The property names keep the input's spelling (CountryId, Name, ...) as persistent field names with field access, because Hibernate does not require another spelling; JPQL paths are case-sensitive and use the same spelling.",
    "The foreign key columns (Address.Country, Customer.Address, Invoice.Customer) stay plain integer properties as in the input, not associations; the queries therefore use Hibernate's entity joins with an ON condition.",
    "These properties have the same names as the entities they refer to, and Hibernate resolves a simple name after JOIN as an attribute of an entity already in the FROM clause before it tries an entity name. The joined entities are therefore written with their fully qualified names (Billing.Country, Billing.Address, Billing.Customer), which no attribute matches. Root entities in FROM keep their simple names, as they are not resolved as attributes.",
    "NOT NULL int columns map to int, the nullable Customer.Address to Integer, DATETIME2(0) to java.time.LocalDateTime and DECIMAL(18,2) to java.math.BigDecimal.",
    "Each query class and its .jpql file carry the name of the source query; the static method has the same name with a lower-case first letter, following the Java convention.",
    "In FindOpenInvoicesOf2025 the string '2025-01-01' became an HQL local datetime literal at midnight, which is the value SQL Server converts the string to. The source has no upper bound on IssuedAt despite the query's name, and none was added.",
    "In FindInvoiceAges, DATEDIFF(day, ...) became timestampdiff(day, ...); the cast to Integer keeps the int type of the source column, since HQL types the function as Long.",
    "The column aliases [Days to pay] and [Paid?] are not plain HQL identifiers and became DaysToPay and Paid; the rows are read by position as Object[], so their values are unaffected.",
    "No source query has an ORDER BY, so none was added and the row order is unspecified, as in the source."
  ]
}
```