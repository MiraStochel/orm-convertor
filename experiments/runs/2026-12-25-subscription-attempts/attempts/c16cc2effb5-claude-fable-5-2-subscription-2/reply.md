FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Country")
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
        return this.CountryId;
    }

    public void setCountryId(int value) {
        this.CountryId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getIsoCode() {
        return this.IsoCode;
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

@Entity(name = "Address")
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
        return this.AddressId;
    }

    public void setAddressId(int value) {
        this.AddressId = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public int getCountry() {
        return this.Country;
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

@Entity(name = "Customer")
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

    public Customer() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAddress() {
        return this.Address;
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

@Entity(name = "Invoice")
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

    public Invoice() {
    }

    public int getInvoiceId() {
        return this.InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getCustomer() {
        return this.Customer;
    }

    public void setCustomer(int value) {
        this.Customer = value;
    }

    public LocalDateTime getIssuedAt() {
        return this.IssuedAt;
    }

    public void setIssuedAt(LocalDateTime value) {
        this.IssuedAt = value;
    }

    public LocalDateTime getPaidAt() {
        return this.PaidAt;
    }

    public void setPaidAt(LocalDateTime value) {
        this.PaidAt = value;
    }

    public BigDecimal getTotal() {
        return this.Total;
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
                select a.AddressId, a.City, co.Name
                from Address a
                join Country co on co.CountryId = a.Country""";
        return em.createQuery(jpql);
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

    public static Query findCustomerCities(EntityManager em) {
        String jpql = """
                select c.CustomerId, c.Name, a.City
                from Customer c
                left join Address a on a.AddressId = c.Address""";
        return em.createQuery(jpql);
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

    public static Query findRevenueByCountry(EntityManager em) {
        String jpql = """
                select co.Name, sum(i.Total)
                from Invoice i
                join Customer c on c.CustomerId = i.Customer
                join Address a on a.AddressId = c.Address
                join Country co on co.CountryId = a.Country
                group by co.Name""";
        return em.createQuery(jpql);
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

    public static Query findCzechCustomers(EntityManager em) {
        String jpql = """
                select c.CustomerId, c.Name
                from Customer c
                where c.Address in (select a.AddressId
                                    from Address a
                                    join Country co on co.CountryId = a.Country
                                    where co.IsoCode = 'CZ')""";
        return em.createQuery(jpql);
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

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        String jpql = """
                select i.InvoiceId, i.Total
                from Invoice i
                where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
select i.InvoiceId, i.Total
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
                select i.InvoiceId,
                       cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer),
                       case when i.PaidAt is null then 'no' else 'yes' end
                from Invoice i""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```
select i.InvoiceId,
       cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer),
       case when i.PaidAt is null then 'no' else 'yes' end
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
                select i.InvoiceId, c.Name, i.Total
                from Invoice i
                join Customer c on c.CustomerId = i.Customer
                where i.PaidAt is null""";
        return em.createQuery(jpql);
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface describing the agent identity, the model name, the current date and the local environment (working directory, platform, shell, OS version). Only the model name was used, to fill the 'model' field; the rest was ignored.",
    "An automatically attached system reminder containing the user's e-mail address. It was ignored and is not used anywhere in the translation."
  ],
  "assumptions": [
    "The input declares the namespace 'Billing', so every Java file uses 'package Billing;' instead of the example package 'Shop' (the task says the package is the namespace of the input where it has one).",
    "The four C# classes of Billing.cs are split into one Java file per class (Country, Address, Customer, Invoice).",
    "Property names are kept exactly as in the input (PascalCase). The entities use field access (@Id on the field), so the Hibernate attribute names are 'CountryId', 'Name', 'Address' and so on; getters and setters are getX/setX.",
    "The foreign-key properties Address.Country, Customer.Address and Invoice.Customer stay scalar columns (int / Integer) as in the Dapper classes and are not turned into @ManyToOne associations. The joins are HQL entity joins with an explicit ON condition, which mirror the source SQL joins one to one.",
    "C# int maps to Java int, int? to Integer, string to String, DateTime / DateTime? to java.time.LocalDateTime (DATETIME2(0)), decimal to java.math.BigDecimal (precision 18, scale 2).",
    "The NVARCHAR columns (Country.Name, Address.City, Customer.Name) are marked with org.hibernate.annotations.Nationalized. The VARCHAR column Country.IsoCode is not, so the literal 'CZ' is compared as a plain varchar literal as in the source.",
    "Every @Table carries schema = \"{{schema}}\"; the JPQL texts carry no schema because they name entities.",
    "Query classes and files keep the query names of the input (for example FindAddressCountries). The single public static method in each class has the same name in Java camelCase (findAddressCountries), following the 'methodName' / 'MethodName.jpql' pattern of the task.",
    "Each query method returns jakarta.persistence.Query from em.createQuery(jpql), without running it. Every select list has at least two items, so each row is an Object[] in the order of the source select list.",
    "The column aliases of the source SQL (including [Invoice], [Days to pay], [Paid?]) are omitted in JPQL, because the rows are compared by position and aliases with spaces or '?' are not valid HQL identifiers.",
    "FindOpenInvoicesOf2025: the T-SQL string literal '2025-01-01', which is implicitly converted to datetime2 midnight, is written as the HQL literal 'datetime 2025-01-01 00:00:00'. Hibernate renders it on SQL Server as a cast to datetime2, which is the same boundary value.",
    "FindInvoiceAges: DATEDIFF(day, IssuedAt, PaidAt) is written as the HQL function timestampdiff(day, ...), which SQLServerDialect renders as datediff(day, ...), so the day-boundary semantics and the NULL result for unpaid invoices are kept. It is wrapped in cast(... as Integer) so the value arrives as a java.lang.Integer matching the T-SQL int rather than a Long.",
    "FindRevenueByCountry: sum(i.Total) yields java.math.BigDecimal, corresponding to the decimal the source query returns. Grouping is done by the database under the same collation.",
    "No query has an ORDER BY in the source, so none was added; the row order is left to the database, as in the source.",
    "No native SQL was needed, so there is no SqlQuery file.",
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7.x and HQL only."
  ]
}
```