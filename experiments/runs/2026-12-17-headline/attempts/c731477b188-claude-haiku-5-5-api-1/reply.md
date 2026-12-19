FILE: Album.java | JavaEntity
```java
package Shop;

public class Album {
    private int Id;
    private String Title;
    private int ArtistId;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public int getArtistId() { return ArtistId; }
    public void setArtistId(int ArtistId) { this.ArtistId = ArtistId; }
}
```

FILE: Artist.java | JavaEntity
```java
package Shop;

public class Artist {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getCompany() { return Company; }
    public void setCompany(String Company) { this.Company = Company; }
    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }
    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }
    public String getState() { return State; }
    public void setState(String State) { this.State = State; }
    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }
    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }
    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public Integer getSupportRepId() { return SupportRepId; }
    public void setSupportRepId(Integer SupportRepId) { this.SupportRepId = SupportRepId; }
}
```

FILE: Employee.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public Integer getReportsTo() { return ReportsTo; }
    public void setReportsTo(Integer ReportsTo) { this.ReportsTo = ReportsTo; }
    public LocalDateTime getBirthDate() { return BirthDate; }
    public void setBirthDate(LocalDateTime BirthDate) { this.BirthDate = BirthDate; }
    public LocalDateTime getHireDate() { return HireDate; }
    public void setHireDate(LocalDateTime HireDate) { this.HireDate = HireDate; }
    public String getAddress() { return Address; }
    public void setAddress(String Address) { this.Address = Address; }
    public String getCity() { return City; }
    public void setCity(String City) { this.City = City; }
    public String getState() { return State; }
    public void setState(String State) { this.State = State; }
    public String getCountry() { return Country; }
    public void setCountry(String Country) { this.Country = Country; }
    public String getPostalCode() { return PostalCode; }
    public void setPostalCode(String PostalCode) { this.PostalCode = PostalCode; }
    public String getPhone() { return Phone; }
    public void setPhone(String Phone) { this.Phone = Phone; }
    public String getFax() { return Fax; }
    public void setFax(String Fax) { this.Fax = Fax; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
}
```

FILE: Genre.java | JavaEntity
```java
package Shop;

public class Genre {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Invoice.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int CustomerId) { this.CustomerId = CustomerId; }
    public LocalDateTime getInvoiceDate() { return InvoiceDate; }
    public void setInvoiceDate(LocalDateTime InvoiceDate) { this.InvoiceDate = InvoiceDate; }
    public String getBillingAddress() { return BillingAddress; }
    public void setBillingAddress(String BillingAddress) { this.BillingAddress = BillingAddress; }
    public String getBillingCity() { return BillingCity; }
    public void setBillingCity(String BillingCity) { this.BillingCity = BillingCity; }
    public String getBillingState() { return BillingState; }
    public void setBillingState(String BillingState) { this.BillingState = BillingState; }
    public String getBillingCountry() { return BillingCountry; }
    public void setBillingCountry(String BillingCountry) { this.BillingCountry = BillingCountry; }
    public String getBillingPostalCode() { return BillingPostalCode; }
    public void setBillingPostalCode(String BillingPostalCode) { this.BillingPostalCode = BillingPostalCode; }
    public BigDecimal getTotal() { return Total; }
    public void setTotal(BigDecimal Total) { this.Total = Total; }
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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public int getInvoiceId() { return InvoiceId; }
    public void setInvoiceId(int InvoiceId) { this.InvoiceId = InvoiceId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
    public int getQuantity() { return Quantity; }
    public void setQuantity(int Quantity) { this.Quantity = Quantity; }
}
```

FILE: MediaType.java | JavaEntity
```java
package Shop;

public class MediaType {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: Playlist.java | JavaEntity
```java
package Shop;

public class Playlist {
    private int Id;
    private String Name;

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: PlaylistTrack.java | JavaEntity
```java
package Shop;

public class PlaylistTrack {
    private int PlaylistId;
    private int TrackId;

    public int getPlaylistId() { return PlaylistId; }
    public void setPlaylistId(int PlaylistId) { this.PlaylistId = PlaylistId; }
    public int getTrackId() { return TrackId; }
    public void setTrackId(int TrackId) { this.TrackId = TrackId; }
}
```

FILE: Track.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Integer getAlbumId() { return AlbumId; }
    public void setAlbumId(Integer AlbumId) { this.AlbumId = AlbumId; }
    public int getMediaTypeId() { return MediaTypeId; }
    public void setMediaTypeId(int MediaTypeId) { this.MediaTypeId = MediaTypeId; }
    public Integer getGenreId() { return GenreId; }
    public void setGenreId(Integer GenreId) { this.GenreId = GenreId; }
    public String getComposer() { return Composer; }
    public void setComposer(String Composer) { this.Composer = Composer; }
    public int getMilliseconds() { return Milliseconds; }
    public void setMilliseconds(int Milliseconds) { this.Milliseconds = Milliseconds; }
    public Integer getBytes() { return Bytes; }
    public void setBytes(Integer Bytes) { this.Bytes = Bytes; }
    public BigDecimal getUnitPrice() { return UnitPrice; }
    public void setUnitPrice(BigDecimal UnitPrice) { this.UnitPrice = UnitPrice; }
}
```

FILE: AlbumGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlbumGetAll {
    List<Album> GetAll();
}
```

FILE: AlbumGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetAll">
    <select id="GetAll" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album]
    </select>
</mapper>
```

FILE: AlbumGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetById {
    List<Album> GetById(@Param("id") Integer id);
}
```

FILE: AlbumGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetById">
    <select id="GetById" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [Id] = #{id,jdbcType=INTEGER}
    </select>
</mapper>
```

FILE: AlbumGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlbumGetByArtistId {
    List<Album> GetByArtistId(@Param("id") int id);
}
```

FILE: AlbumGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlbumGetByArtistId">
    <select id="GetByArtistId" resultType="Shop.Album">
        SELECT [Id], [Title], [ArtistId] FROM [{{schema}}].[Album] WHERE [ArtistId] = #{id}
    </select>
</mapper>
```

FILE: ArtistGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface ArtistGetAll {
    List<Artist> GetAll();
}
```

FILE: ArtistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetAll">
    <select id="GetAll" resultType="Shop.Artist">
        SELECT [Id], [Name] FROM [{{schema}}].[Artist]
    </select>
</mapper>
```

FILE: ArtistGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ArtistGetById {
    List<Artist> GetById(@Param("id") int id);
}
```

FILE: ArtistGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ArtistGetById">
    <select id="GetById" resultType="Shop.Artist">
        SELECT [Id], [Name] FROM [{{schema}}].[Artist] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: CustomerGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface CustomerGetAll {
    List<Customer> GetAll();
}
```

FILE: CustomerGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetAll">
    <select id="GetAll" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer]
    </select>
</mapper>
```

FILE: CustomerGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetById {
    List<Customer> GetById(@Param("id") int id);
}
```

FILE: CustomerGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetById">
    <select id="GetById" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: CustomerGetBySupportRepId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface CustomerGetBySupportRepId {
    List<Customer> GetBySupportRepId(@Param("id") int id);
}
```

FILE: CustomerGetBySupportRepId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CustomerGetBySupportRepId">
    <select id="GetBySupportRepId" resultType="Shop.Customer">
        SELECT [Id], [FirstName], [LastName], [Company], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email], [SupportRepId] FROM [{{schema}}].[Customer] WHERE [SupportRepId] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface EmployeeGetAll {
    List<Employee> GetAll();
}
```

FILE: EmployeeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetAll">
    <select id="GetAll" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee]
    </select>
</mapper>
```

FILE: EmployeeGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetById {
    List<Employee> GetById(@Param("id") int id);
}
```

FILE: EmployeeGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetById">
    <select id="GetById" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetReportsTo.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetReportsTo {
    List<Employee> GetReportsTo(@Param("id") int id);
}
```

FILE: EmployeeGetReportsTo.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetReportsTo">
    <select id="GetReportsTo" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: EmployeeGetDirectReports.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface EmployeeGetDirectReports {
    List<Employee> GetDirectReports(@Param("id") int id);
}
```

FILE: EmployeeGetDirectReports.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.EmployeeGetDirectReports">
    <select id="GetDirectReports" resultType="Shop.Employee">
        SELECT [Id], [LastName], [FirstName], [Title], [ReportsTo], [BirthDate], [HireDate], [Address], [City], [State], [Country], [PostalCode], [Phone], [Fax], [Email] FROM [{{schema}}].[Employee] WHERE [ReportsTo] = #{id}
    </select>
</mapper>
```

FILE: GenreGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GenreGetAll {
    List<Genre> GetAll();
}
```

FILE: GenreGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetAll">
    <select id="GetAll" resultType="Shop.Genre">
        SELECT [Id], [Name] FROM [{{schema}}].[Genre]
    </select>
</mapper>
```

FILE: GenreGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GenreGetById {
    List<Genre> GetById(@Param("id") int id);
}
```

FILE: GenreGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GenreGetById">
    <select id="GetById" resultType="Shop.Genre">
        SELECT [Id], [Name] FROM [{{schema}}].[Genre] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceGetAll {
    List<Invoice> GetAll();
}
```

FILE: InvoiceGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetAll">
    <select id="GetAll" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice]
    </select>
</mapper>
```

FILE: InvoiceGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetById {
    List<Invoice> GetById(@Param("id") int id);
}
```

FILE: InvoiceGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetById">
    <select id="GetById" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceGetByEmployeeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByEmployeeId {
    List<Invoice> GetByEmployeeId(@Param("id") int id);
}
```

FILE: InvoiceGetByEmployeeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByEmployeeId">
    <select id="GetByEmployeeId" resultType="Shop.Invoice">
        SELECT i.[Id], i.[CustomerId], i.[InvoiceDate], i.[BillingAddress], i.[BillingCity], i.[BillingState], i.[BillingCountry], i.[BillingPostalCode], i.[Total] FROM [{{schema}}].[Invoice] AS i WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Customer] AS c WHERE c.[Id] = i.[CustomerId] AND c.[SupportRepId] = 5)
    </select>
</mapper>
```

FILE: InvoiceGetByCustomerId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceGetByCustomerId {
    List<Invoice> GetByCustomerId(@Param("id") int id);
}
```

FILE: InvoiceGetByCustomerId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceGetByCustomerId">
    <select id="GetByCustomerId" resultType="Shop.Invoice">
        SELECT [Id], [CustomerId], [InvoiceDate], [BillingAddress], [BillingCity], [BillingState], [BillingCountry], [BillingPostalCode], [Total] FROM [{{schema}}].[Invoice] WHERE [CustomerId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface InvoiceLineGetAll {
    List<InvoiceLine> GetAll();
}
```

FILE: InvoiceLineGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetAll">
    <select id="GetAll" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine]
    </select>
</mapper>
```

FILE: InvoiceLineGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetById {
    List<InvoiceLine> GetById(@Param("id") int id);
}
```

FILE: InvoiceLineGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetById">
    <select id="GetById" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByInvoiceId {
    List<InvoiceLine> GetByInvoiceId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [InvoiceId] = #{id}
    </select>
</mapper>
```

FILE: InvoiceLineGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface InvoiceLineGetByTrackId {
    List<InvoiceLine> GetByTrackId(@Param("id") int id);
}
```

FILE: InvoiceLineGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.InvoiceLineGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.InvoiceLine">
        SELECT [Id], [InvoiceId], [TrackId], [UnitPrice], [Quantity] FROM [{{schema}}].[InvoiceLine] WHERE [TrackId] = #{id}
    </select>
</mapper>
```

FILE: MediaTypeGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface MediaTypeGetAll {
    List<MediaType> GetAll();
}
```

FILE: MediaTypeGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetAll">
    <select id="GetAll" resultType="Shop.MediaType">
        SELECT [Id], [Name] FROM [{{schema}}].[MediaType]
    </select>
</mapper>
```

FILE: MediaTypeGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MediaTypeGetById {
    List<MediaType> GetById(@Param("id") int id);
}
```

FILE: MediaTypeGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.MediaTypeGetById">
    <select id="GetById" resultType="Shop.MediaType">
        SELECT [Id], [Name] FROM [{{schema}}].[MediaType] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface PlaylistGetAll {
    List<Playlist> GetAll();
}
```

FILE: PlaylistGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetAll">
    <select id="GetAll" resultType="Shop.Playlist">
        SELECT [Id], [Name] FROM [{{schema}}].[Playlist]
    </select>
</mapper>
```

FILE: PlaylistGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetById {
    List<Playlist> GetById(@Param("id") int id);
}
```

FILE: PlaylistGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetById">
    <select id="GetById" resultType="Shop.Playlist">
        SELECT [Id], [Name] FROM [{{schema}}].[Playlist] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: PlaylistGetByTrackId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface PlaylistGetByTrackId {
    List<Playlist> GetByTrackId(@Param("id") int id);
}
```

FILE: PlaylistGetByTrackId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.PlaylistGetByTrackId">
    <select id="GetByTrackId" resultType="Shop.Playlist">
        SELECT p.[Id], p.[Name] FROM [{{schema}}].[Playlist] AS p WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS pt WHERE pt.[PlaylistId] = p.[Id] AND pt.[TrackId] = #{id})
    </select>
</mapper>
```

FILE: TrackGetAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface TrackGetAll {
    List<Track> GetAll();
}
```

FILE: TrackGetAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetAll">
    <select id="GetAll" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track]
    </select>
</mapper>
```

FILE: TrackGetById.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetById {
    List<Track> GetById(@Param("id") int id);
}
```

FILE: TrackGetById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetById">
    <select id="GetById" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [Id] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByAlbumId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByAlbumId {
    List<Track> GetByAlbumId(@Param("id") int id);
}
```

FILE: TrackGetByAlbumId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByAlbumId">
    <select id="GetByAlbumId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [AlbumId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByGenreId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByGenreId {
    List<Track> GetByGenreId(@Param("id") int id);
}
```

FILE: TrackGetByGenreId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByGenreId">
    <select id="GetByGenreId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [GenreId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByMediaTypeId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByMediaTypeId {
    List<Track> GetByMediaTypeId(@Param("id") int id);
}
```

FILE: TrackGetByMediaTypeId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByMediaTypeId">
    <select id="GetByMediaTypeId" resultType="Shop.Track">
        SELECT [Id], [Name], [AlbumId], [MediaTypeId], [GenreId], [Composer], [Milliseconds], [Bytes], [UnitPrice] FROM [{{schema}}].[Track] WHERE [MediaTypeId] = #{id}
    </select>
</mapper>
```

FILE: TrackGetByPlaylistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByPlaylistId {
    List<Track> GetByPlaylistId(@Param("id") int id);
}
```

FILE: TrackGetByPlaylistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByPlaylistId">
    <select id="GetByPlaylistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[PlaylistTrack] AS p WHERE p.[TrackId] = t.[Id] AND p.[PlaylistId] = #{id})
    </select>
</mapper>
```

FILE: TrackGetByArtistId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByArtistId {
    List<Track> GetByArtistId(@Param("id") int id);
}
```

FILE: TrackGetByArtistId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByArtistId">
    <select id="GetByArtistId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[Album] AS a WHERE a.[Id] = t.[AlbumId] AND a.[ArtistId] = 5)
    </select>
</mapper>
```

FILE: TrackGetByInvoiceId.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface TrackGetByInvoiceId {
    List<Track> GetByInvoiceId(@Param("id") int id);
}
```

FILE: TrackGetByInvoiceId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.TrackGetByInvoiceId">
    <select id="GetByInvoiceId" resultType="Shop.Track">
        SELECT t.[Id], t.[Name], t.[AlbumId], t.[MediaTypeId], t.[GenreId], t.[Composer], t.[Milliseconds], t.[Bytes], t.[UnitPrice] FROM [{{schema}}].[Track] AS t WHERE EXISTS (SELECT 1 FROM [{{schema}}].[InvoiceLine] AS il WHERE il.[TrackId] = t.[Id] AND il.[InvoiceId] = #{id})
    </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every read method of every repository is one query: one mapper interface, one XML mapper document, one select id equal to the source method name, namespace equal to the interface's full name (Shop.<Interface>). Each interface and XML file is named after its interface.",
    "Every method returns List<TRow>, as the role requires. The FindAsync-based methods (GetById, GetReportsTo) become a WHERE on the key and return a list of zero or one row, the same rows FindAsync yields.",
    "Domain classes carry the scalar columns of their table only. Navigation properties and collections (for example Album.Artist, Artist.Albums, Track.InvoiceLines) are omitted because no query loads them; the constructors that create empty HashSets are omitted for the same reason.",
    "The Convert and ConvertAsync methods are omitted: they build ApiModel types that are not part of the input.",
    "Domain class field names keep the C# property names (Id, ArtistId, ...); getters and setters follow as getId, setId. MyBatis matches the column names to the properties case-insensitively, so the mapping holds.",
    "Types: int for NOT NULL INT columns, Integer for nullable INT columns, String for NVARCHAR, java.time.LocalDateTime for DATETIME, java.math.BigDecimal for NUMERIC(10,2).",
    "Column lists are the table's columns in script order; SQL is T-SQL with bracketed identifiers and the placeholder {{schema}} in every table reference.",
    "AlbumGetById takes a nullable id, as the source does (int? id). A null value gives no row, as WHERE [Id] = NULL does; the parameter is declared with jdbcType=INTEGER so that a null binds on SQL Server.",
    "InvoiceGetByEmployeeId and TrackGetByArtistId keep the literal 5 of the excerpt's rewritten code and ignore their id parameter, as the source does. The parameter is still declared in the interface so that the call shape matches the source; MyBatis accepts an unused parameter.",
    "The rewritten queries use EXISTS. They return the same rows as the excerpt's rewritten EF expressions: each row of the outer table appears once, because the correlated subquery only tests existence.",
    "EmployeeGetReportsTo is the excerpt's FindAsync(id) on Employees, so it has the same SQL as EmployeeGetById.",
    "PlaylistGetByTrackId and TrackGetByPlaylistId correlate through PlaylistTrack by its foreign keys (PlaylistId to Playlist.Id, TrackId to Track.Id), as the EF navigations do.",
    "The source queries have no ORDER BY, so none is emitted; the order of the rows is not defined by either side.",
    "No query is a projection, so every resultType is the domain class; no resultType=\"map\" is used.",
    "The XML documents carry the MyBatis 3 mapper DOCTYPE with its public identifier; MyBatis resolves that identifier from its own jar, so no network access is needed.",
    "Java method names keep the source names (GetAll, GetById, ...) rather than camelCase, because the source names are the query names; MyBatis binds by name and does not require camelCase.",
    "The entity and interface files use the package Shop, the package named in the task, which is the input's namespace only in the sense that the task names it; the input's namespace Chinook.Domain.Entities is not carried over."
  ]
}
```