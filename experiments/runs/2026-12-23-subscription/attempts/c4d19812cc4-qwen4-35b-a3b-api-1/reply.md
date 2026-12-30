FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int value) {
        ArtistId = value;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "FirstName", nullable = false, length = 40)
    private String FirstName;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "Company", length = 80)
    private String Company;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", nullable = false, length = 60)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        LastName = value;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String value) {
        Company = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        Email = value;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        SupportRepId = value;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "FirstName", nullable = false, length = 20)
    private String FirstName;

    @Column(name = "Title", length = 30)
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address", length = 70)
    private String Address;

    @Column(name = "City", length = 40)
    private String City;

    @Column(name = "State", length = 40)
    private String State;

    @Column(name = "Country", length = 40)
    private String Country;

    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Column(name = "Phone", length = 24)
    private String Phone;

    @Column(name = "Fax", length = 24)
    private String Fax;

    @Column(name = "Email", length = 60)
    private String Email;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        LastName = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        FirstName = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer value) {
        ReportsTo = value;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        HireDate = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        City = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        Email = value;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @Column(name = "Id")
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress", length = 70)
    private String BillingAddress;

    @Column(name = "BillingCity", length = 40)
    private String BillingCity;

    @Column(name = "BillingState", length = 40)
    private String BillingState;

    @Column(name = "BillingCountry", length = 40)
    private String BillingCountry;

    @Column(name = "BillingPostalCode", length = 10)
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        InvoiceDate = value;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String value) {
        BillingAddress = value;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String value) {
        BillingCity = value;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String value) {
        BillingState = value;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String value) {
        BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        BillingPostalCode = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        Total = value;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int value) {
        InvoiceId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        TrackId = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        Quantity = value;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name", length = 120)
    private String Name;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PlaylistTrackKey.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private int PlaylistId;

    @Id
    @Column(name = "TrackId")
    private int TrackId;

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int value) {
        PlaylistId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        TrackId = value;
    }

    public static class PlaylistTrackKey implements Serializable {
        private int PlaylistId;
        private int TrackId;

        public PlaylistTrackKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PlaylistTrackKey other
                && PlaylistId == other.PlaylistId
                && TrackId == other.TrackId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(PlaylistId, TrackId);
        }
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private int Id;

    @Column(name = "Name", nullable = false, length = 200)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer", length = 220)
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer value) {
        AlbumId = value;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        MediaTypeId = value;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer value) {
        GenreId = value;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String value) {
        Composer = value;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int value) {
        Milliseconds = value;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer value) {
        Bytes = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        UnitPrice = value;
    }
}
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumRepositoryGetAll {

    public static TypedQuery<Album> getAll(EntityManager em) {
        return em.createQuery("select a from Album a", Album.class);
    }
}
```

FILE: AlbumRepositoryGetAll.jpql | JpqlQuery
```jpql
select a from Album a
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumRepositoryGetById {

    public static TypedQuery<Album> getById(EntityManager em, Integer id) {
        TypedQuery<Album> query =
                em.createQuery("select a from Album a where a.Id = :id", Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumRepositoryGetById.jpql | JpqlQuery
```jpql
select a from Album a where a.Id = :id
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AlbumRepositoryGetByArtistId {

    public static TypedQuery<Album> getByArtistId(EntityManager em, int id) {
        TypedQuery<Album> query =
                em.createQuery("select a from Album a where a.ArtistId = :id", Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
select a from Album a where a.ArtistId = :id
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistRepositoryGetAll {

    public static TypedQuery<Artist> getAll(EntityManager em) {
        return em.createQuery("select ar from Artist ar", Artist.class);
    }
}
```

FILE: ArtistRepositoryGetAll.jpql | JpqlQuery
```jpql
select ar from Artist ar
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ArtistRepositoryGetById {

    public static TypedQuery<Artist> getById(EntityManager em, int id) {
        TypedQuery<Artist> query =
                em.createQuery("select ar from Artist ar where ar.Id = :id", Artist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: ArtistRepositoryGetById.jpql | JpqlQuery
```jpql
select ar from Artist ar where ar.Id = :id
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerRepositoryGetAll {

    public static TypedQuery<Customer> getAll(EntityManager em) {
        return em.createQuery("select c from Customer c", Customer.class);
    }
}
```

FILE: CustomerRepositoryGetAll.jpql | JpqlQuery
```jpql
select c from Customer c
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerRepositoryGetById {

    public static TypedQuery<Customer> getById(EntityManager em, int id) {
        TypedQuery<Customer> query =
                em.createQuery("select c from Customer c where c.Id = :id", Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerRepositoryGetById.jpql | JpqlQuery
```jpql
select c from Customer c where c.Id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class CustomerRepositoryGetBySupportRepId {

    public static TypedQuery<Customer> getBySupportRepId(EntityManager em, int id) {
        TypedQuery<Customer> query =
                em.createQuery("select c from Customer c where c.SupportRepId = :id", Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.jpql | JpqlQuery
```jpql
select c from Customer c where c.SupportRepId = :id
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetAll {

    public static TypedQuery<Employee> getAll(EntityManager em) {
        return em.createQuery("select e from Employee e", Employee.class);
    }
}
```

FILE: EmployeeRepositoryGetAll.jpql | JpqlQuery
```jpql
select e from Employee e
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetById {

    public static TypedQuery<Employee> getById(EntityManager em, int id) {
        TypedQuery<Employee> query =
                em.createQuery("select e from Employee e where e.Id = :id", Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeRepositoryGetById.jpql | JpqlQuery
```jpql
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetReportsTo {

    public static TypedQuery<Employee> getReportsTo(EntityManager em, int id) {
        TypedQuery<Employee> query =
                em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class);
        query.setParameter("id", id);
        return query.setMaxResults(1);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class EmployeeRepositoryGetDirectReports {

    public static TypedQuery<Employee> getDirectReports(EntityManager em, int id) {
        TypedQuery<Employee> query =
                em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.jpql | JpqlQuery
```jpql
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreRepositoryGetAll {

    public static TypedQuery<Genre> getAll(EntityManager em) {
        return em.createQuery("select g from Genre g", Genre.class);
    }
}
```

FILE: GenreRepositoryGetAll.jpql | JpqlQuery
```jpql
select g from Genre g
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GenreRepositoryGetById {

    public static TypedQuery<Genre> getById(EntityManager em, int id) {
        TypedQuery<Genre> query =
                em.createQuery("select g from Genre g where g.Id = :id", Genre.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```jpql
select g from Genre g where g.Id = :id
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceRepositoryGetAll {

    public static TypedQuery<Invoice> getAll(EntityManager em) {
        return em.createQuery("select i from Invoice i", Invoice.class);
    }
}
```

FILE: InvoiceRepositoryGetAll.jpql | JpqlQuery
```jpql
select i from Invoice i
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceRepositoryGetById {

    public static TypedQuery<Invoice> getById(EntityManager em, int id) {
        TypedQuery<Invoice> query =
                em.createQuery("select i from Invoice i where i.Id = :id", Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```jpql
select i from Invoice i where i.Id = :id
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceRepositoryGetByCustomerId {

    public static TypedQuery<Invoice> getByCustomerId(EntityManager em, int id) {
        TypedQuery<Invoice> query =
                em.createQuery("select i from Invoice i where i.CustomerId = :id", Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```jpql
select i from Invoice i where i.CustomerId = :id
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetAll {

    public static TypedQuery<InvoiceLine> getAll(EntityManager em) {
        return em.createQuery("select il from InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.jpql | JpqlQuery
```jpql
select il from InvoiceLine il
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetById {

    public static TypedQuery<InvoiceLine> getById(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query =
                em.createQuery("select il from InvoiceLine il where il.Id = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.Id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetByInvoiceId {

    public static TypedQuery<InvoiceLine> getByInvoiceId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query =
                em.createQuery("select il from InvoiceLine il where il.InvoiceId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.InvoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class InvoiceLineRepositoryGetByTrackId {

    public static TypedQuery<InvoiceLine> getByTrackId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query =
                em.createQuery("select il from InvoiceLine il where il.TrackId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
select il from InvoiceLine il where il.TrackId = :id
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeRepositoryGetAll {

    public static TypedQuery<MediaType> getAll(EntityManager em) {
        return em.createQuery("select m from MediaType m", MediaType.class);
    }
}
```

FILE: MediaTypeRepositoryGetAll.jpql | JpqlQuery
```jpql
select m from MediaType m
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class MediaTypeRepositoryGetById {

    public static TypedQuery<MediaType> getById(EntityManager em, int id) {
        TypedQuery<MediaType> query =
                em.createQuery("select m from MediaType m where m.Id = :id", MediaType.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```jpql
select m from MediaType m where m.Id = :id
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetAll {

    public static TypedQuery<Playlist> getAll(EntityManager em) {
        return em.createQuery("select p from Playlist p", Playlist.class);
    }
}
```

FILE: PlaylistRepositoryGetAll.jpql | JpqlQuery
```jpql
select p from Playlist p
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetById {

    public static TypedQuery<Playlist> getById(EntityManager em, int id) {
        TypedQuery<Playlist> query =
                em.createQuery("select p from Playlist p where p.Id = :id", Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```jpql
select p from Playlist p where p.Id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetTrackByPlaylistId {

    public static TypedQuery<Track> getTrackByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "select t from Track t, PlaylistTrack pt "
                + "where pt.TrackId = t.Id and pt.PlaylistId = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.jpql | JpqlQuery
```jpql
select t from Track t, PlaylistTrack pt where pt.TrackId = t.Id and pt.PlaylistId = :id
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistRepositoryGetByTrackId {

    public static TypedQuery<Playlist> getByTrackId(EntityManager em, int id) {
        TypedQuery<Playlist> query = em.createQuery(
                "select p from Playlist p, PlaylistTrack pt "
                + "where pt.PlaylistId = p.Id and pt.TrackId = :id",
                Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
select p from Playlist p, PlaylistTrack pt where pt.PlaylistId = p.Id and pt.TrackId = :id
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackRepositoryGetAll {

    public static TypedQuery<PlaylistTrack> getAll(EntityManager em) {
        return em.createQuery("select pt from PlaylistTrack pt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackRepositoryGetByPlaylistId {

    public static TypedQuery<PlaylistTrack> getByPlaylistId(EntityManager em, int id) {
        TypedQuery<PlaylistTrack> query =
                em.createQuery("select pt from PlaylistTrack pt where pt.PlaylistId = :id", PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.PlaylistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class PlaylistTrackRepositoryGetByTrackId {

    public static TypedQuery<PlaylistTrack> getByTrackId(EntityManager em, int id) {
        TypedQuery<PlaylistTrack> query =
                em.createQuery("select pt from PlaylistTrack pt where pt.TrackId = :id", PlaylistTrack.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.jpql | JpqlQuery
```jpql
select pt from PlaylistTrack pt where pt.TrackId = :id
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetAll {

    public static TypedQuery<Track> getAll(EntityManager em) {
        return em.createQuery("select t from Track t", Track.class);
    }
}
```

FILE: TrackRepositoryGetAll.jpql | JpqlQuery
```jpql
select t from Track t
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetById {

    public static TypedQuery<Track> getById(EntityManager em, int id) {
        TypedQuery<Track> query =
                em.createQuery("select t from Track t where t.Id = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```jpql
select t from Track t where t.Id = :id
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByInvoiceId {

    public static TypedQuery<Track> getByInvoiceId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "select t from Track t, InvoiceLine il "
                + "where t.Id = il.TrackId and il.InvoiceId = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```jpql
select t from Track t, InvoiceLine il where t.Id = il.TrackId and il.InvoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByPlaylistId {

    public static TypedQuery<Track> getByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "select t from Track t, PlaylistTrack pt "
                + "where t.Id = pt.TrackId and pt.PlaylistId = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```jpql
select t from Track t, PlaylistTrack pt where t.Id = pt.TrackId and pt.PlaylistId = :id
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByArtistId {

    public static TypedQuery<Track> getByArtistId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "select t from Track t, Album al "
                + "where t.AlbumId = al.Id and al.Id = :id",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```jpql
select t from Track t, Album al where t.AlbumId = al.Id and al.Id = :id
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByAlbumId {

    public static TypedQuery<Track> getByAlbumId(EntityManager em, int id) {
        TypedQuery<Track> query =
                em.createQuery("select t from Track t where t.AlbumId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByAlbumId.jpql | JpqlQuery
```jpql
select t from Track t where t.AlbumId = :id
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByGenreId {

    public static TypedQuery<Track> getByGenreId(EntityManager em, int id) {
        TypedQuery<Track> query =
                em.createQuery("select t from Track t where t.GenreId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByGenreId.jpql | JpqlQuery
```jpql
select t from Track t where t.GenreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class TrackRepositoryGetByMediaTypeId {

    public static TypedQuery<Track> getByMediaTypeId(EntityManager em, int id) {
        TypedQuery<Track> query =
                em.createQuery("select t from Track t where t.MediaTypeId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```jpql
select t from Track t where t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (assembled as the assistant behind this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: every class, entity and query alike, is placed in the namespace of the input entity files, 'Chinook.Domain.Entities', because the query files must share the package of the entity classes so that no import is needed for them. The repository namespace 'Chinook.DataDapper.Repositories' is not used, since repository classes are not translated.",
    "Java package names normally start lower case; the input namespace is used verbatim, which compiles with a name-convention warning only.",
    "Query class and file names are prefixed with the source repository name (for example 'AlbumRepositoryGetById', method 'getById') because the same method names (GetAll, GetById, GetByTrackId, …) occur in several repositories and one public class per file with the file's name would otherwise collide. Method names are the source method names in lower camel case; parameter names are 'id', as in the anonymous Dapper parameters.",
    "One query file per repository method. 'InvoiceRepository.GetByEmployeeId' only throws NotImplementedException and holds no SQL, so it is not translated; no method is provided for it.",
    "The entity navigation properties (Artist, Tracks, SupportRep, ReportsToNavigation, Invoices, InvoiceLines, Playlist, PlaylistTrack, Album, Genre, MediaType) and the IConvertModel Convert/ConvertAsync methods are not translated: the ApiModel and converter types are not part of the input, and the mapping keeps the same tables. Foreign keys are mapped as ordinary scalar columns (ArtistId, SupportRepId, ReportsTo, CustomerId, InvoiceId, TrackId, AlbumId, GenreId, MediaTypeId, PlaylistId), which is what Dapper mapped.",
    "Because no associations are mapped, the SQL joins of PlaylistRepository.GetTrackByPlaylistId, PlaylistRepository.GetByTrackId and TrackRepository.GetByInvoiceId / GetByPlaylistId / GetByArtistId are written as a multi-entity FROM list with the join predicate in the WHERE clause, which returns exactly the same rows (the inner joins add no rows and the primary keys guarantee no extra duplicates).",
    "'Select * From X' is translated as a selection of the whole entity of that table; the column list of the table is unchanged, so the same rows come back.",
    "'QueryFirstOrDefault' methods are translated to a TypedQuery; only EmployeeRepositoryGetReportsTo adds setMaxResults(1), because its predicate ReportsTo = :id is not unique while all other FirstOrDefault calls select by primary key and can return at most one row.",
    "Column types: INT non-nullable to int, nullable INT to Integer, NVARCHAR to String with the declared length, NUMERIC(10,2) to BigDecimal with precision 10 and scale 2, DATETIME to java.time.LocalDateTime. No IDENTITY columns exist, so no @GeneratedValue is used; PlaylistTrack gets @IdClass with a composite key on PlaylistId and TrackId.",
    "All queries return entities, so no native SQL or projection files were produced and no result-set aliases are needed.",
    "No schema generation, no persistence.xml and no configuration of any kind are emitted; the schema '{{schema}}' is written in every @Table."
  ]
}
```