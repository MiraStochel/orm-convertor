FILE: Album.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Title", nullable = false, length = 160)
    private String title;

    @Column(name = "ArtistId", nullable = false)
    private int artistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", insertable = false, updatable = false)
    private Artist artist;

    @OneToMany(mappedBy = "album")
    private Set<Track> tracks = new HashSet<>();

    public Album() {
    }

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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "artist")
    private Set<Album> albums = new HashSet<>();

    public Artist() {
    }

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
import jakarta.persistence.FetchType;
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "FirstName", nullable = false, length = 40)
    private String firstName;

    @Column(name = "LastName", nullable = false, length = 20)
    private String lastName;

    @Column(name = "Company", length = 80)
    private String company;

    @Column(name = "Address", length = 70)
    private String address;

    @Column(name = "City", length = 40)
    private String city;

    @Column(name = "State", length = 40)
    private String state;

    @Column(name = "Country", length = 40)
    private String country;

    @Column(name = "PostalCode", length = 10)
    private String postalCode;

    @Column(name = "Phone", length = 24)
    private String phone;

    @Column(name = "Fax", length = 24)
    private String fax;

    @Column(name = "Email", nullable = false, length = 60)
    private String email;

    @Column(name = "SupportRepId")
    private Integer supportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", insertable = false, updatable = false)
    private Employee supportRep;

    @OneToMany(mappedBy = "customer")
    private Set<Invoice> invoices = new HashSet<>();

    public Customer() {
    }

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
import jakarta.persistence.FetchType;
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "LastName", nullable = false, length = 20)
    private String lastName;

    @Column(name = "FirstName", nullable = false, length = 20)
    private String firstName;

    @Column(name = "Title", length = 30)
    private String title;

    @Column(name = "ReportsTo")
    private Integer reportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime birthDate;

    @Column(name = "HireDate")
    private LocalDateTime hireDate;

    @Column(name = "Address", length = 70)
    private String address;

    @Column(name = "City", length = 40)
    private String city;

    @Column(name = "State", length = 40)
    private String state;

    @Column(name = "Country", length = 40)
    private String country;

    @Column(name = "PostalCode", length = 10)
    private String postalCode;

    @Column(name = "Phone", length = 24)
    private String phone;

    @Column(name = "Fax", length = 24)
    private String fax;

    @Column(name = "Email", length = 60)
    private String email;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", insertable = false, updatable = false)
    private Employee reportsToNavigation;

    @OneToMany(mappedBy = "supportRep")
    private Set<Customer> customers = new HashSet<>();

    @OneToMany(mappedBy = "reportsToNavigation")
    private Set<Employee> inverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "genre")
    private Set<Track> tracks = new HashSet<>();

    public Genre() {
    }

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
import jakarta.persistence.FetchType;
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime invoiceDate;

    @Column(name = "BillingAddress", length = 70)
    private String billingAddress;

    @Column(name = "BillingCity", length = 40)
    private String billingCity;

    @Column(name = "BillingState", length = 40)
    private String billingState;

    @Column(name = "BillingCountry", length = 40)
    private String billingCountry;

    @Column(name = "BillingPostalCode", length = 10)
    private String billingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
    private Customer customer;

    @OneToMany(mappedBy = "invoice")
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

    public Invoice() {
    }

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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", insertable = false, updatable = false)
    private Invoice invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track track;

    public InvoiceLine() {
    }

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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "mediaType")
    private Set<Track> tracks = new HashSet<>();

    public MediaType() {
    }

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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "playlist")
    private Set<PlaylistTrack> playlistTracks = new HashSet<>();

    public Playlist() {
    }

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

    private static final long serialVersionUID = 1L;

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
import jakarta.persistence.FetchType;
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
    @Column(name = "PlaylistId", nullable = false)
    private int playlistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int trackId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", insertable = false, updatable = false)
    private Playlist playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track track;

    public PlaylistTrack() {
    }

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
import jakarta.persistence.FetchType;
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
    @Column(name = "Id", nullable = false)
    private int id;

    @Column(name = "Name", nullable = false, length = 200)
    private String name;

    @Column(name = "AlbumId")
    private Integer albumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int mediaTypeId;

    @Column(name = "GenreId")
    private Integer genreId;

    @Column(name = "Composer", length = 220)
    private String composer;

    @Column(name = "Milliseconds", nullable = false)
    private int milliseconds;

    @Column(name = "Bytes")
    private Integer bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal unitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", insertable = false, updatable = false)
    private Album album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", insertable = false, updatable = false)
    private Genre genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", insertable = false, updatable = false)
    private MediaType mediaType;

    @OneToMany(mappedBy = "track")
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "track")
    private Set<PlaylistTrack> playlistTracks = new HashSet<>();

    public Track() {
    }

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
    public static TypedQuery<Album> getAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Album a", Album.class);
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
    public static TypedQuery<Album> getById(EntityManager em, Integer id) {
        TypedQuery<Album> q = em.createQuery("SELECT a FROM Album a WHERE a.id = :id", Album.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Album> getByArtistId(EntityManager em, int id) {
        TypedQuery<Album> q = em.createQuery("SELECT a FROM Album a WHERE a.artistId = :id", Album.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Artist> getAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Artist a", Artist.class);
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
    public static TypedQuery<Artist> getById(EntityManager em, int id) {
        TypedQuery<Artist> q = em.createQuery("SELECT a FROM Artist a WHERE a.id = :id", Artist.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Customer> getAll(EntityManager em) {
        return em.createQuery("SELECT c FROM Customer c", Customer.class);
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
    public static TypedQuery<Customer> getById(EntityManager em, int id) {
        TypedQuery<Customer> q = em.createQuery("SELECT c FROM Customer c WHERE c.id = :id", Customer.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Customer> getBySupportRepId(EntityManager em, int id) {
        TypedQuery<Customer> q = em.createQuery("SELECT c FROM Customer c WHERE c.supportRepId = :id", Customer.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Employee> getAll(EntityManager em) {
        return em.createQuery("SELECT e FROM Employee e", Employee.class);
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
    public static TypedQuery<Employee> getById(EntityManager em, int id) {
        TypedQuery<Employee> q = em.createQuery("SELECT e FROM Employee e WHERE e.id = :id", Employee.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Employee> getReportsTo(EntityManager em, int id) {
        TypedQuery<Employee> q = em.createQuery("SELECT e FROM Employee e WHERE e.reportsTo = :id", Employee.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: EmployeeRepositoryGetReportsTo.jpql | JpqlQuery
```
SELECT e FROM Employee e WHERE e.reportsTo = :id
```

FILE: EmployeeRepositoryGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepositoryGetDirectReports {
    public static TypedQuery<Employee> getDirectReports(EntityManager em, int id) {
        TypedQuery<Employee> q = em.createQuery("SELECT e FROM Employee e WHERE e.reportsTo = :id", Employee.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Genre> getAll(EntityManager em) {
        return em.createQuery("SELECT g FROM Genre g", Genre.class);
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
    public static TypedQuery<Genre> getById(EntityManager em, int id) {
        TypedQuery<Genre> q = em.createQuery("SELECT g FROM Genre g WHERE g.id = :id", Genre.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GenreRepositoryGetById.jpql | JpqlQuery
```
SELECT g FROM Genre g WHERE g.id = :id
```

FILE: InvoiceLineRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetAll {
    public static TypedQuery<InvoiceLine> getAll(EntityManager em) {
        return em.createQuery("SELECT il FROM InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepositoryGetAll.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineRepositoryGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetById {
    public static TypedQuery<InvoiceLine> getById(EntityManager em, int id) {
        TypedQuery<InvoiceLine> q = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.id = :id", InvoiceLine.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: InvoiceLineRepositoryGetById.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.id = :id
```

FILE: InvoiceLineRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByInvoiceId {
    public static TypedQuery<InvoiceLine> getByInvoiceId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> q = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id", InvoiceLine.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: InvoiceLineRepositoryGetByInvoiceId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id
```

FILE: InvoiceLineRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepositoryGetByTrackId {
    public static TypedQuery<InvoiceLine> getByTrackId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> q = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.trackId = :id", InvoiceLine.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: InvoiceLineRepositoryGetByTrackId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.trackId = :id
```

FILE: InvoiceRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetAll {
    public static TypedQuery<Invoice> getAll(EntityManager em) {
        return em.createQuery("SELECT i FROM Invoice i", Invoice.class);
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
    public static TypedQuery<Invoice> getById(EntityManager em, int id) {
        TypedQuery<Invoice> q = em.createQuery("SELECT i FROM Invoice i WHERE i.id = :id", Invoice.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: InvoiceRepositoryGetById.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.id = :id
```

FILE: InvoiceRepositoryGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepositoryGetByCustomerId {
    public static TypedQuery<Invoice> getByCustomerId(EntityManager em, int id) {
        TypedQuery<Invoice> q = em.createQuery("SELECT i FROM Invoice i WHERE i.customerId = :id", Invoice.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: InvoiceRepositoryGetByCustomerId.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.customerId = :id
```

FILE: MediaTypeRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepositoryGetAll {
    public static TypedQuery<MediaType> getAll(EntityManager em) {
        return em.createQuery("SELECT m FROM MediaType m", MediaType.class);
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
    public static TypedQuery<MediaType> getById(EntityManager em, int id) {
        TypedQuery<MediaType> q = em.createQuery("SELECT m FROM MediaType m WHERE m.id = :id", MediaType.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Playlist> getAll(EntityManager em) {
        return em.createQuery("SELECT p FROM Playlist p", Playlist.class);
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
    public static TypedQuery<Playlist> getById(EntityManager em, int id) {
        TypedQuery<Playlist> q = em.createQuery("SELECT p FROM Playlist p WHERE p.id = :id", Playlist.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: PlaylistRepositoryGetById.jpql | JpqlQuery
```
SELECT p FROM Playlist p WHERE p.id = :id
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetTrackByPlaylistId {
    public static TypedQuery<Track> getTrackByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery(
            "SELECT t FROM Playlist p JOIN p.playlistTracks plt JOIN plt.track t WHERE p.id = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: PlaylistRepositoryGetTrackByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Playlist p JOIN p.playlistTracks plt JOIN plt.track t WHERE p.id = :id
```

FILE: PlaylistRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepositoryGetByTrackId {
    public static TypedQuery<Playlist> getByTrackId(EntityManager em, int id) {
        TypedQuery<Playlist> q = em.createQuery(
            "SELECT p FROM Playlist p JOIN p.playlistTracks plt WHERE plt.trackId = :id", Playlist.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: PlaylistRepositoryGetByTrackId.jpql | JpqlQuery
```
SELECT p FROM Playlist p JOIN p.playlistTracks plt WHERE plt.trackId = :id
```

FILE: PlaylistTrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetAll {
    public static TypedQuery<PlaylistTrack> getAll(EntityManager em) {
        return em.createQuery("SELECT plt FROM PlaylistTrack plt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackRepositoryGetAll.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByPlaylistId {
    public static TypedQuery<PlaylistTrack> getByPlaylistId(EntityManager em, int id) {
        TypedQuery<PlaylistTrack> q = em.createQuery(
            "SELECT plt FROM PlaylistTrack plt WHERE plt.playlistId = :id", PlaylistTrack.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: PlaylistTrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.playlistId = :id
```

FILE: PlaylistTrackRepositoryGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackRepositoryGetByTrackId {
    public static TypedQuery<PlaylistTrack> getByTrackId(EntityManager em, int id) {
        TypedQuery<PlaylistTrack> q = em.createQuery(
            "SELECT plt FROM PlaylistTrack plt WHERE plt.trackId = :id", PlaylistTrack.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: PlaylistTrackRepositoryGetByTrackId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.trackId = :id
```

FILE: TrackRepositoryGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetAll {
    public static TypedQuery<Track> getAll(EntityManager em) {
        return em.createQuery("SELECT t FROM Track t", Track.class);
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
    public static TypedQuery<Track> getById(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.id = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: TrackRepositoryGetById.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.id = :id
```

FILE: TrackRepositoryGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByInvoiceId {
    public static TypedQuery<Track> getByInvoiceId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery(
            "SELECT t FROM Track t JOIN t.invoiceLines il WHERE il.invoiceId = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: TrackRepositoryGetByInvoiceId.jpql | JpqlQuery
```
SELECT t FROM Track t JOIN t.invoiceLines il WHERE il.invoiceId = :id
```

FILE: TrackRepositoryGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByPlaylistId {
    public static TypedQuery<Track> getByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery(
            "SELECT t FROM Track t JOIN t.playlistTracks plt WHERE plt.playlistId = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: TrackRepositoryGetByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Track t JOIN t.playlistTracks plt WHERE plt.playlistId = :id
```

FILE: TrackRepositoryGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByArtistId {
    public static TypedQuery<Track> getByArtistId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery(
            "SELECT t FROM Track t JOIN t.album a WHERE a.id = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: TrackRepositoryGetByArtistId.jpql | JpqlQuery
```
SELECT t FROM Track t JOIN t.album a WHERE a.id = :id
```

FILE: TrackRepositoryGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepositoryGetByAlbumId {
    public static TypedQuery<Track> getByAlbumId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.albumId = :id", Track.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Track> getByGenreId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.genreId = :id", Track.class);
        q.setParameter("id", id);
        return q;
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
    public static TypedQuery<Track> getByMediaTypeId(EntityManager em, int id) {
        TypedQuery<Track> q = em.createQuery("SELECT t FROM Track t WHERE t.mediaTypeId = :id", Track.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: TrackRepositoryGetByMediaTypeId.jpql | JpqlQuery
```
SELECT t FROM Track t WHERE t.mediaTypeId = :id
```

REPORT:
```json
{
  "model": "Claude (Anthropic), Claude Opus 4 family",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity fields are written in camelCase (id, title, artistId) with field access. Getters and setters are getId, getTitle and so on, and JPQL uses the camelCase attribute names.",
    "Query classes and JPQL files are named <Entity>Repository<Method> (for example TrackRepositoryGetByInvoiceId). Java methods use camelCase (getByInvoiceId). Each method takes the source parameter name (id) and sets the named JPQL parameter :id.",
    "AlbumRepository.GetById takes int? in the source, so its parameter is Integer.",
    "Dapper ignores the navigation properties, but I mapped them as lazy @ManyToOne / @OneToMany with insertable=false and updatable=false on the join columns. The foreign key columns are also mapped as plain fields. Collections are Sets.",
    "DATETIME columns map to java.time.LocalDateTime. NUMERIC(10,2) columns map to BigDecimal with precision 10 and scale 2.",
    "PlaylistTrack has a composite key. It uses @IdClass with the extra helper class PlaylistTrackId, in its own file with role JavaEntity.",
    "Every table carries schema = \"{{schema}}\" in @Table. No native SQL is used, so there are no SqlQuery files.",
    "The source queries are 'Select *' (or an explicit column list that equals all columns), so they map to entity selects. The source has no ORDER BY, so none is added.",
    "Track GetByArtistId keeps the source behaviour: it joins Album and filters on A.Id = @Id, not on ArtistId. The source parameter is named id but compares with the album id.",
    "EmployeeRepository.GetReportsTo keeps the source behaviour (WHERE ReportsTo = @Id). The Dapper QueryFirstOrDefault becomes a query returning all matching rows, and the caller takes the first. The same applies to the other GetById methods; the primary key makes them return at most one row.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException, so it has no query and no file.",
    "Joins use the mapped relationships (inner joins, duplicates preserved as in the SQL), for example Track JOIN InvoiceLine. In Track GetByInvoiceId, a track appearing on several lines of one invoice is returned once per line, as in the SQL.",
    "The corrected queries (Customer SupportRepId, Playlist.Id) are translated in their corrected form."
  ]
}
```