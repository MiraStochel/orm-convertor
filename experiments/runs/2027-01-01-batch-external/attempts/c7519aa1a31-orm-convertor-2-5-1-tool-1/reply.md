FILE: Album.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Album {

    private int Id;

    private String Title;

    private int ArtistId;

    private Artist Artist;

    private List<Track> Tracks = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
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
        <result column="Id" property="Id" />
        <result column="Title" property="Title" />
        <result column="ArtistId" property="ArtistId" />
    </resultMap>
</mapper>
```

FILE: Artist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Artist {

    private int Id;

    private String Name;

    private List<Album> Albums = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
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
        <result column="Id" property="Id" />
        <result column="Name" property="Name" />
    </resultMap>
</mapper>
```

FILE: Customer.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Customer {

    private int Id;

    private String FirstName;

    private String LastName;

    private String Company;

    private String Address;

    private String City;

    private String State;

    private String Country;

    private String PostalCode;

    private String Phone;

    private String Fax;

    private String Email;

    private Integer SupportRepId;

    private Employee SupportRep;

    private List<Invoice> Invoices = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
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

    public String getCompany() {
        return Company;
    }

    public void setCompany(String value) {
        this.Company = value;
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

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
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
        <result column="Id" property="Id" />
        <result column="FirstName" property="FirstName" />
        <result column="LastName" property="LastName" />
        <result column="Company" property="Company" />
        <result column="Address" property="Address" />
        <result column="City" property="City" />
        <result column="State" property="State" />
        <result column="Country" property="Country" />
        <result column="PostalCode" property="PostalCode" />
        <result column="Phone" property="Phone" />
        <result column="Fax" property="Fax" />
        <result column="Email" property="Email" />
        <result column="SupportRepId" property="SupportRepId" />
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

    private int Id;

    private String LastName;

    private String FirstName;

    private String Title;

    private Integer ReportsTo;

    private LocalDateTime BirthDate;

    private LocalDateTime HireDate;

    private String Address;

    private String City;

    private String State;

    private String Country;

    private String PostalCode;

    private String Phone;

    private String Fax;

    private String Email;

    private Employee ReportsToNavigation;

    private List<Customer> Customers = new ArrayList<>();

    private List<Employee> InverseReportsToNavigation = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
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

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime value) {
        this.BirthDate = value;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime value) {
        this.HireDate = value;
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

    public String getState() {
        return State;
    }

    public void setState(String value) {
        this.State = value;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String value) {
        this.Country = value;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String value) {
        this.PostalCode = value;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String value) {
        this.Phone = value;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String value) {
        this.Fax = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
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
        <result column="Id" property="Id" />
        <result column="LastName" property="LastName" />
        <result column="FirstName" property="FirstName" />
        <result column="Title" property="Title" />
        <result column="ReportsTo" property="ReportsTo" />
        <result column="BirthDate" property="BirthDate" />
        <result column="HireDate" property="HireDate" />
        <result column="Address" property="Address" />
        <result column="City" property="City" />
        <result column="State" property="State" />
        <result column="Country" property="Country" />
        <result column="PostalCode" property="PostalCode" />
        <result column="Phone" property="Phone" />
        <result column="Fax" property="Fax" />
        <result column="Email" property="Email" />
    </resultMap>
</mapper>
```

FILE: Genre.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Genre {

    private int Id;

    private String Name;

    private List<Track> Tracks = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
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
        <result column="Id" property="Id" />
        <result column="Name" property="Name" />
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

    private int Id;

    private int CustomerId;

    private LocalDateTime InvoiceDate;

    private String BillingAddress;

    private String BillingCity;

    private String BillingState;

    private String BillingCountry;

    private String BillingPostalCode;

    private BigDecimal Total;

    private Customer Customer;

    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int value) {
        this.CustomerId = value;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime value) {
        this.InvoiceDate = value;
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

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String value) {
        this.BillingState = value;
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

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        this.Total = value;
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
        <result column="Id" property="Id" />
        <result column="CustomerId" property="CustomerId" />
        <result column="InvoiceDate" property="InvoiceDate" />
        <result column="BillingAddress" property="BillingAddress" />
        <result column="BillingCity" property="BillingCity" />
        <result column="BillingState" property="BillingState" />
        <result column="BillingCountry" property="BillingCountry" />
        <result column="BillingPostalCode" property="BillingPostalCode" />
        <result column="Total" property="Total" />
    </resultMap>
</mapper>
```

FILE: InvoiceLine.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.math.BigDecimal;

public class InvoiceLine {

    private int Id;

    private int InvoiceId;

    private int TrackId;

    private BigDecimal UnitPrice;

    private int Quantity;

    private Invoice Invoice;

    private Track Track;

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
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

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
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
        <result column="Id" property="Id" />
        <result column="InvoiceId" property="InvoiceId" />
        <result column="TrackId" property="TrackId" />
        <result column="UnitPrice" property="UnitPrice" />
        <result column="Quantity" property="Quantity" />
    </resultMap>
</mapper>
```

FILE: MediaType.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class MediaType {

    private int Id;

    private String Name;

    private List<Track> Tracks = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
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
        <result column="Id" property="Id" />
        <result column="Name" property="Name" />
    </resultMap>
</mapper>
```

FILE: Playlist.java | JavaEntity
```java
package Chinook.Domain.Entities;

import java.util.ArrayList;
import java.util.List;

public class Playlist {

    private int Id;

    private String Name;

    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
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
        <result column="Id" property="Id" />
        <result column="Name" property="Name" />
    </resultMap>
</mapper>
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Chinook.Domain.Entities;

public class PlaylistTrack {

    private int PlaylistId;

    private int TrackId;

    private Playlist Playlist;

    private Track Track;

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int value) {
        this.PlaylistId = value;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int value) {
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
        <result column="PlaylistId" property="PlaylistId" />
        <result column="TrackId" property="TrackId" />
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

    private int Id;

    private String Name;

    private Integer AlbumId;

    private int MediaTypeId;

    private Integer GenreId;

    private String Composer;

    private int Milliseconds;

    private Integer Bytes;

    private BigDecimal UnitPrice;

    private Album Album;

    private Genre Genre;

    private MediaType MediaType;

    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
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

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String value) {
        this.Composer = value;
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

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.UnitPrice = value;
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
        <result column="Id" property="Id" />
        <result column="Name" property="Name" />
        <result column="AlbumId" property="AlbumId" />
        <result column="MediaTypeId" property="MediaTypeId" />
        <result column="GenreId" property="GenreId" />
        <result column="Composer" property="Composer" />
        <result column="Milliseconds" property="Milliseconds" />
        <result column="Bytes" property="Bytes" />
        <result column="UnitPrice" property="UnitPrice" />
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
        FROM Album AS Album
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
        SELECT *
        FROM Album AS Album
        WHERE Album.Id = #{id}
    </select>
</mapper>
```

FILE: GetByArtistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByArtistIdMapper {
List<Album> getByArtistId(@Param("Id") int Id);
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
        FROM Album AS Album
        WHERE Album.ArtistId = #{Id}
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
        FROM Artist AS Artist
    </select>
</mapper>
```

FILE: GetById02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById02Mapper {
List<Artist> getById02(@Param("Id") int Id);
}
```

FILE: XML5.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById02Mapper">
    <select id="getById02" resultMap="Chinook.Domain.Entities.ArtistMapper.Artist">
        SELECT *
        FROM Artist AS Artist
        WHERE Artist.Id = #{Id}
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
        FROM Customer AS Customer
    </select>
</mapper>
```

FILE: GetById03Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById03Mapper {
List<Customer> getById03(@Param("Id") int Id);
}
```

FILE: XML7.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById03Mapper">
    <select id="getById03" resultMap="Chinook.Domain.Entities.CustomerMapper.Customer">
        SELECT *
        FROM Customer AS Customer
        WHERE Customer.Id = #{Id}
    </select>
</mapper>
```

FILE: GetBySupportRepIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetBySupportRepIdMapper {
List<Customer> getBySupportRepId(@Param("Id") int Id);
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
        FROM Customer AS Customer
        WHERE Customer.SupportRepId = #{Id}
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
        FROM Employee AS Employee
    </select>
</mapper>
```

FILE: GetById04Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById04Mapper {
List<Employee> getById04(@Param("Id") int Id);
}
```

FILE: XML10.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById04Mapper">
    <select id="getById04" resultMap="Chinook.Domain.Entities.EmployeeMapper.Employee">
        SELECT *
        FROM Employee AS Employee
        WHERE Employee.Id = #{Id}
    </select>
</mapper>
```

FILE: GetReportsToMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetReportsToMapper {
List<Employee> getReportsTo(@Param("Id") int Id);
}
```

FILE: XML11.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetReportsToMapper">
    <select id="getReportsTo" resultMap="Chinook.Domain.Entities.EmployeeMapper.Employee">
        SELECT *
        FROM Employee AS Employee
        WHERE Employee.ReportsTo = #{Id}
    </select>
</mapper>
```

FILE: GetDirectReportsMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetDirectReportsMapper {
List<Employee> getDirectReports(@Param("Id") int Id);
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
        FROM Employee AS Employee
        WHERE Employee.ReportsTo = #{Id}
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
        FROM Genre AS Genre
    </select>
</mapper>
```

FILE: GetById05Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById05Mapper {
List<Genre> getById05(@Param("Id") int Id);
}
```

FILE: XML14.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById05Mapper">
    <select id="getById05" resultMap="Chinook.Domain.Entities.GenreMapper.Genre">
        SELECT *
        FROM Genre AS Genre
        WHERE Genre.Id = #{Id}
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
        FROM InvoiceLine AS InvoiceLine
    </select>
</mapper>
```

FILE: GetById06Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById06Mapper {
List<InvoiceLine> getById06(@Param("Id") int Id);
}
```

FILE: XML16.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById06Mapper">
    <select id="getById06" resultMap="Chinook.Domain.Entities.InvoiceLineMapper.InvoiceLine">
        SELECT *
        FROM InvoiceLine AS InvoiceLine
        WHERE InvoiceLine.Id = #{Id}
    </select>
</mapper>
```

FILE: GetByInvoiceIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByInvoiceIdMapper {
List<InvoiceLine> getByInvoiceId(@Param("Id") int Id);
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
        FROM InvoiceLine AS InvoiceLine
        WHERE InvoiceLine.InvoiceId = #{Id}
    </select>
</mapper>
```

FILE: GetByTrackIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByTrackIdMapper {
List<InvoiceLine> getByTrackId(@Param("Id") int Id);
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
        FROM InvoiceLine AS InvoiceLine
        WHERE InvoiceLine.TrackId = #{Id}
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
        FROM Invoice AS Invoice
    </select>
</mapper>
```

FILE: GetById07Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById07Mapper {
List<Invoice> getById07(@Param("Id") int Id);
}
```

FILE: XML20.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById07Mapper">
    <select id="getById07" resultMap="Chinook.Domain.Entities.InvoiceMapper.Invoice">
        SELECT *
        FROM Invoice AS Invoice
        WHERE Invoice.Id = #{Id}
    </select>
</mapper>
```

FILE: GetByCustomerIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByCustomerIdMapper {
List<Invoice> getByCustomerId(@Param("Id") int Id);
}
```

FILE: XML21.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByCustomerIdMapper">
    <select id="getByCustomerId" resultMap="Chinook.Domain.Entities.InvoiceMapper.Invoice">
        SELECT *
        FROM Invoice AS Invoice
        WHERE Invoice.CustomerId = #{Id}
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

FILE: XML22.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll08Mapper">
    <select id="getAll08" resultMap="Chinook.Domain.Entities.MediaTypeMapper.MediaType">
        SELECT *
        FROM MediaType AS MediaType
    </select>
</mapper>
```

FILE: GetById08Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById08Mapper {
List<MediaType> getById08(@Param("Id") int Id);
}
```

FILE: XML23.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById08Mapper">
    <select id="getById08" resultMap="Chinook.Domain.Entities.MediaTypeMapper.MediaType">
        SELECT *
        FROM MediaType AS MediaType
        WHERE MediaType.Id = #{Id}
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

FILE: XML24.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll09Mapper">
    <select id="getAll09" resultMap="Chinook.Domain.Entities.PlaylistMapper.Playlist">
        SELECT *
        FROM Playlist AS Playlist
    </select>
</mapper>
```

FILE: GetById09Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById09Mapper {
List<Playlist> getById09(@Param("Id") int Id);
}
```

FILE: XML25.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById09Mapper">
    <select id="getById09" resultMap="Chinook.Domain.Entities.PlaylistMapper.Playlist">
        SELECT *
        FROM Playlist AS Playlist
        WHERE Playlist.Id = #{Id}
    </select>
</mapper>
```

FILE: GetTrackByPlaylistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetTrackByPlaylistIdMapper {
List<Track> getTrackByPlaylistId(@Param("Id") int Id);
}
```

FILE: XML26.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetTrackByPlaylistIdMapper">
    <select id="getTrackByPlaylistId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT Track.*
        FROM Playlist AS Playlist
        INNER JOIN PlaylistTrack PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId
        INNER JOIN Track Track ON PlaylistTrack.TrackId = Track.Id
        WHERE Playlist.Id = #{Id}
    </select>
</mapper>
```

FILE: GetByTrackId02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetByTrackId02Mapper {
List<Map<String, Object>> getByTrackId02(@Param("Id") int Id);
}
```

FILE: XML27.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByTrackId02Mapper">
    <select id="getByTrackId02" resultType="map">
        SELECT PL.Id, PL.Name
        FROM Playlist AS PL
        INNER JOIN PlaylistTrack PLT ON PL.Id = PLT.PlaylistId
        WHERE PLT.TrackID = #{Id}
    </select>
</mapper>
```

FILE: GetAll10Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll10Mapper {
List<PlaylistTrack> getAll10();
}
```

FILE: XML28.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll10Mapper">
    <select id="getAll10" resultMap="Chinook.Domain.Entities.PlaylistTrackMapper.PlaylistTrack">
        SELECT *
        FROM PlaylistTrack AS PlaylistTrack
    </select>
</mapper>
```

FILE: GetByPlaylistIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByPlaylistIdMapper {
List<PlaylistTrack> getByPlaylistId(@Param("Id") int Id);
}
```

FILE: XML29.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByPlaylistIdMapper">
    <select id="getByPlaylistId" resultMap="Chinook.Domain.Entities.PlaylistTrackMapper.PlaylistTrack">
        SELECT *
        FROM PlaylistTrack AS PlaylistTrack
        WHERE PlaylistTrack.PlaylistId = #{Id}
    </select>
</mapper>
```

FILE: GetByTrackId03Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByTrackId03Mapper {
List<PlaylistTrack> getByTrackId03(@Param("Id") int Id);
}
```

FILE: XML30.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByTrackId03Mapper">
    <select id="getByTrackId03" resultMap="Chinook.Domain.Entities.PlaylistTrackMapper.PlaylistTrack">
        SELECT *
        FROM PlaylistTrack AS PlaylistTrack
        WHERE PlaylistTrack.TrackId = #{Id}
    </select>
</mapper>
```

FILE: GetAll11Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;

public interface GetAll11Mapper {
List<Track> getAll11();
}
```

FILE: XML31.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetAll11Mapper">
    <select id="getAll11" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS Track
    </select>
</mapper>
```

FILE: GetById10Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetById10Mapper {
List<Track> getById10(@Param("Id") int Id);
}
```

FILE: XML32.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetById10Mapper">
    <select id="getById10" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS Track
        WHERE Track.Id = #{Id}
    </select>
</mapper>
```

FILE: GetByInvoiceId02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetByInvoiceId02Mapper {
List<Map<String, Object>> getByInvoiceId02(@Param("Id") int Id);
}
```

FILE: XML33.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByInvoiceId02Mapper">
    <select id="getByInvoiceId02" resultType="map">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM Track AS T
        INNER JOIN InvoiceLine IL ON T.Id = IL.TrackId
        WHERE IL.InvoiceID = #{Id}
    </select>
</mapper>
```

FILE: GetByPlaylistId02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetByPlaylistId02Mapper {
List<Map<String, Object>> getByPlaylistId02(@Param("Id") int Id);
}
```

FILE: XML34.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByPlaylistId02Mapper">
    <select id="getByPlaylistId02" resultType="map">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM Track AS T
        INNER JOIN PlaylistTrack PLT ON T.Id = PLT.TrackId
        WHERE PLT.PlayListId = #{Id}
    </select>
</mapper>
```

FILE: GetByArtistId02Mapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetByArtistId02Mapper {
List<Map<String, Object>> getByArtistId02(@Param("Id") int Id);
}
```

FILE: XML35.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByArtistId02Mapper">
    <select id="getByArtistId02" resultType="map">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice
        FROM Track AS T
        INNER JOIN Album A ON T.AlbumId = A.Id
        WHERE A.Id = #{Id}
    </select>
</mapper>
```

FILE: GetByAlbumIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByAlbumIdMapper {
List<Track> getByAlbumId(@Param("Id") int Id);
}
```

FILE: XML36.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByAlbumIdMapper">
    <select id="getByAlbumId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS Track
        WHERE Track.AlbumId = #{Id}
    </select>
</mapper>
```

FILE: GetByGenreIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByGenreIdMapper {
List<Track> getByGenreId(@Param("Id") int Id);
}
```

FILE: XML37.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByGenreIdMapper">
    <select id="getByGenreId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS Track
        WHERE Track.GenreId = #{Id}
    </select>
</mapper>
```

FILE: GetByMediaTypeIdMapper.java | JavaQuery
```java
package Chinook.Domain.Entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetByMediaTypeIdMapper {
List<Track> getByMediaTypeId(@Param("Id") int Id);
}
```

FILE: XML38.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Chinook.Domain.Entities.GetByMediaTypeIdMapper">
    <select id="getByMediaTypeId" resultMap="Chinook.Domain.Entities.TrackMapper.Track">
        SELECT *
        FROM Track AS Track
        WHERE Track.MediaTypeId = #{Id}
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Loss (Album.Id, unit Album.cs, artifact CSharp): The annotation [Key] on the property 'Id' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Convention (unit AlbumRepository.cs, artifact CSharp): The class 'AlbumRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ArtistRepository.cs, artifact CSharp): The class 'ArtistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit EmployeeRepository.cs, artifact CSharp): The class 'EmployeeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GenreRepository.cs, artifact CSharp): The class 'GenreRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceLineRepository.cs, artifact CSharp): The class 'InvoiceLineRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit InvoiceRepository.cs, artifact CSharp): The class 'InvoiceRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit MediaTypeRepository.cs, artifact CSharp): The class 'MediaTypeRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistRepository.cs, artifact CSharp): The class 'PlaylistRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit PlaylistTrackRepository.cs, artifact CSharp): The class 'PlaylistTrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Convention (unit TrackRepository.cs, artifact CSharp): The class 'TrackRepository' hands a query over to the framework in its member 'GetAll', so it is read as the code around its queries and not as an entity.",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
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
    "Incompleteness (Album.Artist, artifact XML): The reference to 'Artist' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Album.Tracks, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Artist.Albums, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Customer.SupportRep, artifact XML): The reference to 'Employee' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Customer.Invoices, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Employee.ReportsToNavigation, artifact XML): The reference to 'Employee' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Employee.Customers, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Employee.InverseReportsToNavigation, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Genre.Tracks, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Invoice.Customer, artifact XML): The reference to 'Customer' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Invoice.InvoiceLines, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (InvoiceLine.Invoice, artifact XML): The reference to 'Invoice' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (InvoiceLine.Track, artifact XML): The reference to 'Track' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (MediaType.Tracks, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Playlist.PlaylistTracks, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (PlaylistTrack.Playlist, artifact XML): The reference to 'Playlist' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (PlaylistTrack.Track, artifact XML): The reference to 'Track' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Track.Album, artifact XML): The reference to 'Album' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Track.Genre, artifact XML): The reference to 'Genre' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Track.MediaType, artifact XML): The reference to 'MediaType' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Track.InvoiceLines, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Track.PlaylistTracks, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped."
  ]
}
```
