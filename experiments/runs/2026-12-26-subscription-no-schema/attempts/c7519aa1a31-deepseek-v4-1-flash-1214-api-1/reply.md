FILE: Album.java | JavaEntity
```java
package Shop;

import java.util.ArrayList;
import java.util.List;

public class Album {
    private Integer Id;
    private String Title;
    private Integer ArtistId;
    private Artist Artist;
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
        this.Id = Id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public Integer getArtistId() {
        return ArtistId;
    }

    public void setArtistId(Integer ArtistId) {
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

import java.util.ArrayList;
import java.util.List;

public class Artist {
    private Integer Id;
    private String Name;
    private List<Album> Albums = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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

import java.util.ArrayList;
import java.util.List;

public class Customer {
    private Integer Id;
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

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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

import java.util.ArrayList;
import java.util.Date;
import java.util.List;

public class Employee {
    private Integer Id;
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
    private List<Customer> Customers = new ArrayList<>();
    private List<Employee> InverseReportsToNavigation = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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

import java.util.ArrayList;
import java.util.List;

public class Genre {
    private Integer Id;
    private String Name;
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

public class Invoice {
    private Integer Id;
    private Integer CustomerId;
    private Date InvoiceDate;
    private String BillingAddress;
    private String BillingCity;
    private String BillingState;
    private String BillingCountry;
    private String BillingPostalCode;
    private BigDecimal Total;
    private Customer Customer;
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
        this.Id = Id;
    }

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer CustomerId) {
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
    private Integer Id;
    private Integer InvoiceId;
    private Integer TrackId;
    private BigDecimal UnitPrice;
    private Integer Quantity;
    private Invoice Invoice;
    private Track Track;

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
        this.Id = Id;
    }

    public Integer getInvoiceId() {
        return InvoiceId;
    }

    public void setInvoiceId(Integer InvoiceId) {
        this.InvoiceId = InvoiceId;
    }

    public Integer getTrackId() {
        return TrackId;
    }

    public void setTrackId(Integer TrackId) {
        this.TrackId = TrackId;
    }

    public BigDecimal getUnitPrice() {
        return UnitPrice;
    }

    public void setUnitPrice(BigDecimal UnitPrice) {
        this.UnitPrice = UnitPrice;
    }

    public Integer getQuantity() {
        return Quantity;
    }

    public void setQuantity(Integer Quantity) {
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

import java.util.ArrayList;
import java.util.List;

public class MediaType {
    private Integer Id;
    private String Name;
    private List<Track> Tracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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

import java.util.ArrayList;
import java.util.List;

public class Playlist {
    private Integer Id;
    private String Name;
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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
    private Integer PlaylistId;
    private Integer TrackId;
    private Playlist Playlist;
    private Track Track;

    public Integer getPlaylistId() {
        return PlaylistId;
    }

    public void setPlaylistId(Integer PlaylistId) {
        this.PlaylistId = PlaylistId;
    }

    public Integer getTrackId() {
        return TrackId;
    }

    public void setTrackId(Integer TrackId) {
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
import java.util.ArrayList;
import java.util.List;

public class Track {
    private Integer Id;
    private String Name;
    private Integer AlbumId;
    private Integer MediaTypeId;
    private Integer GenreId;
    private String Composer;
    private Integer Milliseconds;
    private Integer Bytes;
    private BigDecimal UnitPrice;
    private Album Album;
    private Genre Genre;
    private MediaType MediaType;
    private List<InvoiceLine> InvoiceLines = new ArrayList<>();
    private List<PlaylistTrack> PlaylistTracks = new ArrayList<>();

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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

    public Integer getMediaTypeId() {
        return MediaTypeId;
    }

    public void setMediaTypeId(Integer MediaTypeId) {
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

    public Integer getMilliseconds() {
        return Milliseconds;
    }

    public void setMilliseconds(Integer Milliseconds) {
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

FILE: AlbumGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAllMapper">
    <select id="GetAll" resultType="Shop.Album">
        SELECT * FROM {{schema}}.Album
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByIdMapper">
    <select id="GetById" resultType="Shop.Album">
        SELECT TOP (1) * FROM {{schema}}.Album WHERE Id = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Shop.Album">
        SELECT * FROM {{schema}}.Album WHERE ArtistId = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAllMapper">
    <select id="GetAll" resultType="Shop.Artist">
        SELECT * FROM {{schema}}.Artist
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetByIdMapper">
    <select id="GetById" resultType="Shop.Artist">
        SELECT TOP (1) * FROM {{schema}}.Artist WHERE Id = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAllMapper">
    <select id="GetAll" resultType="Shop.Customer">
        SELECT * FROM {{schema}}.Customer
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetByIdMapper">
    <select id="GetById" resultType="Shop.Customer">
        SELECT TOP (1) * FROM {{schema}}.Customer WHERE Id = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepIdMapper">
    <select id="GetBySupportRepId" resultType="Shop.Customer">
        SELECT * FROM {{schema}}.Customer WHERE SupportRepId = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAllMapper">
    <select id="GetAll" resultType="Shop.Employee">
        SELECT * FROM {{schema}}.Employee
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetByIdMapper">
    <select id="GetById" resultType="Shop.Employee">
        SELECT TOP (1) * FROM {{schema}}.Employee WHERE Id = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsToMapper">
    <select id="GetReportsTo" resultType="Shop.Employee">
        SELECT TOP (1) * FROM {{schema}}.Employee WHERE ReportsTo = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReportsMapper">
    <select id="GetDirectReports" resultType="Shop.Employee">
        SELECT * FROM {{schema}}.Employee WHERE ReportsTo = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAllMapper">
    <select id="GetAll" resultType="Shop.Genre">
        SELECT * FROM {{schema}}.Genre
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetByIdMapper">
    <select id="GetById" resultType="Shop.Genre">
        SELECT TOP (1) * FROM {{schema}}.Genre WHERE Id = #{id}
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

FILE: InvoiceLineGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAllMapper">
    <select id="GetAll" resultType="Shop.InvoiceLine">
        SELECT * FROM {{schema}}.InvoiceLine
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByIdMapper">
    <select id="GetById" resultType="Shop.InvoiceLine">
        SELECT TOP (1) * FROM {{schema}}.InvoiceLine WHERE Id = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        SELECT * FROM {{schema}}.InvoiceLine WHERE InvoiceId = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        SELECT * FROM {{schema}}.InvoiceLine WHERE TrackId = #{id}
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

FILE: InvoiceGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAllMapper">
    <select id="GetAll" resultType="Shop.Invoice">
        SELECT * FROM {{schema}}.Invoice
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByIdMapper">
    <select id="GetById" resultType="Shop.Invoice">
        SELECT TOP (1) * FROM {{schema}}.Invoice WHERE Id = #{id}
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

FILE: InvoiceGetByCustomerIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerIdMapper">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        SELECT * FROM {{schema}}.Invoice WHERE CustomerId = #{id}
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

FILE: MediaTypeGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAllMapper">
    <select id="GetAll" resultType="Shop.MediaType">
        SELECT * FROM {{schema}}.MediaType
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetByIdMapper">
    <select id="GetById" resultType="Shop.MediaType">
        SELECT TOP (1) * FROM {{schema}}.MediaType WHERE Id = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAllMapper">
    <select id="GetAll" resultType="Shop.Playlist">
        SELECT * FROM {{schema}}.Playlist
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByIdMapper">
    <select id="GetById" resultType="Shop.Playlist">
        SELECT TOP (1) * FROM {{schema}}.Playlist WHERE Id = #{id}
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

FILE: PlaylistGetTrackByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetTrackByPlaylistIdMapper">
    <select id="GetTrackByPlaylistId" resultType="Shop.Track">
        SELECT Track.* FROM {{schema}}.Playlist INNER JOIN {{schema}}.PlaylistTrack ON Playlist.Id = PlaylistTrack.PlaylistId INNER JOIN {{schema}}.Track ON PlaylistTrack.TrackId = Track.Id WHERE Playlist.Id = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetTrackByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetTrackByPlaylistIdMapper {
    List<Track> GetTrackByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT PL.Id, PL.Name FROM {{schema}}.Playlist AS PL INNER JOIN {{schema}}.PlaylistTrack PLT ON PL.Id = PLT.PlaylistId WHERE PLT.TrackID = #{id}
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

FILE: PlaylistTrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetAllMapper">
    <select id="GetAll" resultType="Shop.PlaylistTrack">
        SELECT * FROM {{schema}}.PlaylistTrack
    </select>
</mapper>
```

FILE: PlaylistTrackGetAllMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistTrackGetAllMapper {
    List<PlaylistTrack> GetAll();
}
```

FILE: PlaylistTrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByPlaylistIdMapper">
    <select id="GetByPlaylistId" resultType="Shop.PlaylistTrack">
        SELECT * FROM {{schema}}.PlaylistTrack WHERE PlaylistId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByPlaylistIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByPlaylistIdMapper {
    List<PlaylistTrack> GetByPlaylistId(@Param("id") int id);
}
```

FILE: PlaylistTrackGetByTrackIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistTrackGetByTrackIdMapper">
    <select id="GetByTrackId" resultType="Shop.PlaylistTrack">
        SELECT * FROM {{schema}}.PlaylistTrack WHERE TrackId = #{id}
    </select>
</mapper>
```

FILE: PlaylistTrackGetByTrackIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistTrackGetByTrackIdMapper {
    List<PlaylistTrack> GetByTrackId(@Param("id") int id);
}
```

FILE: TrackGetAllMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAllMapper">
    <select id="GetAll" resultType="Shop.Track">
        SELECT * FROM {{schema}}.Track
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByIdMapper">
    <select id="GetById" resultType="Shop.Track">
        SELECT TOP (1) * FROM {{schema}}.Track WHERE Id = #{id}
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

FILE: TrackGetByInvoiceIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceIdMapper">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.InvoiceLine AS IL ON T.Id = IL.TrackId WHERE IL.InvoiceID = #{id}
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

FILE: TrackGetByPlaylistIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistIdMapper">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.PlaylistTrack AS PLT ON T.Id = PLT.TrackId WHERE PLT.PlayListId = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistIdMapper">
    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT T.Id, T.Name, T.AlbumId, T.MediaTypeId, T.GenreId, T.Composer, T.Milliseconds, T.Bytes, T.UnitPrice FROM {{schema}}.Track AS T INNER JOIN {{schema}}.Album AS A ON T.AlbumId = A.Id WHERE A.Id = #{id}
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

FILE: TrackGetByAlbumIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumIdMapper">
    <select id="GetByAlbumId" resultType="Shop.Track">
        SELECT * FROM {{schema}}.Track WHERE AlbumId = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreIdMapper">
    <select id="GetByGenreId" resultType="Shop.Track">
        SELECT * FROM {{schema}}.Track WHERE GenreId = #{id}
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
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeIdMapper">
    <select id="GetByMediaTypeId" resultType="Shop.Track">
        SELECT * FROM {{schema}}.Track WHERE MediaTypeId = #{id}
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

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "InvoiceRepository.GetByEmployeeId was omitted because its source implementation only throws NotImplementedException and contains no SQL query to translate.",
    "Dapper QueryFirstOrDefault calls were translated with TOP (1) and a mapper method returning List, so the result contains zero or one row, matching the source's single-or-default result.",
    "The SQL parameter name was normalized to lowercase id in #{id} to match @Param(\"id\"), which is required because MyBatis parameter lookup is case-sensitive while the source SQL sometimes writes @Id, @ID, or @InvoiceID case-insensitively.",
    "C# int and int? were mapped to Java Integer, decimal to java.math.BigDecimal, DateTime and DateTime? to java.util.Date, and ICollection properties to initialized java.util.List properties.",
    "Mapper interface and document names were formed from the source repository entity plus query method name because the source uses repository classes rather than mapper interfaces.",
    "Every table reference, including joined tables, was qualified with {{schema}}; no database objects are created, altered, or dropped."
  ]
}
```