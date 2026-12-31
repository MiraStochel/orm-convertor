FILE: Album.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;
    private Artist Artist;
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public int getArtistId() {
        return ArtistId;
    }

    public void setArtistId(int ArtistId) {
        this.ArtistId = ArtistId;
    }

    public Artist getArtist() {
        return Artist;
    }

    public void setArtist(Artist Artist) {
        this.Artist = Artist;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Artist {
    private int Id;
    private String Name;
    private Collection<Album> Albums = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(Collection<Album> Albums) {
        this.Albums = Albums;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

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
    private Collection<Invoice> Invoices = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getCompany() {
        return Company;
    }

    public void setCompany(String Company) {
        this.Company = Company;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public Integer getSupportRepId() {
        return SupportRepId;
    }

    public void setSupportRepId(Integer SupportRepId) {
        this.SupportRepId = SupportRepId;
    }

    public Employee getSupportRep() {
        return SupportRep;
    }

    public void setSupportRep(Employee SupportRep) {
        this.SupportRep = SupportRep;
    }

    public Collection<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(Collection<Invoice> Invoices) {
        this.Invoices = Invoices;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<Customer> Customers = new HashSet<>();
    private Collection<Employee> InverseReportsToNavigation = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public Integer getReportsTo() {
        return ReportsTo;
    }

    public void setReportsTo(Integer ReportsTo) {
        this.ReportsTo = ReportsTo;
    }

    public LocalDateTime getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(LocalDateTime BirthDate) {
        this.BirthDate = BirthDate;
    }

    public LocalDateTime getHireDate() {
        return HireDate;
    }

    public void setHireDate(LocalDateTime HireDate) {
        this.HireDate = HireDate;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String City) {
        this.City = City;
    }

    public String getState() {
        return State;
    }

    public void setState(String State) {
        this.State = State;
    }

    public String getCountry() {
        return Country;
    }

    public void setCountry(String Country) {
        this.Country = Country;
    }

    public String getPostalCode() {
        return PostalCode;
    }

    public void setPostalCode(String PostalCode) {
        this.PostalCode = PostalCode;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getFax() {
        return Fax;
    }

    public void setFax(String Fax) {
        this.Fax = Fax;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }

    public Employee getReportsToNavigation() {
        return ReportsToNavigation;
    }

    public void setReportsToNavigation(Employee ReportsToNavigation) {
        this.ReportsToNavigation = ReportsToNavigation;
    }

    public Collection<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(Collection<Customer> Customers) {
        this.Customers = Customers;
    }

    public Collection<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(Collection<Employee> InverseReportsToNavigation) {
        this.InverseReportsToNavigation = InverseReportsToNavigation;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Genre {
    private int Id;
    private String Name;
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public LocalDateTime getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(LocalDateTime InvoiceDate) {
        this.InvoiceDate = InvoiceDate;
    }

    public String getBillingAddress() {
        return BillingAddress;
    }

    public void setBillingAddress(String BillingAddress) {
        this.BillingAddress = BillingAddress;
    }

    public String getBillingCity() {
        return BillingCity;
    }

    public void setBillingCity(String BillingCity) {
        this.BillingCity = BillingCity;
    }

    public String getBillingState() {
        return BillingState;
    }

    public void setBillingState(String BillingState) {
        this.BillingState = BillingState;
    }

    public String getBillingCountry() {
        return BillingCountry;
    }

    public void setBillingCountry(String BillingCountry) {
        this.BillingCountry = BillingCountry;
    }

    public String getBillingPostalCode() {
        return BillingPostalCode;
    }

    public void setBillingPostalCode(String BillingPostalCode) {
        this.BillingPostalCode = BillingPostalCode;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer Customer) {
        this.Customer = Customer;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) {
        this.InvoiceLines = InvoiceLines;
    }
}
```

FILE: InvoiceLine.java | JavaEntity
```java
package Shop;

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

    public void setId(int Id) {
        this.Id = Id;
    }

    public int getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(int InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public int getQuantity() {
        return Quantity;
    }

    public void setQuantity(int Quantity) {
        this.Quantity = Quantity;
    }

    public Invoice getInvoice() {
        return Invoice;
    }

    public void setInvoice(Invoice Invoice) {
        this.Invoice = Invoice;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track Track) {
        this.Track = Track;
    }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class MediaType {
    private int Id;
    private String Name;
    private Collection<Track> Tracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(Collection<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import java.util.Collection;
import java.util.HashSet;

public class Playlist {
    private int Id;
    private String Name;
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) {
        this.PlaylistTracks = PlaylistTracks;
    }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int PlaylistId;
    private int TrackId;
    private Playlist Playlist;
    private Track Track;

    public int getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(int PlaylistId) {
        this.PlaylistId = PlaylistId;
    }

    public int getTrackId() {
        return TrackId;
    }

    public void setTrackId(int TrackId) {
        this.TrackId = TrackId;
    }

    public Playlist getPlaylist() {
        return Playlist;
    }

    public void setPlaylist(Playlist Playlist) {
        this.Playlist = Playlist;
    }

    public Track getTrack() {
        return Track;
    }

    public void setTrack(Track Track) {
        this.Track = Track;
    }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.Collection;
import java.util.HashSet;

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
    private Collection<InvoiceLine> InvoiceLines = new HashSet<>();
    private Collection<PlaylistTrack> PlaylistTracks = new HashSet<>();

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getAlbumId() {
        return AlbumId;
    }

    public void setAlbumId(Integer AlbumId) {
        this.AlbumId = AlbumId;
    }

    public int getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(int MediaTypeId) {
        this.MediaTypeId = MediaTypeId;
    }

    public Integer getGenreId() {
        return GenreId;
    }

    public void setGenreId(Integer GenreId) {
        this.GenreId = GenreId;
    }

    public String getComposer() {
        return Composer;
    }

    public void setComposer(String Composer) {
        this.Composer = Composer;
    }

    public int getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(int Milliseconds) {
        this.Milliseconds = Milliseconds;
    }

    public Integer getBytes() {
        return Bytes;
    }

    public void setBytes(Integer Bytes) {
        this.Bytes = Bytes;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public Album getAlbum() {
        return Album;
    }

    public void setAlbum(Album Album) {
        this.Album = Album;
    }

    public Genre getGenre() {
        return Genre;
    }

    public void setGenre(Genre Genre) {
        this.Genre = Genre;
    }

    public MediaType getMediaType() {
        return MediaType;
    }

    public void setMediaType(MediaType MediaType) {
        this.MediaType = MediaType;
    }

    public Collection<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(Collection<InvoiceLine> InvoiceLines) {
        this.InvoiceLines = InvoiceLines;
    }

    public Collection<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(Collection<PlaylistTrack> PlaylistTracks) {
        this.PlaylistTracks = PlaylistTracks;
    }
}
```

FILE: AlbumGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAllMapper">
    <select id="GetAll" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId]
        FROM {{schema}}.Album
    </select>
</mapper>
```

FILE: AlbumGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumGetAllMapper {
    List<Album> GetAll();
}
```

FILE: AlbumGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByIdMapper">
    <select id="GetById" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId]
        FROM {{schema}}.Album
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: AlbumGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByIdMapper {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId]
        FROM {{schema}}.Album
        WHERE [ArtistId] = #{id}
    </select>
</mapper>
```

FILE: AlbumGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistIdMapper {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: ArtistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAllMapper">
    <select id="GetAll" resultType="Shop.Artist">
        SELECT [Id], [Name]
        FROM {{schema}}.Artist
    </select>
</mapper>
```

FILE: ArtistGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistGetAllMapper {
    List<Artist> GetAll();
}
```

FILE: ArtistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetByIdMapper">
    <select id="GetById" resultType="Shop.Artist">
        SELECT [Id], [Name]
        FROM {{schema}}.Artist
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: ArtistGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetByIdMapper {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: CustomerGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAllMapper">
    <select id="GetAll" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM {{schema}}.Customer
    </select>
</mapper>
```

FILE: CustomerGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerGetAllMapper {
    List<Customer> GetAll();
}
```

FILE: CustomerGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetByIdMapper">
    <select id="GetById" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM {{schema}}.Customer
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: CustomerGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetByIdMapper {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepIdMapper">
    <select id="GetBySupportRepId" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM {{schema}}.Customer
        WHERE [SupportRepId] = #{id}
    </select>
</mapper>
```

FILE: CustomerGetBySupportRepIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepIdMapper {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: EmployeeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAllMapper">
    <select id="GetAll" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.Employee
    </select>
</mapper>
```

FILE: EmployeeGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeGetAllMapper {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetByIdMapper">
    <select id="GetById" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.Employee
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetByIdMapper {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetReportsToMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsToMapper">
    <select id="GetReportsTo" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.Employee
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetReportsToMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsToMapper {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReportsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReportsMapper">
    <select id="GetDirectReports" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM {{schema}}.Employee
        WHERE [ReportsTo] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetDirectReportsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReportsMapper {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: GenreGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAllMapper">
    <select id="GetAll" resultType="Shop.Genre">
        SELECT [Id], [Name]
        FROM {{schema}}.Genre
    </select>
</mapper>
```

FILE: GenreGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreGetAllMapper {
    List<Genre> GetAll();
}
```

FILE: GenreGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetByIdMapper">
    <select id="GetById" resultType="Shop.Genre">
        SELECT [Id], [Name]
        FROM {{schema}}.Genre
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: GenreGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetByIdMapper {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAllMapper">
    <select id="GetAll" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
        FROM {{schema}}.Invoice
    </select>
</mapper>
```

FILE: InvoiceGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceGetAllMapper {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByIdMapper">
    <select id="GetById" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
        FROM {{schema}}.Invoice
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByIdMapper {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetByEmployeeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByEmployeeIdMapper">
    <select id="GetByEmployeeId" resultType="Shop.Invoice">
        SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total]
        FROM {{schema}}.Invoice i
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.Customer c
            WHERE c.[Id] = i.[CustomerId]
              AND c.[SupportRepId] = 5
        )
    </select>
</mapper>
```

FILE: InvoiceGetByEmployeeIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByEmployeeIdMapper {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerIdMapper">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total]
        FROM {{schema}}.Invoice
        WHERE [CustomerId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByCustomerIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerIdMapper {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: InvoiceLineGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAllMapper">
    <select id="GetAll" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.InvoiceLine
    </select>
</mapper>
```

FILE: InvoiceLineGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineGetAllMapper {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByIdMapper">
    <select id="GetById" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.InvoiceLine
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByIdMapper {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.InvoiceLine
        WHERE [InvoiceId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceIdMapper {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM {{schema}}.InvoiceLine
        WHERE [TrackId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackIdMapper {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: MediaTypeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAllMapper">
    <select id="GetAll" resultType="Shop.MediaType">
        SELECT [Id], [Name]
        FROM {{schema}}.MediaType
    </select>
</mapper>
```

FILE: MediaTypeGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeGetAllMapper {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetByIdMapper">
    <select id="GetById" resultType="Shop.MediaType">
        SELECT [Id], [Name]
        FROM {{schema}}.MediaType
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: MediaTypeGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetByIdMapper {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAllMapper">
    <select id="GetAll" resultType="Shop.Playlist">
        SELECT [Id], [Name]
        FROM {{schema}}.Playlist
    </select>
</mapper>
```

FILE: PlaylistGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistGetAllMapper {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByIdMapper">
    <select id="GetById" resultType="Shop.Playlist">
        SELECT [Id], [Name]
        FROM {{schema}}.Playlist
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByIdMapper {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT p.[Id], p.[Name]
        FROM {{schema}}.Playlist p
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.PlaylistTrack pt
            WHERE pt.[PlaylistId] = p.[Id]
              AND pt.[TrackId] = #{id}
        )
    </select>
</mapper>
```

FILE: PlaylistGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackIdMapper {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAllMapper">
    <select id="GetAll" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM {{schema}}.Track
    </select>
</mapper>
```

FILE: TrackGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackGetAllMapper {
    List<Track> GetAll();
}
```

FILE: TrackGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByIdMapper">
    <select id="GetById" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM {{schema}}.Track
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByIdMapper {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetByAlbumIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumIdMapper">
    <select id="GetByAlbumId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM {{schema}}.Track
        WHERE [AlbumId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByAlbumIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumIdMapper {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByGenreIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreIdMapper">
    <select id="GetByGenreId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM {{schema}}.Track
        WHERE [GenreId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByGenreIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreIdMapper {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeIdMapper">
    <select id="GetByMediaTypeId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice]
        FROM {{schema}}.Track
        WHERE [MediaTypeId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByMediaTypeIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeIdMapper {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistIdMapper">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM {{schema}}.Track t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.PlaylistTrack p
            WHERE p.[TrackId] = t.[Id]
              AND p.[PlaylistId] = #{id}
        )
    </select>
</mapper>
```

FILE: TrackGetByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistIdMapper {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM {{schema}}.Track t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.Album a
            WHERE a.[Id] = t.[AlbumId]
              AND a.[ArtistId] = 5
        )
    </select>
</mapper>
```

FILE: TrackGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistIdMapper {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM {{schema}}.Track t
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.InvoiceLine o
            WHERE o.[TrackId] = t.[Id]
              AND o.[InvoiceId] = #{id}
        )
    </select>
</mapper>
```

FILE: TrackGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceIdMapper {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The prescribed package name Shop was used for all domain classes and mapper interfaces.",
    "C# nullable int values were translated to java.lang.Integer, non-nullable int values to int, decimal values to java.math.BigDecimal, and DateTime values to java.time.LocalDateTime.",
    "Entity navigation properties were retained as Java reference or Collection fields, while MyBatis maps only the selected table columns.",
    "Each source query that returns one entity was represented by a List-returning mapper method as required; it therefore returns zero or one rows.",
    "The ignored id parameters in InvoiceRepository.GetByEmployeeId and TrackRepository.GetByArtistId were retained in the interfaces, while the SQL preserves the source hard-coded value 5.",
    "EXISTS predicates include the relationship correlation columns implied by the EF navigation properties, so the returned row sets match the source queries."
  ]
}
```