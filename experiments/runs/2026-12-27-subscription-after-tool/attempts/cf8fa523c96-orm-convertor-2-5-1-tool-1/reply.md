FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class EmailDomain {

    private Integer EmailDomainId;

    private String Name;

    private byte[] NameHash;

    private LocalDateTime CreateDate;

    private List<User> Users = new ArrayList<>();

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        this.EmailDomainId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public byte[] getNameHash() {
        return NameHash;
    }

    public void setNameHash(byte[] value) {
        this.NameHash = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public List<User> getUsers() {
        return Users;
    }

    public void setUsers(List<User> value) {
        this.Users = value;
    }
}
```

FILE: EmailDomain.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.EmailDomainMapper">
    <resultMap id="EmailDomain" type="Cofoundry.Domain.Data.EmailDomain" autoMapping="false">
        <id column="EmailDomainId" property="EmailDomainId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="NameHash" property="NameHash" jdbcType="BINARY" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {

    private Integer ImageAssetId;

    private Integer ImageAssetGroupId;

    private int Ordering;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private ImageAsset ImageAsset;

    private ImageAssetGroup ImageAssetGroup;

    private User Creator;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        this.ImageAssetId = value;
    }

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        this.ImageAssetGroupId = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        this.Ordering = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        this.ImageAsset = value;
    }

    public ImageAssetGroup getImageAssetGroup() {
        return ImageAssetGroup;
    }

    public void setImageAssetGroup(ImageAssetGroup value) {
        this.ImageAssetGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: ImageAssetGroupItem.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ImageAssetGroupItemMapper">
    <resultMap id="ImageAssetGroupItem" type="Cofoundry.Domain.Data.ImageAssetGroupItem" autoMapping="false">
        <id column="ImageAssetId" property="ImageAssetId" jdbcType="INTEGER" />
        <id column="ImageAssetGroupId" property="ImageAssetGroupId" jdbcType="INTEGER" />
        <result column="Ordering" property="Ordering" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class ImageAssetGroup {

    private Integer ImageAssetGroupId;

    private String GroupName;

    private Integer ParentImageAssetGroupId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private ImageAssetGroup ParentImageAssetGroup;

    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    private User Creator;

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        this.ImageAssetGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        this.GroupName = value;
    }

    public Integer getParentImageAssetGroupId() {
        return ParentImageAssetGroupId;
    }

    public void setParentImageAssetGroupId(Integer value) {
        this.ParentImageAssetGroupId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public ImageAssetGroup getParentImageAssetGroup() {
        return ParentImageAssetGroup;
    }

    public void setParentImageAssetGroup(ImageAssetGroup value) {
        this.ParentImageAssetGroup = value;
    }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() {
        return ImageAssetGroupItems;
    }

    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) {
        this.ImageAssetGroupItems = value;
    }

    public List<ImageAssetGroup> getChildImageAssetGroups() {
        return ChildImageAssetGroups;
    }

    public void setChildImageAssetGroups(List<ImageAssetGroup> value) {
        this.ChildImageAssetGroups = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: ImageAssetGroup.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ImageAssetGroupMapper">
    <resultMap id="ImageAssetGroup" type="Cofoundry.Domain.Data.ImageAssetGroup" autoMapping="false">
        <id column="ImageAssetGroupId" property="ImageAssetGroupId" jdbcType="INTEGER" />
        <result column="GroupName" property="GroupName" jdbcType="NVARCHAR" />
        <result column="ParentImageAssetGroupId" property="ParentImageAssetGroupId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class ImageAsset {

    private Integer ImageAssetId;

    private String FileName;

    private String FileNameOnDisk;

    private String Title;

    private String FileExtension;

    private String VerificationToken;

    private Integer DefaultAnchorLocation;

    private int WidthInPixels;

    private int HeightInPixels;

    private long FileSizeInBytes;

    private LocalDateTime FileUpdateDate;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private LocalDateTime UpdateDate;

    private int UpdaterId;

    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    private User Creator;

    private User Updater;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        this.ImageAssetId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public String getFileNameOnDisk() {
        return FileNameOnDisk;
    }

    public void setFileNameOnDisk(String value) {
        this.FileNameOnDisk = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public String getFileExtension() {
        return FileExtension;
    }

    public void setFileExtension(String value) {
        this.FileExtension = value;
    }

    public String getVerificationToken() {
        return VerificationToken;
    }

    public void setVerificationToken(String value) {
        this.VerificationToken = value;
    }

    public Integer getDefaultAnchorLocation() {
        return DefaultAnchorLocation;
    }

    public void setDefaultAnchorLocation(Integer value) {
        this.DefaultAnchorLocation = value;
    }

    public int getWidthInPixels() {
        return WidthInPixels;
    }

    public void setWidthInPixels(int value) {
        this.WidthInPixels = value;
    }

    public int getHeightInPixels() {
        return HeightInPixels;
    }

    public void setHeightInPixels(int value) {
        this.HeightInPixels = value;
    }

    public long getFileSizeInBytes() {
        return FileSizeInBytes;
    }

    public void setFileSizeInBytes(long value) {
        this.FileSizeInBytes = value;
    }

    public LocalDateTime getFileUpdateDate() {
        return FileUpdateDate;
    }

    public void setFileUpdateDate(LocalDateTime value) {
        this.FileUpdateDate = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public int getUpdaterId() {
        return UpdaterId;
    }

    public void setUpdaterId(int value) {
        this.UpdaterId = value;
    }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() {
        return ImageAssetGroupItems;
    }

    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) {
        this.ImageAssetGroupItems = value;
    }

    public List<ImageAssetTag> getImageAssetTags() {
        return ImageAssetTags;
    }

    public void setImageAssetTags(List<ImageAssetTag> value) {
        this.ImageAssetTags = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }

    public User getUpdater() {
        return Updater;
    }

    public void setUpdater(User value) {
        this.Updater = value;
    }
}
```

FILE: ImageAsset.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ImageAssetMapper">
    <resultMap id="ImageAsset" type="Cofoundry.Domain.Data.ImageAsset" autoMapping="false">
        <id column="ImageAssetId" property="ImageAssetId" jdbcType="INTEGER" />
        <result column="FileName" property="FileName" jdbcType="NVARCHAR" />
        <result column="FileNameOnDisk" property="FileNameOnDisk" jdbcType="VARCHAR" />
        <result column="Title" property="Title" jdbcType="NVARCHAR" />
        <result column="FileExtension" property="FileExtension" jdbcType="NVARCHAR" />
        <result column="VerificationToken" property="VerificationToken" jdbcType="CHAR" />
        <result column="ImageCropAnchorLocationId" property="DefaultAnchorLocation" jdbcType="INTEGER" />
        <result column="WidthInPixels" property="WidthInPixels" jdbcType="INTEGER" />
        <result column="HeightInPixels" property="HeightInPixels" jdbcType="INTEGER" />
        <result column="FileSizeInBytes" property="FileSizeInBytes" jdbcType="BIGINT" />
        <result column="FileUpdateDate" property="FileUpdateDate" jdbcType="TIMESTAMP" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
        <result column="UpdateDate" property="UpdateDate" jdbcType="TIMESTAMP" />
        <result column="UpdaterId" property="UpdaterId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class ImageAssetTag {

    private Integer ImageAssetId;

    private Integer TagId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private ImageAsset ImageAsset;

    private Tag Tag;

    private User Creator;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        this.ImageAssetId = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        this.TagId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        this.ImageAsset = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        this.Tag = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: ImageAssetTag.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ImageAssetTagMapper">
    <resultMap id="ImageAssetTag" type="Cofoundry.Domain.Data.ImageAssetTag" autoMapping="false">
        <id column="ImageAssetId" property="ImageAssetId" jdbcType="INTEGER" />
        <id column="TagId" property="TagId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageTemplate {

    private Integer PageTemplateId;

    private String FileName;

    private String Name;

    private String FullPath;

    private String CustomEntityDefinitionCode;

    private String CustomEntityModelType;

    private int PageTypeId;

    private String Description;

    private boolean IsArchived;

    private LocalDateTime CreateDate;

    private LocalDateTime UpdateDate;

    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    private List<PageVersion> PageVersions = new ArrayList<>();

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        this.PageTemplateId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getFullPath() {
        return FullPath;
    }

    public void setFullPath(String value) {
        this.FullPath = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        this.CustomEntityDefinitionCode = value;
    }

    public String getCustomEntityModelType() {
        return CustomEntityModelType;
    }

    public void setCustomEntityModelType(String value) {
        this.CustomEntityModelType = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        this.PageTypeId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        this.IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public List<PageTemplateRegion> getPageTemplateRegions() {
        return PageTemplateRegions;
    }

    public void setPageTemplateRegions(List<PageTemplateRegion> value) {
        this.PageTemplateRegions = value;
    }

    public List<PageVersion> getPageVersions() {
        return PageVersions;
    }

    public void setPageVersions(List<PageVersion> value) {
        this.PageVersions = value;
    }
}
```

FILE: PageTemplate.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageTemplateMapper">
    <resultMap id="PageTemplate" type="Cofoundry.Domain.Data.PageTemplate" autoMapping="false">
        <id column="PageTemplateId" property="PageTemplateId" jdbcType="INTEGER" />
        <result column="FileName" property="FileName" jdbcType="NVARCHAR" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="FullPath" property="FullPath" jdbcType="NVARCHAR" />
        <result column="CustomEntityDefinitionCode" property="CustomEntityDefinitionCode" jdbcType="CHAR" />
        <result column="CustomEntityModelType" property="CustomEntityModelType" jdbcType="NVARCHAR" />
        <result column="PageTypeId" property="PageTypeId" jdbcType="INTEGER" />
        <result column="Description" property="Description" jdbcType="NVARCHAR" />
        <result column="IsArchived" property="IsArchived" jdbcType="BOOLEAN" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="UpdateDate" property="UpdateDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageTemplateRegion {

    private Integer PageTemplateRegionId;

    private String Name;

    private int PageTemplateId;

    private boolean IsCustomEntityRegion;

    private LocalDateTime CreateDate;

    private LocalDateTime UpdateDate;

    private PageTemplate PageTemplate;

    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer value) {
        this.PageTemplateRegionId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public int getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(int value) {
        this.PageTemplateId = value;
    }

    public boolean isIsCustomEntityRegion() {
        return IsCustomEntityRegion;
    }

    public void setIsCustomEntityRegion(boolean value) {
        this.IsCustomEntityRegion = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        this.PageTemplate = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        this.PageVersionBlocks = value;
    }
}
```

FILE: PageTemplateRegion.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageTemplateRegionMapper">
    <resultMap id="PageTemplateRegion" type="Cofoundry.Domain.Data.PageTemplateRegion" autoMapping="false">
        <id column="PageTemplateRegionId" property="PageTemplateRegionId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="PageTemplateId" property="PageTemplateId" jdbcType="INTEGER" />
        <result column="IsCustomEntityRegion" property="IsCustomEntityRegion" jdbcType="BOOLEAN" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="UpdateDate" property="UpdateDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class Locale {

    private Integer LocaleId;

    private String IETFLanguageTag;

    private String LocaleName;

    private Integer ParentLocaleId;

    private boolean IsActive;

    private Locale ParentLocale;

    private List<Locale> ChildLocales = new ArrayList<>();

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        this.LocaleId = value;
    }

    public String getIETFLanguageTag() {
        return IETFLanguageTag;
    }

    public void setIETFLanguageTag(String value) {
        this.IETFLanguageTag = value;
    }

    public String getLocaleName() {
        return LocaleName;
    }

    public void setLocaleName(String value) {
        this.LocaleName = value;
    }

    public Integer getParentLocaleId() {
        return ParentLocaleId;
    }

    public void setParentLocaleId(Integer value) {
        this.ParentLocaleId = value;
    }

    public boolean isIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        this.IsActive = value;
    }

    public Locale getParentLocale() {
        return ParentLocale;
    }

    public void setParentLocale(Locale value) {
        this.ParentLocale = value;
    }

    public List<Locale> getChildLocales() {
        return ChildLocales;
    }

    public void setChildLocales(List<Locale> value) {
        this.ChildLocales = value;
    }
}
```

FILE: Locale.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.LocaleMapper">
    <resultMap id="Locale" type="Cofoundry.Domain.Data.Locale" autoMapping="false">
        <id column="LocaleId" property="LocaleId" jdbcType="INTEGER" />
        <result column="IETFLanguageTag" property="IETFLanguageTag" jdbcType="NVARCHAR" />
        <result column="LocaleName" property="LocaleName" jdbcType="NVARCHAR" />
        <result column="ParentLocaleId" property="ParentLocaleId" jdbcType="INTEGER" />
        <result column="IsActive" property="IsActive" jdbcType="BOOLEAN" />
    </resultMap>
</mapper>
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class Page {

    private Integer PageId;

    private String UrlPath;

    private String CustomEntityDefinitionCode;

    private String PublishStatusCode;

    private int PageDirectoryId;

    private Integer LocaleId;

    private int PageTypeId;

    private LocalDateTime PublishDate;

    private LocalDateTime LastPublishDate;

    private int AccessRuleViolationActionId;

    private String UserAreaCodeForSignInRedirect;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private PageDirectory PageDirectory;

    private Locale Locale;

    private UserArea UserAreaForSignInRedirect;

    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    private List<PageTag> PageTags = new ArrayList<>();

    private List<PageVersion> PageVersions = new ArrayList<>();

    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    private List<PageAccessRule> AccessRules = new ArrayList<>();

    private User Creator;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        this.UrlPath = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        this.CustomEntityDefinitionCode = value;
    }

    public String getPublishStatusCode() {
        return PublishStatusCode;
    }

    public void setPublishStatusCode(String value) {
        this.PublishStatusCode = value;
    }

    public int getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(int value) {
        this.PageDirectoryId = value;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        this.LocaleId = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        this.PageTypeId = value;
    }

    public LocalDateTime getPublishDate() {
        return PublishDate;
    }

    public void setPublishDate(LocalDateTime value) {
        this.PublishDate = value;
    }

    public LocalDateTime getLastPublishDate() {
        return LastPublishDate;
    }

    public void setLastPublishDate(LocalDateTime value) {
        this.LastPublishDate = value;
    }

    public int getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(int value) {
        this.AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        this.UserAreaCodeForSignInRedirect = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        this.Locale = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        this.UserAreaForSignInRedirect = value;
    }

    public List<PageGroupItem> getPageGroupItems() {
        return PageGroupItems;
    }

    public void setPageGroupItems(List<PageGroupItem> value) {
        this.PageGroupItems = value;
    }

    public List<PageTag> getPageTags() {
        return PageTags;
    }

    public void setPageTags(List<PageTag> value) {
        this.PageTags = value;
    }

    public List<PageVersion> getPageVersions() {
        return PageVersions;
    }

    public void setPageVersions(List<PageVersion> value) {
        this.PageVersions = value;
    }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() {
        return PagePublishStatusQueries;
    }

    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) {
        this.PagePublishStatusQueries = value;
    }

    public List<PageAccessRule> getAccessRules() {
        return AccessRules;
    }

    public void setAccessRules(List<PageAccessRule> value) {
        this.AccessRules = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: Page.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageMapper">
    <resultMap id="Page" type="Cofoundry.Domain.Data.Page" autoMapping="false">
        <id column="PageId" property="PageId" jdbcType="INTEGER" />
        <result column="UrlPath" property="UrlPath" jdbcType="NVARCHAR" />
        <result column="CustomEntityDefinitionCode" property="CustomEntityDefinitionCode" jdbcType="CHAR" />
        <result column="PublishStatusCode" property="PublishStatusCode" jdbcType="CHAR" />
        <result column="PageDirectoryId" property="PageDirectoryId" jdbcType="INTEGER" />
        <result column="LocaleId" property="LocaleId" jdbcType="INTEGER" />
        <result column="PageTypeId" property="PageTypeId" jdbcType="INTEGER" />
        <result column="PublishDate" property="PublishDate" jdbcType="TIMESTAMP" />
        <result column="LastPublishDate" property="LastPublishDate" jdbcType="TIMESTAMP" />
        <result column="AccessRuleViolationActionId" property="AccessRuleViolationActionId" jdbcType="INTEGER" />
        <result column="UserAreaCodeForSignInRedirect" property="UserAreaCodeForSignInRedirect" jdbcType="CHAR" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageAccessRule {

    private Integer PageAccessRuleId;

    private String UserAreaCode;

    private int PageId;

    private Integer RoleId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private Page Page;

    private UserArea UserArea;

    private Role Role;

    private User Creator;

    public Integer getPageAccessRuleId() {
        return PageAccessRuleId;
    }

    public void setPageAccessRuleId(Integer value) {
        this.PageAccessRuleId = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public int getPageId() {
        return PageId;
    }

    public void setPageId(int value) {
        this.PageId = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageAccessRule.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageAccessRuleMapper">
    <resultMap id="PageAccessRule" type="Cofoundry.Domain.Data.PageAccessRule" autoMapping="false">
        <id column="PageAccessRuleId" property="PageAccessRuleId" jdbcType="INTEGER" />
        <result column="UserAreaCode" property="UserAreaCode" jdbcType="CHAR" />
        <result column="PageId" property="PageId" jdbcType="INTEGER" />
        <result column="RoleId" property="RoleId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageDirectory {

    private Integer PageDirectoryId;

    private String Name;

    private String UrlPath;

    private Integer ParentPageDirectoryId;

    private int AccessRuleViolationActionId;

    private String UserAreaCodeForSignInRedirect;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private PageDirectory ParentPageDirectory;

    private UserArea UserAreaForSignInRedirect;

    private List<Page> Pages = new ArrayList<>();

    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();

    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    private PageDirectoryPath PageDirectoryPath;

    private User Creator;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        this.PageDirectoryId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        this.UrlPath = value;
    }

    public Integer getParentPageDirectoryId() {
        return ParentPageDirectoryId;
    }

    public void setParentPageDirectoryId(Integer value) {
        this.ParentPageDirectoryId = value;
    }

    public int getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(int value) {
        this.AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        this.UserAreaCodeForSignInRedirect = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getParentPageDirectory() {
        return ParentPageDirectory;
    }

    public void setParentPageDirectory(PageDirectory value) {
        this.ParentPageDirectory = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        this.UserAreaForSignInRedirect = value;
    }

    public List<Page> getPages() {
        return Pages;
    }

    public void setPages(List<Page> value) {
        this.Pages = value;
    }

    public List<PageDirectory> getChildPageDirectories() {
        return ChildPageDirectories;
    }

    public void setChildPageDirectories(List<PageDirectory> value) {
        this.ChildPageDirectories = value;
    }

    public List<PageDirectoryLocale> getPageDirectoryLocales() {
        return PageDirectoryLocales;
    }

    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) {
        this.PageDirectoryLocales = value;
    }

    public List<PageDirectoryAccessRule> getAccessRules() {
        return AccessRules;
    }

    public void setAccessRules(List<PageDirectoryAccessRule> value) {
        this.AccessRules = value;
    }

    public List<PageDirectoryClosure> getAncestorPageDirectories() {
        return AncestorPageDirectories;
    }

    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) {
        this.AncestorPageDirectories = value;
    }

    public List<PageDirectoryClosure> getDescendantPageDirectories() {
        return DescendantPageDirectories;
    }

    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) {
        this.DescendantPageDirectories = value;
    }

    public PageDirectoryPath getPageDirectoryPath() {
        return PageDirectoryPath;
    }

    public void setPageDirectoryPath(PageDirectoryPath value) {
        this.PageDirectoryPath = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageDirectory.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageDirectoryMapper">
    <resultMap id="PageDirectory" type="Cofoundry.Domain.Data.PageDirectory" autoMapping="false">
        <id column="PageDirectoryId" property="PageDirectoryId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="UrlPath" property="UrlPath" jdbcType="NVARCHAR" />
        <result column="ParentPageDirectoryId" property="ParentPageDirectoryId" jdbcType="INTEGER" />
        <result column="AccessRuleViolationActionId" property="AccessRuleViolationActionId" jdbcType="INTEGER" />
        <result column="UserAreaCodeForSignInRedirect" property="UserAreaCodeForSignInRedirect" jdbcType="CHAR" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageDirectoryPath {

    private Integer PageDirectoryId;

    private String FullUrlPath;

    private int Depth;

    private PageDirectory PageDirectory;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        this.PageDirectoryId = value;
    }

    public String getFullUrlPath() {
        return FullUrlPath;
    }

    public void setFullUrlPath(String value) {
        this.FullUrlPath = value;
    }

    public int getDepth() {
        return Depth;
    }

    public void setDepth(int value) {
        this.Depth = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }
}
```

FILE: PageDirectoryPath.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageDirectoryPathMapper">
    <resultMap id="PageDirectoryPath" type="Cofoundry.Domain.Data.PageDirectoryPath" autoMapping="false">
        <id column="PageDirectoryId" property="PageDirectoryId" jdbcType="INTEGER" />
        <result column="FullUrlPath" property="FullUrlPath" jdbcType="NVARCHAR" />
        <result column="Depth" property="Depth" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PageDirectoryClosure {

    private Integer AncestorPageDirectoryId;

    private Integer DescendantPageDirectoryId;

    private int Distance;

    private PageDirectory AncestorPageDirectory;

    private PageDirectory DescendantPageDirectory;

    public Integer getAncestorPageDirectoryId() {
        return AncestorPageDirectoryId;
    }

    public void setAncestorPageDirectoryId(Integer value) {
        this.AncestorPageDirectoryId = value;
    }

    public Integer getDescendantPageDirectoryId() {
        return DescendantPageDirectoryId;
    }

    public void setDescendantPageDirectoryId(Integer value) {
        this.DescendantPageDirectoryId = value;
    }

    public int getDistance() {
        return Distance;
    }

    public void setDistance(int value) {
        this.Distance = value;
    }

    public PageDirectory getAncestorPageDirectory() {
        return AncestorPageDirectory;
    }

    public void setAncestorPageDirectory(PageDirectory value) {
        this.AncestorPageDirectory = value;
    }

    public PageDirectory getDescendantPageDirectory() {
        return DescendantPageDirectory;
    }

    public void setDescendantPageDirectory(PageDirectory value) {
        this.DescendantPageDirectory = value;
    }
}
```

FILE: PageDirectoryClosure.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageDirectoryClosureMapper">
    <resultMap id="PageDirectoryClosure" type="Cofoundry.Domain.Data.PageDirectoryClosure" autoMapping="false">
        <id column="AncestorPageDirectoryId" property="AncestorPageDirectoryId" jdbcType="INTEGER" />
        <id column="DescendantPageDirectoryId" property="DescendantPageDirectoryId" jdbcType="INTEGER" />
        <result column="Distance" property="Distance" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {

    private Integer PageDirectoryAccessRuleId;

    private String UserAreaCode;

    private int PageDirectoryId;

    private Integer RoleId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private PageDirectory PageDirectory;

    private UserArea UserArea;

    private Role Role;

    private User Creator;

    public Integer getPageDirectoryAccessRuleId() {
        return PageDirectoryAccessRuleId;
    }

    public void setPageDirectoryAccessRuleId(Integer value) {
        this.PageDirectoryAccessRuleId = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public int getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(int value) {
        this.PageDirectoryId = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageDirectoryAccessRule.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageDirectoryAccessRuleMapper">
    <resultMap id="PageDirectoryAccessRule" type="Cofoundry.Domain.Data.PageDirectoryAccessRule" autoMapping="false">
        <id column="PageDirectoryAccessRuleId" property="PageDirectoryAccessRuleId" jdbcType="INTEGER" />
        <result column="UserAreaCode" property="UserAreaCode" jdbcType="CHAR" />
        <result column="PageDirectoryId" property="PageDirectoryId" jdbcType="INTEGER" />
        <result column="RoleId" property="RoleId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageDirectoryLocale {

    private Integer PageDirectoryLocaleId;

    private String UrlPath;

    private int PageDirectoryId;

    private int LocaleId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private PageDirectory PageDirectory;

    private Locale Locale;

    private User Creator;

    public Integer getPageDirectoryLocaleId() {
        return PageDirectoryLocaleId;
    }

    public void setPageDirectoryLocaleId(Integer value) {
        this.PageDirectoryLocaleId = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        this.UrlPath = value;
    }

    public int getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(int value) {
        this.PageDirectoryId = value;
    }

    public int getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(int value) {
        this.LocaleId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        this.PageDirectory = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        this.Locale = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageDirectoryLocale.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageDirectoryLocaleMapper">
    <resultMap id="PageDirectoryLocale" type="Cofoundry.Domain.Data.PageDirectoryLocale" autoMapping="false">
        <id column="PageDirectoryLocaleId" property="PageDirectoryLocaleId" jdbcType="INTEGER" />
        <result column="UrlPath" property="UrlPath" jdbcType="NVARCHAR" />
        <result column="PageDirectoryId" property="PageDirectoryId" jdbcType="INTEGER" />
        <result column="LocaleId" property="LocaleId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {

    private Integer PageBlockTypeTemplateId;

    private String Name;

    private String FileName;

    private int PageBlockTypeId;

    private String Description;

    private LocalDateTime CreateDate;

    private PageBlockType PageBlockType;

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        this.PageBlockTypeTemplateId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public int getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(int value) {
        this.PageBlockTypeId = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        this.PageBlockType = value;
    }
}
```

FILE: PageBlockTypeTemplate.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageBlockTypeTemplateMapper">
    <resultMap id="PageBlockTypeTemplate" type="Cofoundry.Domain.Data.PageBlockTypeTemplate" autoMapping="false">
        <id column="PageBlockTypeTemplateId" property="PageBlockTypeTemplateId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="FileName" property="FileName" jdbcType="NVARCHAR" />
        <result column="PageBlockTypeId" property="PageBlockTypeId" jdbcType="INTEGER" />
        <result column="Description" property="Description" jdbcType="NVARCHAR" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageBlockType {

    private Integer PageBlockTypeId;

    private String Name;

    private String FileName;

    private String Description;

    private boolean IsArchived;

    private LocalDateTime CreateDate;

    private LocalDateTime UpdateDate;

    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        this.PageBlockTypeId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        this.FileName = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        this.Description = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        this.IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public List<PageBlockTypeTemplate> getPageBlockTemplates() {
        return PageBlockTemplates;
    }

    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) {
        this.PageBlockTemplates = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        this.PageVersionBlocks = value;
    }
}
```

FILE: PageBlockType.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageBlockTypeMapper">
    <resultMap id="PageBlockType" type="Cofoundry.Domain.Data.PageBlockType" autoMapping="false">
        <id column="PageBlockTypeId" property="PageBlockTypeId" jdbcType="INTEGER" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="FileName" property="FileName" jdbcType="NVARCHAR" />
        <result column="Description" property="Description" jdbcType="NVARCHAR" />
        <result column="IsArchived" property="IsArchived" jdbcType="BOOLEAN" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="UpdateDate" property="UpdateDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageGroupItem {

    private Integer PageId;

    private Integer PageGroupId;

    private int Ordering;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private Page Page;

    private PageGroup PageGroup;

    private User Creator;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        this.PageGroupId = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        this.Ordering = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public PageGroup getPageGroup() {
        return PageGroup;
    }

    public void setPageGroup(PageGroup value) {
        this.PageGroup = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageGroupItem.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageGroupItemMapper">
    <resultMap id="PageGroupItem" type="Cofoundry.Domain.Data.PageGroupItem" autoMapping="false">
        <id column="PageId" property="PageId" jdbcType="INTEGER" />
        <id column="PageGroupId" property="PageGroupId" jdbcType="INTEGER" />
        <result column="Ordering" property="Ordering" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageGroup {

    private Integer PageGroupId;

    private String GroupName;

    private Integer ParentGroupId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private PageGroup ParentPageGroup;

    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    private User Creator;

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        this.PageGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        this.GroupName = value;
    }

    public Integer getParentGroupId() {
        return ParentGroupId;
    }

    public void setParentGroupId(Integer value) {
        this.ParentGroupId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public PageGroup getParentPageGroup() {
        return ParentPageGroup;
    }

    public void setParentPageGroup(PageGroup value) {
        this.ParentPageGroup = value;
    }

    public List<PageGroupItem> getPageGroupItems() {
        return PageGroupItems;
    }

    public void setPageGroupItems(List<PageGroupItem> value) {
        this.PageGroupItems = value;
    }

    public List<PageGroup> getChildPageGroups() {
        return ChildPageGroups;
    }

    public void setChildPageGroups(List<PageGroup> value) {
        this.ChildPageGroups = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageGroup.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageGroupMapper">
    <resultMap id="PageGroup" type="Cofoundry.Domain.Data.PageGroup" autoMapping="false">
        <id column="PageGroupId" property="PageGroupId" jdbcType="INTEGER" />
        <result column="GroupName" property="GroupName" jdbcType="NVARCHAR" />
        <result column="ParentPageGroupId" property="ParentGroupId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageTag {

    private Integer PageId;

    private Integer TagId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private Page Page;

    private Tag Tag;

    private User Creator;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        this.TagId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        this.Tag = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageTag.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageTagMapper">
    <resultMap id="PageTag" type="Cofoundry.Domain.Data.PageTag" autoMapping="false">
        <id column="PageId" property="PageId" jdbcType="INTEGER" />
        <id column="TagId" property="TagId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PageVersion {

    private Integer PageVersionId;

    private String Title;

    private String MetaDescription;

    private String OpenGraphTitle;

    private int PageId;

    private int PageTemplateId;

    private int DisplayVersion;

    private int WorkFlowStatusId;

    private boolean ExcludeFromSitemap;

    private String OpenGraphDescription;

    private Integer OpenGraphImageId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private Page Page;

    private PageTemplate PageTemplate;

    private ImageAsset OpenGraphImageAsset;

    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    private User Creator;

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        this.PageVersionId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public String getMetaDescription() {
        return MetaDescription;
    }

    public void setMetaDescription(String value) {
        this.MetaDescription = value;
    }

    public String getOpenGraphTitle() {
        return OpenGraphTitle;
    }

    public void setOpenGraphTitle(String value) {
        this.OpenGraphTitle = value;
    }

    public int getPageId() {
        return PageId;
    }

    public void setPageId(int value) {
        this.PageId = value;
    }

    public int getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(int value) {
        this.PageTemplateId = value;
    }

    public int getDisplayVersion() {
        return DisplayVersion;
    }

    public void setDisplayVersion(int value) {
        this.DisplayVersion = value;
    }

    public int getWorkFlowStatusId() {
        return WorkFlowStatusId;
    }

    public void setWorkFlowStatusId(int value) {
        this.WorkFlowStatusId = value;
    }

    public boolean isExcludeFromSitemap() {
        return ExcludeFromSitemap;
    }

    public void setExcludeFromSitemap(boolean value) {
        this.ExcludeFromSitemap = value;
    }

    public String getOpenGraphDescription() {
        return OpenGraphDescription;
    }

    public void setOpenGraphDescription(String value) {
        this.OpenGraphDescription = value;
    }

    public Integer getOpenGraphImageId() {
        return OpenGraphImageId;
    }

    public void setOpenGraphImageId(Integer value) {
        this.OpenGraphImageId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        this.PageTemplate = value;
    }

    public ImageAsset getOpenGraphImageAsset() {
        return OpenGraphImageAsset;
    }

    public void setOpenGraphImageAsset(ImageAsset value) {
        this.OpenGraphImageAsset = value;
    }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() {
        return PagePublishStatusQueries;
    }

    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) {
        this.PagePublishStatusQueries = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        this.PageVersionBlocks = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageVersion.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageVersionMapper">
    <resultMap id="PageVersion" type="Cofoundry.Domain.Data.PageVersion" autoMapping="false">
        <id column="PageVersionId" property="PageVersionId" jdbcType="INTEGER" />
        <result column="Title" property="Title" jdbcType="NVARCHAR" />
        <result column="MetaDescription" property="MetaDescription" jdbcType="NVARCHAR" />
        <result column="OpenGraphTitle" property="OpenGraphTitle" jdbcType="NVARCHAR" />
        <result column="PageId" property="PageId" jdbcType="INTEGER" />
        <result column="PageTemplateId" property="PageTemplateId" jdbcType="INTEGER" />
        <result column="DisplayVersion" property="DisplayVersion" jdbcType="INTEGER" />
        <result column="WorkFlowStatusId" property="WorkFlowStatusId" jdbcType="INTEGER" />
        <result column="ExcludeFromSitemap" property="ExcludeFromSitemap" jdbcType="BOOLEAN" />
        <result column="OpenGraphDescription" property="OpenGraphDescription" jdbcType="NVARCHAR" />
        <result column="OpenGraphImageId" property="OpenGraphImageId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class PageVersionBlock {

    private Integer PageVersionBlockId;

    private String SerializedData;

    private int PageVersionId;

    private int PageTemplateRegionId;

    private int PageBlockTypeId;

    private int Ordering;

    private Integer PageBlockTypeTemplateId;

    private LocalDateTime CreateDate;

    private int CreatorId;

    private LocalDateTime UpdateDate;

    private PageVersion PageVersion;

    private PageTemplateRegion PageTemplateRegion;

    private PageBlockType PageBlockType;

    private PageBlockTypeTemplate PageBlockTypeTemplate;

    private User Creator;

    public Integer getPageVersionBlockId() {
        return PageVersionBlockId;
    }

    public void setPageVersionBlockId(Integer value) {
        this.PageVersionBlockId = value;
    }

    public String getSerializedData() {
        return SerializedData;
    }

    public void setSerializedData(String value) {
        this.SerializedData = value;
    }

    public int getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(int value) {
        this.PageVersionId = value;
    }

    public int getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(int value) {
        this.PageTemplateRegionId = value;
    }

    public int getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(int value) {
        this.PageBlockTypeId = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        this.Ordering = value;
    }

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        this.PageBlockTypeTemplateId = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public int getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(int value) {
        this.CreatorId = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        this.UpdateDate = value;
    }

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        this.PageVersion = value;
    }

    public PageTemplateRegion getPageTemplateRegion() {
        return PageTemplateRegion;
    }

    public void setPageTemplateRegion(PageTemplateRegion value) {
        this.PageTemplateRegion = value;
    }

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        this.PageBlockType = value;
    }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() {
        return PageBlockTypeTemplate;
    }

    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) {
        this.PageBlockTypeTemplate = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: PageVersionBlock.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PageVersionBlockMapper">
    <resultMap id="PageVersionBlock" type="Cofoundry.Domain.Data.PageVersionBlock" autoMapping="false">
        <id column="PageVersionBlockId" property="PageVersionBlockId" jdbcType="INTEGER" />
        <result column="SerializedData" property="SerializedData" jdbcType="NVARCHAR" />
        <result column="PageVersionId" property="PageVersionId" jdbcType="INTEGER" />
        <result column="PageTemplateRegionId" property="PageTemplateRegionId" jdbcType="INTEGER" />
        <result column="PageBlockTypeId" property="PageBlockTypeId" jdbcType="INTEGER" />
        <result column="Ordering" property="Ordering" jdbcType="INTEGER" />
        <result column="PageBlockTypeTemplateId" property="PageBlockTypeTemplateId" jdbcType="INTEGER" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
        <result column="UpdateDate" property="UpdateDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class PagePublishStatusQuery {

    private Integer PageId;

    private Short PublishStatusQueryId;

    private int PageVersionId;

    private Page Page;

    private PageVersion PageVersion;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        this.PageId = value;
    }

    public Short getPublishStatusQueryId() {
        return PublishStatusQueryId;
    }

    public void setPublishStatusQueryId(Short value) {
        this.PublishStatusQueryId = value;
    }

    public int getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(int value) {
        this.PageVersionId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        this.Page = value;
    }

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        this.PageVersion = value;
    }
}
```

FILE: PagePublishStatusQuery.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PagePublishStatusQueryMapper">
    <resultMap id="PagePublishStatusQuery" type="Cofoundry.Domain.Data.PagePublishStatusQuery" autoMapping="false">
        <id column="PageId" property="PageId" jdbcType="INTEGER" />
        <id column="PublishStatusQueryId" property="PublishStatusQueryId" jdbcType="SMALLINT" />
        <result column="PageVersionId" property="PageVersionId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class Permission {

    private Integer PermissionId;

    private String PermissionCode;

    private String EntityDefinitionCode;

    private List<RolePermission> RolePermissions = new ArrayList<>();

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        this.PermissionId = value;
    }

    public String getPermissionCode() {
        return PermissionCode;
    }

    public void setPermissionCode(String value) {
        this.PermissionCode = value;
    }

    public String getEntityDefinitionCode() {
        return EntityDefinitionCode;
    }

    public void setEntityDefinitionCode(String value) {
        this.EntityDefinitionCode = value;
    }

    public List<RolePermission> getRolePermissions() {
        return RolePermissions;
    }

    public void setRolePermissions(List<RolePermission> value) {
        this.RolePermissions = value;
    }
}
```

FILE: Permission.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.PermissionMapper">
    <resultMap id="Permission" type="Cofoundry.Domain.Data.Permission" autoMapping="false">
        <id column="PermissionId" property="PermissionId" jdbcType="INTEGER" />
        <result column="PermissionCode" property="PermissionCode" jdbcType="CHAR" />
        <result column="EntityDefinitionCode" property="EntityDefinitionCode" jdbcType="CHAR" />
    </resultMap>
</mapper>
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class Role {

    private Integer RoleId;

    private String Title;

    private String RoleCode;

    private String UserAreaCode;

    private UserArea UserArea;

    private List<RolePermission> RolePermissions = new ArrayList<>();

    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public String getRoleCode() {
        return RoleCode;
    }

    public void setRoleCode(String value) {
        this.RoleCode = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public List<RolePermission> getRolePermissions() {
        return RolePermissions;
    }

    public void setRolePermissions(List<RolePermission> value) {
        this.RolePermissions = value;
    }

    public List<PageAccessRule> getPageAccessRules() {
        return PageAccessRules;
    }

    public void setPageAccessRules(List<PageAccessRule> value) {
        this.PageAccessRules = value;
    }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() {
        return PageDirectoryAccessRules;
    }

    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) {
        this.PageDirectoryAccessRules = value;
    }
}
```

FILE: Role.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.RoleMapper">
    <resultMap id="Role" type="Cofoundry.Domain.Data.Role" autoMapping="false">
        <id column="RoleId" property="RoleId" jdbcType="INTEGER" />
        <result column="Title" property="Title" jdbcType="NVARCHAR" />
        <result column="RoleCode" property="RoleCode" jdbcType="CHAR" />
        <result column="UserAreaCode" property="UserAreaCode" jdbcType="CHAR" />
    </resultMap>
</mapper>
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

public class RolePermission {

    private Integer RoleId;

    private Integer PermissionId;

    private Role Role;

    private Permission Permission;

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        this.RoleId = value;
    }

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        this.PermissionId = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public Permission getPermission() {
        return Permission;
    }

    public void setPermission(Permission value) {
        this.Permission = value;
    }
}
```

FILE: RolePermission.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.RolePermissionMapper">
    <resultMap id="RolePermission" type="Cofoundry.Domain.Data.RolePermission" autoMapping="false">
        <id column="RoleId" property="RoleId" jdbcType="INTEGER" />
        <id column="PermissionId" property="PermissionId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class Tag {

    private Integer TagId;

    private String TagText;

    private LocalDateTime CreateDate;

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        this.TagId = value;
    }

    public String getTagText() {
        return TagText;
    }

    public void setTagText(String value) {
        this.TagText = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }
}
```

FILE: Tag.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.TagMapper">
    <resultMap id="Tag" type="Cofoundry.Domain.Data.Tag" autoMapping="false">
        <id column="TagId" property="TagId" jdbcType="INTEGER" />
        <result column="TagText" property="TagText" jdbcType="NVARCHAR" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;

public class User {

    private Integer UserId;

    private String FirstName;

    private String LastName;

    private String DisplayName;

    private String Email;

    private String UniqueEmail;

    private String Username;

    private String UniqueUsername;

    private String UserAreaCode;

    private String SecurityStamp;

    private Integer EmailDomainId;

    private String Password;

    private Integer PasswordHashVersion;

    private LocalDateTime DeletedDate;

    private LocalDateTime DeactivatedDate;

    private LocalDateTime LastPasswordChangeDate;

    private LocalDateTime LastSignInDate;

    private LocalDateTime PreviousSignInDate;

    private boolean RequirePasswordChange;

    private int RoleId;

    private boolean IsSystemAccount;

    private LocalDateTime AccountVerifiedDate;

    private LocalDateTime CreateDate;

    private Integer CreatorId;

    private EmailDomain EmailDomain;

    private Role Role;

    private UserArea UserArea;

    private User Creator;

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        this.UserId = value;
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

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String value) {
        this.DisplayName = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        this.Email = value;
    }

    public String getUniqueEmail() {
        return UniqueEmail;
    }

    public void setUniqueEmail(String value) {
        this.UniqueEmail = value;
    }

    public String getUsername() {
        return Username;
    }

    public void setUsername(String value) {
        this.Username = value;
    }

    public String getUniqueUsername() {
        return UniqueUsername;
    }

    public void setUniqueUsername(String value) {
        this.UniqueUsername = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public String getSecurityStamp() {
        return SecurityStamp;
    }

    public void setSecurityStamp(String value) {
        this.SecurityStamp = value;
    }

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        this.EmailDomainId = value;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String value) {
        this.Password = value;
    }

    public Integer getPasswordHashVersion() {
        return PasswordHashVersion;
    }

    public void setPasswordHashVersion(Integer value) {
        this.PasswordHashVersion = value;
    }

    public LocalDateTime getDeletedDate() {
        return DeletedDate;
    }

    public void setDeletedDate(LocalDateTime value) {
        this.DeletedDate = value;
    }

    public LocalDateTime getDeactivatedDate() {
        return DeactivatedDate;
    }

    public void setDeactivatedDate(LocalDateTime value) {
        this.DeactivatedDate = value;
    }

    public LocalDateTime getLastPasswordChangeDate() {
        return LastPasswordChangeDate;
    }

    public void setLastPasswordChangeDate(LocalDateTime value) {
        this.LastPasswordChangeDate = value;
    }

    public LocalDateTime getLastSignInDate() {
        return LastSignInDate;
    }

    public void setLastSignInDate(LocalDateTime value) {
        this.LastSignInDate = value;
    }

    public LocalDateTime getPreviousSignInDate() {
        return PreviousSignInDate;
    }

    public void setPreviousSignInDate(LocalDateTime value) {
        this.PreviousSignInDate = value;
    }

    public boolean isRequirePasswordChange() {
        return RequirePasswordChange;
    }

    public void setRequirePasswordChange(boolean value) {
        this.RequirePasswordChange = value;
    }

    public int getRoleId() {
        return RoleId;
    }

    public void setRoleId(int value) {
        this.RoleId = value;
    }

    public boolean isIsSystemAccount() {
        return IsSystemAccount;
    }

    public void setIsSystemAccount(boolean value) {
        this.IsSystemAccount = value;
    }

    public LocalDateTime getAccountVerifiedDate() {
        return AccountVerifiedDate;
    }

    public void setAccountVerifiedDate(LocalDateTime value) {
        this.AccountVerifiedDate = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        this.CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        this.CreatorId = value;
    }

    public EmailDomain getEmailDomain() {
        return EmailDomain;
    }

    public void setEmailDomain(EmailDomain value) {
        this.EmailDomain = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        this.Role = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        this.UserArea = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        this.Creator = value;
    }
}
```

FILE: User.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.UserMapper">
    <resultMap id="User" type="Cofoundry.Domain.Data.User" autoMapping="false">
        <id column="UserId" property="UserId" jdbcType="INTEGER" />
        <result column="FirstName" property="FirstName" jdbcType="NVARCHAR" />
        <result column="LastName" property="LastName" jdbcType="NVARCHAR" />
        <result column="DisplayName" property="DisplayName" jdbcType="NVARCHAR" />
        <result column="Email" property="Email" jdbcType="NVARCHAR" />
        <result column="UniqueEmail" property="UniqueEmail" jdbcType="NVARCHAR" />
        <result column="Username" property="Username" jdbcType="NVARCHAR" />
        <result column="UniqueUsername" property="UniqueUsername" jdbcType="NVARCHAR" />
        <result column="UserAreaCode" property="UserAreaCode" jdbcType="CHAR" />
        <result column="SecurityStamp" property="SecurityStamp" jdbcType="NVARCHAR" />
        <result column="EmailDomainId" property="EmailDomainId" jdbcType="INTEGER" />
        <result column="Password" property="Password" jdbcType="NVARCHAR" />
        <result column="PasswordHashVersion" property="PasswordHashVersion" jdbcType="INTEGER" />
        <result column="DeletedDate" property="DeletedDate" jdbcType="TIMESTAMP" />
        <result column="DeactivatedDate" property="DeactivatedDate" jdbcType="TIMESTAMP" />
        <result column="LastPasswordChangeDate" property="LastPasswordChangeDate" jdbcType="TIMESTAMP" />
        <result column="LastSignInDate" property="LastSignInDate" jdbcType="TIMESTAMP" />
        <result column="PreviousSignInDate" property="PreviousSignInDate" jdbcType="TIMESTAMP" />
        <result column="RequirePasswordChange" property="RequirePasswordChange" jdbcType="BOOLEAN" />
        <result column="RoleId" property="RoleId" jdbcType="INTEGER" />
        <result column="IsSystemAccount" property="IsSystemAccount" jdbcType="BOOLEAN" />
        <result column="AccountVerifiedDate" property="AccountVerifiedDate" jdbcType="TIMESTAMP" />
        <result column="CreateDate" property="CreateDate" jdbcType="TIMESTAMP" />
        <result column="CreatorId" property="CreatorId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.util.ArrayList;
import java.util.List;

public class UserArea {

    private String UserAreaCode;

    private String Name;

    private List<User> Users = new ArrayList<>();

    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        this.UserAreaCode = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public List<User> getUsers() {
        return Users;
    }

    public void setUsers(List<User> value) {
        this.Users = value;
    }

    public List<PageAccessRule> getPageAccessRules() {
        return PageAccessRules;
    }

    public void setPageAccessRules(List<PageAccessRule> value) {
        this.PageAccessRules = value;
    }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() {
        return PageDirectoryAccessRules;
    }

    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) {
        this.PageDirectoryAccessRules = value;
    }
}
```

FILE: UserArea.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.UserAreaMapper">
    <resultMap id="UserArea" type="Cofoundry.Domain.Data.UserArea" autoMapping="false">
        <id column="UserAreaCode" property="UserAreaCode" jdbcType="CHAR" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: GetUserAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserAsyncMapper {
List<User> getUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetUserAsyncMapper">
    <select id="getUserAsync" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserAreaCode = #{userAreaCode} AND (u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL) AND u.UniqueUsername = #{uniqueUsername}
    </select>
</mapper>
```

FILE: GetAllLocalesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAllLocalesMapper {
List<Locale> getAllLocales();
}
```

FILE: XML2.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAllLocalesMapper">
    <select id="getAllLocales" resultMap="Cofoundry.Domain.Data.LocaleMapper.Locale">
        SELECT *
        FROM Locale AS l
        WHERE l.IsActive = 1
        ORDER BY l.LocaleName ASC
    </select>
</mapper>
```

FILE: QueryMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface QueryMapper {
List<PageBlockType> query();
}
```

FILE: XML3.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.QueryMapper">
    <select id="query" resultMap="Cofoundry.Domain.Data.PageBlockTypeMapper.PageBlockType">
        SELECT *
        FROM PageBlockType AS p
        WHERE p.IsArchived = 0
        ORDER BY p.Name ASC
    </select>
</mapper>
```

FILE: ExecuteAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface ExecuteAsyncMapper {
List<PageDirectory> executeAsync();
}
```

FILE: XML4.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsyncMapper">
    <select id="executeAsync" resultMap="Cofoundry.Domain.Data.PageDirectoryMapper.PageDirectory">
        SELECT *
        FROM PageDirectory AS p
    </select>
</mapper>
```

FILE: ExecuteAsync02Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface ExecuteAsync02Mapper {
List<PageGroup> executeAsync02();
}
```

FILE: XML5.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync02Mapper">
    <select id="executeAsync02" resultMap="Cofoundry.Domain.Data.PageGroupMapper.PageGroup">
        SELECT *
        FROM PageGroup AS p
        ORDER BY p.GroupName ASC
    </select>
</mapper>
```

FILE: ExecuteAsync03Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface ExecuteAsync03Mapper {
List<PageGroup> executeAsync03();
}
```

FILE: XML6.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync03Mapper">
    <select id="executeAsync03" resultMap="Cofoundry.Domain.Data.PageGroupMapper.PageGroup">
        SELECT *
        FROM PageGroup AS p
        ORDER BY p.GroupName ASC
    </select>
</mapper>
```

FILE: ExecuteAsync04Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface ExecuteAsync04Mapper {
List<PageTemplate> executeAsync04();
}
```

FILE: XML7.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync04Mapper">
    <select id="executeAsync04" resultMap="Cofoundry.Domain.Data.PageTemplateMapper.PageTemplate">
        SELECT *
        FROM PageTemplate AS p
        WHERE p.IsArchived = 0
        ORDER BY p.FileName ASC
    </select>
</mapper>
```

FILE: ExecuteAsync05Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync05Mapper {
List<Page> executeAsync05(@Param("query_PageId") int query_PageId);
}
```

FILE: XML8.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync05Mapper">
    <select id="executeAsync05" resultMap="Cofoundry.Domain.Data.PageMapper.Page">
        SELECT TOP (1) *
        FROM Page AS p
        WHERE p.PageId = #{query_PageId}
    </select>
</mapper>
```

FILE: MapInheritedRulesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MapInheritedRulesMapper {
List<PageDirectoryClosure> mapInheritedRules(@Param("dbPage_PageDirectoryId") int dbPage_PageDirectoryId);
}
```

FILE: XML9.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.MapInheritedRulesMapper">
    <select id="mapInheritedRules" resultMap="Cofoundry.Domain.Data.PageDirectoryClosureMapper.PageDirectoryClosure">
        SELECT *
        FROM PageDirectoryClosure AS p
        WHERE p.DescendantPageDirectoryId = #{dbPage_PageDirectoryId} AND (p.DescendantPageDirectoryId = #{dbPage_PageDirectoryId} AND EXISTS (SELECT * FROM PageDirectoryAccessRule AS r WHERE r.PageDirectoryId = p.AncestorPageDirectoryId))
        ORDER BY p.Distance DESC
    </select>
</mapper>
```

FILE: GetPageVersionByIdAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionByIdAsyncMapper {
List<PageVersion> getPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: XML10.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionByIdAsyncMapper">
    <select id="getPageVersionByIdAsync" resultMap="Cofoundry.Domain.Data.PageVersionMapper.PageVersion">
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = #{id}
        ORDER BY p.CreateDate DESC
    </select>
</mapper>
```

FILE: ExecuteAsync06Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync06Mapper {
List<PageDirectory> executeAsync06(@Param("query_PageDirectoryId") int query_PageDirectoryId);
}
```

FILE: XML11.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync06Mapper">
    <select id="executeAsync06" resultMap="Cofoundry.Domain.Data.PageDirectoryMapper.PageDirectory">
        SELECT TOP (1) *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId = #{query_PageDirectoryId}
    </select>
</mapper>
```

FILE: MapInheritedRules02Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface MapInheritedRules02Mapper {
List<PageDirectoryClosure> mapInheritedRules02(@Param("dbPageDirectory_PageDirectoryId") int dbPageDirectory_PageDirectoryId);
}
```

FILE: XML12.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.MapInheritedRules02Mapper">
    <select id="mapInheritedRules02" resultMap="Cofoundry.Domain.Data.PageDirectoryClosureMapper.PageDirectoryClosure">
        SELECT *
        FROM PageDirectoryClosure AS p
        WHERE p.DescendantPageDirectoryId = #{dbPageDirectory_PageDirectoryId} AND p.AncestorPageDirectoryId &lt;&gt; p.DescendantPageDirectoryId AND (p.DescendantPageDirectoryId = #{dbPageDirectory_PageDirectoryId} AND EXISTS (SELECT * FROM PageDirectoryAccessRule AS r WHERE r.PageDirectoryId = p.AncestorPageDirectoryId))
        ORDER BY p.Distance DESC
    </select>
</mapper>
```

FILE: ExecuteAsync07Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync07Mapper {
List<PageDirectory> executeAsync07(@Param("query_PageDirectoryIds") Collection<Integer> query_PageDirectoryIds);
}
```

FILE: XML13.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync07Mapper">
    <select id="executeAsync07" resultMap="Cofoundry.Domain.Data.PageDirectoryMapper.PageDirectory">
        SELECT *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId IN <foreach item="item" collection="query_PageDirectoryIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: ExecuteAsync08Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface ExecuteAsync08Mapper {
List<PageDirectory> executeAsync08();
}
```

FILE: XML14.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync08Mapper">
    <select id="executeAsync08" resultMap="Cofoundry.Domain.Data.PageDirectoryMapper.PageDirectory">
        SELECT *
        FROM PageDirectory AS p
    </select>
</mapper>
```

FILE: GetPageVersionBlocksAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlocksAsyncMapper {
List<PageVersionBlock> getPageVersionBlocksAsync(@Param("query_PageVersionId") int query_PageVersionId);
}
```

FILE: XML15.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionBlocksAsyncMapper">
    <select id="getPageVersionBlocksAsync" resultMap="Cofoundry.Domain.Data.PageVersionBlockMapper.PageVersionBlock">
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId = #{query_PageVersionId}
    </select>
</mapper>
```

FILE: QueryPageAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface QueryPageAsyncMapper {
List<PageVersion> queryPageAsync(@Param("query_PageId") int query_PageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: XML16.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.QueryPageAsyncMapper">
    <select id="queryPageAsync" resultMap="Cofoundry.Domain.Data.PageVersionMapper.PageVersion">
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = #{query_PageId} AND p.PageVersionId = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageBlocksAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageBlocksAsyncMapper {
List<PageVersionBlock> getPageBlocksAsync(@Param("page_PageVersionId") int page_PageVersionId);
}
```

FILE: XML17.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageBlocksAsyncMapper">
    <select id="getPageBlocksAsync" resultMap="Cofoundry.Domain.Data.PageVersionBlockMapper.PageVersionBlock">
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId = #{page_PageVersionId}
    </select>
</mapper>
```

FILE: GetPageBlocksAsync02Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageBlocksAsync02Mapper {
List<PageVersionBlock> getPageBlocksAsync02(@Param("versionIds") Collection<Integer> versionIds);
}
```

FILE: XML18.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageBlocksAsync02Mapper">
    <select id="getPageBlocksAsync02" resultMap="Cofoundry.Domain.Data.PageVersionBlockMapper.PageVersionBlock">
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionId IN <foreach item="item" collection="versionIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: QueryPageAsync02Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface QueryPageAsync02Mapper {
List<PageVersion> queryPageAsync02(@Param("query_PageId") int query_PageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: XML19.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.QueryPageAsync02Mapper">
    <select id="queryPageAsync02" resultMap="Cofoundry.Domain.Data.PageVersionMapper.PageVersion">
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = #{query_PageId} AND p.PageVersionId = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPagesAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPagesAsyncMapper {
List<Page> getPagesAsync();
}
```

FILE: XML20.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPagesAsyncMapper">
    <select id="getPagesAsync" resultMap="Cofoundry.Domain.Data.PageMapper.Page">
        SELECT *
        FROM Page AS p
    </select>
</mapper>
```

FILE: GetPageVersionsAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageVersionsAsyncMapper {
List<PageVersion> getPageVersionsAsync();
}
```

FILE: XML21.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageVersionsAsyncMapper">
    <select id="getPageVersionsAsync" resultMap="Cofoundry.Domain.Data.PageVersionMapper.PageVersion">
        SELECT p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0
    </select>
</mapper>
```

FILE: GetPageTemplatesAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetPageTemplatesAsyncMapper {
List<PageTemplate> getPageTemplatesAsync();
}
```

FILE: XML22.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetPageTemplatesAsyncMapper">
    <select id="getPageTemplatesAsync" resultMap="Cofoundry.Domain.Data.PageTemplateMapper.PageTemplate">
        SELECT *
        FROM PageTemplate AS p
        WHERE p.IsArchived = 0
    </select>
</mapper>
```

FILE: GetAccessRulesAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetAccessRulesAsyncMapper {
List<PageAccessRule> getAccessRulesAsync();
}
```

FILE: XML23.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetAccessRulesAsyncMapper">
    <select id="getAccessRulesAsync" resultMap="Cofoundry.Domain.Data.PageAccessRuleMapper.PageAccessRule">
        SELECT *
        FROM PageAccessRule AS p
        ORDER BY p.UserAreaCode ASC, p.RoleId ASC
    </select>
</mapper>
```

FILE: QueryPagesMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface QueryPagesMapper {
List<PagePublishStatusQuery> queryPages(@Param("publishStatusQueryId") short publishStatusQueryId, @Param("query_PageIds") Collection<Integer> query_PageIds);
}
```

FILE: XML24.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.QueryPagesMapper">
    <select id="queryPages" resultMap="Cofoundry.Domain.Data.PagePublishStatusQueryMapper.PagePublishStatusQuery">
        SELECT *
        FROM PagePublishStatusQuery AS p
        INNER JOIN PageVersion p_PageVersion ON p.PageVersionId = p_PageVersion.PageVersionId
        INNER JOIN PageTemplate p_PageVersion_PageTemplate ON p_PageVersion.PageTemplateId = p_PageVersion_PageTemplate.PageTemplateId
        WHERE p.PublishStatusQueryId = #{publishStatusQueryId} AND p_PageVersion_PageTemplate.IsArchived = 0 AND p.PageId IN <foreach item="item" collection="query_PageIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: ExecuteAsync09Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync09Mapper {
List<PageTemplate> executeAsync09(@Param("query_PageTemplateId") int query_PageTemplateId);
}
```

FILE: XML25.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync09Mapper">
    <select id="executeAsync09" resultMap="Cofoundry.Domain.Data.PageTemplateMapper.PageTemplate">
        SELECT TOP (1) *
        FROM PageTemplate AS p
        WHERE p.PageTemplateId = #{query_PageTemplateId}
    </select>
</mapper>
```

FILE: ExecuteAsync10Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync10Mapper {
List<PageVersionBlock> executeAsync10(@Param("query_PageVersionBlockIds") Collection<Integer> query_PageVersionBlockIds);
}
```

FILE: XML26.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync10Mapper">
    <select id="executeAsync10" resultMap="Cofoundry.Domain.Data.PageVersionBlockMapper.PageVersionBlock">
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionBlockId IN <foreach item="item" collection="query_PageVersionBlockIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: GetOrderedBlockIdsMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetOrderedBlockIdsMapper {
List<Map<String, Object>> getOrderedBlockIds(@Param("pageVersionBlock_PageVersionId") int pageVersionBlock_PageVersionId, @Param("pageVersionBlock_PageTemplateRegionId") int pageVersionBlock_PageTemplateRegionId);
}
```

FILE: XML27.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetOrderedBlockIdsMapper">
    <select id="getOrderedBlockIds" resultType="map">
        SELECT p.PageVersionBlockId AS PageVersionBlockId
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND (p.PageVersionId = #{pageVersionBlock_PageVersionId} AND p.PageTemplateRegionId = #{pageVersionBlock_PageTemplateRegionId})
        ORDER BY p.Ordering ASC
    </select>
</mapper>
```

FILE: QueryBlockMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface QueryBlockMapper {
List<PageVersionBlock> queryBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: XML28.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.QueryBlockMapper">
    <select id="queryBlock" resultMap="Cofoundry.Domain.Data.PageVersionBlockMapper.PageVersionBlock">
        SELECT p.*
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p_PageBlockType.IsArchived = 0 AND p.PageVersionBlockId = #{pageVersionBlockId}
    </select>
</mapper>
```

FILE: ExecuteAsync11Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync11Mapper {
List<PageVersion> executeAsync11(@Param("query_PageVersionIds") Collection<Integer> query_PageVersionIds);
}
```

FILE: XML29.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync11Mapper">
    <select id="executeAsync11" resultMap="Cofoundry.Domain.Data.PageVersionMapper.PageVersion">
        SELECT *
        FROM PageVersion AS p
        WHERE p.PageVersionId IN <foreach item="item" collection="query_PageVersionIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: Query02Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface Query02Mapper {
List<PageVersion> query02(@Param("id") int id);
}
```

FILE: XML30.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.Query02Mapper">
    <select id="query02" resultMap="Cofoundry.Domain.Data.PageVersionMapper.PageVersion">
        SELECT p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = #{id}
        ORDER BY p.CreateDate DESC
    </select>
</mapper>
```

FILE: GetRoleCodesAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;

public interface GetRoleCodesAsyncMapper {
List<Role> getRoleCodesAsync();
}
```

FILE: XML31.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.GetRoleCodesAsyncMapper">
    <select id="getRoleCodesAsync" resultMap="Cofoundry.Domain.Data.RoleMapper.Role">
        SELECT *
        FROM Role AS r
        WHERE r.RoleCode IS NOT NULL
    </select>
</mapper>
```

FILE: ExecuteAsync12Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync12Mapper {
List<User> executeAsync12(@Param("userId") int userId);
}
```

FILE: XML32.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync12Mapper">
    <select id="executeAsync12" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE (u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL) AND u.UserId = #{userId}
    </select>
</mapper>
```

FILE: ExecuteAsync13Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync13Mapper {
List<Page> executeAsync13(@Param("query_Id") int query_Id);
}
```

FILE: XML33.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync13Mapper">
    <select id="executeAsync13" resultMap="Cofoundry.Domain.Data.PageMapper.Page">
        SELECT TOP (1) *
        FROM Page AS p
        WHERE p.PageId = #{query_Id}
    </select>
</mapper>
```

FILE: ExecuteAsync14Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync14Mapper {
List<Page> executeAsync14(@Param("query_Id") int query_Id);
}
```

FILE: XML34.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync14Mapper">
    <select id="executeAsync14" resultMap="Cofoundry.Domain.Data.PageMapper.Page">
        SELECT TOP (1) *
        FROM Page AS p
        WHERE p.PageId = #{query_Id}
    </select>
</mapper>
```

FILE: ExecuteAsync15Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync15Mapper {
List<PageDirectory> executeAsync15(@Param("query_Id") int query_Id);
}
```

FILE: XML35.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync15Mapper">
    <select id="executeAsync15" resultMap="Cofoundry.Domain.Data.PageDirectoryMapper.PageDirectory">
        SELECT TOP (1) *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId = #{query_Id}
    </select>
</mapper>
```

FILE: ExecuteAsync16Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync16Mapper {
List<PageDirectory> executeAsync16(@Param("query_Id") int query_Id);
}
```

FILE: XML36.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync16Mapper">
    <select id="executeAsync16" resultMap="Cofoundry.Domain.Data.PageDirectoryMapper.PageDirectory">
        SELECT TOP (1) *
        FROM PageDirectory AS p
        WHERE p.PageDirectoryId = #{query_Id}
    </select>
</mapper>
```

FILE: ExecuteAsync17Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync17Mapper {
List<PageVersion> executeAsync17(@Param("query_Id") int query_Id, @Param("draft") int draft);
}
```

FILE: XML37.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync17Mapper">
    <select id="executeAsync17" resultMap="Cofoundry.Domain.Data.PageVersionMapper.PageVersion">
        SELECT TOP (1) p.*
        FROM PageVersion AS p
        INNER JOIN PageTemplate p_PageTemplate ON p.PageTemplateId = p_PageTemplate.PageTemplateId
        WHERE p_PageTemplate.IsArchived = 0 AND p.PageId = #{query_Id} AND p.WorkFlowStatusId = #{draft}
    </select>
</mapper>
```

FILE: ExecuteAsync18Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync18Mapper {
List<Map<String, Object>> executeAsync18(@Param("query_Id") int query_Id);
}
```

FILE: XML38.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync18Mapper">
    <select id="executeAsync18" resultType="map">
        SELECT TOP (1) p_PageBlockType.FileName AS BlockTypeFileName
        FROM PageVersionBlock AS p
        INNER JOIN PageBlockType p_PageBlockType ON p.PageBlockTypeId = p_PageBlockType.PageBlockTypeId
        WHERE p.PageVersionBlockId = #{query_Id}
    </select>
</mapper>
```

FILE: ExecuteAsync19Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync19Mapper {
List<User> executeAsync19(@Param("query_Id") int query_Id);
}
```

FILE: XML39.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync19Mapper">
    <select id="executeAsync19" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = #{query_Id}
    </select>
</mapper>
```

FILE: ExecuteAsync20Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync20Mapper {
List<User> executeAsync20(@Param("query_UserId") int query_UserId);
}
```

FILE: XML40.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync20Mapper">
    <select id="executeAsync20" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserId = #{query_UserId}
    </select>
</mapper>
```

FILE: ExecuteAsync21Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync21Mapper {
List<User> executeAsync21(@Param("query_UserAreaCode") String query_UserAreaCode, @Param("email") String email);
}
```

FILE: XML41.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync21Mapper">
    <select id="executeAsync21" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserAreaCode = #{query_UserAreaCode} AND u.Email = #{email}
    </select>
</mapper>
```

FILE: Query03Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface Query03Mapper {
List<User> query03(@Param("query_UserId") int query_UserId);
}
```

FILE: XML42.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.Query03Mapper">
    <select id="query03" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT *
        FROM [User] AS u
        WHERE u.UserId = #{query_UserId}
    </select>
</mapper>
```

FILE: ExecuteAsync22Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync22Mapper {
List<User> executeAsync22(@Param("query_UserAreaCode") String query_UserAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: XML43.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync22Mapper">
    <select id="executeAsync22" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserAreaCode = #{query_UserAreaCode} AND u.UniqueUsername = #{uniqueUsername}
    </select>
</mapper>
```

FILE: ExecuteAsync23Mapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ExecuteAsync23Mapper {
List<User> executeAsync23(@Param("query_UserId") int query_UserId);
}
```

FILE: XML44.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.ExecuteAsync23Mapper">
    <select id="executeAsync23" resultMap="Cofoundry.Domain.Data.UserMapper.User">
        SELECT TOP (1) *
        FROM [User] AS u
        WHERE u.UserId = #{query_UserId}
    </select>
</mapper>
```

FILE: RunAdditionalValidationAsyncMapper.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface RunAdditionalValidationAsyncMapper {
List<Map<String, Object>> runAdditionalValidationAsync(@Param("userId") int userId);
}
```

FILE: XML45.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Cofoundry.Domain.Data.RunAdditionalValidationAsyncMapper">
    <select id="runAdditionalValidationAsync" resultType="map">
        SELECT TOP (1) u.Email AS Email
        FROM [User] AS u
        WHERE u.UserId = #{userId}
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
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call HasDefaultSchema(…) has an argument that is neither a literal, nameof nor a lambda naming a member, so what it states is not read and was dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The call MapCofoundryContent() is outside the fluent configuration the tool reads; it and the rest of its chain (ApplyConfiguration(…), ApplyConfiguration(…)) were dropped (decision 132).",
    "Loss (EmailDomain, unit EmailDomainMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (EmailDomain.CreateDate, unit EmailDomainMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetGroup, unit ImageAssetGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAsset, unit ImageAssetMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (ImageAsset.VerificationToken, unit ImageAssetMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (ImageAsset.FileUpdateDate, unit ImageAssetMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The statement 'UpdateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (ImageAssetTag, unit ImageAssetTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'ImageAssetTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Locale, unit LocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule, unit PageAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageAccessRule.UserAreaCode, unit PageAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageBlockType, unit PageBlockTypeMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockType.Description, unit PageBlockTypeMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.CreateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockType.UpdateDate, unit PageBlockTypeMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.Description, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageBlockTypeTemplate.CreateDate, unit PageBlockTypeTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageDirectoryAccessRule, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryAccessRule.UserAreaCode, unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryAccessRuleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryClosure, unit PageDirectoryClosureMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryLocale, unit PageDirectoryLocaleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryLocaleMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectory, unit PageDirectoryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageDirectoryMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageDirectoryPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageDirectoryPath.FullUrlPath, unit PageDirectoryPathMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageGroupItem, unit PageGroupItemMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupItemMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageGroup, unit PageGroupMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageGroupMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Page, unit PageMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Page.PublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Page.LastPublishDate, unit PageMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PagePublishStatusQuery, unit PagePublishStatusQueryMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTag, unit PageTagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageTagMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageTagMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageTemplate, unit PageTemplateMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplate.Description, unit PageTemplateMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.CreateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplate.UpdateDate, unit PageTemplateMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion, unit PageTemplateRegionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageTemplateRegion.CreateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageTemplateRegion.UpdateDate, unit PageTemplateRegionMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (PageVersionBlock, unit PageVersionBlockMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (PageVersionBlock.SerializedData, unit PageVersionBlockMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionBlockMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (PageVersion, unit PageVersionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The statement 'CreateAuditableMappingHelper.Map(builder);' in Configure of 'PageVersionMap' is outside the fluent configuration the tool reads - a chain of calls over the builder of an entity, with literal arguments - and was dropped (decision 132).",
    "Loss (Permission, unit PermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Permission.PermissionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Permission.EntityDefinitionCode, unit PermissionMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role, unit RoleMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Role.RoleCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (Role.UserAreaCode, unit RoleMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (RolePermission, unit RolePermissionMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag, unit TagMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (Tag.CreateDate, unit TagMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (UserArea, unit UserAreaMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (UserArea.UserAreaCode, unit UserAreaMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User, unit UserMap.cs, artifact CSharp): The call ToTable(…) has an argument that is neither a literal nor nameof - or a table builder, whose contents the model has no place for -, and what that argument states was dropped (decision 132).",
    "Loss (User.Password, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.UserAreaCode, unit UserMap.cs, artifact CSharp): The call IsCharType(…) is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.SecurityStamp, unit UserMap.cs, artifact CSharp): The call IsNVarCharMaxType() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.LastPasswordChangeDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.PreviousSignInDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.CreateDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeactivatedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (User.DeletedDate, unit UserMap.cs, artifact CSharp): The call IsUtc() is outside the fluent configuration the tool reads; it and the rest of its chain were dropped (decision 132).",
    "Loss (unit CofoundryDbContext.cs, artifact CSharp): The class 'CofoundryDbContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit EmailDomainMap.cs, artifact CSharp): The class 'EmailDomainMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (ImageAsset.ImageAssetGroupItems, unit ImageAsset.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroup, unit ImageAssetGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (ImageAssetGroupItem, unit ImageAssetGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit ImageAssetGroupItemMap.cs, artifact CSharp): The class 'ImageAssetGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetGroupMap.cs, artifact CSharp): The class 'ImageAssetGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetMap.cs, artifact CSharp): The class 'ImageAssetMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ImageAssetTagMap.cs, artifact CSharp): The class 'ImageAssetTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit LocaleMap.cs, artifact CSharp): The class 'LocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (Page.PageGroupItems, unit Page.cs, artifact CSharpEntity): The annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageAccessRuleMap.cs, artifact CSharp): The class 'PageAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeMap.cs, artifact CSharp): The class 'PageBlockTypeMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageBlockTypeTemplateMap.cs, artifact CSharp): The class 'PageBlockTypeTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryAccessRuleMap.cs, artifact CSharp): The class 'PageDirectoryAccessRuleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryClosureMap.cs, artifact CSharp): The class 'PageDirectoryClosureMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryLocaleMap.cs, artifact CSharp): The class 'PageDirectoryLocaleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryMap.cs, artifact CSharp): The class 'PageDirectoryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageDirectoryPathMap.cs, artifact CSharp): The class 'PageDirectoryPathMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (PageGroup, unit PageGroup.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (PageGroupItem, unit PageGroupItem.cs, artifact CSharpEntity): The class annotation [Obsolete] has no counterpart in the intermediate representation and was dropped.",
    "Loss (unit PageGroupItemMap.cs, artifact CSharp): The class 'PageGroupItemMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageGroupMap.cs, artifact CSharp): The class 'PageGroupMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageMap.cs, artifact CSharp): The class 'PageMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PagePublishStatusQueryMap.cs, artifact CSharp): The class 'PagePublishStatusQueryMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTagMap.cs, artifact CSharp): The class 'PageTagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateMap.cs, artifact CSharp): The class 'PageTemplateMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageTemplateRegionMap.cs, artifact CSharp): The class 'PageTemplateRegionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionBlockMap.cs, artifact CSharp): The class 'PageVersionBlockMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PageVersionMap.cs, artifact CSharp): The class 'PageVersionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit PermissionMap.cs, artifact CSharp): The class 'PermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RoleMap.cs, artifact CSharp): The class 'RoleMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit RolePermissionMap.cs, artifact CSharp): The class 'RolePermissionMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit TagMap.cs, artifact CSharp): The class 'TagMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserAreaMap.cs, artifact CSharp): The class 'UserAreaMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit UserMap.cs, artifact CSharp): The class 'UserMap' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Convention (unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharp): The class 'AuthenticateUserCredentialsQueryHandler' hands a query over to the framework in its member 'GetUserAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllActiveLocalesQueryHandler.cs, artifact CSharp): The class 'GetAllActiveLocalesQueryHandler' hands a query over to the framework in its member 'GetAllLocales', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageBlockTypeSummariesQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharp): The class 'GetAllPageDirectoryRoutesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageGroupSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetAllPageTemplateMicroSummariesQueryHandler.cs, artifact CSharp): The class 'GetAllPageTemplateMicroSummariesQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageAccessRuleSetDetailsByPageIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionByIdAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharp): The class 'GetPageDirectoryTreeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRegionDetailsByPageVersionIdQueryHandler.cs, artifact CSharp): The class 'GetPageRegionDetailsByPageVersionIdQueryHandler' hands a query over to the framework in its member 'GetPageVersionBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderDetailsByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageRenderDetailsByIdRangeQueryHandler' hands a query over to the framework in its member 'GetPageBlocksAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetPageRenderSummaryByIdQueryHandler' hands a query over to the framework in its member 'QueryPageAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageRouteLookupQueryHandler.cs, artifact CSharp): The class 'GetPageRouteLookupQueryHandler' hands a query over to the framework in its member 'GetPagesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'QueryPages', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageTemplateDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionBlockRenderDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionBlockRenderDetailsByIdQueryHandler' hands a query over to the framework in its member 'GetOrderedBlockIds', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharp): The class 'GetPageVersionEntityMicroSummariesByIdRangeQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharp): The class 'GetPageVersionSummariesByPageIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharp): The class 'GetRoleDetailsByRoleCodeQueryHandler' hands a query over to the framework in its member 'GetRoleCodesAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateCurrentUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDirectoryCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageDraftVersionCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdatePageVersionBlockCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharp): The class 'GetUpdateUserCommandByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserDetailsByIdQueryHandler.cs, artifact CSharp): The class 'GetUserDetailsByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByEmailQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByIdQueryHandler' hands a query over to the framework in its member 'Query', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharp): The class 'GetUserMicroSummaryByUsernameQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit GetUserSummaryByIdQueryHandler.cs, artifact CSharp): The class 'GetUserSummaryByIdQueryHandler' hands a query over to the framework in its member 'ExecuteAsync', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharp): The class 'ValidateUserAccountVerificationByEmailQueryHandler' hands a query over to the framework in its member 'RunAdditionalValidationAsync', so it is read as the code around its queries and not as an entity.",
    "Supplied (EmailDomain.Name): Database type VarChar supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.EmailDomainId): Database type Integer supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.NameHash): Database type Binary supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (EmailDomain.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.EmailDomain'.",
    "Supplied (ImageAssetGroupItem.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.ImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroupItem.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroupItem'.",
    "Supplied (ImageAssetGroup.ImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.GroupName): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.ParentImageAssetGroupId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAssetGroup.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetGroup'.",
    "Supplied (ImageAsset.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileNameOnDisk): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.Title): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileExtension): Database type VarChar supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.VerificationToken): Database type Char supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.DefaultAnchorLocation): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.WidthInPixels): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.HeightInPixels): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileSizeInBytes): Database type BigInt supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.FileUpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAsset.UpdaterId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAsset'.",
    "Supplied (ImageAssetTag.ImageAssetId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (ImageAssetTag.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.ImageAssetTag'.",
    "Supplied (PageTemplate.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.FullPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CustomEntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CustomEntityModelType): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.PageTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.IsArchived): Database type Boolean supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplate.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplate'.",
    "Supplied (PageTemplateRegion.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.PageTemplateRegionId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.IsCustomEntityRegion): Database type Boolean supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (PageTemplateRegion.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTemplateRegion'.",
    "Supplied (Locale.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.IETFLanguageTag): Database type VarChar supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.LocaleName): Database type VarChar supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.ParentLocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Locale.IsActive): Database type Boolean supplied by the database catalog from '{{schema}}.Locale'.",
    "Supplied (Page.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CustomEntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishStatusCode): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PageTypeId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.PublishDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.LastPublishDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.AccessRuleViolationActionId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.UserAreaCodeForSignInRedirect): Database type Char supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (Page.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.Page'.",
    "Supplied (PageAccessRule.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.PageAccessRuleId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageAccessRule.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageAccessRule'.",
    "Supplied (PageDirectory.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.ParentPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.AccessRuleViolationActionId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.UserAreaCodeForSignInRedirect): Database type Char supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectory.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectory'.",
    "Supplied (PageDirectoryPath.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryPath.FullUrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryPath.Depth): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryPath'.",
    "Supplied (PageDirectoryClosure.AncestorPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryClosure.DescendantPageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryClosure.Distance): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryClosure'.",
    "Supplied (PageDirectoryAccessRule.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.PageDirectoryAccessRuleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryAccessRule.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryAccessRule'.",
    "Supplied (PageDirectoryLocale.PageDirectoryLocaleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.UrlPath): Database type VarChar supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.PageDirectoryId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.LocaleId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageDirectoryLocale.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageDirectoryLocale'.",
    "Supplied (PageBlockTypeTemplate.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.PageBlockTypeTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockTypeTemplate.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockTypeTemplate'.",
    "Supplied (PageBlockType.Name): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.FileName): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.Description): Database type VarChar supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.IsArchived): Database type Boolean supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageBlockType.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageBlockType'.",
    "Supplied (PageGroupItem.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.PageGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroupItem.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroupItem'.",
    "Supplied (PageGroup.GroupName): Database type VarChar supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.ParentGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.PageGroupId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageGroup.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageGroup'.",
    "Supplied (PageTag.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageTag.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageTag'.",
    "Supplied (PageVersion.Title): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.MetaDescription): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.OpenGraphTitle): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.PageTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.DisplayVersion): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.WorkFlowStatusId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.ExcludeFromSitemap): Database type Boolean supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.OpenGraphDescription): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.OpenGraphImageId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersion.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersion'.",
    "Supplied (PageVersionBlock.SerializedData): Database type VarChar supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageVersionBlockId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageTemplateRegionId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageBlockTypeId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.Ordering): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.PageBlockTypeTemplateId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PageVersionBlock.UpdateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.PageVersionBlock'.",
    "Supplied (PagePublishStatusQuery.PageId): Database type Integer supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (PagePublishStatusQuery.PublishStatusQueryId): Database type SmallInt supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (PagePublishStatusQuery.PageVersionId): Database type Integer supplied by the database catalog from '{{schema}}.PagePublishStatusQuery'.",
    "Supplied (Permission.PermissionCode): Database type Char supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.PermissionId): Database type Integer supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Permission.EntityDefinitionCode): Database type Char supplied by the database catalog from '{{schema}}.Permission'.",
    "Supplied (Role.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.RoleCode): Database type Char supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (Role.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.Role'.",
    "Supplied (RolePermission.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.RolePermission'.",
    "Supplied (RolePermission.PermissionId): Database type Integer supplied by the database catalog from '{{schema}}.RolePermission'.",
    "Supplied (Tag.TagText): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TagId): Database type Integer supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (User.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Email): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UniqueEmail): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Username): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UniqueUsername): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.SecurityStamp): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.UserId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.EmailDomainId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.Password): Database type VarChar supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PasswordHashVersion): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeletedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.DeactivatedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastPasswordChangeDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.LastSignInDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.PreviousSignInDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.RequirePasswordChange): Database type Boolean supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.RoleId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.IsSystemAccount): Database type Boolean supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.AccountVerifiedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreateDate): Database type Timestamp supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (User.CreatorId): Database type Integer supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (UserArea.UserAreaCode): Database type Char supplied by the database catalog from '{{schema}}.UserArea'.",
    "Supplied (UserArea.Name): Database type VarChar supplied by the database catalog from '{{schema}}.UserArea'.",
    "Loss (ImageAsset): The class ImageAsset lists IUpdateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAsset inherits from it - properties, possibly the key - the conversion does not see, and ImageAsset is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroup): The class ImageAssetGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroup inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetGroupItem): The class ImageAssetGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetGroupItem inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (ImageAssetTag): The class ImageAssetTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what ImageAssetTag inherits from it - properties, possibly the key - the conversion does not see, and ImageAssetTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (Page): The class Page lists IEntityAccessRestrictable<PageAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what Page inherits from it - properties, possibly the key - the conversion does not see, and Page is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageAccessRule): The class PageAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectory): The class PageDirectory lists IEntityAccessRestrictable<PageDirectoryAccessRule> first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectory inherits from it - properties, possibly the key - the conversion does not see, and PageDirectory is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryAccessRule): The class PageDirectoryAccessRule lists IEntityAccessRule first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryAccessRule inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryAccessRule is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageDirectoryLocale): The class PageDirectoryLocale lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageDirectoryLocale inherits from it - properties, possibly the key - the conversion does not see, and PageDirectoryLocale is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroup): The class PageGroup lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroup inherits from it - properties, possibly the key - the conversion does not see, and PageGroup is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageGroupItem): The class PageGroupItem lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageGroupItem inherits from it - properties, possibly the key - the conversion does not see, and PageGroupItem is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageTag): The class PageTag lists IEntityTag first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageTag inherits from it - properties, possibly the key - the conversion does not see, and PageTag is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersion): The class PageVersion lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersion inherits from it - properties, possibly the key - the conversion does not see, and PageVersion is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (PageVersionBlock): The class PageVersionBlock lists ICreateAuditable first among its base types, where the language puts the base class, and no unit of this conversion declares it. If it is a class, what PageVersionBlock inherits from it - properties, possibly the key - the conversion does not see, and PageVersionBlock is translated with the members it declares itself; if it is an interface, the generated class does not implement it.",
    "Loss (EmailDomain): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.EmailDomainId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.NameHash): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Users): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.EmailDomainId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Users): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EmailDomain.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (EmailDomain.NameHash, artifact JavaEntity): The initializer '[]' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAssetGroupItem): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAsset): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.Ordering): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAsset): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.ImageAssetGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroupItem.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.GroupName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.GroupName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ParentImageAssetGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ParentImageAssetGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ChildImageAssetGroups): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ParentImageAssetGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ImageAssetGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.ChildImageAssetGroups): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetGroup.GroupName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileNameOnDisk): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileExtension): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileNameOnDisk): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileExtension): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.VerificationToken): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.DefaultAnchorLocation): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.WidthInPixels): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.HeightInPixels): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileSizeInBytes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileUpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.UpdaterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Updater): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetTags): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.ImageAssetTags): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.Updater): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAsset.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset.FileNameOnDisk, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset.Title, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset.FileExtension, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAsset.VerificationToken, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (ImageAssetTag): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAssetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.TagId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAsset): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Tag): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAssetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.ImageAsset): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Tag): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ImageAssetTag.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FullPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityDefinitionCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityModelType): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FullPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityDefinitionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CustomEntityModelType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.IsArchived): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateRegions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageVersions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageTemplateRegions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.PageVersions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplate.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageTemplate.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageTemplate.FullPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageTemplateRegion): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplateRegionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.IsCustomEntityRegion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageVersionBlocks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplateRegionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageTemplate): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.PageVersionBlocks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTemplateRegion.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (Locale): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.IETFLanguageTag): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.IETFLanguageTag): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ParentLocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ParentLocale): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.IsActive): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ChildLocales): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.LocaleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ParentLocale): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.ChildLocales): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Locale.IETFLanguageTag, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (Locale.LocaleName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (Page): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UrlPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CustomEntityDefinitionCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PublishStatusCode): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CustomEntityDefinitionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PublishStatusCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.LocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Locale): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PublishDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.LastPublishDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.AccessRuleViolationActionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UserAreaCodeForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UserAreaForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageTags): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageVersions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PagePublishStatusQueries): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.AccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Locale): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UserAreaForSignInRedirect): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageTags): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PageVersions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.PagePublishStatusQueries): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.AccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Page.UrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (Page.PublishStatusCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageAccessRule): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.PageAccessRuleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.PageAccessRuleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageAccessRule.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageDirectory): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UrlPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ParentPageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ParentPageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AccessRuleViolationActionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UserAreaCodeForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UserAreaForSignInRedirect): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Pages): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ChildPageDirectories): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryLocales): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AncestorPageDirectories): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.DescendantPageDirectories): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ParentPageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UserAreaForSignInRedirect): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Pages): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.ChildPageDirectories): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryLocales): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.AncestorPageDirectories): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.DescendantPageDirectories): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.PageDirectoryPath): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectory.UrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageDirectoryPath): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.FullUrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.Depth): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryPath.FullUrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageDirectoryClosure): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.Distance): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectoryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.AncestorPageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryClosure.DescendantPageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectoryAccessRuleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectoryAccessRuleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryAccessRule.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageDirectoryLocale): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.UrlPath): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectoryLocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.UrlPath): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectoryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.LocaleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Locale): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectoryLocaleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.PageDirectory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Locale): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageDirectoryLocale.UrlPath, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageBlockTypeTemplate): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockTypeTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockTypeTemplateId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.PageBlockType): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockTypeTemplate.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageBlockTypeTemplate.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageBlockType): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.FileName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.FileName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.IsArchived): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTemplates): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageVersionBlocks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTypeId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageBlockTemplates): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.PageVersionBlocks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageBlockType.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageBlockType.FileName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageGroupItem): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Ordering): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.PageGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroupItem.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.GroupName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.GroupName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ParentGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ParentPageGroup): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupItems): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ChildPageGroups): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ParentPageGroup): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.PageGroupItems): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.ChildPageGroups): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageGroup.GroupName, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageTag): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.TagId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Tag): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Tag): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageTag.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.MetaDescription): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphTitle): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.MetaDescription): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphTitle): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageTemplate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.DisplayVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.WorkFlowStatusId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.ExcludeFromSitemap): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphDescription): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphImageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphImageAsset): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PagePublishStatusQueries): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionBlocks): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageTemplate): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.OpenGraphImageAsset): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PagePublishStatusQueries): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.PageVersionBlocks): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersion.Title, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PageVersionBlock): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.SerializedData): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersionBlockId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageTemplateRegionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageTemplateRegion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.Ordering): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeTemplateId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeTemplate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.UpdateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersionBlockId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageVersion): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageTemplateRegion): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockType): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.PageBlockTypeTemplate): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PageVersionBlock.SerializedData, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (PagePublishStatusQuery): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PublishStatusQueryId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageVersionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.Page): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PublishStatusQueryId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.Page): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PagePublishStatusQuery.PageVersion): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.PermissionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.PermissionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.EntityDefinitionCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.RolePermissions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.PermissionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.RolePermissions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Permission.PermissionCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (Role): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.Title): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.Title): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RoleCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RolePermissions): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageDirectoryAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RoleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.RolePermissions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.PageDirectoryAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Role.Title, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (Role.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (RolePermission): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.PermissionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Permission): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.RoleId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.PermissionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (RolePermission.Permission): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagText): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagText): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.TagText, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (User): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.FirstName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DisplayName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Email): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueEmail): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Username): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueUsername): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.FirstName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DisplayName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueEmail): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Username): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UniqueUsername): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.SecurityStamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.EmailDomainId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.EmailDomain): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Password): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.PasswordHashVersion): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DeletedDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.DeactivatedDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastPasswordChangeDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.LastSignInDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.PreviousSignInDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.RequirePasswordChange): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.RoleId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Role): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserArea): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.IsSystemAccount): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.AccountVerifiedDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.CreateDate): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.CreatorId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Creator): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.EmailDomain): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Role): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.UserArea): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Creator): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (User.Username, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (User.UniqueUsername, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (User.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (User.SecurityStamp, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserArea): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.UserAreaCode): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Users): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageDirectoryAccessRules): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.UserAreaCode): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.Users): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.PageDirectoryAccessRules): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (UserArea.UserAreaCode, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserArea.Name, artifact JavaEntity): The initializer 'string.Empty' is not a literal both languages spell alike; it was dropped.",
    "Convention (query GetUserAsync, unit AuthenticateUserCredentialsQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query Query, unit GetAllPageBlockTypeSummariesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync, unit GetAllPageDirectoryRoutesQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync02, unit GetAllPageGroupMicroSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupMicroSummary()\n            {\n                Name = g.GroupName,\n                PageGroupId = g.PageGroupId,\n                ParentGroupId = g.ParentGroupId\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync03, unit GetAllPageGroupSummariesQueryHandler.cs, artifact CSharpQuery): The projection 'new PageGroupSummaryQueryModel()\n            {\n                PageGroup = g,\n                Creator = g.Creator,\n                NumPages = g\n                    .PageGroupItems\n                    .Count()\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync05, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules, unit GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'g.WorkFlowStatusId == (int)WorkFlowStatus.Published' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query GetPageVersionByIdAsync, unit GetPageDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync06, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query MapInheritedRules02, unit GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new RootEntityMicroSummary()\n            {\n                RootEntityId = d.PageDirectoryId,\n                RootEntityTitle = d.Name ?? d.UrlPath,\n                EntityDefinitionName = definition.Name,\n                EntityDefinitionCode = definition.EntityDefinitionCode\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync07, unit GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync08, unit GetPageDirectoryTreeQueryHandler.cs, artifact CSharpQuery): The projection 'new PageDirectoryTreeNodeQueryModel()\n               {\n                   Creator = d.Creator,\n                   PageDirectory = d,\n                   NumPages = d.Pages.Count()\n               }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync, unit GetPageRenderDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): FirstOrDefaultAsync() is carried as Take(1), which selects the same row; that the caller receives it as a single value rather than as a list of one is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'pageVersionId', a local the member computes before the query as 'query.PageVersionId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!query.PageVersionId.HasValue) { throw new Exception(\"A PageVersionId mus...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query QueryPageAsync02, unit GetPageRenderSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query stands under 'if (query.PublishStatus == PublishStatusQuery.SpecificVersion)', which the generated method does not hold; its caller decides whether the query runs.",
    "Loss (query GetPagesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query GetPageVersionsAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageVersionQueryResult()\n            {\n                PageId = v.PageId,\n                PageVersionId = v.PageVersionId,\n                Title = v.Title,\n                WorkFlowStatusId = v.WorkFlowStatusId,\n                CreateDate = v.CreateDate,\n                ExcludeFromSitemap = v.ExcludeFromSitemap,\n                PageTemplateId = v.PageTemplateId,\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The projection 'new PageTemplateQueryResult()\n            {\n                PageTemplateId = t.PageTemplateId,\n                HasPageRegions = t.PageTemplateRegions.Any(s => !s.IsCustomEntityRegion),\n                HasCustomEntityRegions = t.PageTemplateRegions.Any(s => s.IsCustomEntityRegion)\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query GetPageTemplatesAsync, unit GetPageRouteLookupQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projected expression 'p.Page' uses 'p.Page', a navigation of the entity rather than a column, which no operand of the query representation stands for, and was dropped.",
    "Loss (query QueryPages, unit GetPageSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query reads 'publishStatusQueryId', a local the member computes before the query as '(short)PublishStatusQuery.Latest'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync09, unit GetPageTemplateDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = m.PageVersionBlockId,\n                RootEntityId = m.PageVersion.PageId,\n                RootEntityTitle = m.PageVersion.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = m.PageVersion.PagePublishStatusQueries.Count == 0\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync10, unit GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The projection 'new ChildEntityMicroSummary()\n            {\n                ChildEntityId = v.PageVersionId,\n                RootEntityId = v.PageId,\n                RootEntityTitle = v.Title,\n                EntityDefinitionCode = definition.EntityDefinitionCode,\n                EntityDefinitionName = definition.Name,\n                IsPreviousVersion = v.PagePublishStatusQueries.Count == 0 // not draft or latest published version\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Loss (query ExecuteAsync11, unit GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query Query02, unit GetPageVersionSummariesByPageIdQueryHandler.cs, artifact CSharpQuery): The ordering key 'v.WorkFlowStatusId == (int)WorkFlowStatus.Draft' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query GetRoleCodesAsync, unit GetRoleDetailsByRoleCodeQueryHandler.cs, artifact CSharpQuery): The query calls ToDictionaryAsync(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdateCurrentUserCommand()\n            {\n                Email = u.Email,\n                FirstName = u.FirstName,\n                LastName = u.LastName\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'executionContext.UserContext.UserId.Value'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync12, unit GetUpdateCurrentUserCommandByIdQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!executionContext.UserContext.UserId.HasValue) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync13, unit GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls ThenInclude(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync14, unit GetUpdatePageCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync15, unit GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync16, unit GetUpdatePageDirectoryCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The projection 'new UpdatePageDraftVersionCommand\n            {\n                MetaDescription = v.MetaDescription,\n                OpenGraphDescription = v.OpenGraphDescription,\n                OpenGraphImageId = v.OpenGraphImageId,\n                OpenGraphTitle = v.OpenGraphTitle,\n                PageId = v.PageId,\n                ShowInSiteMap = !v.ExcludeFromSitemap,\n                Title = v.Title\n            }' is not a shape the query representation carries; the whole entity is materialized instead.",
    "Convention (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync17, unit GetUpdatePageDraftVersionCommandByIdQueryHandler.cs, artifact CSharpQuery): The query reads 'draft', a local the member computes before the query as '(int)WorkFlowStatus.Draft'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): The projected expression 'b' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Convention (query ExecuteAsync18, unit GetUpdatePageVersionBlockCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync19, unit GetUpdateUserCommandByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync20, unit GetUserDetailsByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'email', a local the member computes before the query as '_userDataFormatter.NormalizeEmail(query.UserAreaCode, query.Email)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Email)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync21, unit GetUserMicroSummaryByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (email == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Convention (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The query reads 'uniqueUsername', a local the member computes before the query as '_userDataFormatter.UniquifyUsername(query.UserAreaCode, query.Username)'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (string.IsNullOrWhiteSpace(query.Username)) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync22, unit GetUserMicroSummaryByUsernameQueryHandler.cs, artifact CSharpQuery): The member runs 'if (uniqueUsername == null) { return null; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Loss (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): The query calls Include(), which the query representation does not carry; the call was left out.",
    "Convention (query ExecuteAsync23, unit GetUserSummaryByIdQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Convention (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): SingleOrDefaultAsync() is carried as Take(1), which selects the same row; the check that the query yields no second row is a fact of the calling code, not of the query, and the artifact does not carry it.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The query reads 'userId', a local the member computes before the query as 'tokenResult.Data.UserId'; the generated method takes it as a parameter, so its caller computes the value.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult == null) { throw new InvalidUserAccountVerificationRequestExc...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (!tokenResult.IsSuccess) { return; }' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Loss (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact CSharpQuery): The member runs 'if (tokenResult.Data.UserAreaCode != query.UserAreaCode) { throw new InvalidU...' before the query, which may return or throw without running it; the generated method holds the query alone, so its caller keeps that condition.",
    "Convention (query RunAdditionalValidationAsync, unit ValidateUserAccountVerificationByEmailQueryHandler.cs, artifact JavaQuery): A row of the result may hold NULL in every column, and MyBatis hands such a row over as null in its place in the list unless the configuration sets returnInstanceForEmptyRow; the null element stands for the row of NULLs."
  ]
}
```
