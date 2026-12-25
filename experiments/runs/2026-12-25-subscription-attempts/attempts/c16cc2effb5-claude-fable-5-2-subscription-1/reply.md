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

    public static Query FindAddressCountries(EntityManager em) {
        String jpql =
                "select a.AddressId as AddressId, a.City as City, co.Name as CountryName "
                + "from Address a "
                + "inner join Billing.Country co on co.CountryId = a.Country";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
from Address a
inner join Billing.Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    public static Query FindCustomerCities(EntityManager em) {
        String jpql =
                "select c.CustomerId as CustomerId, c.Name as Name, a.City as City "
                + "from Customer c "
                + "left join Billing.Address a on a.AddressId = c.Address";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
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

    public static Query FindRevenueByCountry(EntityManager em) {
        String jpql =
                "select co.Name as CountryName, sum(i.Total) as Revenue "
                + "from Invoice i "
                + "inner join Billing.Customer c on c.CustomerId = i.Customer "
                + "inner join Billing.Address a on a.AddressId = c.Address "
                + "inner join Billing.Country co on co.CountryId = a.Country "
                + "group by co.Name";
        return em.createQuery(jpql);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
select co.Name as CountryName, sum(i.Total) as Revenue
from Invoice i
inner join Billing.Customer c on c.CustomerId = i.Customer
inner join Billing.Address a on a.AddressId = c.Address
inner join Billing.Country co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    public static Query FindCzechCustomers(EntityManager em) {
        String jpql =
                "select c.CustomerId as CustomerId, c.Name as Name "
                + "from Customer c "
                + "where c.Address in (select a.AddressId "
                + "from Address a "
                + "inner join Billing.Country co on co.CountryId = a.Country "
                + "where co.IsoCode = 'CZ')";
        return em.createQuery(jpql);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
select c.CustomerId as CustomerId, c.Name as Name
from Customer c
where c.Address in (select a.AddressId
                    from Address a
                    inner join Billing.Country co on co.CountryId = a.Country
                    where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    public static Query FindOpenInvoicesOf2025(EntityManager em) {
        String jpql =
                "select i.InvoiceId as InvoiceId, i.Total as Total "
                + "from Invoice i "
                + "where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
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

    public static Query FindInvoiceAges(EntityManager em) {
        String jpql =
                "select i.InvoiceId, "
                + "cast(timestampdiff(day, i.IssuedAt, i.PaidAt) as Integer), "
                + "case when i.PaidAt is null then 'no' else 'yes' end "
                + "from Invoice i";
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

    public static Query FindOpenInvoices(EntityManager em) {
        String jpql =
                "select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total "
                + "from Invoice i "
                + "inner join Billing.Customer c on c.CustomerId = i.Customer "
                + "where i.PaidAt is null";
        return em.createQuery(jpql);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Invoice i
inner join Billing.Customer c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date); it was ignored.",
    "The interface's system prompt named the model; it was used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and was not tested.",
    "The package of all files is 'Billing', the namespace of the input, read from the rule 'package Shop; - the namespace of the input where it has one'.",
    "The foreign-key properties Address.Country, Customer.Address and Invoice.Customer stay scalar (int / Integer) as in the input and are not turned into @ManyToOne associations; the queries join the entities explicitly with ON conditions.",
    "These three property names equal entity names. As far as I recall, Hibernate's HQL resolves an unqualified join target such as 'join Country co' first as an attribute of a FROM element (here the basic attribute Address.Country), so every joined entity is written with its fully qualified class name (Billing.Country, Billing.Address, Billing.Customer). These names depend on the package being 'Billing'. Root entities in FROM keep their simple names.",
    "The entities use field access (@Id on the field) with fields spelled exactly as the input properties (CountryId, Name, ...), so the attribute names in the queries keep the input spelling; getters and setters follow the getX/setX pattern.",
    "Each query class is named after the query and its single public static method carries the same name as the class (for example FindAddressCountries.FindAddressCountries), which is legal Java and keeps the query name; the method returns jakarta.persistence.Query because every query is a projection.",
    "Type mapping: INT NOT NULL -> int, nullable INT -> Integer, NVARCHAR -> String with @Nationalized, VARCHAR -> String, DATETIME2(0) -> java.time.LocalDateTime, DECIMAL(18,2) -> java.math.BigDecimal.",
    "FindOpenInvoicesOf2025: the T-SQL string literal '2025-01-01' compared with a DATETIME2 column is written as the HQL literal 'datetime 2025-01-01 00:00:00', because HQL rejects comparing a temporal attribute with a string; it denotes the same instant.",
    "FindInvoiceAges: DATEDIFF(day, IssuedAt, PaidAt) is written as HQL timestampdiff(day, i.IssuedAt, i.PaidAt), which I expect SQLServerDialect to render as datediff(day, ...). It is wrapped in cast(... as Integer) so the value comes back as an Integer like the INT of the source; it is NULL where PaidAt is NULL.",
    "FindInvoiceAges: the column aliases [Invoice], [Days to pay] and [Paid?] are left out, because they are not plain HQL identifiers and 'Invoice' is also an entity name; the rows are Object[] read by position, so the aliases do not affect the result. The other queries keep the source aliases.",
    "No query has an ORDER BY in the source, so none was added; row order is unspecified in both source and translation.",
    "No tool, search or external source was used, by me or by the interface."
  ]
}
```