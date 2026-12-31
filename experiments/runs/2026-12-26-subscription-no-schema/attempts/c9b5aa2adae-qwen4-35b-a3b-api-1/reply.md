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

    @Column(name = "ArtistId")
    private int artistId;

    @ManyToOne
    @JoinColumn(name = "ArtistId", insertable = false, updatable = false)
    private Artist artist;

    @OneToMany(mappedBy = "album")
    private Set<Track> tracks = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public int getArtistId() {
        return artistId;
    }

    public void setArtistId(int artistId) {
        this.artistId = artistId;
    }

    public Artist getArtist() {
        return artist;
    }

    public void setArtist(Artist artist) {
        this.artist = artist;
    }

    public Set<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.tracks = tracks;
    }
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

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Set<Album> getAlbums() {
        return albums;
    }

    public void setAlbums(Set<Album> albums) {
        this.albums = albums;
    }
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

    @Column(name = "SupportRepId")
    private Integer supportRepId;

    @ManyToOne
    @JoinColumn(name = "SupportRepId", insertable = false, updatable = false)
    private Employee supportRep;

    @OneToMany(mappedBy = "customer")
    private Set<Invoice> invoices = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getCompany() {
        return company;
    }

    public void setCompany(String company) {
        this.company = company;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPostalCode() {
        return postalCode;
    }

    public void setPostalCode(String postalCode) {
        this.postalCode = postalCode;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Integer getSupportRepId() {
        return supportRepId;
    }

    public void setSupportRepId(Integer supportRepId) {
        this.supportRepId = supportRepId;
    }

    public Employee getSupportRep() {
        return supportRep;
    }

    public void setSupportRep(Employee supportRep) {
        this.supportRep = supportRep;
    }

    public Set<Invoice> getInvoices() {
        return invoices;
    }

    public void setInvoices(Set<Invoice> invoices) {
        this.invoices = invoices;
    }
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

    @ManyToOne
    @JoinColumn(name = "ReportsTo", insertable = false, updatable = false)
    private Employee reportsToNavigation;

    @OneToMany(mappedBy = "supportRep")
    private Set<Customer> customers = new HashSet<>();

    @OneToMany(mappedBy = "reportsToNavigation")
    private Set<Employee> inverseReportsToNavigation = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getReportsTo() {
        return reportsTo;
    }

    public void setReportsTo(Integer reportsTo) {
        this.reportsTo = reportsTo;
    }

    public LocalDateTime getBirthDate() {
        return birthDate;
    }

    public void setBirthDate(LocalDateTime birthDate) {
        this.birthDate = birthDate;
    }

    public LocalDateTime getHireDate() {
        return hireDate;
    }

    public void setHireDate(LocalDateTime hireDate) {
        this.hireDate = hireDate;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPostalCode() {
        return postalCode;
    }

    public void setPostalCode(String postalCode) {
        this.postalCode = postalCode;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Employee getReportsToNavigation() {
        return reportsToNavigation;
    }

    public void setReportsToNavigation(Employee reportsToNavigation) {
        this.reportsToNavigation = reportsToNavigation;
    }

    public Set<Customer> getCustomers() {
        return customers;
    }

    public void setCustomers(Set<Customer> customers) {
        this.customers = customers;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return inverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) {
        this.inverseReportsToNavigation = inverseReportsToNavigation;
    }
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

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Set<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.tracks = tracks;
    }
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

    @Column(name = "CustomerId")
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

    @Column(name = "Total", precision = 10, scale = 2)
    private BigDecimal total;

    @ManyToOne
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
    private Customer customer;

    @OneToMany(mappedBy = "invoice")
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public LocalDateTime getInvoiceDate() {
        return invoiceDate;
    }

    public void setInvoiceDate(LocalDateTime invoiceDate) {
        this.invoiceDate = invoiceDate;
    }

    public String getBillingAddress() {
        return billingAddress;
    }

    public void setBillingAddress(String billingAddress) {
        this.billingAddress = billingAddress;
    }

    public String getBillingCity() {
        return billingCity;
    }

    public void setBillingCity(String billingCity) {
        this.billingCity = billingCity;
    }

    public String getBillingState() {
        return billingState;
    }

    public void setBillingState(String billingState) {
        this.billingState = billingState;
    }

    public String getBillingCountry() {
        return billingCountry;
    }

    public void setBillingCountry(String billingCountry) {
        this.billingCountry = billingCountry;
    }

    public String getBillingPostalCode() {
        return billingPostalCode;
    }

    public void setBillingPostalCode(String billingPostalCode) {
        this.billingPostalCode = billingPostalCode;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }

    public Customer getCustomer() {
        return customer;
    }

    public void setCustomer(Customer customer) {
        this.customer = customer;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }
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

    @Column(name = "InvoiceId")
    private int invoiceId;

    @Column(name = "TrackId")
    private int trackId;

    @Column(name = "UnitPrice", precision = 10, scale = 2)
    private BigDecimal unitPrice;

    @Column(name = "Quantity")
    private int quantity;

    @ManyToOne
    @JoinColumn(name = "InvoiceId", insertable = false, updatable = false)
    private Invoice invoice;

    @ManyToOne
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track track;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public int getInvoiceId() {
        return invoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.invoiceId = invoiceId;
    }

    public int getTrackId() {
        return trackId;
    }

    public void setTrackId(int trackId) {
        this.trackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public Invoice getInvoice() {
        return invoice;
    }

    public void setInvoice(Invoice invoice) {
        this.invoice = invoice;
    }

    public Track getTrack() {
        return track;
    }

    public void setTrack(Track track) {
        this.track = track;
    }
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

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Set<Track> getTracks() {
        return tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.tracks = tracks;
    }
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

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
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
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.Pk.class)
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

    public int getPlaylistId() {
        return playlistId;
    }

    public void setPlaylistId(int playlistId) {
        this.playlistId = playlistId;
    }

    public int getTrackId() {
        return trackId;
    }

    public void setTrackId(int trackId) {
        this.trackId = trackId;
    }

    public Playlist getPlaylist() {
        return playlist;
    }

    public void setPlaylist(Playlist playlist) {
        this.playlist = playlist;
    }

    public Track getTrack() {
        return track;
    }

    public void setTrack(Track track) {
        this.track = track;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PlaylistTrack)) {
            return false;
        }
        PlaylistTrack that = (PlaylistTrack) other;
        return playlistId == that.playlistId && trackId == that.trackId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(playlistId, trackId);
    }

    public static class Pk implements Serializable {

        private static final long serialVersionUID = 1L;

        private int playlistId;
        private int trackId;

        public Pk() {
        }

        public int getPlaylistId() {
            return playlistId;
        }

        public void setPlaylistId(int playlistId) {
            this.playlistId = playlistId;
        }

        public int getTrackId() {
            return trackId;
        }

        public void setTrackId(int trackId) {
            this.trackId = trackId;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof Pk)) {
                return false;
            }
            Pk that = (Pk) other;
            return playlistId == that.playlistId && trackId == that.trackId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(playlistId, trackId);
        }
    }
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

    @Column(name = "AlbumId")
    private Integer albumId;

    @Column(name = "MediaTypeId")
    private int mediaTypeId;

    @Column(name = "GenreId")
    private Integer genreId;

    @Column(name = "Composer")
    private String composer;

    @Column(name = "Milliseconds")
    private int milliseconds;

    @Column(name = "Bytes")
    private Integer bytes;

    @Column(name = "UnitPrice", precision = 10, scale = 2)
    private BigDecimal unitPrice;

    @ManyToOne
    @JoinColumn(name = "AlbumId", insertable = false, updatable = false)
    private Album album;

    @ManyToOne
    @JoinColumn(name = "GenreId", insertable = false, updatable = false)
    private Genre genre;

    @ManyToOne
    @JoinColumn(name = "MediaTypeId", insertable = false, updatable = false)
    private MediaType mediaType;

    @OneToMany(mappedBy = "track")
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "track")
    private Set<PlaylistTrack> playlistTracks = new HashSet<>();

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getAlbumId() {
        return albumId;
    }

    public void setAlbumId(Integer albumId) {
        this.albumId = albumId;
    }

    public int getMediaTypeId() {
        return mediaTypeId;
    }

    public void setMediaTypeId(int mediaTypeId) {
        this.mediaTypeId = mediaTypeId;
    }

    public Integer getGenreId() {
        return genreId;
    }

    public void setGenreId(Integer genreId) {
        this.genreId = genreId;
    }

    public String getComposer() {
        return composer;
    }

    public void setComposer(String composer) {
        this.composer = composer;
    }

    public int getMilliseconds() {
        return milliseconds;
    }

    public void setMilliseconds(int milliseconds) {
        this.milliseconds = milliseconds;
    }

    public Integer getBytes() {
        return bytes;
    }

    public void setBytes(Integer bytes) {
        this.bytes = bytes;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public Album getAlbum() {
        return album;
    }

    public void setAlbum(Album album) {
        this.album = album;
    }

    public Genre getGenre() {
        return genre;
    }

    public void setGenre(Genre genre) {
        this.genre = genre;
    }

    public MediaType getMediaType() {
        return mediaType;
    }

    public void setMediaType(MediaType mediaType) {
        this.mediaType = mediaType;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return invoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        this.invoiceLines = invoiceLines;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return playlistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        this.playlistTracks = playlistTracks;
    }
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
        String jpql = "SELECT a FROM Album a WHERE a.id = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery

```
SELECT a FROM Album a WHERE a.id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT a FROM Album a WHERE a.artistId = :id";
        return em.createQuery(jpql, Album.class)
                .setParameter("id", id);
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery

```
SELECT a FROM Album a WHERE a.artistId = :id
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
        String jpql = "SELECT a FROM Artist a WHERE a.id = :id";
        return em.createQuery(jpql, Artist.class)
                .setParameter("id", id);
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery

```
SELECT a FROM Artist a WHERE a.id = :id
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
        String jpql = "SELECT c FROM Customer c WHERE c.id = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery

```
SELECT c FROM Customer c WHERE c.id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "SELECT c FROM Customer c WHERE c.supportRepId = :id";
        return em.createQuery(jpql, Customer.class)
                .setParameter("id", id);
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery

```
SELECT c FROM Customer c WHERE c.supportRepId = :id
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
        String jpql = "SELECT e FROM Employee e WHERE e.id = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery

```
SELECT e FROM Employee e WHERE e.id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.reportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery

```
SELECT e FROM Employee e WHERE e.reportsTo = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "SELECT e FROM Employee e WHERE e.reportsTo = :id";
        return em.createQuery(jpql, Employee.class)
                .setParameter("id", id);
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery

```
SELECT e FROM Employee e WHERE e.reportsTo = :id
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
        String jpql = "SELECT g FROM Genre g WHERE g.id = :id";
        return em.createQuery(jpql, Genre.class)
                .setParameter("id", id);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery

```
SELECT g FROM Genre g WHERE g.id = :id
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
        String jpql = "SELECT i FROM Invoice i WHERE i.id = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery

```
SELECT i FROM Invoice i WHERE i.id = :id
```

FILE: InvoiceGetByCustomerId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "SELECT i FROM Invoice i WHERE i.customerId = :id";
        return em.createQuery(jpql, Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery

```
SELECT i FROM Invoice i WHERE i.customerId = :id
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
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.id = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery

```
SELECT il FROM InvoiceLine il WHERE il.id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery

```
SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT il FROM InvoiceLine il WHERE il.trackId = :id";
        return em.createQuery(jpql, InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery

```
SELECT il FROM InvoiceLine il WHERE il.trackId = :id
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
        String jpql = "SELECT m FROM MediaType m WHERE m.id = :id";
        return em.createQuery(jpql, MediaType.class)
                .setParameter("id", id);
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery

```
SELECT m FROM MediaType m WHERE m.id = :id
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
        String jpql = "SELECT p FROM Playlist p WHERE p.id = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery

```
SELECT p FROM Playlist p WHERE p.id = :id
```

FILE: PlaylistGetTrackByPlaylistId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetTrackByPlaylistId {

    public static TypedQuery<Track> GetTrackByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM PlaylistTrack pt JOIN pt.playlist pl JOIN pt.track t WHERE pl.id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery

```
SELECT t FROM PlaylistTrack pt JOIN pt.playlist pl JOIN pt.track t WHERE pl.id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pl FROM PlaylistTrack pt JOIN pt.playlist pl WHERE pt.trackId = :id";
        return em.createQuery(jpql, Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery

```
SELECT pl FROM PlaylistTrack pt JOIN pt.playlist pl WHERE pt.trackId = :id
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
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.playlistId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery

```
SELECT pt FROM PlaylistTrack pt WHERE pt.playlistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {

    public static TypedQuery<PlaylistTrack> GetByTrackId(EntityManager em, int id) {
        String jpql = "SELECT pt FROM PlaylistTrack pt WHERE pt.trackId = :id";
        return em.createQuery(jpql, PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery

```
SELECT pt FROM PlaylistTrack pt WHERE pt.trackId = :id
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
        String jpql = "SELECT t FROM Track t WHERE t.id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery

```
SELECT t FROM Track t WHERE t.id = :id
```

FILE: TrackGetByInvoiceId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "SELECT t FROM InvoiceLine il JOIN il.track t WHERE il.invoiceId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery

```
SELECT t FROM InvoiceLine il JOIN il.track t WHERE il.invoiceId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM PlaylistTrack pt JOIN pt.track t WHERE pt.playlistId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery

```
SELECT t FROM PlaylistTrack pt JOIN pt.track t WHERE pt.playlistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t JOIN t.album a WHERE a.id = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery

```
SELECT t FROM Track t JOIN t.album a WHERE a.id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.albumId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery

```
SELECT t FROM Track t WHERE t.albumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.genreId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery

```
SELECT t FROM Track t WHERE t.genreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "SELECT t FROM Track t WHERE t.mediaTypeId = :id";
        return em.createQuery(jpql, Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery

```
SELECT t FROM Track t WHERE t.mediaTypeId = :id
```

REPORT:

```json
{
  "model": "Anthropic Claude; the interface did not disclose an exact version string to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the instructions fix `package Shop;` for every file, so all entity and query classes are in `Shop`, although the input namespaces are `Chinook.Domain.Entities` (entities) and `Chinook.DataDapper.Repositories` (repositories). One package was required so that the caller can compile the query files against the entities.",
    "Property names: C# PascalCase properties were written as Java lowerCamelCase fields with matching getters/setters (`Id` -> `id`/`getId()`, `ArtistId` -> `artistId`/`getArtistId()`). Every column is nevertheless bound explicitly with `@Column(name = \"...\")` / `@JoinColumn(name = \"...\")` to the exact name the C# property has (`Id`, `Title`, `ArtistId`, `SupportRepId`, `ReportsTo`, ...), so the generated SQL touches the same columns whatever the naming strategy does.",
    "Column names of the database were taken from the SQL of the input repositories, which show `T.Id`, `IL.TrackId`, `IL.InvoiceID`, `PLT.PlaylistId`, `PLT.TrackID`, `A.Id`, `PL.Id`: primary keys are the column `Id`, foreign keys are `<Table>Id`, except `Employee.ReportsTo` and `PlaylistTrack(PlaylistId, TrackId)`. Table names are the C# class names (Album, Artist, Customer, Employee, Genre, Invoice, InvoiceLine, MediaType, Playlist, PlaylistTrack, Track).",
    "Schema: every `@Table` carries `schema = \"{{schema}}\"`. No native SQL was needed, so no SQL text with the schema placeholder was written.",
    "`PlaylistTrack` has no single key in the input; it is mapped with a composite key through a nested `@IdClass` (`PlaylistTrack.Pk`), kept inside the entity file so that one file still holds one top-level public class. The nested class is not annotated with `@Entity`, so the caller's persistence-unit builder does not pick it up separately.",
    "No `@GeneratedValue`: the input has no identity or sequence configuration and the code only reads, so the identifiers are treated as assigned.",
    "Associations that share a column with a basic property (`Album.artist`/`artistId`, `Track.album`/`albumId`, `Customer.supportRep`/`supportRepId`, `Employee.reportsToNavigation`/`reportsTo`, `InvoiceLine.*`, `PlaylistTrack.*`) are mapped with `@JoinColumn(..., insertable = false, updatable = false)` so both mappings can coexist. Fetch types are the JPA defaults: `@ManyToOne` eager, `@OneToMany` lazy.",
    "`QueryFirstOrDefault` / `QueryFirstOrDefaultAsync` cannot be expressed by a method that returns an unexecuted `TypedQuery`; the translated method returns the plain query (no `setMaxResults`, no `getSingleResult`). Taking the first row, or null when there is none, is left to the caller. This affects AlbumGetById, ArtistGetById, CustomerGetById, EmployeeGetById, EmployeeGetReportsTo, GenreGetById, InvoiceGetById, InvoiceLineGetById, MediaTypeGetById, PlaylistGetById, TrackGetById.",
    "`InvoiceRepository.GetByEmployeeId` throws `NotImplementedException` in the input and has no SQL, so no query file was produced for it.",
    "`EmployeeRepository.GetReportsTo` and `EmployeeRepository.GetDirectReports` use the same SQL in the input; they were translated into two files with the same JPQL.",
    "The `Convert`/`ConvertAsync` methods, the `IConvertModel<T>` interface, the `*ApiModel` types, the repository interfaces, the `DbInfo` connection helper, the connection creation and the empty `Dispose` implementations were not translated: they are not data access, they are not part of the supplied types, and the role list only allows entity and query files.",
    "Type mapping: C# `int` -> `int`, `int?` -> `Integer`, `string` -> `String`, `DateTime`/`DateTime?` -> `java.time.LocalDateTime`, `decimal` -> `java.math.BigDecimal` (with `precision = 10, scale = 2` on Total, UnitPrice), `ICollection<T>`/`HashSet<T>` -> `java.util.Set<T>` initialised with a `HashSet` as in the constructors.",
    "All queries were translated to JPQL (no `em.createNativeQuery`), so no `SqlQuery` files were produced; the JPQL of each query is duplicated in a `.jpql` file named like its `.java` file, and the JPQL string is also inline in the Java file because a query file cannot read a resource at run time.",
    "Query method names keep the PascalCase spelling of the input methods (`GetAll`, `GetById`, `GetByArtistId`, ...) and the single parameter keeps the name `id` used by the input's anonymous parameter objects (Dapper matches `@id`/`@Id` case-insensitively)."
  ]
}
```