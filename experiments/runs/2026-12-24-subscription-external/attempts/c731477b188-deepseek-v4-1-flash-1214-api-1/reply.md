FILE: Album.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;
    private Artist Artist;
    private List<Track> Tracks;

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

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Artist {
    private int Id;
    private String Name;
    private List<Album> Albums;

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

    public List<Album> getAlbums() {
        return Albums;
    }

    public void setAlbums(List<Album> Albums) {
        this.Albums = Albums;
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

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
    private List<Invoice> Invoices;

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

    public List<Invoice> getInvoices() {
        return Invoices;
    }

    public void setInvoices(List<Invoice> Invoices) {
        this.Invoices = Invoices;
    }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.util.Date;
import java.util.List;

public class Employee {
    private int Id;
    private String LastName;
    private String FirstName;
    private String Title;
    private Integer ReportsTo;
    private Date BirthDate;
    private Date HireDate;
    private String Address;
    private String City;
    private String State;
    private String Country;
    private String PostalCode;
    private String Phone;
    private String Fax;
    private String Email;
    private Employee ReportsToNavigation;
    private List<Customer> Customers;
    private List<Employee> InverseReportsToNavigation;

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

    public Date getBirthDate() {
        return BirthDate;
    }

    public void setBirthDate(Date BirthDate) {
        this.BirthDate = BirthDate;
    }

    public Date getHireDate() {
        return HireDate;
    }

    public void setHireDate(Date HireDate) {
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

    public List<Customer> getCustomers() {
        return Customers;
    }

    public void setCustomers(List<Customer> Customers) {
        this.Customers = Customers;
    }

    public List<Employee> getInverseReportsToNavigation() {
        return InverseReportsToNavigation;
    }

    public void setInverseReportsToNavigation(List<Employee> InverseReportsToNavigation) {
        this.InverseReportsToNavigation = InverseReportsToNavigation;
    }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Genre {
    private int Id;
    private String Name;
    private List<Track> Tracks;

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

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.Date;
import java.util.List;

public class Invoice {
    private int Id;
    private int CustomerId;
    private Date InvoiceDate;
    private String BillingAddress;
    private String BillingCity;
    private String BillingState;
    private String BillingCountry;
    private String BillingPostalCode;
    private BigDecimal Total;
    private Customer Customer;
    private List<InvoiceLine> InvoiceLines;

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

    public Date getInvoiceDate() {
        return InvoiceDate;
    }

    public void setInvoiceDate(Date InvoiceDate) {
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

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> InvoiceLines) {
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

import java.util.List;

public class MediaType {
    private int Id;
    private String Name;
    private List<Track> Tracks;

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

    public List<Track> getTracks() {
        return Tracks;
    }

    public void setTracks(List<Track> Tracks) {
        this.Tracks = Tracks;
    }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

import java.util.List;

public class Playlist {
    private int Id;
    private String Name;
    private List<PlaylistTrack> PlaylistTracks;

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

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> PlaylistTracks) {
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
    private List<InvoiceLine> InvoiceLines;
    private List<PlaylistTrack> PlaylistTracks;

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

    public List<InvoiceLine> getInvoiceLines() {
        return InvoiceLines;
    }

    public void setInvoiceLines(List<InvoiceLine> InvoiceLines) {
        this.InvoiceLines = InvoiceLines;
    }

    public List<PlaylistTrack> getPlaylistTracks() {
        return PlaylistTracks;
    }

    public void setPlaylistTracks(List<PlaylistTrack> PlaylistTracks) {
        this.PlaylistTracks = PlaylistTracks;
    }
}
```

FILE: AlbumRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumRepositoryGetAllMapper {
    List<Album> GetAll();
}
```

FILE: AlbumRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId]
        FROM [{{schema}}].[Album]
    </select>
</mapper>
```

FILE: AlbumRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetByIdMapper {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId]
        FROM [{{schema}}].[Album]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: AlbumRepositoryGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumRepositoryGetByArtistIdMapper {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: AlbumRepositoryGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumRepositoryGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId]
        FROM [{{schema}}].[Album]
        WHERE [ArtistId] = #{id}
    </select>
</mapper>
```

FILE: ArtistRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistRepositoryGetAllMapper {
    List<Artist> GetAll();
}
```

FILE: ArtistRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Artist">
        SELECT [Id], [Name]
        FROM [{{schema}}].[Artist]
    </select>
</mapper>
```

FILE: ArtistRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistRepositoryGetByIdMapper {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: ArtistRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Artist">
        SELECT [Id], [Name]
        FROM [{{schema}}].[Artist]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: CustomerRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerRepositoryGetAllMapper {
    List<Customer> GetAll();
}
```

FILE: CustomerRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
               [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM [{{schema}}].[Customer]
    </select>
</mapper>
```

FILE: CustomerRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetByIdMapper {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
               [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM [{{schema}}].[Customer]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: CustomerRepositoryGetBySupportRepIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerRepositoryGetBySupportRepIdMapper {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: CustomerRepositoryGetBySupportRepIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerRepositoryGetBySupportRepIdMapper">
    <select id="GetBySupportRepId" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country],
               [PostalCode], [Phone], [Fax], [Email], [SupportRepId]
        FROM [{{schema}}].[Customer]
        WHERE [SupportRepId] = #{id}
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeRepositoryGetAllMapper {
    List<Employee> GetAll();
}
```

FILE: EmployeeRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetByIdMapper {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetReportsToMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetReportsToMapper {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetReportsToMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetReportsToMapper">
    <select id="GetReportsTo" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeRepositoryGetDirectReportsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeRepositoryGetDirectReportsMapper {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: EmployeeRepositoryGetDirectReportsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeRepositoryGetDirectReportsMapper">
    <select id="GetDirectReports" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate],
               [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email]
        FROM [{{schema}}].[Employee]
        WHERE [ReportsTo] = #{id}
    </select>
</mapper>
```

FILE: GenreRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreRepositoryGetAllMapper {
    List<Genre> GetAll();
}
```

FILE: GenreRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Genre">
        SELECT [Id], [Name]
        FROM [{{schema}}].[Genre]
    </select>
</mapper>
```

FILE: GenreRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreRepositoryGetByIdMapper {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: GenreRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Genre">
        SELECT [Id], [Name]
        FROM [{{schema}}].[Genre]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineRepositoryGetAllMapper {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByIdMapper {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByInvoiceIdMapper {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
        WHERE [InvoiceId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineRepositoryGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineRepositoryGetByTrackIdMapper {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceLineRepositoryGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineRepositoryGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity]
        FROM [{{schema}}].[InvoiceLine]
        WHERE [TrackId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceRepositoryGetAllMapper {
    List<Invoice> GetAll();
}
```

FILE: InvoiceRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
               [BillingCountry], [BillingPostalCode], [Total]
        FROM [{{schema}}].[Invoice]
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByIdMapper {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
               [BillingCountry], [BillingPostalCode], [Total]
        FROM [{{schema}}].[Invoice]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetByEmployeeIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByEmployeeIdMapper {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByEmployeeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetByEmployeeIdMapper">
    <select id="GetByEmployeeId" resultType="Shop.Invoice">
        SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity],
               i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total]
        FROM [{{schema}}].[Invoice] AS i
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Customer] AS c
            WHERE c.[Id] = i.[CustomerId]
              AND c.[SupportRepId] = 5
        )
    </select>
</mapper>
```

FILE: InvoiceRepositoryGetByCustomerIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceRepositoryGetByCustomerIdMapper {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: InvoiceRepositoryGetByCustomerIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceRepositoryGetByCustomerIdMapper">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState],
               [BillingCountry], [BillingPostalCode], [Total]
        FROM [{{schema}}].[Invoice]
        WHERE [CustomerId] = #{id}
    </select>
</mapper>
```

FILE: MediaTypeRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeRepositoryGetAllMapper {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.MediaType">
        SELECT [Id], [Name]
        FROM [{{schema}}].[MediaType]
    </select>
</mapper>
```

FILE: MediaTypeRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeRepositoryGetByIdMapper {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: MediaTypeRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.MediaType">
        SELECT [Id], [Name]
        FROM [{{schema}}].[MediaType]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: PlaylistRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistRepositoryGetAllMapper {
    List<Playlist> GetAll();
}
```

FILE: PlaylistRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Playlist">
        SELECT [Id], [Name]
        FROM [{{schema}}].[Playlist]
    </select>
</mapper>
```

FILE: PlaylistRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByIdMapper {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Playlist">
        SELECT [Id], [Name]
        FROM [{{schema}}].[Playlist]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: PlaylistRepositoryGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistRepositoryGetByTrackIdMapper {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistRepositoryGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistRepositoryGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT p.[Id], p.[Name]
        FROM [{{schema}}].[Playlist] AS p
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[PlaylistTrack] AS pt
            WHERE pt.[PlaylistId] = p.[Id]
              AND pt.[TrackId] = #{id}
        )
    </select>
</mapper>
```

FILE: TrackRepositoryGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackRepositoryGetAllMapper {
    List<Track> GetAll();
}
```

FILE: TrackRepositoryGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetAllMapper">
    <select id="GetAll" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
    </select>
</mapper>
```

FILE: TrackRepositoryGetByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByIdMapper {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByIdMapper">
    <select id="GetById" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetByAlbumIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByAlbumIdMapper {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByAlbumIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByAlbumIdMapper">
    <select id="GetByAlbumId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [AlbumId] = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetByGenreIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByGenreIdMapper {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByGenreIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByGenreIdMapper">
    <select id="GetByGenreId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [GenreId] = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetByMediaTypeIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByMediaTypeIdMapper {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByMediaTypeIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByMediaTypeIdMapper">
    <select id="GetByMediaTypeId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds],
               [Bytes], [UnitPrice]
        FROM [{{schema}}].[Track]
        WHERE [MediaTypeId] = #{id}
    </select>
</mapper>
```

FILE: TrackRepositoryGetByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByPlaylistIdMapper {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByPlaylistIdMapper">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
               t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM [{{schema}}].[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[PlaylistTrack] AS pt
            WHERE pt.[TrackId] = t.[Id]
              AND pt.[PlaylistId] = #{id}
        )
    </select>
</mapper>
```

FILE: TrackRepositoryGetByArtistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByArtistIdMapper {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByArtistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
               t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM [{{schema}}].[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[Album] AS a
            WHERE a.[Id] = t.[AlbumId]
              AND a.[ArtistId] = 5
        )
    </select>
</mapper>
```

FILE: TrackRepositoryGetByInvoiceIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackRepositoryGetByInvoiceIdMapper {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackRepositoryGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackRepositoryGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer],
               t.[Milliseconds], t.[Bytes], t.[UnitPrice]
        FROM [{{schema}}].[Track] AS t
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[InvoiceLine] AS il
            WHERE il.[TrackId] = t.[Id]
              AND il.[InvoiceId] = #{id}
        )
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "OpenAI GPT (exact model version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only repository query methods were translated into mapper queries; constructors, Dispose, Convert/ConvertAsync, DbContext configuration, repository infrastructure, and other non-query code were omitted.",
    "Single-entity methods such as FindAsync are represented as List-returning mapper methods as required by the answer format, with the query returning zero or one row.",
    "AsNoTrackingWithIdentityResolution has no effect on the SQL row set, so navigation properties are not eagerly loaded or joined.",
    "The hard-coded SupportRepId = 5 in InvoiceRepository.GetByEmployeeId and ArtistId = 5 in TrackRepository.GetByArtistId were preserved even though each method has an id parameter that is unused by its source implementation.",
    "EmployeeRepository.GetReportsTo selects by Id because its source calls FindAsync(id).",
    "No ORDER BY was added because the source queries specify no ordering.",
    "C# int was mapped to Java int, nullable int? to Integer, DateTime/DateTime? to java.util.Date, decimal to java.math.BigDecimal, and collection navigation properties to java.util.List.",
    "Mapper names were derived from repository and method names to keep one uniquely named mapper document and one mapper interface per query."
  ]
}
```