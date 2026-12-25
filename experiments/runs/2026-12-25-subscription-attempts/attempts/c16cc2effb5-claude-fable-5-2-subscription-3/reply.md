FILE: Country.java | JavaEntity
```java
package Billing;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Country")
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Address")
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Customer")
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity(name = "Invoice")
@Access(AccessType.FIELD)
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

    private static final String JPQL =
            "select a.AddressId as AddressId, a.City as City, co.Name as CountryName "
            + "from Billing.Address as a "
            + "inner join Billing.Country as co on co.CountryId = a.Country";

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```jpql
select a.AddressId as AddressId, a.City as City, co.Name as CountryName
from Billing.Address as a
inner join Billing.Country as co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    private static final String JPQL =
            "select c.CustomerId as CustomerId, c.Name as Name, a.City as City "
            + "from Billing.Customer as c "
            + "left join Billing.Address as a on a.AddressId = c.Address";

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name, a.City as City
from Billing.Customer as c
left join Billing.Address as a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    private static final String JPQL =
            "select co.Name as CountryName, sum(i.Total) as Revenue "
            + "from Billing.Invoice as i "
            + "inner join Billing.Customer as c on c.CustomerId = i.Customer "
            + "inner join Billing.Address as a on a.AddressId = c.Address "
            + "inner join Billing.Country as co on co.CountryId = a.Country "
            + "group by co.Name";

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```jpql
select co.Name as CountryName, sum(i.Total) as Revenue
from Billing.Invoice as i
inner join Billing.Customer as c on c.CustomerId = i.Customer
inner join Billing.Address as a on a.AddressId = c.Address
inner join Billing.Country as co on co.CountryId = a.Country
group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    private static final String JPQL =
            "select c.CustomerId as CustomerId, c.Name as Name "
            + "from Billing.Customer as c "
            + "where c.Address in (select a.AddressId "
            + "from Billing.Address as a "
            + "inner join Billing.Country as co on co.CountryId = a.Country "
            + "where co.IsoCode = 'CZ')";

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, c.Name as Name
from Billing.Customer as c
where c.Address in (select a.AddressId
                    from Billing.Address as a
                    inner join Billing.Country as co on co.CountryId = a.Country
                    where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    private static final String JPQL =
            "select i.InvoiceId as InvoiceId, i.Total as Total "
            + "from Billing.Invoice as i "
            + "where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null";

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, i.Total as Total
from Billing.Invoice as i
where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    private static final String JPQL =
            "select i.InvoiceId, "
            + "cast(((i.PaidAt - i.IssuedAt) by day) as Integer), "
            + "case when i.PaidAt is null then 'no' else 'yes' end "
            + "from Billing.Invoice as i";

    public static Query findInvoiceAges(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```jpql
select i.InvoiceId,
       cast(((i.PaidAt - i.IssuedAt) by day) as Integer),
       case when i.PaidAt is null then 'no' else 'yes' end
from Billing.Invoice as i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    private static final String JPQL =
            "select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total "
            + "from Billing.Invoice as i "
            + "inner join Billing.Customer as c on c.CustomerId = i.Customer "
            + "where i.PaidAt is null";

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```jpql
select i.InvoiceId as InvoiceId, c.Name as CustomerName, i.Total as Total
from Billing.Invoice as i
inner join Billing.Customer as c on c.CustomerId = i.Customer
where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context block holding the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied a system prompt with environment information (working directory, platform, shell, OS version, current date, model name); none of it was used for the translation except the model name in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 6/7 behaviour, which I assume holds for 7.4.5.Final.",
    "The package is Billing, the namespace of the input, read from the rule that the package is the namespace of the input where it has one; Shop was taken as the placeholder of the template.",
    "Each query class is named after the query (e.g. FindAddressCountries) and its single public static method has the same name with a lower-case first letter (e.g. findAddressCountries), following the methodName / MethodName.jpql pattern of the task.",
    "Property names are kept exactly as in the input (CountryId, Name, Country, Address, Customer, ...). To make Hibernate use these spellings as attribute names, the entities use field access (annotations on fields named exactly like the input properties); getters and setters are getX/setX.",
    "The foreign-key properties Address.Country, Customer.Address and Invoice.Customer stay basic integer attributes as in the Dapper classes (int / Integer), no @ManyToOne associations were introduced; the joins are written as HQL entity joins with an explicit ON condition.",
    "Entities are referenced in the JPQL by their fully-qualified class name (Billing.Address, Billing.Country, ...). The attributes Country, Address and Customer have the same names as entities, and as far as I know Hibernate resolves an unqualified join target first against attributes of the existing from-elements (so 'join Country co' after 'from Address a' would be read as the attribute join a.Country and fail). The qualified name avoids this without renaming a property. This relies on the default non-strict JPA query compliance and on the package staying Billing.",
    "Type mapping: int -> int, int? -> Integer, string -> String, DateTime / DateTime? -> java.time.LocalDateTime, decimal -> java.math.BigDecimal. NVARCHAR columns carry @Nationalized, the VARCHAR column IsoCode does not.",
    "Every table annotation carries schema = \"{{schema}}\"; no SQL text is written by hand, so no SqlQuery file exists and all seven queries are JPQL/HQL.",
    "Select aliases are kept where they are plain identifiers; in FindInvoiceAges the aliases [Invoice], [Days to pay] and [Paid?] are dropped because they are not valid JPQL identifiers and the rows are read by position.",
    "DATEDIFF(day, i.IssuedAt, i.PaidAt) is written as ((i.PaidAt - i.IssuedAt) by day), which SQLServerDialect should render as datediff(day, IssuedAt, PaidAt) with the same day-boundary semantics and NULL for unpaid invoices; it is cast to Integer so that the value arrives as a 32-bit integer like the int of the source rather than as a Long.",
    "The comparison i.IssuedAt >= '2025-01-01' is written with the HQL literal datetime 2025-01-01 00:00:00, which is the value SQL Server derives from the string for a DATETIME2 column.",
    "SUM(i.Total) is the HQL sum over a BigDecimal attribute and returns a BigDecimal with the scale delivered by the server (decimal(38,2)).",
    "No ORDER BY was added; like the source queries, the translated queries return their rows in an unspecified order.",
    "Queries return jakarta.persistence.Query from em.createQuery(jpql) without a result class, so each row is an Object[] in select-list order; every query selects at least two items."
  ]
}
```