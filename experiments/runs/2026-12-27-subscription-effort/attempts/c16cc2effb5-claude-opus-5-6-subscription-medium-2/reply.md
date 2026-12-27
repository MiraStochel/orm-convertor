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

    public Country() {
    }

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

    public Address() {
    }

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

    public Customer() {
    }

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

    public Invoice() {
    }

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
                join Country co on co.CountryId = a.Country
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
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
        String jpql = """
                select c.CustomerId as CustomerId, c.Name as Name, a.City as City
                from Customer c
                left join Address a on a.AddressId = c.Address
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City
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
        String jpql = """
                select co.Name as CountryName, sum(i.Total) as Revenue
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
```jpql
select co.Name as CountryName, sum(i.Total) as Revenue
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
        String jpql = """
                select c.CustomerId as CustomerId, c.Name as Name
                from Customer c
                where c.Address in (select a.AddressId
                                    from Address a
                                    join Country co on co.CountryId = a.Country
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
                    join Country co on co.CountryId = a.Country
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
                where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total
from Invoice i
where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null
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
                join Customer c on c.CustomerId = i.Customer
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
join Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used for the translation: the user's email address (value withheld here as private)",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, OS version, current date, general instructions on handling downloaded files)",
    "Supplied by the interface: a system prompt naming the agent and the model and giving notes on time estimates; only the model name was used, for this report"
  ],
  "assumptions": [
    "The code was neither compiled nor run; it rests on knowledge of Hibernate ORM 7 only.",
    "The C# namespace Billing becomes the Java package Billing.",
    "Property names keep the exact spelling of the input (CountryId, IssuedAt, ...) as Java field names. The entities use field access, so these are also the attribute names in the JPQL.",
    "Foreign keys stay plain int/Integer attributes, as in the input classes, instead of becoming associations. The queries therefore use entity joins with an explicit ON condition.",
    "Each query class and .jpql file keeps the name of the source query; the static method has the same name with a lower-case first letter, following the methodName pattern of the task.",
    "DATETIME2(0) is mapped to LocalDateTime, DECIMAL(18,2) to BigDecimal, and NVARCHAR columns are marked @Nationalized.",
    "The queries use HQL extensions beyond standard JPQL: entity joins, the datetime literal, timestampdiff and cast to Integer.",
    "DATEDIFF(day, ...) is written as timestampdiff(day, ...), which Hibernate is expected to render on SQL Server as datediff_big with the same day-boundary counting. The cast to Integer restores the INT type of the source column.",
    "The aliases [Days to pay] and [Paid?] became DaysToPay and Paid, because they are not plain identifiers in JPQL. Rows are read by position, so the values are unaffected.",
    "FindOpenInvoicesOf2025 has no upper date bound in the source despite its name; this was kept, so open invoices issued after 2025 are also returned.",
    "No source query has an ORDER BY, so none was added and the row order is unspecified."
  ]
}
```