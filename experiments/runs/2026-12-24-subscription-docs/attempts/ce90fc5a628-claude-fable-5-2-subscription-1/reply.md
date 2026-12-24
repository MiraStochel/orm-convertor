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

    @Column(name = "Address")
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

    @Column(name = "PaidAt")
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
                select a.AddressId as AddressId, a.City as City, co.Name as CountryName
                from Address a
                join Billing.Country co on co.CountryId = a.Country
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```text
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
```text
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
```text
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
                where c.Address in (
                    select a.AddressId
                    from Address a
                    join Billing.Country co on co.CountryId = a.Country
                    where co.IsoCode = 'CZ'
                )
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```text
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.Address in (
    select a.AddressId
    from Address a
    join Billing.Country co on co.CountryId = a.Country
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
```text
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
                select i.InvoiceId,
                       cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer),
                       case when i.PaidAt is null then 'no' else 'yes' end
                from Invoice i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```text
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
```text
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Invoice i
join Billing.Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an account context (a system reminder holding the user's e-mail address); it was ignored and is not used anywhere in the answer.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7 and on the documentation excerpts in the message.",
    "The package is 'Billing', the namespace of the input, read from the rule 'package Shop; - the namespace of the input where it has one'. All entity and query classes are in this package.",
    "The foreign key columns Address.Country, Customer.Address and Invoice.Customer stay scalar properties (int / Integer) with the names and types of the Dapper classes; they are not turned into @ManyToOne associations. The joins are therefore HQL entity joins with an explicit 'on' condition, as in the source SQL.",
    "The joined entities are written with their fully qualified names (Billing.Country, Billing.Address, Billing.Customer). Each of these scalar properties has the same name as the entity joined in the query, and HQL would, as far as I recall, resolve the unqualified name in a join as the attribute of the preceding root or join (a basic attribute, which cannot be joined) and not as the entity. Root entities in 'from' are resolved as entity names and stay unqualified.",
    "Entities use field access (annotations on the fields); the fields keep the PascalCase names of the input, so the HQL attribute names are CountryId, Name, IsoCode, and so on. Getters and setters are getX / setX.",
    "Each query class is named after the query (for example FindOpenInvoices) and its single public static method has the same name with a lower-case first letter (findOpenInvoices), following the 'methodName' / 'MethodName.jpql' pattern of the message.",
    "All queries are HQL projections created with em.createQuery(jpql) and returned as jakarta.persistence.Query; there is no native SQL, hence no SqlQuery file.",
    "Select aliases are kept where they are valid HQL identifiers. In FindInvoiceAges the aliases [Invoice], [Days to pay] and [Paid?] are omitted because they are not plain identifiers (and 'Invoice' is also an entity name); the rows are Object[] in select-list order, so aliases do not affect the result.",
    "DATEDIFF(day, IssuedAt, PaidAt) is translated as cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer). On SQLServerDialect this renders as datediff or datediff_big with unit day, which counts day boundaries like the source; the cast returns the value as Integer like the int of the source, and NULL when PaidAt is NULL.",
    "The string literal '2025-01-01' compared with the DATETIME2 column is translated as the HQL datetime literal 2025-01-01 00:00:00, the value SQL Server converts the string to.",
    "SUM(Total) is returned as java.math.BigDecimal with scale 2; Total is BigDecimal, IssuedAt and PaidAt are java.time.LocalDateTime, and the case expression returns the strings 'no' and 'yes'.",
    "The NVARCHAR columns (Country.Name, Address.City, Customer.Name) are marked @Nationalized; Country.IsoCode (VARCHAR) is not, so the literal 'CZ' is compared as a varchar literal as in the source.",
    "The source queries have no ORDER BY, so none was added; the row order is unspecified in both versions.",
    "The placeholder {{schema}} appears only in the schema attribute of @Table of each entity; the HQL texts name entities, not tables, so they contain no schema."
  ]
}
```