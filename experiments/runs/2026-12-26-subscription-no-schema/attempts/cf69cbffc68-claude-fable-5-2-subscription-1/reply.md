FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
@Access(AccessType.FIELD)
public class Album {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Nationalized
    @Column(name = "Title", nullable = false, length = 160)
    private String Title;

    @Column(name = "ArtistId", nullable = false)
    private int ArtistId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ArtistId", insertable = false, updatable = false)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Artist", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Artist {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
@Access(AccessType.FIELD)
public class Customer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
@Access(AccessType.FIELD)
public class Employee {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

    @Column(name = "BirthDate", columnDefinition = "datetime")
    private LocalDateTime BirthDate;

    @Column(name = "HireDate", columnDefinition = "datetime")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Genre", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Genre {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
@Access(AccessType.FIELD)
public class Invoice {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "InvoiceDate", nullable = false, columnDefinition = "datetime")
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

    @Column(name = "Total", nullable = false, precision = 10, scale = 2, columnDefinition = "numeric(10, 2)")
    private BigDecimal Total;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "InvoiceLine", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class InvoiceLine {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "InvoiceId", nullable = false)
    private int InvoiceId;

    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2, columnDefinition = "numeric(10, 2)")
    private BigDecimal UnitPrice;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "InvoiceId", insertable = false, updatable = false)
    private Invoice Invoice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "MediaType", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class MediaType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Playlist", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Playlist {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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
import java.util.Objects;

public class PlaylistTrackId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PlaylistId;

    private int TrackId;

    public PlaylistTrackId() {
    }

    public PlaylistTrackId(int playlistId, int trackId) {
        this.PlaylistId = playlistId;
        this.TrackId = trackId;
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
        return Objects.hash(this.PlaylistId, this.TrackId);
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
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
@Access(AccessType.FIELD)
public class PlaylistTrack {

    @Id
    @Column(name = "PlaylistId", nullable = false)
    private int PlaylistId;

    @Id
    @Column(name = "TrackId", nullable = false)
    private int TrackId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PlaylistId", insertable = false, updatable = false)
    private Playlist Playlist;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TrackId", insertable = false, updatable = false)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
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
@Access(AccessType.FIELD)
public class Track {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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

    @Column(name = "UnitPrice", nullable = false, precision = 10, scale = 2, columnDefinition = "numeric(10, 2)")
    private BigDecimal UnitPrice;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AlbumId", insertable = false, updatable = false)
    private Album Album;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "GenreId", insertable = false, updatable = false)
    private Genre Genre;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MediaTypeId", insertable = false, updatable = false)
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
        return em.createQuery("select a from Album a", Album.class);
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
        TypedQuery<Album> query = em.createQuery("select a from Album a where a.Id = :id", Album.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Album> query = em.createQuery("select a from Album a where a.ArtistId = :id", Album.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select a from Artist a", Artist.class);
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
        TypedQuery<Artist> query = em.createQuery("select a from Artist a where a.Id = :id", Artist.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select c from Customer c", Customer.class);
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
        TypedQuery<Customer> query = em.createQuery("select c from Customer c where c.Id = :id", Customer.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Customer> query = em.createQuery("select a from Customer a where a.SupportRepId = :id", Customer.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select e from Employee e", Employee.class);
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
        TypedQuery<Employee> query = em.createQuery("select e from Employee e where e.Id = :id", Employee.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Employee> query = em.createQuery("select e from Employee e where e.Id = :id", Employee.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Employee> query = em.createQuery("select e from Employee e where e.ReportsTo = :id", Employee.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select g from Genre g", Genre.class);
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
        TypedQuery<Genre> query = em.createQuery("select g from Genre g where g.Id = :id", Genre.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select a from InvoiceLine a", InvoiceLine.class);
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
        TypedQuery<InvoiceLine> query = em.createQuery("select a from InvoiceLine a where a.Id = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<InvoiceLine> query = em.createQuery("select a from InvoiceLine a where a.InvoiceId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<InvoiceLine> query = em.createQuery("select a from InvoiceLine a where a.TrackId = :id", InvoiceLine.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select i from Invoice i", Invoice.class);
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
        TypedQuery<Invoice> query = em.createQuery("select i from Invoice i where i.Id = :id", Invoice.class);
        query.setParameter("id", id);
        return query;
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
        // The source query ignores its parameter "id" and filters by the constant 5; the translation does the same.
        return em.createQuery("select i from Invoice i where exists (select 1 from Customer c where c.Id = i.CustomerId and c.SupportRepId = 5)", Invoice.class);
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
        TypedQuery<Invoice> query = em.createQuery("select i from Invoice i where i.CustomerId = :id", Invoice.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select m from MediaType m", MediaType.class);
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
        TypedQuery<MediaType> query = em.createQuery("select m from MediaType m where m.Id = :id", MediaType.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select c from Playlist c", Playlist.class);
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
        TypedQuery<Playlist> query = em.createQuery("select c from Playlist c where c.Id = :id", Playlist.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Playlist> query = em.createQuery("select c from Playlist c where exists (select 1 from PlaylistTrack o where o.PlaylistId = c.Id and o.TrackId = :id)", Playlist.class);
        query.setParameter("id", id);
        return query;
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
        return em.createQuery("select t from Track t", Track.class);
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
        TypedQuery<Track> query = em.createQuery("select t from Track t where t.Id = :id", Track.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Track> query = em.createQuery("select a from Track a where a.AlbumId = :id", Track.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Track> query = em.createQuery("select a from Track a where a.GenreId = :id", Track.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Track> query = em.createQuery("select a from Track a where a.MediaTypeId = :id", Track.class);
        query.setParameter("id", id);
        return query;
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
        TypedQuery<Track> query = em.createQuery("select t from Track t where exists (select 1 from PlaylistTrack p where p.TrackId = t.Id and p.PlaylistId = :id)", Track.class);
        query.setParameter("id", id);
        return query;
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
        // The source query ignores its parameter "id" and filters by the constant 5; the translation does the same.
        return em.createQuery("select t from Track t where exists (select 1 from Album a where a.Id = t.AlbumId and a.ArtistId = 5)", Track.class);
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
        TypedQuery<Track> query = em.createQuery("select c from Track c where exists (select 1 from InvoiceLine o where o.TrackId = c.Id and o.InvoiceId = :id)", Track.class);
        query.setParameter("id", id);
        return query;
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
    "The interface attached a system reminder with the user's account e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "Package: the entity classes of the input live in the namespace Chinook.Domain.Entities, so every Java file uses 'package Chinook.Domain.Entities;' (the 'Shop' in the task is read as a placeholder for inputs without a namespace). The query classes are in the same package.",
    "Query names repeat across repositories (GetAll, GetById, ...), so each query class and file is named <Repository>_<Method> (e.g. AlbumRepository_GetAll.java and AlbumRepository_GetAll.jpql); the static method inside keeps the source name (GetAll, GetById, ...), and the parameter keeps its source name 'id'.",
    "Every repository method is treated as a query, including the FindAsync-based GetById/GetReportsTo methods, which are written as 'select e from E e where e.Id = :id' (0 or 1 row). AlbumRepository.GetById takes Integer because the source parameter is int?; a null id returns no rows, as EF Core's Find does for a null key.",
    "InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId ignore their parameter 'id' in the source and filter by the constant 5; the translation keeps the parameter in the method signature and the literal 5 in the JPQL, so those queries have no bind parameter.",
    "Property names are kept in the source's PascalCase by using field access (@Access(AccessType.FIELD)) with fields named exactly like the C# properties; JPQL therefore refers to a.Id, a.ArtistId and so on. Getters and setters follow the getX/setX pattern.",
    "Each foreign key is mapped twice, as in the source: the scalar property (e.g. ArtistId) is the writable mapping, and the navigation (e.g. Artist) is a LAZY @ManyToOne on the same column with insertable=false, updatable=false. Collection navigations are LAZY @OneToMany(mappedBy=...) typed as java.util.Set. No navigation is fetched by any query, matching the source, which has no Include.",
    "PlaylistTrack has the composite key (PlaylistId, TrackId) mapped with @IdClass; the helper class PlaylistTrackId is an added file that Hibernate requires, given role JavaEntity although it carries no @Entity annotation.",
    "Type mapping: int -> int, int? -> Integer, string -> String with @Nationalized (EF Core maps string to nvarchar on SQL Server), DateTime with column type datetime -> java.time.LocalDateTime, decimal numeric(10,2) -> java.math.BigDecimal with precision 10 and scale 2.",
    "Single-column int keys are marked GenerationType.IDENTITY, following the EF Core convention for int keys on SQL Server; no query inserts, so this does not affect results.",
    "Index names, foreign-key constraint names, the primary-key constraint name, delete behaviours and the model-level collation annotation are schema or change-tracking metadata only and are not reproduced, since the translation creates no schema and performs no writes.",
    "AsNoTrackingWithIdentityResolution only affects change tracking, not the rows returned; no read-only hint is set, so the methods return the plain em.createQuery(...) result as the task describes.",
    "The source queries have no ORDER BY, so none is added; row order is left to the database, as in the source.",
    "The API-model conversion methods (Convert, ConvertAsync) and the IConvertModel interface are not data access and are not translated; the DbContext and the repository classes are translated as the entity mappings and the query classes respectively."
  ]
}
```