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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Title", nullable = false)
    private String title;

    @Column(name = "ArtistId", nullable = false)
    private int artistId;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "FirstName", nullable = false)
    private String firstName;

    @Column(name = "LastName", nullable = false)
    private String lastName;

    @Column(name = "Company")
    private String company;

    @Column(name = "Address")
    private String address;

    @Column(name = "City")
    private String city;

    @Column(name = "State")
    private String state;

    @Column(name = "Country")
    private String country;

    @Column(name = "PostalCode")
    private String postalCode;

    @Column(name = "Phone")
    private String phone;

    @Column(name = "Fax")
    private String fax;

    @Column(name = "Email", nullable = false)
    private String email;

    @Column(name = "SupportRepId")
    private Integer supportRepId;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    public String getCompany() { return company; }
    public void setCompany(String company) { this.company = company; }

    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }

    public String getState() { return state; }
    public void setState(String state) { this.state = state; }

    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }

    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }

    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    public Integer getSupportRepId() { return supportRepId; }
    public void setSupportRepId(Integer supportRepId) { this.supportRepId = supportRepId; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "LastName", nullable = false)
    private String lastName;

    @Column(name = "FirstName", nullable = false)
    private String firstName;

    @Column(name = "Title")
    private String title;

    @Column(name = "ReportsTo")
    private Integer reportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime birthDate;

    @Column(name = "HireDate")
    private LocalDateTime hireDate;

    @Column(name = "Address")
    private String address;

    @Column(name = "City")
    private String city;

    @Column(name = "State")
    private String state;

    @Column(name = "Country")
    private String country;

    @Column(name = "PostalCode")
    private String postalCode;

    @Column(name = "Phone")
    private String phone;

    @Column(name = "Fax")
    private String fax;

    @Column(name = "Email")
    private String email;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public Integer getReportsTo() { return reportsTo; }
    public void setReportsTo(Integer reportsTo) { this.reportsTo = reportsTo; }

    public LocalDateTime getBirthDate() { return birthDate; }
    public void setBirthDate(LocalDateTime birthDate) { this.birthDate = birthDate; }

    public LocalDateTime getHireDate() { return hireDate; }
    public void setHireDate(LocalDateTime hireDate) { this.hireDate = hireDate; }

    public String getAddress() { return address; }
    public void setAddress(String address) { this.address = address; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }

    public String getState() { return state; }
    public void setState(String state) { this.state = state; }

    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }

    public String getPostalCode() { return postalCode; }
    public void setPostalCode(String postalCode) { this.postalCode = postalCode; }

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }

    public String getFax() { return fax; }
    public void setFax(String fax) { this.fax = fax; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime invoiceDate;

    @Column(name = "BillingAddress")
    private String billingAddress;

    @Column(name = "BillingCity")
    private String billingCity;

    @Column(name = "BillingState")
    private String billingState;

    @Column(name = "BillingCountry")
    private String billingCountry;

    @Column(name = "BillingPostalCode")
    private String billingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal total;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public int getCustomerId() { return customerId; }
    public void setCustomerId(int customerId) { this.customerId = customerId; }

    public LocalDateTime getInvoiceDate() { return invoiceDate; }
    public void setInvoiceDate(LocalDateTime invoiceDate) { this.invoiceDate = invoiceDate; }

    public String getBillingAddress() { return billingAddress; }
    public void setBillingAddress(String billingAddress) { this.billingAddress = billingAddress; }

    public String getBillingCity() { return billingCity; }
    public void setBillingCity(String billingCity) { this.billingCity = billingCity; }

    public String getBillingState() { return billingState; }
    public void setBillingState(String billingState) { this.billingState = billingState; }

    public String getBillingCountry() { return billingCountry; }
    public void setBillingCountry(String billingCountry) { this.billingCountry = billingCountry; }

    public String getBillingPostalCode() { return billingPostalCode; }
    public void setBillingPostalCode(String billingPostalCode) { this.billingPostalCode = billingPostalCode; }

    public BigDecimal getTotal() { return total; }
    public void setTotal(BigDecimal total) { this.total = total; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "InvoiceId", nullable = false)
    private int invoiceId;

    @Column(name = "TrackId", nullable = false)
    private int trackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal unitPrice;

    @Column(name = "Quantity", nullable = false)
    private int quantity;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public int getInvoiceId() { return invoiceId; }
    public void setInvoiceId(int invoiceId) { this.invoiceId = invoiceId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name")
    private String name;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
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
    @Column(name = "PlaylistId", nullable = false)
    private int playlistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int trackId;

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private int playlistId;
    private int trackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        this.playlistId = playlistId;
        this.trackId = trackId;
    }

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PlaylistTrackId)) return false;
        PlaylistTrackId that = (PlaylistTrackId) o;
        return playlistId == that.playlistId && trackId == that.trackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(playlistId, trackId);
    }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "AlbumId")
    private Integer albumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int mediaTypeId;

    @Column(name = "GenreId")
    private Integer genreId;

    @Column(name = "Composer")
    private String composer;

    @Column(name = "Milliseconds", nullable = false)
    private int milliseconds;

    @Column(name = "Bytes")
    private Integer bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal unitPrice;

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Integer getAlbumId() { return albumId; }
    public void setAlbumId(Integer albumId) { this.albumId = albumId; }

    public int getMediaTypeId() { return mediaTypeId; }
    public void setMediaTypeId(int mediaTypeId) { this.mediaTypeId = mediaTypeId; }

    public Integer getGenreId() { return genreId; }
    public void setGenreId(Integer genreId) { this.genreId = genreId; }

    public String getComposer() { return composer; }
    public void setComposer(String composer) { this.composer = composer; }

    public int getMilliseconds() { return milliseconds; }
    public void setMilliseconds(int milliseconds) { this.milliseconds = milliseconds; }

    public Integer getBytes() { return bytes; }
    public void setBytes(Integer bytes) { this.bytes = bytes; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetAll {

    public static final String JPQL = "SELECT a FROM Album a";

    public static TypedQuery<Album> albumGetAll(EntityManager em) {
        return em.createQuery(JPQL, Album.class);
    }
}
```

FILE: albumGetAll.jpql | JpqlQuery
```
SELECT a FROM Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {

    public static final String JPQL = "SELECT a FROM Album a WHERE a.id = :id";

    public static TypedQuery<Album> albumGetById(EntityManager em, Integer id) {
        return em.createQuery(JPQL, Album.class).setParameter("id", id);
    }
}
```

FILE: albumGetById.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    public static final String JPQL = "SELECT a FROM Album a WHERE a.artistId = :id";

    public static TypedQuery<Album> albumGetByArtistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Album.class).setParameter("id", id);
    }
}
```

FILE: albumGetByArtistId.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.artistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {

    public static final String JPQL = "SELECT a FROM Artist a";

    public static TypedQuery<Artist> artistGetAll(EntityManager em) {
        return em.createQuery(JPQL, Artist.class);
    }
}
```

FILE: artistGetAll.jpql | JpqlQuery
```
SELECT a FROM Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {

    public static final String JPQL = "SELECT a FROM Artist a WHERE a.id = :id";

    public static TypedQuery<Artist> artistGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Artist.class).setParameter("id", id);
    }
}
```

FILE: artistGetById.jpql | JpqlQuery
```
SELECT a FROM Artist a WHERE a.id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {

    public static final String JPQL = "SELECT c FROM Customer c";

    public static TypedQuery<Customer> customerGetAll(EntityManager em) {
        return em.createQuery(JPQL, Customer.class);
    }
}
```

FILE: customerGetAll.jpql | JpqlQuery
```
SELECT c FROM Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {

    public static final String JPQL = "SELECT c FROM Customer c WHERE c.id = :id";

    public static TypedQuery<Customer> customerGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Customer.class).setParameter("id", id);
    }
}
```

FILE: customerGetById.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    public static final String JPQL = "SELECT c FROM Customer c WHERE c.supportRepId = :id";

    public static TypedQuery<Customer> customerGetBySupportRepId(EntityManager em, int id) {
        return em.createQuery(JPQL, Customer.class).setParameter("id", id);
    }
}
```

FILE: customerGetBySupportRepId.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.supportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {

    public static final String JPQL = "SELECT e FROM Employee e";

    public static TypedQuery<Employee> employeeGetAll(EntityManager em) {
        return em.createQuery(JPQL, Employee.class);
    }
}
```

FILE: employeeGetAll.jpql | JpqlQuery
```
SELECT e FROM Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {

    public static final String JPQL = "SELECT e FROM Employee e WHERE e.id = :id";

    public static TypedQuery<Employee> employeeGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class).setParameter("id", id);
    }
}
```

FILE: employeeGetById.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    public static final String JPQL = "SELECT e FROM Employee e WHERE e.reportsTo = :id";

    public static TypedQuery<Employee> employeeGetReportsTo(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class).setParameter("id", id);
    }
}
```

FILE: employeeGetReportsTo.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.reportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    public static final String JPQL = "SELECT e FROM Employee e WHERE e.reportsTo = :id";

    public static TypedQuery<Employee> employeeGetDirectReports(EntityManager em, int id) {
        return em.createQuery(JPQL, Employee.class).setParameter("id", id);
    }
}
```

FILE: employeeGetDirectReports.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.reportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {

    public static final String JPQL = "SELECT g FROM Genre g";

    public static TypedQuery<Genre> genreGetAll(EntityManager em) {
        return em.createQuery(JPQL, Genre.class);
    }
}
```

FILE: genreGetAll.jpql | JpqlQuery
```
SELECT g FROM Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {

    public static final String JPQL = "SELECT g FROM Genre g WHERE g.id = :id";

    public static TypedQuery<Genre> genreGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Genre.class).setParameter("id", id);
    }
}
```

FILE: genreGetById.jpql | JpqlQuery
```
SELECT g FROM Genre g WHERE g.id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {

    public static final String JPQL = "SELECT i FROM Invoice i";

    public static TypedQuery<Invoice> invoiceGetAll(EntityManager em) {
        return em.createQuery(JPQL, Invoice.class);
    }
}
```

FILE: invoiceGetAll.jpql | JpqlQuery
```
SELECT i FROM Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {

    public static final String JPQL = "SELECT i FROM Invoice i WHERE i.id = :id";

    public static TypedQuery<Invoice> invoiceGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Invoice.class).setParameter("id", id);
    }
}
```

FILE: invoiceGetById.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    public static final String JPQL = "SELECT i FROM Invoice i WHERE i.customerId = :id";

    public static TypedQuery<Invoice> invoiceGetByCustomerId(EntityManager em, int id) {
        return em.createQuery(JPQL, Invoice.class).setParameter("id", id);
    }
}
```

FILE: invoiceGetByCustomerId.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.customerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {

    public static final String JPQL = "SELECT il FROM InvoiceLine il";

    public static TypedQuery<InvoiceLine> invoiceLineGetAll(EntityManager em) {
        return em.createQuery(JPQL, InvoiceLine.class);
    }
}
```

FILE: invoiceLineGetAll.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {

    public static final String JPQL = "SELECT il FROM InvoiceLine il WHERE il.id = :id";

    public static TypedQuery<InvoiceLine> invoiceLineGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: invoiceLineGetById.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    public static final String JPQL = "SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id";

    public static TypedQuery<InvoiceLine> invoiceLineGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: invoiceLineGetByInvoiceId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    public static final String JPQL = "SELECT il FROM InvoiceLine il WHERE il.trackId = :id";

    public static TypedQuery<InvoiceLine> invoiceLineGetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: invoiceLineGetByTrackId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.trackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {

    public static final String JPQL = "SELECT m FROM MediaType m";

    public static TypedQuery<MediaType> mediaTypeGetAll(EntityManager em) {
        return em.createQuery(JPQL, MediaType.class);
    }
}
```

FILE: mediaTypeGetAll.jpql | JpqlQuery
```
SELECT m FROM MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {

    public static final String JPQL = "SELECT m FROM MediaType m WHERE m.id = :id";

    public static TypedQuery<MediaType> mediaTypeGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, MediaType.class).setParameter("id", id);
    }
}
```

FILE: mediaTypeGetById.jpql | JpqlQuery
```
SELECT m FROM MediaType m WHERE m.id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {

    public static final String JPQL = "SELECT p FROM Playlist p";

    public static TypedQuery<Playlist> playlistGetAll(EntityManager em) {
        return em.createQuery(JPQL, Playlist.class);
    }
}
```

FILE: playlistGetAll.jpql | JpqlQuery
```
SELECT p FROM Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {

    public static final String JPQL = "SELECT p FROM Playlist p WHERE p.id = :id";

    public static TypedQuery<Playlist> playlistGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Playlist.class).setParameter("id", id);
    }
}
```

FILE: playlistGetById.jpql | JpqlQuery
```
SELECT p FROM Playlist p WHERE p.id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {

    public static final String JPQL =
            "SELECT t FROM Playlist p, PlaylistTrack plt, Track t "
            + "WHERE p.id = plt.playlistId AND plt.trackId = t.id AND p.id = :id";

    public static TypedQuery<Track> playlistGetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: playlistGetTrackByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Playlist p, PlaylistTrack plt, Track t WHERE p.id = plt.playlistId AND plt.trackId = t.id AND p.id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    public static final String JPQL =
            "SELECT p FROM Playlist p, PlaylistTrack plt "
            + "WHERE p.id = plt.playlistId AND plt.trackId = :id";

    public static TypedQuery<Playlist> playlistGetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, Playlist.class).setParameter("id", id);
    }
}
```

FILE: playlistGetByTrackId.jpql | JpqlQuery
```
SELECT p FROM Playlist p, PlaylistTrack plt WHERE p.id = plt.playlistId AND plt.trackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {

    public static final String JPQL = "SELECT plt FROM PlaylistTrack plt";

    public static TypedQuery<PlaylistTrack> playlistTrackGetAll(EntityManager em) {
        return em.createQuery(JPQL, PlaylistTrack.class);
    }
}
```

FILE: playlistTrackGetAll.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {

    public static final String JPQL = "SELECT plt FROM PlaylistTrack plt WHERE plt.playlistId = :id";

    public static TypedQuery<PlaylistTrack> playlistTrackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: playlistTrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.playlistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {

    public static final String JPQL = "SELECT plt FROM PlaylistTrack plt WHERE plt.trackId = :id";

    public static TypedQuery<PlaylistTrack> playlistTrackGetByTrackId(EntityManager em, int id) {
        return em.createQuery(JPQL, PlaylistTrack.class).setParameter("id", id);
    }
}
```

FILE: playlistTrackGetByTrackId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.trackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {

    public static final String JPQL = "SELECT t FROM Track t";

    public static TypedQuery<Track> trackGetAll(EntityManager em) {
        return em.createQuery(JPQL, Track.class);
    }
}
```

FILE: trackGetAll.jpql | JpqlQuery
```
SELECT t FROM Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {

    public static final String JPQL = "SELECT t FROM Track t WHERE t.id = :id";

    public static TypedQuery<Track> trackGetById(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: trackGetById.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    public static final String JPQL =
            "SELECT t FROM Track t, InvoiceLine il "
            + "WHERE t.id = il.trackId AND il.invoiceId = :id";

    public static TypedQuery<Track> trackGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: trackGetByInvoiceId.jpql | JpqlQuery
```
SELECT t FROM Track t, InvoiceLine il WHERE t.id = il.trackId AND il.invoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    public static final String JPQL =
            "SELECT t FROM Track t, PlaylistTrack plt "
            + "WHERE t.id = plt.trackId AND plt.playlistId = :id";

    public static TypedQuery<Track> trackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: trackGetByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Track t, PlaylistTrack plt WHERE t.id = plt.trackId AND plt.playlistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    public static final String JPQL =
            "SELECT t FROM Track t, Album a "
            + "WHERE t.albumId = a.id AND a.id = :id";

    public static TypedQuery<Track> trackGetByArtistId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: trackGetByArtistId.jpql | JpqlQuery
```
SELECT t FROM Track t, Album a WHERE t.albumId = a.id AND a.id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    public static final String JPQL = "SELECT t FROM Track t WHERE t.albumId = :id";

    public static TypedQuery<Track> trackGetByAlbumId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: trackGetByAlbumId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.albumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    public static final String JPQL = "SELECT t FROM Track t WHERE t.genreId = :id";

    public static TypedQuery<Track> trackGetByGenreId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: trackGetByGenreId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.genreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    public static final String JPQL = "SELECT t FROM Track t WHERE t.mediaTypeId = :id";

    public static TypedQuery<Track> trackGetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery(JPQL, Track.class).setParameter("id", id);
    }
}
```

FILE: trackGetByMediaTypeId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.mediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic; the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every class uses package Shop as the task's example states, not the C# namespaces Chinook.Domain.Entities or Chinook.DataDapper.Repositories.",
    "Only the scalar columns of each table are mapped. The C# navigation properties and collections (Album.Artist, Album.Tracks, Track.Album, InvoiceLine.Track and so on) are not mapped, because the Dapper code never loads them; foreign-key columns are mapped as plain attributes instead. No relationship mapping was added, so no extra joins or fetch behaviour exist.",
    "Convert and ConvertAsync methods, the constructors that initialise collections, Dispose, the Connection property, the repository interfaces and the ApiModel types are not translated: they are not data access.",
    "Java field names are camelCase (id, firstName, ...) and the getters and setters keep the C# property names (getId, getFirstName, ...). The C# names are not kept as field names.",
    "Nullable columns map to wrapper types (Integer for INT NULL, String for NVARCHAR NULL). NOT NULL columns map to primitives (int) or String. NUMERIC(10,2) maps to BigDecimal with precision 10 and scale 2. DATETIME maps to java.time.LocalDateTime.",
    "Each JPQL file name must be unique, so each query method is named after its entity plus the source method name (for example albumGetAll for Album.GetAll), and the query class is named the same with a capital first letter (AlbumGetAll). The JPQL file is named after the method.",
    "The Album GetById parameter is int? in the source, so it is Integer here. A null value binds as null and matches no row, the same as Dapper with Id = NULL.",
    "Single-row Dapper calls (QueryFirstOrDefault) return a TypedQuery here, so the caller must fetch the first row or null, for example with getResultList. The query itself returns the same rows as the Dapper SQL.",
    "Every query is written in JPQL, so no native SQL is used and no SqlQuery file exists. Joins are written as comma joins with the join condition in WHERE, which returns the same rows as the INNER JOIN of the source.",
    "No DISTINCT is added. Track.GetByInvoiceId joins InvoiceLine and can return the same track more than once when an invoice has two lines with that track; the Dapper SQL does the same, so the JPQL keeps that behaviour.",
    "Track.GetByArtistId filters on A.Id = @Id, which is the album id, not an artist id. The translation keeps this behaviour (a.id = :id on Album) and the method name is kept.",
    "Playlist.GetByTrackId selects only PL.Id and PL.Name, which are all the columns of Playlist, so it returns Playlist entities with the same rows.",
    "Employee.GetReportsTo and Employee.GetDirectReports have the same SQL in the source; each has its own query file, with the same JPQL.",
    "InvoiceRepository.GetByEmployeeId throws NotImplementedException and contains no SQL, so it has no translation.",
    "The PlaylistTrack table has a composite primary key, so the entity uses @IdClass with the PlaylistTrackId class, which is included as a JavaEntity file with public getters, setters, equals and hashCode.",
    "Entity names in JPQL are the default unqualified class names. The table schema is written as {{schema}} in every @Table annotation.",
    "Column names in the annotations match the SQL Server column names exactly. No uppercase-column-names setting is used, as the caller specifies.",
    "Nothing has been compiled or run against the database, and no tool was used."
  ]
}
```