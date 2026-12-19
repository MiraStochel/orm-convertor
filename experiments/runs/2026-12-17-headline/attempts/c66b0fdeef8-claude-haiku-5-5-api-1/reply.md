FILE: Album.java | JavaEntity
```java
package Shop;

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

    @Column(name = "Title")
    private String Title;

    @Column(name = "ArtistId")
    private int ArtistId;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getTitle() { return Title; }
    public void setTitle(String title) { this.Title = title; }

    public int getArtistId() { return ArtistId; }
    public void setArtistId(int artistId) { this.ArtistId = artistId; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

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

    @Column(name = "Name")
    private String Name;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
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
    @Column(name = "Id")
    private int Id;

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "Company")
    private String Company;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email")
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { this.FirstName = firstName; }

    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { this.LastName = lastName; }

    public String getCompany() { return Company; }
    public void setCompany(String company) { this.Company = company; }

    public String getAddress() { return Address; }
    public void setAddress(String address) { this.Address = address; }

    public String getCity() { return City; }
    public void setCity(String city) { this.City = city; }

    public String getState() { return State; }
    public void setState(String state) { this.State = state; }

    public String getCountry() { return Country; }
    public void setCountry(String country) { this.Country = country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String postalCode) { this.PostalCode = postalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String phone) { this.Phone = phone; }

    public String getFax() { return Fax; }
    public void setFax(String fax) { this.Fax = fax; }

    public String getEmail() { return Email; }
    public void setEmail(String email) { this.Email = email; }

    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer supportRepId) { this.SupportRepId = supportRepId; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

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

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "Title")
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Column(name = "Address")
    private String Address;

    @Column(name = "City")
    private String City;

    @Column(name = "State")
    private String State;

    @Column(name = "Country")
    private String Country;

    @Column(name = "PostalCode")
    private String PostalCode;

    @Column(name = "Phone")
    private String Phone;

    @Column(name = "Fax")
    private String Fax;

    @Column(name = "Email")
    private String Email;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { this.LastName = lastName; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { this.FirstName = firstName; }

    public String getTitle() { return Title; }
    public void setTitle(String title) { this.Title = title; }

    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer reportsTo) { this.ReportsTo = reportsTo; }

    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime birthDate) { this.BirthDate = birthDate; }

    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime hireDate) { this.HireDate = hireDate; }

    public String getAddress() { return Address; }
    public void setAddress(String address) { this.Address = address; }

    public String getCity() { return City; }
    public void setCity(String city) { this.City = city; }

    public String getState() { return State; }
    public void setState(String state) { this.State = state; }

    public String getCountry() { return Country; }
    public void setCountry(String country) { this.Country = country; }

    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String postalCode) { this.PostalCode = postalCode; }

    public String getPhone() { return Phone; }
    public void setPhone(String phone) { this.Phone = phone; }

    public String getFax() { return Fax; }
    public void setFax(String fax) { this.Fax = fax; }

    public String getEmail() { return Email; }
    public void setEmail(String email) { this.Email = email; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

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

    @Column(name = "Name")
    private String Name;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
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
    @Column(name = "Id")
    private int Id;

    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "InvoiceDate")
    private LocalDateTime InvoiceDate;

    @Column(name = "BillingAddress")
    private String BillingAddress;

    @Column(name = "BillingCity")
    private String BillingCity;

    @Column(name = "BillingState")
    private String BillingState;

    @Column(name = "BillingCountry")
    private String BillingCountry;

    @Column(name = "BillingPostalCode")
    private String BillingPostalCode;

    @Column(name = "Total")
    private BigDecimal Total;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime invoiceDate) { this.InvoiceDate = invoiceDate; }

    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String billingAddress) { this.BillingAddress = billingAddress; }

    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String billingCity) { this.BillingCity = billingCity; }

    public String getBillingState() { return BillingState; }
    public void setBillingState(String billingState) { this.BillingState = billingState; }

    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String billingCountry) { this.BillingCountry = billingCountry; }

    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String billingPostalCode) { this.BillingPostalCode = billingPostalCode; }

    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal total) { this.Total = total; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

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

    @Column(name = "InvoiceId")
    private int InvoiceId;

    @Column(name = "TrackId")
    private int TrackId;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    @Column(name = "Quantity")
    private int Quantity;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int invoiceId) { this.InvoiceId = invoiceId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }

    public int getQuantity() { return Quantity; }
    public void setQuantity(int quantity) { this.Quantity = quantity; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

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

    @Column(name = "Name")
    private String Name;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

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

    @Column(name = "Name")
    private String Name;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private int PlaylistId;
    private int TrackId;

    public PlaylistTrackId() {
    }

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int playlistId) { this.PlaylistId = playlistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PlaylistTrackId)) return false;
        PlaylistTrackId other = (PlaylistTrackId) o;
        return PlaylistId == other.PlaylistId && TrackId == other.TrackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PlaylistId, TrackId);
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrackId.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private int PlaylistId;

    @Id
    @Column(name = "TrackId")
    private int TrackId;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int playlistId) { this.PlaylistId = playlistId; }

    public int getTrackId() { return TrackId; }
    public void setTrackId(int trackId) { this.TrackId = trackId; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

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

    @Column(name = "Name")
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId")
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Column(name = "Composer")
    private String Composer;

    @Column(name = "Milliseconds")
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice")
    private BigDecimal UnitPrice;

    public int getId() { return Id; }
    public void setId(int id) { this.Id = id; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer albumId) { this.AlbumId = albumId; }

    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int mediaTypeId) { this.MediaTypeId = mediaTypeId; }

    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer genreId) { this.GenreId = genreId; }

    public String getComposer() { return Composer; }
    public void setComposer(String composer) { this.Composer = composer; }

    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int milliseconds) { this.Milliseconds = milliseconds; }

    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer bytes) { this.Bytes = bytes; }

    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.UnitPrice = unitPrice; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```
SELECT a FROM Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.Id = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.ArtistId = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```
SELECT a FROM Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.Id = :id";
        return em.createQuery(jpql, Artist.class).setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```
SELECT c FROM Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.Id = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```
SELECT e FROM Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.Id = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```
SELECT g FROM Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.Id = :id";
        return em.createQuery(jpql, Genre.class).setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```
SELECT i FROM Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.Id = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT il FROM InvoiceLine il";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT m FROM MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```
SELECT m FROM MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.Id = :id";
        return em.createQuery(jpql, MediaType.class).setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT p FROM Playlist p";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```
SELECT p FROM Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE p.Id = :id";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Playlist pl, PlaylistTrack plt, Track t "
                + "WHERE plt.PlaylistId = pl.Id AND t.Id = plt.TrackId AND pl.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Playlist pl, PlaylistTrack plt, Track t WHERE plt.PlaylistId = pl.Id AND t.Id = plt.TrackId AND pl.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pl FROM Playlist pl, PlaylistTrack plt "
                + "WHERE pl.Id = plt.PlaylistId AND plt.TrackId = :id";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```
SELECT pl FROM Playlist pl, PlaylistTrack plt WHERE pl.Id = plt.PlaylistId AND plt.TrackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {

    public static TypedQuery<PlaylistTrack> GetAll(EntityManager em) {
        String jpql = "SELECT pt FROM PlaylistTrack pt";
        return em.createQuery(jpql, PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```
SELECT pt FROM PlaylistTrack pt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {

    public static TypedQuery<PlaylistTrack> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```
SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```
SELECT t FROM Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, InvoiceLine il "
                + "WHERE t.Id = il.TrackId AND il.InvoiceId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```
SELECT t FROM Track t, InvoiceLine il WHERE t.Id = il.TrackId AND il.InvoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, PlaylistTrack plt "
                + "WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Track t, PlaylistTrack plt WHERE t.Id = plt.TrackId AND plt.PlaylistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t, Album a "
                + "WHERE t.AlbumId = a.Id AND a.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```
SELECT t FROM Track t, Album a WHERE t.AlbumId = a.Id AND a.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.AlbumId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.GenreId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop (as named in the rules) for all entity and query classes; the C# namespaces Chinook.Domain.Entities and Chinook.DataDapper.Repositories are not kept.",
    "Only the persistence-relevant parts of the entity files are translated. The Convert and ConvertAsync methods and the IConvertModel interface are not translated: they build API models from types (IConvertModel, the ApiModel classes) that are not part of the input and map no data.",
    "Navigation properties (Artist, Album, Tracks, Customer, Invoices, Employee, SupportRep, ReportsToNavigation, Customers, InverseReportsToNavigation, Invoice, InvoiceLines, Track, PlaylistTracks, Genre, MediaType, Playlist, Album and similar) are not mapped as associations. The Dapper queries load only columns, so the navigation properties were always null; the foreign key columns are mapped as plain attributes, which avoids duplicate mappings of the same column. Relationship-based joins are therefore written as comma-separated FROM clauses with WHERE conditions.",
    "Every table column of the input is mapped as a scalar attribute with the same name as the column. Nullable C# value types map to java.lang.Integer; non-nullable int maps to int; decimal maps to java.math.BigDecimal; DateTime maps to java.time.LocalDateTime; string maps to String.",
    "Table names are the names used in the Dapper SQL (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track), each with schema {{schema}}.",
    "No @GeneratedValue is set, because the translation writes no rows; the identity columns are only read.",
    "PlaylistTrack has a composite primary key (PlaylistId, TrackId). It is mapped with @IdClass(PlaylistTrackId.class); PlaylistTrackId is an additional JavaEntity file in the same package.",
    "Query files are named <Entity><Method>.java, because method names such as GetAll and GetById repeat across entities. Each class carries the source method name, e.g. AlbumGetAll.GetAll(em). The JPQL file is named after the Java file (e.g. AlbumGetAll.jpql), not after the method alone, for the same reason.",
    "Every query returns a TypedQuery of the entity type. The Dapper queries select all columns of the entity table, or exactly the columns of the entity, so no projection type is needed. No query is written as native SQL, so there are no SqlQuery files.",
    "Each query method takes EntityManager em first, then the source parameter under its source name: id. Integer id is used where the C# parameter is int? (AlbumGetById); all other parameters are int.",
    "The Dapper methods return one row (QueryFirstOrDefault) for GetById, GetReportsTo and similar methods. The translated methods return the TypedQuery; the caller takes the first row (getResultList, then the first element or null), which gives the same row. GetReportsTo has no ORDER BY in the source, so which of several matching rows comes first is undefined in both versions.",
    "The Dapper query Track.GetByArtistId joins Album and filters on A.Id = @Id, i.e. on the album id, not on an artist id. The translation keeps this filter so that the same rows are returned; this is flagged as a likely defect in the source.",
    "The corrections recorded in the input (CustomerRepository.GetBySupportRepId using SupportRepId, PlaylistRepository.GetTrackByPlaylistId and GetByTrackId using Playlist.Id) are taken as they stand in the input.",
    "PlaylistRepository.GetByTrackId selects PL.Id and PL.Name only; the Playlist entity has exactly these two columns, so mapping SELECT pl yields the same data.",
    "The Dapper query Track.GetByPlaylistId uses the column spelling PLT.PlayListId. Column names in SQL Server are case-insensitive under the default collation, so the translation uses PlaylistId, the spelling of the column in the other queries and in the schema of the input.",
    "The JPQL SELECT statements with more than one entity in FROM use WHERE conditions instead of JOIN ... ON, so that no relationship mapping is needed. Duplicates produced by the inner joins of the Dapper queries (for example Track.GetByInvoiceId when one track occurs twice on an invoice) are produced in the same way, since JPQL does not add DISTINCT.",
    "The Dapper repository methods that throw NotImplementedException (InvoiceRepository.GetByEmployeeId) have no SQL and are not translated.",
    "The write methods (Exists, Add, Update, Delete) and the Dapper.Contrib usings are left out, as the input notes state; Dispose, the connection property and the connection handling are not translated because EntityManager and the persistence context replace them.",
    "The input files' excerpt notes and the using directives of C# are not carried over; Java imports are written in each file that uses them.",
    "Entity mapping uses field access (annotations on fields) and the JPQL attribute names are the Java field names, which are identical to the property names of the input.",
    "The EclipseLink persistence unit, its provider and its data source (including the connection string and the persistence.xml) are not part of the answer, as the rules require.",
    "Column and attribute names are taken exactly as spelled in the input; EclipseLink matches them case-sensitively in JPQL, so the spelling of the JPQL attribute names follows the Java fields."
  ]
}
```