FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Album", schema = "{{schema}}")
public class Album {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ArtistId", nullable = false, insertable = false, updatable = false)
    private Artist Artist;

    @OneToMany(mappedBy = "Album", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Album() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public int getArtistId() {
        return this.ArtistId;
    }

    public void setArtistId(int value) {
        this.ArtistId = value;
    }

    public Artist getArtist() {
        return this.Artist;
    }

    public void setArtist(Artist value) {
        this.Artist = value;
    }

    public Set<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
public class Artist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Artist", fetch = FetchType.LAZY)
    private Set<Album> Albums = new HashSet<>();

    public Artist() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Album> getAlbums() {
        return this.Albums;
    }

    public void setAlbums(Set<Album> value) {
        this.Albums = value;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customer", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "FirstName", nullable = false, length = 40)
    private String FirstName;

    @Nationalized
    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Nationalized
    @Column(name = "Company", length = 80)
    private String Company;

    @Nationalized
    @Column(name = "Address", length = 70)
    private String Address;

    @Nationalized
    @Column(name = "City", length = 40)
    private String City;

    @Nationalized
    @Column(name = "State", length = 40)
    private String State;

    @Nationalized
    @Column(name = "Country", length = 40)
    private String Country;

    @Nationalized
    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Nationalized
    @Column(name = "Phone", length = 24)
    private String Phone;

    @Nationalized
    @Column(name = "Fax", length = 24)
    private String Fax;

    @Nationalized
    @Column(name = "Email", nullable = false, length = 60)
    private String Email;

    @Column(name = "SupportRepId")
    private Integer SupportRepId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "SupportRepId", insertable = false, updatable = false)
    private Employee SupportRep;

    @OneToMany(mappedBy = "Customer", fetch = FetchType.LAZY)
    private Set<Invoice> Invoices = new HashSet<>();

    public Customer() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getCompany() {
        return this.Company;
    }

    public void setCompany(String value) {
        this.Company = value;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Integer getSupportRepId() {
        return this.SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        this.SupportRepId = value;
    }

    public Employee getSupportRep() {
        return this.SupportRep;
    }

    public void setSupportRep(Employee value) {
        this.SupportRep = value;
    }

    public Set<Invoice> getInvoices() {
        return this.Invoices;
    }

    public void setInvoices(Set<Invoice> value) {
        this.Invoices = value;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Employee", schema = "{{schema}}")
public class Employee {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "LastName", nullable = false, length = 20)
    private String LastName;

    @Nationalized
    @Column(name = "FirstName", nullable = false, length = 20)
    private String FirstName;

    @Nationalized
    @Column(name = "Title", length = 30)
    private String Title;

    @Column(name = "ReportsTo")
    private Integer ReportsTo;

    @Column(name = "BirthDate")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate")
    private LocalDateTime HireDate;

    @Nationalized
    @Column(name = "Address", length = 70)
    private String Address;

    @Nationalized
    @Column(name = "City", length = 40)
    private String City;

    @Nationalized
    @Column(name = "State", length = 40)
    private String State;

    @Nationalized
    @Column(name = "Country", length = 40)
    private String Country;

    @Nationalized
    @Column(name = "PostalCode", length = 10)
    private String PostalCode;

    @Nationalized
    @Column(name = "Phone", length = 24)
    private String Phone;

    @Nationalized
    @Column(name = "Fax", length = 24)
    private String Fax;

    @Nationalized
    @Column(name = "Email", length = 60)
    private String Email;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ReportsTo", insertable = false, updatable = false)
    private Employee ReportsToNavigation;

    @OneToMany(mappedBy = "SupportRep", fetch = FetchType.LAZY)
    private Set<Customer> Customers = new HashSet<>();

    @OneToMany(mappedBy = "ReportsToNavigation", fetch = FetchType.LAZY)
    private Set<Employee> InverseReportsToNavigation = new HashSet<>();

    public Employee() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public Integer getReportsTo() {
        return this.ReportsTo;
    }

    public void setReportsTo(Integer value) {
        this.ReportsTo = value;
    }

    public LocalDateTime getBirthDate() {
        return this.BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return this.HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
    }

    public String getAddress() {
        return this.Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return this.City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getState() {
        return this.State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return this.Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return this.PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return this.Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return this.Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return this.Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public Employee getReportsToNavigation() {
        return this.ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public Set<Customer> getCustomers() {
        return this.Customers;
    }

    public void setCustomers(Set<Customer> value) {
        this.Customers = value;
    }

    public Set<Employee> getInverseReportsToNavigation() {
        return this.InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Set<Employee> value) {
        this.InverseReportsToNavigation = value;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
public class Genre {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Genre", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public Genre() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Invoice", schema = "{{schema}}")
public class Invoice {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", nullable = false)
    private LocalDateTime InvoiceDate;

    @Nationalized
    @Column(name = "BillingAddress", length = 70)
    private String BillingAddress;

    @Nationalized
    @Column(name = "BillingCity", length = 40)
    private String BillingCity;

    @Nationalized
    @Column(name = "BillingState", length = 40)
    private String BillingState;

    @Nationalized
    @Column(name = "BillingCountry", length = 40)
    private String BillingCountry;

    @Nationalized
    @Column(name = "BillingPostalCode", length = 10)
    private String BillingPostalCode;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", nullable = false, insertable = false, updatable = false)
    private Customer Customer;

    @OneToMany(mappedBy = "Invoice", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    public Invoice() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return this.InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
    }

    public String getBillingAddress() {
        return this.BillingAddress;
    }

    public void setBillingAddress(String value) {
        this.BillingAddress = value;
    }

    public String getBillingCity() {
        return this.BillingCity;
    }

    public void setBillingCity(String value) {
        this.BillingCity = value;
    }

    public String getBillingState() {
        return this.BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
    }

    public String getBillingCountry() {
        return this.BillingCountry;
    }

    public void setBillingCountry(String value) {
        this.BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return this.BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        this.BillingPostalCode = value;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> value) {
        this.InvoiceLines = value;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    @JoinColumn(name = "InvoiceId", nullable = false, insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", nullable = false, insertable = false, updatable = false)
    private Track Track;

    public InvoiceLine() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getInvoiceId() {
        return this.InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public int getQuantity() {
        return this.Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public Invoice getInvoice() {
        return this.Invoice;
    }

    public void setInvoice(Invoice value) {
        this.Invoice = value;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
public class MediaType {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "MediaType", fetch = FetchType.LAZY)
    private Set<Track> Tracks = new HashSet<>();

    public MediaType() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<Track> getTracks() {
        return this.Tracks;
    }

    public void setTracks(Set<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
public class Playlist {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "Name", length = 120)
    private String Name;

    @OneToMany(mappedBy = "Playlist", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Playlist() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: PlaylistTrackId.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.io.Serializable;

public class PlaylistTrackId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PlaylistId;

    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistIdValue, int trackIdValue) {
        this.PlaylistId = playlistIdValue;
        this.TrackId = trackIdValue;
    }

    public int getPlaylistId() {
        return this.PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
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
        return 31 * Integer.hashCode(this.PlaylistId) + Integer.hashCode(this.TrackId);
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PlaylistId", nullable = false, insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TrackId", nullable = false, insertable = false, updatable = false)
    private Track Track;

    public PlaylistTrack() {
    }

    public int getPlaylistId() {
        return this.PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return this.TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public Playlist getPlaylist() {
        return this.Playlist;
    }

    public void setPlaylist(Playlist value) {
        this.Playlist = value;
    }

    public Track getTrack() {
        return this.Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Track", schema = "{{schema}}")
public class Track {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 200)
    private String Name;

    @Column(name = "AlbumId")
    private Integer AlbumId;

    @Column(name = "MediaTypeId", nullable = false)
    private int MediaTypeId;

    @Column(name = "GenreId")
    private Integer GenreId;

    @Nationalized
    @Column(name = "Composer", length = 220)
    private String Composer;

    @Column(name = "Milliseconds", nullable = false)
    private int Milliseconds;

    @Column(name = "Bytes")
    private Integer Bytes;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2)
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "MediaTypeId", nullable = false, insertable = false, updatable = false)
    private MediaType MediaType;

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<InvoiceLine> InvoiceLines = new HashSet<>();

    @OneToMany(mappedBy = "Track", fetch = FetchType.LAZY)
    private Set<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public Track() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public Integer getAlbumId() {
        return this.AlbumId;
    }

    public void setAlbumId(Integer value) {
        this.AlbumId = value;
    }

    public int getMediaTypeId() {
        return this.MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        this.MediaTypeId = value;
    }

    public Integer getGenreId() {
        return this.GenreId;
    }

    public void setGenreId(Integer value) {
        this.GenreId = value;
    }

    public String getComposer() {
        return this.Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
    }

    public int getMilliseconds() {
        return this.Milliseconds;
    }

    public void setMilliseconds(int value) {
        this.Milliseconds = value;
    }

    public Integer getBytes() {
        return this.Bytes;
    }

    public void setBytes(Integer value) {
        this.Bytes = value;
    }

    public BigDecimal getUnitPrice() {
        return this.UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public Album getAlbum() {
        return this.Album;
    }

    public void setAlbum(Album value) {
        this.Album = value;
    }

    public Genre getGenre() {
        return this.Genre;
    }

    public void setGenre(Genre value) {
        this.Genre = value;
    }

    public MediaType getMediaType() {
        return this.MediaType;
    }

    public void setMediaType(MediaType value) {
        this.MediaType = value;
    }

    public Set<InvoiceLine> getInvoiceLines() {
        return this.InvoiceLines;
    }

    public void setInvoiceLines(Set<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public Set<PlaylistTrack> getPlaylistTracks() {
        return this.PlaylistTracks;
    }

    public void setPlaylistTracks(Set<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: AlbumRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetAll {

    public static TypedQuery<Album> GetAll(EntityManager em) {
        String jpql = "select a from Album a";
        return em.createQuery(jpql, Album.class);
    }
}
```

FILE: AlbumRepository_GetAll.jpql | JpqlQuery
```
select a from Album a
```

FILE: AlbumRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetById {

    public static TypedQuery<Album> GetById(EntityManager em, Integer id) {
        String jpql = "select a from Album a where a.Id = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumRepository_GetById.jpql | JpqlQuery
```
select a from Album a where a.Id = :id
```

FILE: AlbumRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlbumRepository_GetByArtistId {

    public static TypedQuery<Album> GetByArtistId(EntityManager em, int id) {
        String jpql = "select a from Album a where a.ArtistId = :id";
        return em.createQuery(jpql, Album.class).setParameter("id", id);
    }
}
```

FILE: AlbumRepository_GetByArtistId.jpql | JpqlQuery
```
select a from Album a where a.ArtistId = :id
```

FILE: ArtistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetAll {

    public static TypedQuery<Artist> GetAll(EntityManager em) {
        String jpql = "select a from Artist a";
        return em.createQuery(jpql, Artist.class);
    }
}
```

FILE: ArtistRepository_GetAll.jpql | JpqlQuery
```
select a from Artist a
```

FILE: ArtistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ArtistRepository_GetById {

    public static TypedQuery<Artist> GetById(EntityManager em, int id) {
        String jpql = "select a from Artist a where a.Id = :id";
        return em.createQuery(jpql, Artist.class).setParameter("id", id);
    }
}
```

FILE: ArtistRepository_GetById.jpql | JpqlQuery
```
select a from Artist a where a.Id = :id
```

FILE: CustomerRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetAll {

    public static TypedQuery<Customer> GetAll(EntityManager em) {
        String jpql = "select c from Customer c";
        return em.createQuery(jpql, Customer.class);
    }
}
```

FILE: CustomerRepository_GetAll.jpql | JpqlQuery
```
select c from Customer c
```

FILE: CustomerRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetById {

    public static TypedQuery<Customer> GetById(EntityManager em, int id) {
        String jpql = "select c from Customer c where c.Id = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerRepository_GetById.jpql | JpqlQuery
```
select c from Customer c where c.Id = :id
```

FILE: CustomerRepository_GetBySupportRepId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CustomerRepository_GetBySupportRepId {

    public static TypedQuery<Customer> GetBySupportRepId(EntityManager em, int id) {
        String jpql = "select a from Customer a where a.SupportRepId = :id";
        return em.createQuery(jpql, Customer.class).setParameter("id", id);
    }
}
```

FILE: CustomerRepository_GetBySupportRepId.jpql | JpqlQuery
```
select a from Customer a where a.SupportRepId = :id
```

FILE: EmployeeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetAll {

    public static TypedQuery<Employee> GetAll(EntityManager em) {
        String jpql = "select e from Employee e";
        return em.createQuery(jpql, Employee.class);
    }
}
```

FILE: EmployeeRepository_GetAll.jpql | JpqlQuery
```
select e from Employee e
```

FILE: EmployeeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetById {

    public static TypedQuery<Employee> GetById(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.Id = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeRepository_GetById.jpql | JpqlQuery
```
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetReportsTo.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetReportsTo {

    public static TypedQuery<Employee> GetReportsTo(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.Id = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeRepository_GetReportsTo.jpql | JpqlQuery
```
select e from Employee e where e.Id = :id
```

FILE: EmployeeRepository_GetDirectReports.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class EmployeeRepository_GetDirectReports {

    public static TypedQuery<Employee> GetDirectReports(EntityManager em, int id) {
        String jpql = "select e from Employee e where e.ReportsTo = :id";
        return em.createQuery(jpql, Employee.class).setParameter("id", id);
    }
}
```

FILE: EmployeeRepository_GetDirectReports.jpql | JpqlQuery
```
select e from Employee e where e.ReportsTo = :id
```

FILE: GenreRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetAll {

    public static TypedQuery<Genre> GetAll(EntityManager em) {
        String jpql = "select g from Genre g";
        return em.createQuery(jpql, Genre.class);
    }
}
```

FILE: GenreRepository_GetAll.jpql | JpqlQuery
```
select g from Genre g
```

FILE: GenreRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GenreRepository_GetById {

    public static TypedQuery<Genre> GetById(EntityManager em, int id) {
        String jpql = "select g from Genre g where g.Id = :id";
        return em.createQuery(jpql, Genre.class).setParameter("id", id);
    }
}
```

FILE: GenreRepository_GetById.jpql | JpqlQuery
```
select g from Genre g where g.Id = :id
```

FILE: InvoiceLineRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetAll {

    public static TypedQuery<InvoiceLine> GetAll(EntityManager em) {
        String jpql = "select a from InvoiceLine a";
        return em.createQuery(jpql, InvoiceLine.class);
    }
}
```

FILE: InvoiceLineRepository_GetAll.jpql | JpqlQuery
```
select a from InvoiceLine a
```

FILE: InvoiceLineRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetById {

    public static TypedQuery<InvoiceLine> GetById(EntityManager em, int id) {
        String jpql = "select a from InvoiceLine a where a.Id = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetById.jpql | JpqlQuery
```
select a from InvoiceLine a where a.Id = :id
```

FILE: InvoiceLineRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByInvoiceId {

    public static TypedQuery<InvoiceLine> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "select a from InvoiceLine a where a.InvoiceId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByInvoiceId.jpql | JpqlQuery
```
select a from InvoiceLine a where a.InvoiceId = :id
```

FILE: InvoiceLineRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceLineRepository_GetByTrackId {

    public static TypedQuery<InvoiceLine> GetByTrackId(EntityManager em, int id) {
        String jpql = "select a from InvoiceLine a where a.TrackId = :id";
        return em.createQuery(jpql, InvoiceLine.class).setParameter("id", id);
    }
}
```

FILE: InvoiceLineRepository_GetByTrackId.jpql | JpqlQuery
```
select a from InvoiceLine a where a.TrackId = :id
```

FILE: InvoiceRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetAll {

    public static TypedQuery<Invoice> GetAll(EntityManager em) {
        String jpql = "select i from Invoice i";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceRepository_GetAll.jpql | JpqlQuery
```
select i from Invoice i
```

FILE: InvoiceRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetById {

    public static TypedQuery<Invoice> GetById(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.Id = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceRepository_GetById.jpql | JpqlQuery
```
select i from Invoice i where i.Id = :id
```

FILE: InvoiceRepository_GetByEmployeeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByEmployeeId {

    public static TypedQuery<Invoice> GetByEmployeeId(EntityManager em, int id) {
        String jpql = "select i from Invoice i where exists (select 1 from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)";
        return em.createQuery(jpql, Invoice.class);
    }
}
```

FILE: InvoiceRepository_GetByEmployeeId.jpql | JpqlQuery
```
select i from Invoice i where exists (select 1 from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)
```

FILE: InvoiceRepository_GetByCustomerId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class InvoiceRepository_GetByCustomerId {

    public static TypedQuery<Invoice> GetByCustomerId(EntityManager em, int id) {
        String jpql = "select i from Invoice i where i.CustomerId = :id";
        return em.createQuery(jpql, Invoice.class).setParameter("id", id);
    }
}
```

FILE: InvoiceRepository_GetByCustomerId.jpql | JpqlQuery
```
select i from Invoice i where i.CustomerId = :id
```

FILE: MediaTypeRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetAll {

    public static TypedQuery<MediaType> GetAll(EntityManager em) {
        String jpql = "select m from MediaType m";
        return em.createQuery(jpql, MediaType.class);
    }
}
```

FILE: MediaTypeRepository_GetAll.jpql | JpqlQuery
```
select m from MediaType m
```

FILE: MediaTypeRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class MediaTypeRepository_GetById {

    public static TypedQuery<MediaType> GetById(EntityManager em, int id) {
        String jpql = "select m from MediaType m where m.Id = :id";
        return em.createQuery(jpql, MediaType.class).setParameter("id", id);
    }
}
```

FILE: MediaTypeRepository_GetById.jpql | JpqlQuery
```
select m from MediaType m where m.Id = :id
```

FILE: PlaylistRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetAll {

    public static TypedQuery<Playlist> GetAll(EntityManager em) {
        String jpql = "select c from Playlist c";
        return em.createQuery(jpql, Playlist.class);
    }
}
```

FILE: PlaylistRepository_GetAll.jpql | JpqlQuery
```
select c from Playlist c
```

FILE: PlaylistRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetById {

    public static TypedQuery<Playlist> GetById(EntityManager em, int id) {
        String jpql = "select c from Playlist c where c.Id = :id";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistRepository_GetById.jpql | JpqlQuery
```
select c from Playlist c where c.Id = :id
```

FILE: PlaylistRepository_GetByTrackId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class PlaylistRepository_GetByTrackId {

    public static TypedQuery<Playlist> GetByTrackId(EntityManager em, int id) {
        String jpql = "select c from Playlist c where exists (select 1 from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)";
        return em.createQuery(jpql, Playlist.class).setParameter("id", id);
    }
}
```

FILE: PlaylistRepository_GetByTrackId.jpql | JpqlQuery
```
select c from Playlist c where exists (select 1 from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)
```

FILE: TrackRepository_GetAll.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetAll {

    public static TypedQuery<Track> GetAll(EntityManager em) {
        String jpql = "select t from Track t";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackRepository_GetAll.jpql | JpqlQuery
```
select t from Track t
```

FILE: TrackRepository_GetById.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetById {

    public static TypedQuery<Track> GetById(EntityManager em, int id) {
        String jpql = "select t from Track t where t.Id = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetById.jpql | JpqlQuery
```
select t from Track t where t.Id = :id
```

FILE: TrackRepository_GetByAlbumId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByAlbumId {

    public static TypedQuery<Track> GetByAlbumId(EntityManager em, int id) {
        String jpql = "select a from Track a where a.AlbumId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByAlbumId.jpql | JpqlQuery
```
select a from Track a where a.AlbumId = :id
```

FILE: TrackRepository_GetByGenreId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByGenreId {

    public static TypedQuery<Track> GetByGenreId(EntityManager em, int id) {
        String jpql = "select a from Track a where a.GenreId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByGenreId.jpql | JpqlQuery
```
select a from Track a where a.GenreId = :id
```

FILE: TrackRepository_GetByMediaTypeId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByMediaTypeId {

    public static TypedQuery<Track> GetByMediaTypeId(EntityManager em, int id) {
        String jpql = "select a from Track a where a.MediaTypeId = :id";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByMediaTypeId.jpql | JpqlQuery
```
select a from Track a where a.MediaTypeId = :id
```

FILE: TrackRepository_GetByPlaylistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByPlaylistId {

    public static TypedQuery<Track> GetByPlaylistId(EntityManager em, int id) {
        String jpql = "select t from Track t where exists (select 1 from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByPlaylistId.jpql | JpqlQuery
```
select t from Track t where exists (select 1 from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)
```

FILE: TrackRepository_GetByArtistId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByArtistId {

    public static TypedQuery<Track> GetByArtistId(EntityManager em, int id) {
        String jpql = "select t from Track t where exists (select 1 from Album a where a.Id = t.AlbumId and a.ArtistId = 5)";
        return em.createQuery(jpql, Track.class);
    }
}
```

FILE: TrackRepository_GetByArtistId.jpql | JpqlQuery
```
select t from Track t where exists (select 1 from Album a where a.Id = t.AlbumId and a.ArtistId = 5)
```

FILE: TrackRepository_GetByInvoiceId.java | JavaQuery
```java
package Chinook.Domain.Entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class TrackRepository_GetByInvoiceId {

    public static TypedQuery<Track> GetByInvoiceId(EntityManager em, int id) {
        String jpql = "select c from Track c where exists (select 1 from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)";
        return em.createQuery(jpql, Track.class).setParameter("id", id);
    }
}
```

FILE: TrackRepository_GetByInvoiceId.jpql | JpqlQuery
```
select c from Track c where exists (select 1 from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context entry attached automatically by the interface, holding the account email address of the user - ignored, not used and not reproduced.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and id) - ignored, except for the model name and id written into this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge only and is untested.",
    "Package: the entity classes of the input are in the namespace Chinook.Domain.Entities, so every Java file uses 'package Chinook.Domain.Entities;' ('package Shop;' was read as the fallback for an input without a namespace). The query classes are in that package too, as the task requires, although the repositories are in Chinook.DataEFCore.Repositories.",
    "Query names collide across repositories (GetAll, GetById, ...), so each query file and its class is named <Repository>_<Method> (for example AlbumRepository_GetAll.java and .jpql), while the public static method keeps the source name unchanged (GetAll, GetById, ...).",
    "Entity fields keep the PascalCase property names of the input (Id, Title, ArtistId, ...) and are mapped with field access, so JPQL paths are written a.Id, a.ArtistId and so on; getters and setters follow the getX/setX form.",
    "FindAsync(id) is translated as a JPQL query by primary key ('where x.Id = :id') returning a TypedQuery with zero or one row; no setMaxResults(1) is added, because the key is unique. EmployeeRepository.GetReportsTo is the same lookup as GetById, as in the source.",
    "AlbumRepository.GetById takes 'int? id' and is therefore declared with Integer id; a null id yields no row, assumed to match FindAsync returning null for a null key.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter id in the source and filter by the constant 5; the translation keeps the parameter in the method signature, keeps the constant 5 in the JPQL and sets no query parameter.",
    "The Any(...) predicates, both over DbSets and over collection navigations, are written as correlated 'exists (select 1 from ...)' subqueries over the foreign-key scalar attributes.",
    "No ORDER BY is added, since the source queries have none; row order is unspecified on both sides.",
    "AsNoTrackingWithIdentityResolution has no counterpart in the translation; the queries return ordinary managed entities, and no read-only hint is set.",
    "Navigation properties are kept as LAZY @ManyToOne (join column insertable = false, updatable = false, beside the scalar foreign-key attribute) and LAZY @OneToMany(mappedBy = ...) Sets; nothing is fetched eagerly, matching EF Core without Include or lazy-loading proxies. Reading a navigation after the entity manager is closed would fail.",
    "PlaylistTrack has a composite key mapped with @IdClass(PlaylistTrackId.class); PlaylistTrackId.java is an extra plain serializable class (not an @Entity), delivered under the role JavaEntity.",
    "ChinookContext.cs is translated into the annotations of the entity classes (table, columns, lengths, nullability, keys, relationships); no separate Java file is produced for it, because the caller builds the persistence unit. HasIndex and constraint names are omitted, since they only matter for schema generation.",
    "The repository files are translated into the query files only; Dispose and the constructors have no counterpart.",
    "The Convert() and ConvertAsync() methods and the IConvertModel interface are omitted, because they depend on ApiModel types that are not part of the input and are not data access.",
    "String attributes carry org.hibernate.annotations.Nationalized because the columns are NVARCHAR; DATETIME maps to java.time.LocalDateTime, NUMERIC(10,2) to java.math.BigDecimal, INT NOT NULL to int and nullable INT to Integer.",
    "No @GeneratedValue is used, since the Id columns of the given DDL are not IDENTITY and the translation writes nothing.",
    "No identifier is quoted, since none of the table or column names is a T-SQL reserved word; the schema is written literally as {{schema}} in every @Table annotation."
  ]
}
```