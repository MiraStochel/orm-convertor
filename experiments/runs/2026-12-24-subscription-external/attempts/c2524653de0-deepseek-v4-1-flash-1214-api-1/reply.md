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
    private int Id;

    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ArtistId", referencedColumnName = "Id", nullable = false,
            insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int artistId) {
        this.ArtistId = artistId;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist artist) {
        this.Artist = artist;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.Tracks = tracks;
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = true, length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Set<Album> albums) {
        this.Albums = albums;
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "FirstName", nullable = false, length = 40)
    private String FirstName;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "Company", nullable = true, length = 80)
    private String Company;

    @Column(name = "Address", nullable = true, length = 70)
    private String Address;

    @Column(name = "City", nullable = true, length = 40)
    private String City;

    @Column(name = "State", nullable = true, length = 40)
    private String State;

    @Column(name = "Country", nullable = true, length = 40)
    private String Country;

    @Column(name = "PostalCode", nullable = true, length = 10)
    private String PostalCode;

    @Column(name = "Phone", nullable = true, length = 24)
    private String Phone;

    @Column(name = "Fax", nullable = true, length = 24)
    private String Fax;

    @Column(name = "Email", nullable = false, length = 60)
    private String Email;

    @Column(name = "SupportRepId", nullable = true)
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "SupportRepId", referencedColumnName = "Id", nullable = true,
            insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String company) {
        this.Company = company;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        this.Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        this.State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        this.PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        this.Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        this.Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        this.Email = email;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer supportRepId) {
        this.SupportRepId = supportRepId;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee supportRep) {
        this.SupportRep = supportRep;
    }

    public Set<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Set<Invoice> invoices) {
        this.Invoices = invoices;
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
import jakarta.persistence.Temporal;
import jakarta.persistence.TemporalType;
import java.util.Date;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {
    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Column(name = "FirstName", nullable = false, length = 20)
    private String FirstName;

    @Column(name = "Title", nullable = true, length = 30)
    private String Title;

    @Column(name = "ReportsTo", nullable = true)
    private Integer ReportsTo;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "BirthDate", nullable = true)
    private Date BirthDate;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "HireDate", nullable = true)
    private Date HireDate;

    @Column(name = "Address", nullable = true, length = 70)
    private String Address;

    @Column(name = "City", nullable = true, length = 40)
    private String City;

    @Column(name = "State", nullable = true, length = 40)
    private String State;

    @Column(name = "Country", nullable = true, length = 40)
    private String Country;

    @Column(name = "PostalCode", nullable = true, length = 10)
    private String PostalCode;

    @Column(name = "Phone", nullable = true, length = 24)
    private String Phone;

    @Column(name = "Fax", nullable = true, length = 24)
    private String Fax;

    @Column(name = "Email", nullable = true, length = 60)
    private String Email;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "ReportsTo", referencedColumnName = "Id", nullable = true,
            insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        this.Title = title;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer reportsTo) {
        this.ReportsTo = reportsTo;
    }

    public Date getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(Date birthDate) {
        this.BirthDate = birthDate;
    }

    public Date getHireDate() {
        return HireDate;
    }

    public void setHireDate(Date hireDate) {
        this.HireDate = hireDate;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        this.Address = address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        this.City = city;
    }

    public String getState() {
        return State;
    }

    public void setState(String state) {
        this.State = state;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String country) {
        this.Country = country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String postalCode) {
        this.PostalCode = postalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String phone) {
        this.Phone = phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String fax) {
        this.Fax = fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        this.Email = email;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee reportsToNavigation) {
        this.ReportsToNavigation = reportsToNavigation;
    }

    public Set<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Set<Customer> customers) {
        this.Customers = customers;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> inverseReportsToNavigation) {
        this.InverseReportsToNavigation = inverseReportsToNavigation;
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = true, length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.Tracks = tracks;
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
import jakarta.persistence.Temporal;
import jakarta.persistence.TemporalType;
import java.math.BigDecimal;
import java.util.Date;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {
    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Temporal(TemporalType.TIMESTAMP)
    @Column(name = "InvoiceDate", nullable = false)
    private Date InvoiceDate;

    @Column(name = "BillingAddress", nullable = true, length = 70)
    private String BillingAddress;

    @Column(name = "BillingCity", nullable = true, length = 40)
    private String BillingCity;

    @Column(name = "BillingState", nullable = true, length = 40)
    private String BillingState;

    @Column(name = "BillingCountry", nullable = true, length = 40)
    private String BillingCountry;

    @Column(name = "BillingPostalCode", nullable = true, length = 10)
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "Id", nullable = false,
            insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public Date getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(Date invoiceDate) {
        this.InvoiceDate = invoiceDate;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String billingAddress) {
        this.BillingAddress = billingAddress;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String billingCity) {
        this.BillingCity = billingCity;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String billingState) {
        this.BillingState = billingState;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String billingCountry) {
        this.BillingCountry = billingCountry;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String billingPostalCode) {
        this.BillingPostalCode = billingPostalCode;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer customer) {
        this.Customer = customer;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        this.InvoiceLines = invoiceLines;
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "InvoiceId", referencedColumnName = "Id", nullable = false,
            insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", nullable = false,
            insertable = false, updatable = false)
    private Track Track;

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int invoiceId) {
        this.InvoiceId = invoiceId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int quantity) {
        this.Quantity = quantity;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice invoice) {
        this.Invoice = invoice;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        this.Track = track;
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = true, length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Set<Track> tracks) {
        this.Tracks = tracks;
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = true, length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        this.PlaylistTracks = playlistTracks;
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
import java.io.Serializable;

@Entity
@Table(name = "PlaylistTrack", schema = "{{schema}}")
@IdClass(PlaylistTrack.PlaylistTrackId.class)
public class PlaylistTrack {
    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PlaylistId", referencedColumnName = "Id", nullable = false,
            insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", referencedColumnName = "Id", nullable = false,
            insertable = false, updatable = false)
    private Track Track;

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int playlistId) {
        this.PlaylistId = playlistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int trackId) {
        this.TrackId = trackId;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist playlist) {
        this.Playlist = playlist;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track track) {
        this.Track = track;
    }

    public static class PlaylistTrackId implements Serializable {
        private static final long serialVersionUID = 1L;

        public int PlaylistId;
        public int TrackId;

        public PlaylistTrackId() {
        }

        public PlaylistTrackId(int playlistId, int trackId) {
            this.PlaylistId = playlistId;
            this.TrackId = trackId;
        }

        @Override
        public boolean equals(Object other) {
            if (this == other) {
                return true;
            }
            if (!(other instanceof PlaylistTrackId)) {
                return false;
            }
            PlaylistTrackId that = (PlaylistTrackId) other;
            return this.PlaylistId == that.PlaylistId && this.TrackId == that.TrackId;
        }

        @Override
        public int hashCode() {
            return 31 * PlaylistId + TrackId;
        }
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
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Name", nullable = false, length = 200)
    private String Name;

    @Column(name = "AlbumId", nullable = true)
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId", nullable = true)
    private Integer GenreId;

    @Column(name = "Composer", nullable = true, length = 220)
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes", nullable = true)
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "AlbumId", referencedColumnName = "Id", nullable = true,
            insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "GenreId", referencedColumnName = "Id", nullable = true,
            insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "MediaTypeId", referencedColumnName = "Id", nullable = false,
            insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        this.Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer albumId) {
        this.AlbumId = albumId;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int mediaTypeId) {
        this.MediaTypeId = mediaTypeId;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer genreId) {
        this.GenreId = genreId;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String composer) {
        this.Composer = composer;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int milliseconds) {
        this.Milliseconds = milliseconds;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer bytes) {
        this.Bytes = bytes;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.UnitPrice = unitPrice;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album album) {
        this.Album = album;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre genre) {
        this.Genre = genre;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType mediaType) {
        this.MediaType = mediaType;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> invoiceLines) {
        this.InvoiceLines = invoiceLines;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> playlistTracks) {
        this.PlaylistTracks = playlistTracks;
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
        return em.createQuery("SELECT a FROM Album a", Album.class);
    }
}
```

FILE: AlbumGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Album a
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetById {
    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        TypedQuery<Album> query = em.createQuery("SELECT a FROM Album a WHERE a.Id = :id", Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.Id = :id
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumGetByArtistId {
    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        TypedQuery<Album> query = em.createQuery("SELECT a FROM Album a WHERE a.ArtistId = :id", Album.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: AlbumGetByArtistId.jpql | JpqlQuery
```jpql
SELECT a FROM Album a WHERE a.ArtistId = :id
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetAll {
    public static TypedQuery<Artist> GetAll(EntityManager em) {
        return em.createQuery("SELECT a FROM Artist a", Artist.class);
    }
}
```

FILE: ArtistGetAll.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistGetById {
    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        TypedQuery<Artist> query = em.createQuery("SELECT a FROM Artist a WHERE a.Id = :id", Artist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: ArtistGetById.jpql | JpqlQuery
```jpql
SELECT a FROM Artist a WHERE a.Id = :id
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetAll {
    public static TypedQuery<Customer> GetAll(EntityManager em) {
        return em.createQuery("SELECT c FROM Customer c", Customer.class);
    }
}
```

FILE: CustomerGetAll.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetById {
    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        TypedQuery<Customer> query = em.createQuery("SELECT c FROM Customer c WHERE c.Id = :id", Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerGetById.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.Id = :id
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerGetBySupportRepId {
    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        TypedQuery<Customer> query = em.createQuery("SELECT c FROM Customer c WHERE c.SupportRepId = :id", Customer.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: CustomerGetBySupportRepId.jpql | JpqlQuery
```jpql
SELECT c FROM Customer c WHERE c.SupportRepId = :id
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetAll {
    public static TypedQuery<Employee> GetAll(EntityManager em) {
        return em.createQuery("SELECT e FROM Employee e", Employee.class);
    }
}
```

FILE: EmployeeGetAll.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetById {
    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        TypedQuery<Employee> query = em.createQuery("SELECT e FROM Employee e WHERE e.Id = :id", Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetById.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetReportsTo {
    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        TypedQuery<Employee> query = em.createQuery("SELECT e FROM Employee e WHERE e.Id = :id", Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetReportsTo.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.Id = :id
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeGetDirectReports {
    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        TypedQuery<Employee> query = em.createQuery("SELECT e FROM Employee e WHERE e.ReportsTo = :id", Employee.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: EmployeeGetDirectReports.jpql | JpqlQuery
```jpql
SELECT e FROM Employee e WHERE e.ReportsTo = :id
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetAll {
    public static TypedQuery<Genre> GetAll(EntityManager em) {
        return em.createQuery("SELECT g FROM Genre g", Genre.class);
    }
}
```

FILE: GenreGetAll.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreGetById {
    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        TypedQuery<Genre> query = em.createQuery("SELECT g FROM Genre g WHERE g.Id = :id", Genre.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GenreGetById.jpql | JpqlQuery
```jpql
SELECT g FROM Genre g WHERE g.Id = :id
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetAll {
    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        return em.createQuery("SELECT i FROM Invoice i", Invoice.class);
    }
}
```

FILE: InvoiceGetAll.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetById {
    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        TypedQuery<Invoice> query = em.createQuery("SELECT i FROM Invoice i WHERE i.Id = :id", Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceGetById.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.Id = :id
```

FILE: InvoiceGetByEmployeeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByEmployeeId {
    public static TypedQuery<Invoice> GetByEmployeeId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)",
                Invoice.class);
    }
}
```

FILE: InvoiceGetByEmployeeId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE EXISTS (SELECT c FROM Customer c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceGetByCustomerId {
    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        TypedQuery<Invoice> query = em.createQuery("SELECT i FROM Invoice i WHERE i.CustomerId = :id", Invoice.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceGetByCustomerId.jpql | JpqlQuery
```jpql
SELECT i FROM Invoice i WHERE i.CustomerId = :id
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetAll {
    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        return em.createQuery("SELECT il FROM InvoiceLine il", InvoiceLine.class);
    }
}
```

FILE: InvoiceLineGetAll.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetById {
    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.Id = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetById.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.Id = :id
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByInvoiceId {
    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.InvoiceId = :id
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineGetByTrackId {
    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        TypedQuery<InvoiceLine> query = em.createQuery("SELECT il FROM InvoiceLine il WHERE il.TrackId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: InvoiceLineGetByTrackId.jpql | JpqlQuery
```jpql
SELECT il FROM InvoiceLine il WHERE il.TrackId = :id
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetAll {
    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        return em.createQuery("SELECT m FROM MediaType m", MediaType.class);
    }
}
```

FILE: MediaTypeGetAll.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeGetById {
    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        TypedQuery<MediaType> query = em.createQuery("SELECT m FROM MediaType m WHERE m.Id = :id", MediaType.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: MediaTypeGetById.jpql | JpqlQuery
```jpql
SELECT m FROM MediaType m WHERE m.Id = :id
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetAll {
    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        return em.createQuery("SELECT p FROM Playlist p", Playlist.class);
    }
}
```

FILE: PlaylistGetAll.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetById {
    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        TypedQuery<Playlist> query = em.createQuery("SELECT p FROM Playlist p WHERE p.Id = :id", Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetById.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE p.Id = :id
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistGetByTrackId {
    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        TypedQuery<Playlist> query = em.createQuery(
                "SELECT p FROM Playlist p WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = p.Id AND pt.TrackId = :id)",
                Playlist.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: PlaylistGetByTrackId.jpql | JpqlQuery
```jpql
SELECT p FROM Playlist p WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.PlaylistId = p.Id AND pt.TrackId = :id)
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetAll {
    public static TypedQuery<Track> GetAll(EntityManager em) {
        return em.createQuery("SELECT t FROM Track t", Track.class);
    }
}
```

FILE: TrackGetAll.jpql | JpqlQuery
```jpql
SELECT t FROM Track t
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetById {
    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.Id = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetById.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.Id = :id
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByAlbumId {
    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.AlbumId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByAlbumId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.AlbumId = :id
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByGenreId {
    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.GenreId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByGenreId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.GenreId = :id
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByMediaTypeId {
    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery("SELECT t FROM Track t WHERE t.MediaTypeId = :id", Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByMediaTypeId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE t.MediaTypeId = :id
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByPlaylistId {
    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "SELECT t FROM Track t WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = t.Id AND pt.PlaylistId = :id)",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByPlaylistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT pt FROM PlaylistTrack pt WHERE pt.TrackId = t.Id AND pt.PlaylistId = :id)
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByArtistId {
    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        return em.createQuery(
                "SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)",
                Track.class);
    }
}
```

FILE: TrackGetByArtistId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT a FROM Album a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackGetByInvoiceId {
    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        TypedQuery<Track> query = em.createQuery(
                "SELECT t FROM Track t WHERE EXISTS (SELECT il FROM InvoiceLine il WHERE il.TrackId = t.Id AND il.InvoiceId = :id)",
                Track.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: TrackGetByInvoiceId.jpql | JpqlQuery
```jpql
SELECT t FROM Track t WHERE EXISTS (SELECT il FROM InvoiceLine il WHERE il.TrackId = t.Id AND il.InvoiceId = :id)
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes use the required package Shop and every table mapping uses the literal schema placeholder {{schema}}.",
    "Repository query methods are represented by one query class per source method; to avoid collisions among repeated method names such as GetAll and GetById, each query class and file is prefixed with its entity name while the static method keeps the source method name.",
    "Each JpqlQuery file has the same base name as its corresponding JavaQuery file.",
    "Nullable C# int? parameters and properties are represented by java.lang.Integer; non-nullable int values use int.",
    "C# decimal values are represented by java.math.BigDecimal with precision 10 and scale 2; C# DateTime values are represented by java.util.Date with TemporalType.TIMESTAMP.",
    "FindAsync calls are translated into primary-key JPQL queries; a null Album id is bound as a null parameter and therefore matches no row under SQL three-valued logic.",
    "The hard-coded values 5 in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId are preserved even though their id parameters are unused, matching the source code.",
    "Navigation properties are mapped as lazy relationships, and relationship join columns that duplicate scalar foreign-key properties are read-only (insertable=false, updatable=false) so the scalar property owns the column mapping.",
    "PlaylistTrack uses a nested public static IdClass with public fields named PlaylistId and TrackId to map its composite primary key."
  ]
}
```