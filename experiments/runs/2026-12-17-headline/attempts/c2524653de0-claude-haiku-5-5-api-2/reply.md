FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Title")
    private String title;

    @Column(name = "ArtistId", insertable = false, updatable = false)
    private int artistId;

    @ManyToOne
    @JoinColumn(name = "ArtistId")
    private Artist artist;

    @OneToMany(mappedBy = "album")
    private Set<Track> tracks = new HashSet<>();

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }

    public int getArtistId() { return artistId; }
    public void setArtistId(int artistId) { this.artistId = artistId; }

    public Artist getArtist() { return artist; }
    public void setArtist(Artist artist) { this.artist = artist; }

    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @OneToMany(mappedBy = "artist")
    private Set<Album> albums = new HashSet<>();

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<Album> getAlbums() { return albums; }
    public void setAlbums(Set<Album> albums) { this.albums = albums; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "FirstName")
    private String firstName;

    @Column(name = "LastName")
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

    @Column(name = "Email")
    private String email;

    @Column(name = "SupportRepId", insertable = false, updatable = false)
    private Integer supportRepId;

    @ManyToOne
    @JoinColumn(name = "SupportRepId")
    private Employee supportRep;

    @OneToMany(mappedBy = "customer")
    private Set<Invoice> invoices = new HashSet<>();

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

    public Employee getSupportRep() { return supportRep; }
    public void setSupportRep(Employee supportRep) { this.supportRep = supportRep; }

    public Set<Invoice> getInvoices() { return invoices; }
    public void setInvoices(Set<Invoice> invoices) { this.invoices = invoices; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "LastName")
    private String lastName;

    @Column(name = "FirstName")
    private String firstName;

    @Column(name = "Title")
    private String title;

    @Column(name = "ReportsTo", insertable = false, updatable = false)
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

    @ManyToOne
    @JoinColumn(name = "ReportsTo")
    private Employee reportsToNavigation;

    @OneToMany(mappedBy = "supportRep")
    private Set<Customer> customers = new HashSet<>();

    @OneToMany(mappedBy = "reportsToNavigation")
    private Set<Employee> inverseReportsToNavigation = new HashSet<>();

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

    public Employee getReportsToNavigation() { return reportsToNavigation; }
    public void setReportsToNavigation(Employee reportsToNavigation) { this.reportsToNavigation = reportsToNavigation; }

    public Set<Customer> getCustomers() { return customers; }
    public void setCustomers(Set<Customer> customers) { this.customers = customers; }

    public Set<Employee> getInverseReportsToNavigation() { return inverseReportsToNavigation; }
    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) { this.inverseReportsToNavigation = inverseReportsToNavigation; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @OneToMany(mappedBy = "genre")
    private Set<Track> tracks = new HashSet<>();

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "CustomerId", insertable = false, updatable = false)
    private int customerId;

    @Column(name = "InvoiceDate")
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

    @Column(name = "Total")
    private BigDecimal total;

    @ManyToOne
    @JoinColumn(name = "CustomerId")
    private Customer customer;

    @OneToMany(mappedBy = "invoice")
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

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

    public Customer getCustomer() { return customer; }
    public void setCustomer(Customer customer) { this.customer = customer; }

    public Set<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
public class InvoiceLine {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "InvoiceId", insertable = false, updatable = false)
    private int invoiceId;

    @Column(name = "TrackId", insertable = false, updatable = false)
    private int trackId;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    @Column(name = "Quantity")
    private int quantity;

    @ManyToOne
    @JoinColumn(name = "InvoiceId")
    private Invoice invoice;

    @ManyToOne
    @JoinColumn(name = "TrackId")
    private Track track;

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

    public Invoice getInvoice() { return invoice; }
    public void setInvoice(Invoice invoice) { this.invoice = invoice; }

    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @OneToMany(mappedBy = "mediaType")
    private Set<Track> tracks = new HashSet<>();

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<Track> getTracks() { return tracks; }
    public void setTracks(Set<Track> tracks) { this.tracks = tracks; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @OneToMany(mappedBy = "playlist")
    private Set<PlaylistTrack> playlistTracks = new HashSet<>();

    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Set<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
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
        PlaylistTrackId other = (PlaylistTrackId) o;
        return playlistId == other.playlistId && trackId == other.trackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(playlistId, trackId);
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrackId.class)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId")
    private int playlistId;

    @Id
    @Column(name = "TrackId")
    private int trackId;

    @ManyToOne
    @JoinColumn(name = "PlaylistId", insertable = false, updatable = false)
    private Playlist playlist;

    @ManyToOne
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track track;

    public int getPlaylistId() { return playlistId; }
    public void setPlaylistId(int playlistId) { this.playlistId = playlistId; }

    public int getTrackId() { return trackId; }
    public void setTrackId(int trackId) { this.trackId = trackId; }

    public Playlist getPlaylist() { return playlist; }
    public void setPlaylist(Playlist playlist) { this.playlist = playlist; }

    public Track getTrack() { return track; }
    public void setTrack(Track track) { this.track = track; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id")
    private int id;

    @Column(name = "Name")
    private String name;

    @Column(name = "AlbumId", insertable = false, updatable = false)
    private Integer albumId;

    @Column(name = "MediaTypeId", insertable = false, updatable = false)
    private int mediaTypeId;

    @Column(name = "GenreId", insertable = false, updatable = false)
    private Integer genreId;

    @Column(name = "Composer")
    private String composer;

    @Column(name = "Milliseconds")
    private int milliseconds;

    @Column(name = "Bytes")
    private Integer bytes;

    @Column(name = "UnitPrice")
    private BigDecimal unitPrice;

    @ManyToOne
    @JoinColumn(name = "AlbumId")
    private Album album;

    @ManyToOne
    @JoinColumn(name = "GenreId")
    private Genre genre;

    @ManyToOne
    @JoinColumn(name = "MediaTypeId")
    private MediaType mediaType;

    @OneToMany(mappedBy = "track")
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "track")
    private Set<PlaylistTrack> playlistTracks = new HashSet<>();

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

    public Album getAlbum() { return album; }
    public void setAlbum(Album album) { this.album = album; }

    public Genre getGenre() { return genre; }
    public void setGenre(Genre genre) { this.genre = genre; }

    public MediaType getMediaType() { return mediaType; }
    public void setMediaType(MediaType mediaType) { this.mediaType = mediaType; }

    public Set<InvoiceLine> getInvoiceLines() { return invoiceLines; }
    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) { this.invoiceLines = invoiceLines; }

    public Set<PlaylistTrack> getPlaylistTracks() { return playlistTracks; }
    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) { this.playlistTracks = playlistTracks; }
}
```

FILE: AlbumRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Album a";
        return em.createQuery(jpql, Album.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: AlbumRepositoryGetAll.jpql | JpqlQuery
```
SELECT a FROM Album a
```

FILE: AlbumRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "SELECT a FROM Album a WHERE a.id = :id";
        return em.createQuery(jpql, Album.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetById.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.id = :id
```

FILE: AlbumRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepositoryGetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.artistId = :id";
        return em.createQuery(jpql, Album.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: AlbumRepositoryGetByArtistId.jpql | JpqlQuery
```
SELECT a FROM Album a WHERE a.artistId = :id
```

FILE: ArtistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "SELECT a FROM Artist a";
        return em.createQuery(jpql, Artist.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: ArtistRepositoryGetAll.jpql | JpqlQuery
```
SELECT a FROM Artist a
```

FILE: ArtistRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepositoryGetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "SELECT a FROM Artist a WHERE a.id = :id";
        return em.createQuery(jpql, Artist.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: ArtistRepositoryGetById.jpql | JpqlQuery
```
SELECT a FROM Artist a WHERE a.id = :id
```

FILE: CustomerRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "SELECT c FROM Customer c";
        return em.createQuery(jpql, Customer.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: CustomerRepositoryGetAll.jpql | JpqlQuery
```
SELECT c FROM Customer c
```

FILE: CustomerRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.id = :id";
        return em.createQuery(jpql, Customer.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetById.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.id = :id
```

FILE: CustomerRepositoryGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepositoryGetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.supportRepId = :id";
        return em.createQuery(jpql, Customer.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: CustomerRepositoryGetBySupportRepId.jpql | JpqlQuery
```
SELECT c FROM Customer c WHERE c.supportRepId = :id
```

FILE: EmployeeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "SELECT e FROM Employee e";
        return em.createQuery(jpql, Employee.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: EmployeeRepositoryGetAll.jpql | JpqlQuery
```
SELECT e FROM Employee e
```

FILE: EmployeeRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.id = :id";
        return em.createQuery(jpql, Employee.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetById.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.id = :id
```

FILE: EmployeeRepositoryGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.id = :id";
        return em.createQuery(jpql, Employee.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.id = :id
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.reportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: EmployeeRepositoryGetDirectReports.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.reportsTo = :id
```

FILE: GenreRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "SELECT g FROM Genre g";
        return em.createQuery(jpql, Genre.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: GenreRepositoryGetAll.jpql | JpqlQuery
```
SELECT g FROM Genre g
```

FILE: GenreRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepositoryGetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "SELECT g FROM Genre g WHERE g.id = :id";
        return em.createQuery(jpql, Genre.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```
SELECT g FROM Genre g WHERE g.id = :id
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "SELECT i FROM Invoice i";
        return em.createQuery(jpql, Invoice.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: InvoiceRepositoryGetAll.jpql | JpqlQuery
```
SELECT i FROM Invoice i
```

FILE: InvoiceRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.id = :id";
        return em.createQuery(jpql, Invoice.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.id = :id
```

FILE: InvoiceRepositoryGetByEmployeeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByEmployeeId {

    // id is accepted as in the source; the source's query does not use it (it compares with the literal 5).
    public static TypedQuery<Invoice> GetByEmployeeId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.id = i.customerId AND c.supportRepId = 5)";
        return em.createQuery(jpql, Invoice.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: InvoiceRepositoryGetByEmployeeId.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.id = i.customerId AND c.supportRepId = 5)
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.customerId = :id";
        return em.createQuery(jpql, Invoice.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.customerId = :id
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "SELECT l FROM InvoiceLine l";
        return em.createQuery(jpql, InvoiceLine.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: InvoiceLineRepositoryGetAll.jpql | JpqlQuery
```
SELECT l FROM InvoiceLine l
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "SELECT l FROM InvoiceLine l WHERE l.id = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```
SELECT l FROM InvoiceLine l WHERE l.id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT l FROM InvoiceLine l WHERE l.invoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```
SELECT l FROM InvoiceLine l WHERE l.invoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT l FROM InvoiceLine l WHERE l.trackId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```
SELECT l FROM InvoiceLine l WHERE l.trackId = :id
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "SELECT m FROM MediaType m";
        return em.createQuery(jpql, MediaType.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: MediaTypeRepositoryGetAll.jpql | JpqlQuery
```
SELECT m FROM MediaType m
```

FILE: MediaTypeRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "SELECT m FROM MediaType m WHERE m.id = :id";
        return em.createQuery(jpql, MediaType.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeRepositoryGetById.jpql | JpqlQuery
```
SELECT m FROM MediaType m WHERE m.id = :id
```

FILE: PlaylistRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "SELECT p FROM Playlist p";
        return em.createQuery(jpql, Playlist.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: PlaylistRepositoryGetAll.jpql | JpqlQuery
```
SELECT p FROM Playlist p
```

FILE: PlaylistRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE p.id = :id";
        return em.createQuery(jpql, Playlist.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```
SELECT p FROM Playlist p WHERE p.id = :id
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT p FROM Playlist p WHERE EXISTS (SELECT o FROM PlaylistTrack o WHERE o.playlistId = p.id AND o.trackId = :id)";
        return em.createQuery(jpql, Playlist.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```
SELECT p FROM Playlist p WHERE EXISTS (SELECT o FROM PlaylistTrack o WHERE o.playlistId = p.id AND o.trackId = :id)
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "SELECT t FROM Track t";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: TrackRepositoryGetAll.jpql | JpqlQuery
```
SELECT t FROM Track t
```

FILE: TrackRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.id = :id";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.id = :id
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.albumId = :id";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByAlbumId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.albumId = :id
```

FILE: TrackRepositoryGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.genreId = :id";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByGenreId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.genreId = :id
```

FILE: TrackRepositoryGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.mediaTypeId = :id";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.mediaTypeId = :id
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE EXISTS (SELECT p FROM PlaylistTrack p WHERE p.trackId = t.id AND p.playlistId = :id)";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE EXISTS (SELECT p FROM PlaylistTrack p WHERE p.trackId = t.id AND p.playlistId = :id)
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByArtistId {

    // id is accepted as in the source; the source's query does not use it (it compares with the literal 5).
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.id = t.albumId AND a.artistId = 5)";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true");
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.id = t.albumId AND a.artistId = 5)
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE EXISTS (SELECT o FROM InvoiceLine o WHERE o.trackId = t.id AND o.invoiceId = :id)";
        return em.createQuery(jpql, Track.class)
                .setHint("eclipselink.read-only", "true")
                .setParameter("id", id);
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE EXISTS (SELECT o FROM InvoiceLine o WHERE o.trackId = t.id AND o.invoiceId = :id)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop as the task names it for all classes and queries, not the C# namespace Chinook.Domain.Entities.",
    "Convert and ConvertAsync methods, IConvertModel and the ApiModel types were dropped: they depend on types not in the input and are not persistence mapping.",
    "Entities map fields with annotations on fields (field access); all tables carry the schema placeholder {{schema}} in @Table.",
    "Navigation properties are mapped as in the source (ManyToOne and OneToMany with mappedBy), so the collections are lazy and not read by any query except through EXISTS subqueries.",
    "Each foreign key column that is also a navigation is mapped twice: once as a read-only basic field (insertable and updatable false) that the JPQL compares, once as the writable side of the relationship. The translation never writes, so the basic fields are never persisted.",
    "PlaylistTrack uses @IdClass(PlaylistTrackId) with two basic @Id fields; PlaylistTrackId is a separate public class in its own file because the rules allow one public class per file.",
    "NOT NULL, column lengths and SQL types are not mapped: they only affect DDL, and the tables are not created or altered. DATETIME maps to LocalDateTime, NUMERIC(10,2) to BigDecimal, INT to int or Integer for nullable columns, NVARCHAR to String.",
    "Each query file is named RepositoryName plus method name (for example TrackRepositoryGetAll) because method names repeat across repositories; the JPQL file carries the same base name, not the bare method name.",
    "Query methods keep the source names (GetAll, GetById, ...) as Java method names; the spelling is not changed to camel case.",
    "The source's AsNoTrackingWithIdentityResolution is translated as the EclipseLink hint eclipselink.read-only set to true on every query; the returned rows are the same, but identity resolution is not replicated.",
    "FindAsync calls are translated as JPQL equality on the id, which returns a list; callers use getSingleResult or getResultList and must handle absence themselves, because EF's FindAsync returned null when no row matched.",
    "Album GetById takes Integer because the source takes int?; a null id yields no rows, while EF's FindAsync with null would not have worked.",
    "Employee GetReportsTo keeps the source behaviour: it returns the employee whose id is given, not the manager, as the source's FindAsync did.",
    "InvoiceRepository GetByEmployeeId and TrackRepository GetByArtistId keep the literal 5 of the source; the id parameter is accepted but not bound, as in the source.",
    "The source's Any and SelectMany over navigations are translated as correlated EXISTS subqueries on the basic id columns; they return the same rows for these tables.",
    "Playlist GetByTrackId and Track GetByPlaylistId and GetByInvoiceId use EXISTS over PlaylistTrack and InvoiceLine on the id columns instead of navigation collections.",
    "No native SQL is used, so there are no SqlQuery files. Every query returns an entity, so there are no projection Query files.",
    "The persistence unit (persistence.xml), the entity list and the database connection are not part of the answer; the caller supplies them.",
    "The source's ordering is absent, so the translated queries have no ORDER BY either; row order is unspecified in both versions.",
    "Commented-out code in InvoiceRepository GetAll was dropped, as it does nothing.",
    "No tool, web search, file access, or external source was used; no interface context was supplied."
  ]
}
```