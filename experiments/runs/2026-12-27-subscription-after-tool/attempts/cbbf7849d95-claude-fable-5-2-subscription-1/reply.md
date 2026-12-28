FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Album {

    private Integer Id;

    private String Title;

    private int ArtistId;

    private Artist Artist;

    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int value) {
        this.ArtistId = value;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist value) {
        this.Artist = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Album.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.AlbumMapper">
    <resultMap id="Album" type="Chinook.Domain.Entities.Album" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Title" property="Title" jdbcType="NVARCHAR" />
        <result column="ArtistId" property="ArtistId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Artist {

    private Integer Id;

    private String Name;

    private List<Album> Albums = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(List<Album> value) {
        this.Albums = value;
    }
}
```

FILE: Artist.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.ArtistMapper">
    <resultMap id="Artist" type="Chinook.Domain.Entities.Artist" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Customer {

    private Integer Id;

    private String Address;

    private String City;

    private String Company;

    private String Country;

    private String Email;

    private String Fax;

    private String FirstName;

    private String LastName;

    private String Phone;

    private String PostalCode;

    private String State;

    private Integer SupportRepId;

    private Employee SupportRep;

    private List<Invoice> Invoices = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String value) {
        this.Company = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer value) {
        this.SupportRepId = value;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee value) {
        this.SupportRep = value;
    }

    public List<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(List<Invoice> value) {
        this.Invoices = value;
    }
}
```

FILE: Customer.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.CustomerMapper">
    <resultMap id="Customer" type="Chinook.Domain.Entities.Customer" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Address" property="Address" jdbcType="NVARCHAR" />
        <result column="City" property="City" jdbcType="NVARCHAR" />
        <result column="Company" property="Company" jdbcType="NVARCHAR" />
        <result column="Country" property="Country" jdbcType="NVARCHAR" />
        <result column="Email" property="Email" jdbcType="NVARCHAR" />
        <result column="Fax" property="Fax" jdbcType="NVARCHAR" />
        <result column="FirstName" property="FirstName" jdbcType="NVARCHAR" />
        <result column="LastName" property="LastName" jdbcType="NVARCHAR" />
        <result column="Phone" property="Phone" jdbcType="NVARCHAR" />
        <result column="PostalCode" property="PostalCode" jdbcType="NVARCHAR" />
        <result column="State" property="State" jdbcType="NVARCHAR" />
        <result column="SupportRepId" property="SupportRepId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: Employee.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class Employee {

    private Integer Id;

    private String Address;

    private LocalDateTime BirthDate;

    private String City;

    private String Country;

    private String Email;

    private String Fax;

    private String FirstName;

    private LocalDateTime HireDate;

    private String LastName;

    private String Phone;

    private String PostalCode;

    private String State;

    private String Title;

    private Integer ReportsTo;

    private Employee ReportsToNavigation;

    private List<Customer> Customers = new ArrayList<>();

    private List<Employee> InverseReportsToNavigation = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String value) {
        this.Address = value;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String value) {
        this.City = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer value) {
        this.ReportsTo = value;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee value) {
        this.ReportsToNavigation = value;
    }

    public List<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(List<Customer> value) {
        this.Customers = value;
    }

    public List<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(List<Employee> value) {
        this.InverseReportsToNavigation = value;
    }
}
```

FILE: Employee.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.EmployeeMapper">
    <resultMap id="Employee" type="Chinook.Domain.Entities.Employee" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Address" property="Address" jdbcType="NVARCHAR" />
        <result column="BirthDate" property="BirthDate" jdbcType="TIMESTAMP" />
        <result column="City" property="City" jdbcType="NVARCHAR" />
        <result column="Country" property="Country" jdbcType="NVARCHAR" />
        <result column="Email" property="Email" jdbcType="NVARCHAR" />
        <result column="Fax" property="Fax" jdbcType="NVARCHAR" />
        <result column="FirstName" property="FirstName" jdbcType="NVARCHAR" />
        <result column="HireDate" property="HireDate" jdbcType="TIMESTAMP" />
        <result column="LastName" property="LastName" jdbcType="NVARCHAR" />
        <result column="Phone" property="Phone" jdbcType="NVARCHAR" />
        <result column="PostalCode" property="PostalCode" jdbcType="NVARCHAR" />
        <result column="State" property="State" jdbcType="NVARCHAR" />
        <result column="Title" property="Title" jdbcType="NVARCHAR" />
        <result column="ReportsTo" property="ReportsTo" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Genre {

    private Integer Id;

    private String Name;

    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: Genre.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GenreMapper">
    <resultMap id="Genre" type="Chinook.Domain.Entities.Genre" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: Invoice.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class Invoice {

    private Integer Id;

    private String BillingAddress;

    private String BillingCity;

    private String BillingCountry;

    private String BillingPostalCode;

    private String BillingState;

    private LocalDateTime InvoiceDate;

    private BigDecimal Total;

    private int CustomerId;

    private Customer Customer;

    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String value) {
        this.BillingAddress = value;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String value) {
        this.BillingCity = value;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String value) {
        this.BillingCountry = value;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String value) {
        this.BillingPostalCode = value;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        this.Customer = value;
    }

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> value) {
        this.InvoiceLines = value;
    }
}
```

FILE: Invoice.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceMapper">
    <resultMap id="Invoice" type="Chinook.Domain.Entities.Invoice" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="BillingAddress" property="BillingAddress" jdbcType="NVARCHAR" />
        <result column="BillingCity" property="BillingCity" jdbcType="NVARCHAR" />
        <result column="BillingCountry" property="BillingCountry" jdbcType="NVARCHAR" />
        <result column="BillingPostalCode" property="BillingPostalCode" jdbcType="NVARCHAR" />
        <result column="BillingState" property="BillingState" jdbcType="NVARCHAR" />
        <result column="InvoiceDate" property="InvoiceDate" jdbcType="TIMESTAMP" />
        <result column="Total" property="Total" jdbcType="DECIMAL" />
        <result column="CustomerId" property="CustomerId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {

    private Integer Id;

    private BigDecimal UnitPrice;

    private int InvoiceId;

    private int TrackId;

    private int Quantity;

    private Invoice Invoice;

    private Track Track;

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int value) {
        this.InvoiceId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
        this.TrackId = value;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int value) {
        this.Quantity = value;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice value) {
        this.Invoice = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: InvoiceLine.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.InvoiceLineMapper">
    <resultMap id="InvoiceLine" type="Chinook.Domain.Entities.InvoiceLine" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="UnitPrice" property="UnitPrice" jdbcType="DECIMAL" />
        <result column="InvoiceId" property="InvoiceId" jdbcType="INTEGER" />
        <result column="TrackId" property="TrackId" jdbcType="INTEGER" />
        <result column="Quantity" property="Quantity" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class MediaType {

    private Integer Id;

    private String Name;

    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> value) {
        this.Tracks = value;
    }
}
```

FILE: MediaType.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.MediaTypeMapper">
    <resultMap id="MediaType" type="Chinook.Domain.Entities.MediaType" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Playlist {

    private Integer Id;

    private String Name;

    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: Playlist.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistMapper">
    <resultMap id="Playlist" type="Chinook.Domain.Entities.Playlist" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {

    private Integer PlaylistId;

    private Integer TrackId;

    private Playlist Playlist;

    private Track Track;

    public Integer getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(Integer value) {
        this.PlaylistId = value;
    }

    public Integer getTrackId() {
        return TrackId;
    }

    public void setTrackId(Integer value) {
        this.TrackId = value;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist value) {
        this.Playlist = value;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track value) {
        this.Track = value;
    }
}
```

FILE: PlaylistTrack.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.PlaylistTrackMapper">
    <resultMap id="PlaylistTrack" type="Chinook.Domain.Entities.PlaylistTrack" autoMapping="false">
        <id column="PlaylistId" property="PlaylistId" jdbcType="INTEGER" />
        <id column="TrackId" property="TrackId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: Track.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

public class Track {

    private Integer Id;

    private String Composer;

    private String Name;

    private BigDecimal UnitPrice;

    private Integer AlbumId;

    private int MediaTypeId;

    private Integer GenreId;

    private int Milliseconds;

    private Integer Bytes;

    private Album Album;

    private Genre Genre;

    private MediaType MediaType;

    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer value) {
        this.AlbumId = value;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int value) {
        this.MediaTypeId = value;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer value) {
        this.GenreId = value;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int value) {
        this.Milliseconds = value;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer value) {
        this.Bytes = value;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album value) {
        this.Album = value;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre value) {
        this.Genre = value;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType value) {
        this.MediaType = value;
    }

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> value) {
        this.InvoiceLines = value;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> value) {
        this.PlaylistTracks = value;
    }
}
```

FILE: Track.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.TrackMapper">
    <resultMap id="Track" type="Chinook.Domain.Entities.Track" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Composer" property="Composer" jdbcType="NVARCHAR" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="UnitPrice" property="UnitPrice" jdbcType="DECIMAL" />
        <result column="AlbumId" property="AlbumId" jdbcType="INTEGER" />
        <result column="MediaTypeId" property="MediaTypeId" jdbcType="INTEGER" />
        <result column="GenreId" property="GenreId" jdbcType="INTEGER" />
        <result column="Milliseconds" property="Milliseconds" jdbcType="INTEGER" />
        <result column="Bytes" property="Bytes" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: GetAllMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAllMapper {
List<Album> getAll();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAllMapper">
    <select id="getAll" resultMap="Chinook.Domain.Entities.AlbumMapper.Album">
        SELECT *
        FROM Album AS a
    </select>
</mapper>
```

FILE: GetByIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByIdMapper {
List<Album> getById(@Param("id") int id);
}
```

FILE: XML2.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByIdMapper">
    <select id="getById" resultMap="Chinook.Domain.Entities.AlbumMapper.Album">
        SELECT TOP (1) *
        FROM Album AS a2
        WHERE a2.Id = #{id}
    </select>
</mapper>
```

FILE: GetByArtistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByArtistIdMapper {
List<Album> getByArtistId(@Param("id") int id);
}
```

FILE: XML3.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByArtistIdMapper">
    <select id="getByArtistId" resultMap="Chinook.Domain.Entities.AlbumMapper.Album">
        SELECT *
        FROM Album AS a
        WHERE a.ArtistId = #{id}
    </select>
</mapper>
```

FILE: GetAll02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll02Mapper {
List<Artist> getAll02();
}
```

FILE: XML4.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll02Mapper">
    <select id="getAll02" resultMap="Chinook.Domain.Entities.ArtistMapper.Artist">
        SELECT *
        FROM Artist AS a
    </select>
</mapper>
```

FILE: GetById02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById02Mapper {
List<Artist> getById02(@Param("id") int id);
}
```

FILE: XML5.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById02Mapper">
    <select id="getById02" resultMap="Chinook.Domain.Entities.ArtistMapper.Artist">
        SELECT TOP (1) *
        FROM Artist AS a2
        WHERE a2.Id = #{id}
    </select>
</mapper>
```

FILE: GetAll03Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll03Mapper {
List<Customer> getAll03();
}
```

FILE: XML6.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll03Mapper">
    <select id="getAll03" resultMap="Chinook.Domain.Entities.CustomerMapper.Customer">
        SELECT *
        FROM Customer AS c
    </select>
</mapper>
```

FILE: GetById03Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById03Mapper {
List<Customer> getById03(@Param("id") int id);
}
```

FILE: XML7.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById03Mapper">
    <select id="getById03" resultMap="Chinook.Domain.Entities.CustomerMapper.Customer">
        SELECT TOP (1) *
        FROM Customer AS c2
        WHERE c2.Id = #{id}
    </select>
</mapper>
```

FILE: GetBySupportRepIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetBySupportRepIdMapper {
List<Customer> getBySupportRepId(@Param("id") int id);
}
```

FILE: XML8.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetBySupportRepIdMapper">
    <select id="getBySupportRepId" resultMap="Chinook.Domain.Entities.CustomerMapper.Customer">
        SELECT *
        FROM Customer AS a
        WHERE a.SupportRepId = #{id}
    </select>
</mapper>
```

FILE: GetAll04Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll04Mapper {
List<Employee> getAll04();
}
```

FILE: XML9.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll04Mapper">
    <select id="getAll04" resultMap="Chinook.Domain.Entities.EmployeeMapper.Employee">
        SELECT *
        FROM Employee AS e
    </select>
</mapper>
```

FILE: GetById04Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById04Mapper {
List<Employee> getById04(@Param("id") int id);
}
```

FILE: XML10.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById04Mapper">
    <select id="getById04" resultMap="Chinook.Domain.Entities.EmployeeMapper.Employee">
        SELECT TOP (1) *
        FROM Employee AS e2
        WHERE e2.Id = #{id}
    </select>
</mapper>
```

FILE: GetReportsToMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetReportsToMapper {
List<Employee> getReportsTo(@Param("id") int id);
}
```

FILE: XML11.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetReportsToMapper">
    <select id="getReportsTo" resultMap="Chinook.Domain.Entities.EmployeeMapper.Employee">
        SELECT TOP (1) *
        FROM Employee AS e
        WHERE e.Id = #{id}
    </select>
</mapper>
```

FILE: GetDirectReportsMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetDirectReportsMapper {
List<Employee> getDirectReports(@Param("id") int id);
}
```

FILE: XML12.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetDirectReportsMapper">
    <select id="getDirectReports" resultMap="Chinook.Domain.Entities.EmployeeMapper.Employee">
        SELECT *
        FROM Employee AS e
        WHERE e.ReportsTo = #{id}
    </select>
</mapper>
```

FILE: GetAll05Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll05Mapper {
List<Genre> getAll05();
}
```

FILE: XML13.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll05Mapper">
    <select id="getAll05" resultMap="Chinook.Domain.Entities.GenreMapper.Genre">
        SELECT *
        FROM Genre AS g
    </select>
</mapper>
```

FILE: GetById05Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById05Mapper {
List<Genre> getById05(@Param("id") int id);
}
```

FILE: XML14.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById05Mapper">
    <select id="getById05" resultMap="Chinook.Domain.Entities.GenreMapper.Genre">
        SELECT TOP (1) *
        FROM Genre AS g2
        WHERE g2.Id = #{id}
    </select>
</mapper>
```

FILE: GetAll06Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll06Mapper {
List<InvoiceLine> getAll06();
}
```

FILE: XML15.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll06Mapper">
    <select id="getAll06" resultMap="Chinook.Domain.Entities.InvoiceLineMapper.InvoiceLine">
        SELECT *
        FROM InvoiceLine AS i
    </select>
</mapper>
```

FILE: GetById06Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById06Mapper {
List<InvoiceLine> getById06(@Param("id") int id);
}
```

FILE: XML16.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById06Mapper">
    <select id="getById06" resultMap="Chinook.Domain.Entities.InvoiceLineMapper.InvoiceLine">
        SELECT TOP (1) *
        FROM InvoiceLine AS i2
        WHERE i2.Id = #{id}
    </select>
</mapper>
```

FILE: GetByInvoiceIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByInvoiceIdMapper {
List<InvoiceLine> getByInvoiceId(@Param("id") int id);
}
```

FILE: XML17.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByInvoiceIdMapper">
    <select id="getByInvoiceId" resultMap="Chinook.Domain.Entities.InvoiceLineMapper.InvoiceLine">
        SELECT *
        FROM InvoiceLine AS a
        WHERE a.InvoiceId = #{id}
    </select>
</mapper>
```

FILE: GetByTrackIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByTrackIdMapper {
List<InvoiceLine> getByTrackId(@Param("id") int id);
}
```

FILE: XML18.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByTrackIdMapper">
    <select id="getByTrackId" resultMap="Chinook.Domain.Entities.InvoiceLineMapper.InvoiceLine">
        SELECT *
        FROM InvoiceLine AS a
        WHERE a.TrackId = #{id}
    </select>
</mapper>
```

FILE: GetAll07Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll07Mapper {
List<Invoice> getAll07();
}
```

FILE: XML19.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll07Mapper">
    <select id="getAll07" resultMap="Chinook.Domain.Entities.InvoiceMapper.Invoice">
        SELECT *
        FROM Invoice AS i
    </select>
</mapper>
```

FILE: GetById07Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById07Mapper {
List<Invoice> getById07(@Param("id") int id);
}
```

FILE: XML20.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById07Mapper">
    <select id="getById07" resultMap="Chinook.Domain.Entities.InvoiceMapper.Invoice">
        SELECT TOP (1) *
        FROM Invoice AS i2
        WHERE i2.Id = #{id}
    </select>
</mapper>
```

FILE: GetByEmployeeIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetByEmployeeIdMapper {
List<Invoice> getByEmployeeId();
}
```

FILE: XML21.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByEmployeeIdMapper">
    <select id="getByEmployeeId" resultMap="Chinook.Domain.Entities.InvoiceMapper.Invoice">
        SELECT *
        FROM Invoice AS i
        WHERE EXISTS (SELECT * FROM Customer AS c WHERE c.Id = i.CustomerId AND c.SupportRepId = 5)
    </select>
</mapper>
```

FILE: GetByCustomerIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByCustomerIdMapper {
List<Invoice> getByCustomerId(@Param("id") int id);
}
```

FILE: XML22.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByCustomerIdMapper">
    <select id="getByCustomerId" resultMap="Chinook.Domain.Entities.InvoiceMapper.Invoice">
        SELECT *
        FROM Invoice AS i
        WHERE i.CustomerId = #{id}
    </select>
</mapper>
```

FILE: GetAll08Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll08Mapper {
List<MediaType> getAll08();
}
```

FILE: XML23.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll08Mapper">
    <select id="getAll08" resultMap="Chinook.Domain.Entities.MediaTypeMapper.MediaType">
        SELECT *
        FROM MediaType AS m
    </select>
</mapper>
```

FILE: GetById08Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById08Mapper {
List<MediaType> getById08(@Param("id") int id);
}
```

FILE: XML24.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById08Mapper">
    <select id="getById08" resultMap="Chinook.Domain.Entities.MediaTypeMapper.MediaType">
        SELECT TOP (1) *
        FROM MediaType AS m2
        WHERE m2.Id = #{id}
    </select>
</mapper>
```

FILE: GetAll09Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll09Mapper {
List<Playlist> getAll09();
}
```

FILE: XML25.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll09Mapper">
    <select id="getAll09" resultMap="Chinook.Domain.Entities.PlaylistMapper.Playlist">
        SELECT *
        FROM Playlist AS p
    </select>
</mapper>
```

FILE: GetById09Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById09Mapper {
List<Playlist> getById09(@Param("id") int id);
}
```

FILE: XML26.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById09Mapper">
    <select id="getById09" resultMap="Chinook.Domain.Entities.PlaylistMapper.Playlist">
        SELECT TOP (1) *
        FROM Playlist AS p2
        WHERE p2.Id = #{id}
    </select>
</mapper>
```

FILE: GetByTrackId02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByTrackId02Mapper {
List<Playlist> getByTrackId02(@Param("id") int id);
}
```

FILE: XML27.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByTrackId02Mapper">
    <select id="getByTrackId02" resultMap="Chinook.Domain.Entities.PlaylistMapper.Playlist">
        SELECT *
        FROM Playlist AS c
        WHERE EXISTS (SELECT * FROM PlaylistTrack AS o WHERE o.PlaylistId = c.Id AND o.TrackId = #{id})
    </select>
</mapper>
```

FILE: GetAll10Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll10Mapper {
List<Track> getAll10();
}
```

FILE: XML28.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll10Mapper">
    <select id="getAll10" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS t
    </select>
</mapper>
```

FILE: GetById10Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById10Mapper {
List<Track> getById10(@Param("id") int id);
}
```

FILE: XML29.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById10Mapper">
    <select id="getById10" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT TOP (1) *
        FROM Track AS t2
        WHERE t2.Id = #{id}
    </select>
</mapper>
```

FILE: GetByAlbumIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByAlbumIdMapper {
List<Track> getByAlbumId(@Param("id") int id);
}
```

FILE: XML30.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByAlbumIdMapper">
    <select id="getByAlbumId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS a
        WHERE a.AlbumId = #{id}
    </select>
</mapper>
```

FILE: GetByGenreIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByGenreIdMapper {
List<Track> getByGenreId(@Param("id") int id);
}
```

FILE: XML31.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByGenreIdMapper">
    <select id="getByGenreId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS a
        WHERE a.GenreId = #{id}
    </select>
</mapper>
```

FILE: GetByMediaTypeIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByMediaTypeIdMapper {
List<Track> getByMediaTypeId(@Param("id") int id);
}
```

FILE: XML32.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByMediaTypeIdMapper">
    <select id="getByMediaTypeId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS a
        WHERE a.MediaTypeId = #{id}
    </select>
</mapper>
```

FILE: GetByPlaylistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByPlaylistIdMapper {
List<Track> getByPlaylistId(@Param("id") int id);
}
```

FILE: XML33.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByPlaylistIdMapper">
    <select id="getByPlaylistId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS t
        WHERE EXISTS (SELECT * FROM PlaylistTrack AS p WHERE p.TrackId = t.Id AND p.PlaylistId = #{id})
    </select>
</mapper>
```

FILE: GetByArtistId02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetByArtistId02Mapper {
List<Track> getByArtistId02();
}
```

FILE: XML34.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByArtistId02Mapper">
    <select id="getByArtistId02" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS t
        WHERE EXISTS (SELECT * FROM Album AS a WHERE a.Id = t.AlbumId AND a.ArtistId = 5)
    </select>
</mapper>
```

FILE: GetByInvoiceId02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByInvoiceId02Mapper {
List<Track> getByInvoiceId02(@Param("id") int id);
}
```

FILE: XML35.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByInvoiceId02Mapper">
    <select id="getByInvoiceId02" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS c
        WHERE EXISTS (SELECT * FROM InvoiceLine AS o WHERE o.InvoiceId = c.Id AND o.InvoiceId = #{id})
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit ChinookContext.cs, artifact CSharp): The call HasAnnotation(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (ArtistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Album.Artist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Artist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (SupportRepId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Customer.SupportRep, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (ReportsTo) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Employee.ReportsToNavigation, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Genre, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (CustomerId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Invoice.Customer, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (InvoiceId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Invoice, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (InvoiceLine.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (MediaType, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Playlist, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The call HasName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (TrackId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack, unit ChinookContext.cs, artifact CSharp): The index over (PlaylistId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Playlist, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (PlaylistTrack.Track, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (AlbumId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (GenreId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (MediaTypeId) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track, unit ChinookContext.cs, artifact CSharp): The index over (Id) is not unique, so it states no mapping fact the intermediate representation carries, and was dropped (decision 055).",
    "Loss (Track.Album, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.Genre, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call OnDelete(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (Track.MediaType, unit ChinookContext.cs, artifact CSharp): The call HasConstraintName(…) has no counterpart in the intermediate representation and was dropped (decision 132).",
    "Loss (unit ChinookContext.cs, artifact CSharp): The statement 'OnModelCreatingPartial(modelBuilder);' in OnModelCreating of 'ChinookContext' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Loss (unit ChinookContext.cs, artifact CSharp): The class 'ChinookContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Supplied (Album.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.Id): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Supplied (Album.ArtistId): Database type Integer supplied by the database catalog from '{{schema}}.Album'.",
    "Conflict (Album.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Album'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Artist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Artist'.",
    "Supplied (Artist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Artist'.",
    "Conflict (Artist.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Artist'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Customer.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.City): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Company): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.State): Database type VarChar supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.Id): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Supplied (Customer.SupportRepId): Database type Integer supplied by the database catalog from '{{schema}}.Customer'.",
    "Conflict (Customer.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Customer'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Employee.Address): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.City): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Country): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Email): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Fax): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Phone): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.PostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.State): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.Id): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Supplied (Employee.ReportsTo): Database type Integer supplied by the database catalog from '{{schema}}.Employee'.",
    "Conflict (Employee.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Employee'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Genre.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Genre'.",
    "Supplied (Genre.Id): Database type Integer supplied by the database catalog from '{{schema}}.Genre'.",
    "Conflict (Genre.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Genre'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Invoice.BillingAddress): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCity): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingCountry): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingPostalCode): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.BillingState): Database type VarChar supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.Id): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Supplied (Invoice.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.Invoice'.",
    "Conflict (Invoice.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Invoice'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (InvoiceLine.Id): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.InvoiceId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Supplied (InvoiceLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.InvoiceLine'.",
    "Conflict (InvoiceLine.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.InvoiceLine'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (MediaType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.MediaType'.",
    "Supplied (MediaType.Id): Database type Integer supplied by the database catalog from '{{schema}}.MediaType'.",
    "Conflict (MediaType.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.MediaType'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (Playlist.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Playlist'.",
    "Supplied (Playlist.Id): Database type Integer supplied by the database catalog from '{{schema}}.Playlist'.",
    "Conflict (Playlist.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Playlist'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (PlaylistTrack.PlaylistId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (PlaylistTrack.TrackId): Database type Integer supplied by the database catalog from '{{schema}}.PlaylistTrack'.",
    "Supplied (Track.Composer): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Id): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.AlbumId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.MediaTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.GenreId): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Milliseconds): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Supplied (Track.Bytes): Database type Integer supplied by the database catalog from '{{schema}}.Track'.",
    "Conflict (Track.Id): The source states the strategy Auto, the catalog column 'Id' is not an IDENTITY column of '{{schema}}.Track'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Loss (Album): The class Album lists IConvertModel<Album, AlbumApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Album inherits from it - properties, possibly the key - the conversion does not see, and Album is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Artist): The class Artist lists IConvertModel<Artist, ArtistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Artist inherits from it - properties, possibly the key - the conversion does not see, and Artist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Customer): The class Customer lists IConvertModel<Customer, CustomerApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Customer inherits from it - properties, possibly the key - the conversion does not see, and Customer is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Employee): The class Employee lists IConvertModel<Employee, EmployeeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Employee inherits from it - properties, possibly the key - the conversion does not see, and Employee is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Genre): The class Genre lists IConvertModel<Genre, GenreApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Genre inherits from it - properties, possibly the key - the conversion does not see, and Genre is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Invoice): The class Invoice lists IConvertModel<Invoice, InvoiceApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Invoice inherits from it - properties, possibly the key - the conversion does not see, and Invoice is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (InvoiceLine): The class InvoiceLine lists IConvertModel<InvoiceLine, InvoiceLineApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what InvoiceLine inherits from it - properties, possibly the key - the conversion does not see, and InvoiceLine is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (MediaType): The class MediaType lists IConvertModel<MediaType, MediaTypeApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what MediaType inherits from it - properties, possibly the key - the conversion does not see, and MediaType is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Playlist): The class Playlist lists IConvertModel<Playlist, PlaylistApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Playlist inherits from it - properties, possibly the key - the conversion does not see, and Playlist is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PlaylistTrack): The class PlaylistTrack lists IConvertModel<PlaylistTrack, PlaylistTrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PlaylistTrack inherits from it - properties, possibly the key - the conversion does not see, and PlaylistTrack is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Track): The class Track lists IConvertModel<Track, TrackApiModel> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Track inherits from it - properties, possibly the key - the conversion does not see, and Track is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Album): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.ArtistId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Artist): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Tracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Artist): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Album.Tracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Albums): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Artist.Albums): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Address): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Company): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Country): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Email): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Fax): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.FirstName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.LastName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Phone): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.PostalCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.State): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Address): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Company): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Country): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Fax): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.FirstName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.LastName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Phone): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.PostalCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.State): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.SupportRepId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.SupportRep): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Invoices): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.SupportRep): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Invoices): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Address): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.City): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Country): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Email): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Fax): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.FirstName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.LastName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Phone): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.PostalCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.State): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.BirthDate): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.HireDate): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Address): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.BirthDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.City): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Country): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Fax): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.FirstName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.HireDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.LastName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Phone): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.PostalCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.State): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.ReportsTo): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.ReportsToNavigation): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Customers): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.InverseReportsToNavigation): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.ReportsToNavigation): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.Customers): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.InverseReportsToNavigation): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Employee.BirthDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Employee.HireDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Genre): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Tracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Genre.Tracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingAddress): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCity): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCountry): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingPostalCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceDate): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Total): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingAddress): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingCountry): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingPostalCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.BillingState): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Total): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Customer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceLines): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.Customer): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceLines): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Invoice.InvoiceDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (InvoiceLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.UnitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.InvoiceId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.TrackId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Invoice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Track): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Invoice): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (InvoiceLine.Track): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Tracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MediaType.Tracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.PlaylistTracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Playlist.PlaylistTracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.PlaylistId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.TrackId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Playlist): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Track): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.PlaylistId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.TrackId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Playlist): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PlaylistTrack.Track): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Composer): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.UnitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Composer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.AlbumId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.MediaTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.GenreId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Milliseconds): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Bytes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Album): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Genre): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.MediaType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.InvoiceLines): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.PlaylistTracks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Album): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.Genre): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.MediaType): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.InvoiceLines): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Track.PlaylistTracks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query GetById, unit AlbumRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Album' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById02, unit ArtistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Artist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById03, unit CustomerRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Customer' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById04, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetReportsTo, unit EmployeeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Employee' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById05, unit GenreRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Genre' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById06, unit InvoiceLineRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'InvoiceLine' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById07, unit InvoiceRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Invoice' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById08, unit MediaTypeRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'MediaType' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById09, unit PlaylistRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Playlist' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them.",
    "Convention (query GetById10, unit TrackRepository.cs, artifact CSharpQuery): FindAsync() is carried as the filter on the key of 'Track' ('Id') with Take(1), which selects the same row; the look-up among the entities the context tracks before the database is asked, and that the caller receives one object rather than a list of one, are facts of the calling code, and the artifact does not carry them."
  ]
}
```
