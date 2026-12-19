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
    @Column(name = "Id")
    private int id;

    @Column(name = "Title", nullable = false, length = 160)
    private String title;

    @Column(name = "ArtistId", nullable = false)
    private int artistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", insertable = false, updatable = false)
    private Artist artist;

    @OneToMany(mappedBy = "album", fetch = FetchType.LAZY)
    private Set<Track> tracks = new HashSet<>();

    public Album() {
    }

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
import jakarta.persistence.FetchType;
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

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "artist", fetch = FetchType.LAZY)
    private Set<Album> albums = new HashSet<>();

    public Artist() {
    }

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
    @Column(name = "Id")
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

    @OneToMany(mappedBy = "customer", fetch = FetchType.LAZY)
    private Set<Invoice> invoices = new HashSet<>();

    public Customer() {
    }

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
    @Column(name = "Id")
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

    @OneToMany(mappedBy = "supportRep", fetch = FetchType.LAZY)
    private Set<Customer> customers = new HashSet<>();

    @OneToMany(mappedBy = "reportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> inverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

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
import jakarta.persistence.FetchType;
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

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "genre", fetch = FetchType.LAZY)
    private Set<Track> tracks = new HashSet<>();

    public Genre() {
    }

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
    @Column(name = "Id")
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

    @OneToMany(mappedBy = "invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

    public Invoice() {
    }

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
    @Column(name = "Id")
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
import jakarta.persistence.FetchType;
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

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "mediaType", fetch = FetchType.LAZY)
    private Set<Track> tracks = new HashSet<>();

    public MediaType() {
    }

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
import jakarta.persistence.FetchType;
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

    @Column(name = "Name", length = 120)
    private String name;

    @OneToMany(mappedBy = "playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> playlistTracks = new HashSet<>();

    public Playlist() {
    }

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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PlaylistTrackId)) {
            return false;
        }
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
    @Column(name = "PlaylistId")
    private int playlistId;

    @Id
    @Column(name = "TrackId")
    private int trackId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", insertable = false, updatable = false)
    private Playlist playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
    private Track track;

    public PlaylistTrack() {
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
    @Column(name = "Id")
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

    @OneToMany(mappedBy = "track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> invoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> playlistTracks = new HashSet<>();

    public Track() {
    }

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
    public static TypedQuery<Album> albumGetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Album a", Album.class);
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
    public static TypedQuery<Album> albumGetById(EntityManager em, Integer id) {
        return em.createQuery("SELECT a FROM Album a WHERE a.id = :id", Album.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Album> albumGetByArtistId(EntityManager em, int id) {
        return em.createQuery("SELECT a FROM Album a WHERE a.artistId = :id", Album.class)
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
    public static TypedQuery<Artist> artistGetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Artist a", Artist.class);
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
    public static TypedQuery<Artist> artistGetById(EntityManager em, int id) {
        return em.createQuery("SELECT a FROM Artist a WHERE a.id = :id", Artist.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Customer> customerGetAll(EntityManager em) {
        return em.createQuery("SELECT c FROM Customer c", Customer.class);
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
    public static TypedQuery<Customer> customerGetById(EntityManager em, int id) {
        return em.createQuery("SELECT c FROM Customer c WHERE c.id = :id", Customer.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Customer> customerGetBySupportRepId(EntityManager em, int id) {
        return em.createQuery("SELECT c FROM Customer c WHERE c.supportRepId = :id", Customer.class)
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
    public static TypedQuery<Employee> employeeGetAll(EntityManager em) {
        return em.createQuery("SELECT e FROM Employee e", Employee.class);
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
    public static TypedQuery<Employee> employeeGetById(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.id = :id", Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Employee> employeeGetReportsTo(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.reportsTo = :id", Employee.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Employee> employeeGetDirectReports(EntityManager em, int id) {
        return em.createQuery("SELECT e FROM Employee e WHERE e.reportsTo = :id", Employee.class)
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
    public static TypedQuery<Genre> genreGetAll(EntityManager em) {
        return em.createQuery("SELECT g FROM Genre g", Genre.class);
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
    public static TypedQuery<Genre> genreGetById(EntityManager em, int id) {
        return em.createQuery("SELECT g FROM Genre g WHERE g.id = :id", Genre.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```
SELECT g FROM Genre g WHERE g.id = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {
    public static TypedQuery<InvoiceLine> invoiceLineGetAll(EntityManager em) {
        return em.createQuery("SELECT il FROM InvoiceLine il", InvoiceLine.class);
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
    public static TypedQuery<InvoiceLine> invoiceLineGetById(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.id = :id", InvoiceLine.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<InvoiceLine> invoiceLineGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.invoiceId = :id", InvoiceLine.class)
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
    public static TypedQuery<InvoiceLine> invoiceLineGetByTrackId(EntityManager em, int id) {
        return em.createQuery("SELECT il FROM InvoiceLine il WHERE il.trackId = :id", InvoiceLine.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```
SELECT il FROM InvoiceLine il WHERE il.trackId = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {
    public static TypedQuery<Invoice> invoiceGetAll(EntityManager em) {
        return em.createQuery("SELECT i FROM Invoice i", Invoice.class);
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
    public static TypedQuery<Invoice> invoiceGetById(EntityManager em, int id) {
        return em.createQuery("SELECT i FROM Invoice i WHERE i.id = :id", Invoice.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Invoice> invoiceGetByCustomerId(EntityManager em, int id) {
        return em.createQuery("SELECT i FROM Invoice i WHERE i.customerId = :id", Invoice.class)
                .setParameter("id", id);
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```
SELECT i FROM Invoice i WHERE i.customerId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {
    public static TypedQuery<MediaType> mediaTypeGetAll(EntityManager em) {
        return em.createQuery("SELECT m FROM MediaType m", MediaType.class);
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
    public static TypedQuery<MediaType> mediaTypeGetById(EntityManager em, int id) {
        return em.createQuery("SELECT m FROM MediaType m WHERE m.id = :id", MediaType.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Playlist> playlistGetAll(EntityManager em) {
        return em.createQuery("SELECT p FROM Playlist p", Playlist.class);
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
    public static TypedQuery<Playlist> playlistGetById(EntityManager em, int id) {
        return em.createQuery("SELECT p FROM Playlist p WHERE p.id = :id", Playlist.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Track> playlistGetTrackByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM Playlist p JOIN p.playlistTracks plt JOIN plt.track t WHERE p.id = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetTrackByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM Playlist p JOIN p.playlistTracks plt JOIN plt.track t WHERE p.id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {
    public static TypedQuery<Playlist> playlistGetByTrackId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT pl FROM Playlist pl JOIN pl.playlistTracks plt WHERE plt.trackId = :id",
                Playlist.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```
SELECT pl FROM Playlist pl JOIN pl.playlistTracks plt WHERE plt.trackId = :id
```

FILE: PlaylistTrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetAll {
    public static TypedQuery<PlaylistTrack> playlistTrackGetAll(EntityManager em) {
        return em.createQuery("SELECT plt FROM PlaylistTrack plt", PlaylistTrack.class);
    }
}
```

FILE: PlaylistTrackGetAll.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt
```

FILE: PlaylistTrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByPlaylistId {
    public static TypedQuery<PlaylistTrack> playlistTrackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery("SELECT plt FROM PlaylistTrack plt WHERE plt.playlistId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.playlistId = :id
```

FILE: PlaylistTrackGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistTrackGetByTrackId {
    public static TypedQuery<PlaylistTrack> playlistTrackGetByTrackId(EntityManager em, int id) {
        return em.createQuery("SELECT plt FROM PlaylistTrack plt WHERE plt.trackId = :id", PlaylistTrack.class)
                .setParameter("id", id);
    }
}
```

FILE: PlaylistTrackGetByTrackId.jpql | JpqlQuery
```
SELECT plt FROM PlaylistTrack plt WHERE plt.trackId = :id
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {
    public static TypedQuery<Track> trackGetAll(EntityManager em) {
        return em.createQuery("SELECT t FROM Track t", Track.class);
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
    public static TypedQuery<Track> trackGetById(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.id = :id", Track.class)
                .setParameter("id", id)
                .setMaxResults(1);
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
    public static TypedQuery<Track> trackGetByInvoiceId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM InvoiceLine il JOIN il.track t WHERE il.invoiceId = :id",
                Track.class)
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
    public static TypedQuery<Track> trackGetByPlaylistId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM PlaylistTrack plt JOIN plt.track t WHERE plt.playlistId = :id",
                Track.class)
                .setParameter("id", id);
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```
SELECT t FROM PlaylistTrack plt JOIN plt.track t WHERE plt.playlistId = :id
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {
    public static TypedQuery<Track> trackGetByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM Track t JOIN t.album a WHERE a.id = :id",
                Track.class)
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
    public static TypedQuery<Track> trackGetByAlbumId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.albumId = :id", Track.class)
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
    public static TypedQuery<Track> trackGetByGenreId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.genreId = :id", Track.class)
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
    public static TypedQuery<Track> trackGetByMediaTypeId(EntityManager em, int id) {
        return em.createQuery("SELECT t FROM Track t WHERE t.mediaTypeId = :id", Track.class)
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
  "model": "Claude (Anthropic), Claude Opus 4.x family",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each repository method became one query: class and file name = entity name + method name (e.g. TrackGetByInvoiceId); the static method is the same name in lower camel case; the JPQL file has the class name. Repository-prefix names were needed because the source methods (GetAll, GetById, ...) repeat across repositories.",
    "Java fields use lower camel case (id, artistId, ...), with explicit @Column names giving the exact database column names. JPQL uses these attribute names. All tables use schema {{schema}} in @Table.",
    "The entity classes carry only the mapping: the IConvertModel/ApiModel Convert and ConvertAsync methods are not translated, because they are not data access. PlaylistTrackId.java was added as the @IdClass of PlaylistTrack (composite key PlaylistId, TrackId).",
    "Navigation properties are mapped as lazy @ManyToOne / @OneToMany(mappedBy) associations. Their join columns are insertable=false, updatable=false, because the foreign key columns are also mapped as plain fields, as in the input. Collections are Set with HashSet initialisation.",
    "DATETIME columns map to java.time.LocalDateTime; NUMERIC(10,2) columns map to BigDecimal (precision 10, scale 2). Nullable columns use wrapper types or reference types.",
    "Dapper QueryFirstOrDefault methods (GetById, Employee GetReportsTo) become queries with setMaxResults(1), which returns the first row or none. No ORDER BY exists in the source, so the first row is whatever the database returns first, as in the source. The Album GetById parameter 'int? id' becomes Integer.",
    "Track GetByArtistId keeps the source behaviour: it joins Track to Album and filters on Album.Id = @Id (not ArtistId), and so excludes tracks with a null AlbumId.",
    "Track GetByInvoiceId and GetByPlaylistId return one Track row per matching InvoiceLine / PlaylistTrack row, with no DISTINCT, as the source SQL does.",
    "Playlist GetTrackByPlaylistId and Playlist GetByTrackId use the corrected queries from the input (Playlist.Id) and return Track and Playlist entities respectively.",
    "InvoiceRepository.GetByEmployeeId only throws NotImplementedException and has no query, so it has no translation. Dispose, the connection property and the constructor are infrastructure and are not translated.",
    "I used JPQL only and no native SQL, so there is no SqlQuery file. Mixed-case unquoted identifiers are fine on SQL Server, so no delimited identifiers are used. The excerpt column casing (e.g. TrackID, InvoiceID, PlayListId) does not matter, because SQL Server resolves column names case-insensitively and the mapping uses the table's own spelling."
  ]
}
```