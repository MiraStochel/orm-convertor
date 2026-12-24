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
@Table(name = "Country", schema = "{{schema}}")
@Access(AccessType.FIELD)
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
@Table(name = "Address", schema = "{{schema}}")
@Access(AccessType.FIELD)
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
@Table(name = "Customer", schema = "{{schema}}")
@Access(AccessType.FIELD)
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
@Table(name = "Invoice", schema = "{{schema}}")
@Access(AccessType.FIELD)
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
            "select a.AddressId, a.City, co.Name from Address a join Billing.Country co on co.CountryId = a.Country";

    public static Query findAddressCountries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindAddressCountries.jpql | JpqlQuery
```
select a.AddressId, a.City, co.Name from Address a join Billing.Country co on co.CountryId = a.Country
```

FILE: FindCustomerCities.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCustomerCities {

    private static final String JPQL =
            "select c.CustomerId, c.Name, a.City from Customer c left join Billing.Address a on a.AddressId = c.Address";

    public static Query findCustomerCities(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCustomerCities.jpql | JpqlQuery
```
select c.CustomerId, c.Name, a.City from Customer c left join Billing.Address a on a.AddressId = c.Address
```

FILE: FindRevenueByCountry.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindRevenueByCountry {

    private static final String JPQL =
            "select co.Name, sum(i.Total) from Invoice i join Billing.Customer c on c.CustomerId = i.Customer join Billing.Address a on a.AddressId = c.Address join Billing.Country co on co.CountryId = a.Country group by co.Name";

    public static Query findRevenueByCountry(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindRevenueByCountry.jpql | JpqlQuery
```
select co.Name, sum(i.Total) from Invoice i join Billing.Customer c on c.CustomerId = i.Customer join Billing.Address a on a.AddressId = c.Address join Billing.Country co on co.CountryId = a.Country group by co.Name
```

FILE: FindCzechCustomers.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindCzechCustomers {

    private static final String JPQL =
            "select c.CustomerId, c.Name from Customer c where c.Address in (select a.AddressId from Billing.Address a join Billing.Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')";

    public static Query findCzechCustomers(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindCzechCustomers.jpql | JpqlQuery
```
select c.CustomerId, c.Name from Customer c where c.Address in (select a.AddressId from Billing.Address a join Billing.Country co on co.CountryId = a.Country where co.IsoCode = 'CZ')
```

FILE: FindOpenInvoicesOf2025.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoicesOf2025 {

    private static final String JPQL =
            "select i.InvoiceId, i.Total from Invoice i where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null";

    public static Query findOpenInvoicesOf2025(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoicesOf2025.jpql | JpqlQuery
```
select i.InvoiceId, i.Total from Invoice i where i.IssuedAt >= datetime 2025-01-01 00:00:00 and i.PaidAt is null
```

FILE: FindInvoiceAges.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindInvoiceAges {

    private static final String JPQL =
            "select i.InvoiceId, cast((i.PaidAt - i.IssuedAt) by day as Integer), case when i.PaidAt is null then 'no' else 'yes' end from Invoice i";

    public static Query findInvoiceAges(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindInvoiceAges.jpql | JpqlQuery
```
select i.InvoiceId, cast((i.PaidAt - i.IssuedAt) by day as Integer), case when i.PaidAt is null then 'no' else 'yes' end from Invoice i
```

FILE: FindOpenInvoices.java | JavaQuery
```java
package Billing;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindOpenInvoices {

    private static final String JPQL =
            "select i.InvoiceId, c.Name, i.Total from Invoice i join Billing.Customer c on c.CustomerId = i.Customer where i.PaidAt is null";

    public static Query findOpenInvoices(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindOpenInvoices.jpql | JpqlQuery
```
select i.InvoiceId, c.Name, i.Total from Invoice i join Billing.Customer c on c.CustomerId = i.Customer where i.PaidAt is null
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface containing the user's e-mail address: ignored, not used and not reproduced here.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date, model name and ID): ignored, except the model name and ID, which fill the model field of this report.",
    "A system prompt from the interface stating that I am a Claude agent built on the Claude Agent SDK and have no tools for running commands or accessing files: no tool was used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7.x and its SQL Server dialect.",
    "The package of all classes is Billing, the namespace of the input.",
    "The entities keep the scalar shape of the Dapper classes: the foreign-key columns Address.Country, Customer.Address and Invoice.Customer are mapped as plain int/Integer attributes, not as @ManyToOne associations. The joins are therefore written as entity joins with an explicit ON condition, which gives the same inner and left joins as the source SQL.",
    "The property names are kept exactly as in the input (PascalCase) as Java field names with field access, so the JPQL attribute names equal the input property names (for example a.AddressId); the accessors are getX/setX.",
    "Because the attributes Address.Country, Customer.Address and Invoice.Customer have the same names as entities, every joined entity and the root of the subquery is written with its fully qualified entity name (Billing.Country, Billing.Address, Billing.Customer). This prevents Hibernate from reading 'join Country co' as a join over the like-named attribute of an entity already in the FROM clause. It relies on Hibernate's default acceptance of fully qualified class names as entity names (hibernate.jpa.compliance.query is off).",
    "Each query class has one public static method named after the query with a lower-case first letter (for example FindOpenInvoices.findOpenInvoices), following the methodName / MethodName.jpql pattern of the task; it returns jakarta.persistence.Query, because every query is a projection.",
    "The select-list aliases of the source, including [Invoice], [Days to pay] and [Paid?], are not reproduced, because the rows are read positionally as Object[]; the order of the select items is that of the source.",
    "The Java types of the result values are Integer for the INT columns, String for the character columns and the CASE expression, and java.math.BigDecimal for Total and SUM(Total).",
    "NVARCHAR columns are mapped with @Nationalized and the VARCHAR(2) column IsoCode is not, so the literal 'CZ' is rendered as a non-Unicode literal as in the source.",
    "In FindOpenInvoicesOf2025 the T-SQL string literal '2025-01-01', which SQL Server converts implicitly to datetime2 midnight, is written as the HQL literal datetime 2025-01-01 00:00:00; Hibernate renders it as a cast of a string to datetime2, which is the same instant.",
    "In FindInvoiceAges, DATEDIFF(day, i.IssuedAt, i.PaidAt) is written as (i.PaidAt - i.IssuedAt) by day, which the SQL Server dialect renders as datediff(day, IssuedAt, PaidAt). It is wrapped in cast(... as Integer) so that the value is an Integer like the int of the source and not a Long; it is null where PaidAt is null.",
    "No query has an ORDER BY, as in the source, so the order of the rows is not defined and I assume the caller compares the rows without regard to order.",
    "The placeholder {{schema}} appears only in the @Table annotations; the JPQL texts name entities, not tables, and no native SQL is used, so there is no SqlQuery file."
  ]
}
```