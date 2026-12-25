FILE: PaddedChar3Converter.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of CHAR columns when it reads them; this converter
 * restores the full width of a char(3) column.
 */
@Converter
public class PaddedChar3Converter implements AttributeConverter<String, String> {

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        return dbData == null ? null : String.format("%-3s", dbData);
    }
}
```

FILE: PaddedChar6Converter.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of CHAR columns when it reads them; this converter
 * restores the full width of a char(6) column.
 */
@Converter
public class PaddedChar6Converter implements AttributeConverter<String, String> {

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        return dbData == null ? null : String.format("%-6s", dbData);
    }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name;

    @Column(name = "NameHash", nullable = false)
    private byte[] NameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users = new ArrayList<>();

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        EmailDomainId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public byte[] getNameHash() {
        return NameHash;
    }

    public void setNameHash(byte[] value) {
        NameHash = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public List<User> getUsers() {
        return Users;
    }

    public void setUsers(List<User> value) {
        Users = value;
    }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName;

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension;

    @Column(name = "VerificationToken", nullable = false, length = 6)
    @Convert(converter = PaddedChar6Converter.class)
    private String VerificationToken;

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title;

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private Integer UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        ImageAssetId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public String getFileNameOnDisk() {
        return FileNameOnDisk;
    }

    public void setFileNameOnDisk(String value) {
        FileNameOnDisk = value;
    }

    public String getFileExtension() {
        return FileExtension;
    }

    public void setFileExtension(String value) {
        FileExtension = value;
    }

    public String getVerificationToken() {
        return VerificationToken;
    }

    public void setVerificationToken(String value) {
        VerificationToken = value;
    }

    public int getWidthInPixels() {
        return WidthInPixels;
    }

    public void setWidthInPixels(int value) {
        WidthInPixels = value;
    }

    public int getHeightInPixels() {
        return HeightInPixels;
    }

    public void setHeightInPixels(int value) {
        HeightInPixels = value;
    }

    public Integer getDefaultAnchorLocation() {
        return DefaultAnchorLocation;
    }

    public void setDefaultAnchorLocation(Integer value) {
        DefaultAnchorLocation = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public long getFileSizeInBytes() {
        return FileSizeInBytes;
    }

    public void setFileSizeInBytes(long value) {
        FileSizeInBytes = value;
    }

    public LocalDateTime getFileUpdateDate() {
        return FileUpdateDate;
    }

    public void setFileUpdateDate(LocalDateTime value) {
        FileUpdateDate = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public Integer getUpdaterId() {
        return UpdaterId;
    }

    public void setUpdaterId(Integer value) {
        UpdaterId = value;
    }

    public User getUpdater() {
        return Updater;
    }

    public void setUpdater(User value) {
        Updater = value;
    }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() {
        return ImageAssetGroupItems;
    }

    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) {
        ImageAssetGroupItems = value;
    }

    public List<ImageAssetTag> getImageAssetTags() {
        return ImageAssetTags;
    }

    public void setImageAssetTags(List<ImageAssetTag> value) {
        ImageAssetTags = value;
    }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        ImageAssetGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        GroupName = value;
    }

    public Integer getParentImageAssetGroupId() {
        return ParentImageAssetGroupId;
    }

    public void setParentImageAssetGroupId(Integer value) {
        ParentImageAssetGroupId = value;
    }

    public ImageAssetGroup getParentImageAssetGroup() {
        return ParentImageAssetGroup;
    }

    public void setParentImageAssetGroup(ImageAssetGroup value) {
        ParentImageAssetGroup = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() {
        return ImageAssetGroupItems;
    }

    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) {
        ImageAssetGroupItems = value;
    }

    public List<ImageAssetGroup> getChildImageAssetGroups() {
        return ChildImageAssetGroups;
    }

    public void setChildImageAssetGroups(List<ImageAssetGroup> value) {
        ChildImageAssetGroups = value;
    }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        ImageAssetId = value;
    }

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        ImageAsset = value;
    }

    public Integer getImageAssetGroupId() {
        return ImageAssetGroupId;
    }

    public void setImageAssetGroupId(Integer value) {
        ImageAssetGroupId = value;
    }

    public ImageAssetGroup getImageAssetGroup() {
        return ImageAssetGroup;
    }

    public void setImageAssetGroup(ImageAssetGroup value) {
        ImageAssetGroup = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        Ordering = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public static class ImageAssetGroupItemKey implements Serializable {
        private Integer ImageAssetId;
        private Integer ImageAssetGroupId;

        public ImageAssetGroupItemKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ImageAssetGroupItemKey other
                && Objects.equals(ImageAssetId, other.ImageAssetId)
                && Objects.equals(ImageAssetGroupId, other.ImageAssetGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, ImageAssetGroupId);
        }
    }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagKey.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getImageAssetId() {
        return ImageAssetId;
    }

    public void setImageAssetId(Integer value) {
        ImageAssetId = value;
    }

    public ImageAsset getImageAsset() {
        return ImageAsset;
    }

    public void setImageAsset(ImageAsset value) {
        ImageAsset = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        TagId = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        Tag = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public static class ImageAssetTagKey implements Serializable {
        private Integer ImageAssetId;
        private Integer TagId;

        public ImageAssetTagKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ImageAssetTagKey other
                && Objects.equals(ImageAssetId, other.ImageAssetId)
                && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, TagId);
        }
    }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName;

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales = new ArrayList<>();

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        LocaleId = value;
    }

    public Integer getParentLocaleId() {
        return ParentLocaleId;
    }

    public void setParentLocaleId(Integer value) {
        ParentLocaleId = value;
    }

    public Locale getParentLocale() {
        return ParentLocale;
    }

    public void setParentLocale(Locale value) {
        ParentLocale = value;
    }

    public String getIETFLanguageTag() {
        return IETFLanguageTag;
    }

    public void setIETFLanguageTag(String value) {
        IETFLanguageTag = value;
    }

    public String getLocaleName() {
        return LocaleName;
    }

    public void setLocaleName(String value) {
        LocaleName = value;
    }

    public boolean isIsActive() {
        return IsActive;
    }

    public void setIsActive(boolean value) {
        IsActive = value;
    }

    public List<Locale> getChildLocales() {
        return ChildLocales;
    }

    public void setChildLocales(List<Locale> value) {
        ChildLocales = value;
    }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    @Convert(converter = PaddedChar6Converter.class)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    @Convert(converter = PaddedChar3Converter.class)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageVersion> PageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        LocaleId = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        Locale = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        UrlPath = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        PageTypeId = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        CustomEntityDefinitionCode = value;
    }

    public String getPublishStatusCode() {
        return PublishStatusCode;
    }

    public void setPublishStatusCode(String value) {
        PublishStatusCode = value;
    }

    public LocalDateTime getPublishDate() {
        return PublishDate;
    }

    public void setPublishDate(LocalDateTime value) {
        PublishDate = value;
    }

    public LocalDateTime getLastPublishDate() {
        return LastPublishDate;
    }

    public void setLastPublishDate(LocalDateTime value) {
        LastPublishDate = value;
    }

    public int getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(int value) {
        AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        UserAreaCodeForSignInRedirect = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        UserAreaForSignInRedirect = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public List<PageGroupItem> getPageGroupItems() {
        return PageGroupItems;
    }

    public void setPageGroupItems(List<PageGroupItem> value) {
        PageGroupItems = value;
    }

    public List<PageTag> getPageTags() {
        return PageTags;
    }

    public void setPageTags(List<PageTag> value) {
        PageTags = value;
    }

    public List<PageVersion> getPageVersions() {
        return PageVersions;
    }

    public void setPageVersions(List<PageVersion> value) {
        PageVersions = value;
    }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() {
        return PagePublishStatusQueries;
    }

    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) {
        PagePublishStatusQueries = value;
    }

    public List<PageAccessRule> getAccessRules() {
        return AccessRules;
    }

    public void setAccessRules(List<PageAccessRule> value) {
        AccessRules = value;
    }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    @Convert(converter = PaddedChar3Converter.class)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageAccessRuleId() {
        return PageAccessRuleId;
    }

    public void setPageAccessRuleId(Integer value) {
        PageAccessRuleId = value;
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        PageBlockTypeId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public List<PageBlockTypeTemplate> getPageBlockTemplates() {
        return PageBlockTemplates;
    }

    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) {
        PageBlockTemplates = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        PageVersionBlocks = value;
    }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        PageBlockTypeTemplateId = value;
    }

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        PageBlockTypeId = value;
    }

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        PageBlockType = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    @Convert(converter = PaddedChar3Converter.class)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory")
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public Integer getParentPageDirectoryId() {
        return ParentPageDirectoryId;
    }

    public void setParentPageDirectoryId(Integer value) {
        ParentPageDirectoryId = value;
    }

    public PageDirectory getParentPageDirectory() {
        return ParentPageDirectory;
    }

    public void setParentPageDirectory(PageDirectory value) {
        ParentPageDirectory = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        UrlPath = value;
    }

    public Integer getAccessRuleViolationActionId() {
        return AccessRuleViolationActionId;
    }

    public void setAccessRuleViolationActionId(Integer value) {
        AccessRuleViolationActionId = value;
    }

    public String getUserAreaCodeForSignInRedirect() {
        return UserAreaCodeForSignInRedirect;
    }

    public void setUserAreaCodeForSignInRedirect(String value) {
        UserAreaCodeForSignInRedirect = value;
    }

    public UserArea getUserAreaForSignInRedirect() {
        return UserAreaForSignInRedirect;
    }

    public void setUserAreaForSignInRedirect(UserArea value) {
        UserAreaForSignInRedirect = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public List<Page> getPages() {
        return Pages;
    }

    public void setPages(List<Page> value) {
        Pages = value;
    }

    public List<PageDirectory> getChildPageDirectories() {
        return ChildPageDirectories;
    }

    public void setChildPageDirectories(List<PageDirectory> value) {
        ChildPageDirectories = value;
    }

    public List<PageDirectoryLocale> getPageDirectoryLocales() {
        return PageDirectoryLocales;
    }

    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) {
        PageDirectoryLocales = value;
    }

    public List<PageDirectoryAccessRule> getAccessRules() {
        return AccessRules;
    }

    public void setAccessRules(List<PageDirectoryAccessRule> value) {
        AccessRules = value;
    }

    public List<PageDirectoryClosure> getAncestorPageDirectories() {
        return AncestorPageDirectories;
    }

    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) {
        AncestorPageDirectories = value;
    }

    public List<PageDirectoryClosure> getDescendantPageDirectories() {
        return DescendantPageDirectories;
    }

    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) {
        DescendantPageDirectories = value;
    }

    public PageDirectoryPath getPageDirectoryPath() {
        return PageDirectoryPath;
    }

    public void setPageDirectoryPath(PageDirectoryPath value) {
        PageDirectoryPath = value;
    }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    @Convert(converter = PaddedChar3Converter.class)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryAccessRuleId() {
        return PageDirectoryAccessRuleId;
    }

    public void setPageDirectoryAccessRuleId(Integer value) {
        PageDirectoryAccessRuleId = value;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureKey.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId")
    private Integer AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private Integer DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public Integer getAncestorPageDirectoryId() {
        return AncestorPageDirectoryId;
    }

    public void setAncestorPageDirectoryId(Integer value) {
        AncestorPageDirectoryId = value;
    }

    public PageDirectory getAncestorPageDirectory() {
        return AncestorPageDirectory;
    }

    public void setAncestorPageDirectory(PageDirectory value) {
        AncestorPageDirectory = value;
    }

    public Integer getDescendantPageDirectoryId() {
        return DescendantPageDirectoryId;
    }

    public void setDescendantPageDirectoryId(Integer value) {
        DescendantPageDirectoryId = value;
    }

    public PageDirectory getDescendantPageDirectory() {
        return DescendantPageDirectory;
    }

    public void setDescendantPageDirectory(PageDirectory value) {
        DescendantPageDirectory = value;
    }

    public int getDistance() {
        return Distance;
    }

    public void setDistance(int value) {
        Distance = value;
    }

    public static class PageDirectoryClosureKey implements Serializable {
        private Integer AncestorPageDirectoryId;
        private Integer DescendantPageDirectoryId;

        public PageDirectoryClosureKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageDirectoryClosureKey other
                && Objects.equals(AncestorPageDirectoryId, other.AncestorPageDirectoryId)
                && Objects.equals(DescendantPageDirectoryId, other.DescendantPageDirectoryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
        }
    }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private Integer PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryLocaleId() {
        return PageDirectoryLocaleId;
    }

    public void setPageDirectoryLocaleId(Integer value) {
        PageDirectoryLocaleId = value;
    }

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
    }

    public Integer getLocaleId() {
        return LocaleId;
    }

    public void setLocaleId(Integer value) {
        LocaleId = value;
    }

    public Locale getLocale() {
        return Locale;
    }

    public void setLocale(Locale value) {
        Locale = value;
    }

    public String getUrlPath() {
        return UrlPath;
    }

    public void setUrlPath(String value) {
        UrlPath = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    public Integer getPageDirectoryId() {
        return PageDirectoryId;
    }

    public void setPageDirectoryId(Integer value) {
        PageDirectoryId = value;
    }

    public PageDirectory getPageDirectory() {
        return PageDirectory;
    }

    public void setPageDirectory(PageDirectory value) {
        PageDirectory = value;
    }

    public int getDepth() {
        return Depth;
    }

    public void setDepth(int value) {
        Depth = value;
    }

    public String getFullUrlPath() {
        return FullUrlPath;
    }

    public void setFullUrlPath(String value) {
        FullUrlPath = value;
    }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        PageGroupId = value;
    }

    public String getGroupName() {
        return GroupName;
    }

    public void setGroupName(String value) {
        GroupName = value;
    }

    public Integer getParentGroupId() {
        return ParentGroupId;
    }

    public void setParentGroupId(Integer value) {
        ParentGroupId = value;
    }

    public PageGroup getParentPageGroup() {
        return ParentPageGroup;
    }

    public void setParentPageGroup(PageGroup value) {
        ParentPageGroup = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public List<PageGroupItem> getPageGroupItems() {
        return PageGroupItems;
    }

    public void setPageGroupItems(List<PageGroupItem> value) {
        PageGroupItems = value;
    }

    public List<PageGroup> getChildPageGroups() {
        return ChildPageGroups;
    }

    public void setChildPageGroups(List<PageGroup> value) {
        ChildPageGroups = value;
    }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemKey.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public Integer getPageGroupId() {
        return PageGroupId;
    }

    public void setPageGroupId(Integer value) {
        PageGroupId = value;
    }

    public PageGroup getPageGroup() {
        return PageGroup;
    }

    public void setPageGroup(PageGroup value) {
        PageGroup = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        Ordering = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public static class PageGroupItemKey implements Serializable {
        private Integer PageId;
        private Integer PageGroupId;

        public PageGroupItemKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageGroupItemKey other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(PageGroupId, other.PageGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PageGroupId);
        }
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryKey.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Short getPublishStatusQueryId() {
        return PublishStatusQueryId;
    }

    public void setPublishStatusQueryId(Short value) {
        PublishStatusQueryId = value;
    }

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        PageVersionId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        PageVersion = value;
    }

    public static class PagePublishStatusQueryKey implements Serializable {
        private Integer PageId;
        private Short PublishStatusQueryId;

        public PagePublishStatusQueryKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PagePublishStatusQueryKey other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(PublishStatusQueryId, other.PublishStatusQueryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PublishStatusQueryId);
        }
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagKey.class)
public class PageTag {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        TagId = value;
    }

    public Tag getTag() {
        return Tag;
    }

    public void setTag(Tag value) {
        Tag = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public static class PageTagKey implements Serializable {
        private Integer PageId;
        private Integer TagId;

        public PageTagKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof PageTagKey other
                && Objects.equals(PageId, other.PageId)
                && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, TagId);
        }
    }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    @Convert(converter = PaddedChar6Converter.class)
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String CustomEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        PageTemplateId = value;
    }

    public int getPageTypeId() {
        return PageTypeId;
    }

    public void setPageTypeId(int value) {
        PageTypeId = value;
    }

    public String getFileName() {
        return FileName;
    }

    public void setFileName(String value) {
        FileName = value;
    }

    public String getFullPath() {
        return FullPath;
    }

    public void setFullPath(String value) {
        FullPath = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public String getDescription() {
        return Description;
    }

    public void setDescription(String value) {
        Description = value;
    }

    public String getCustomEntityDefinitionCode() {
        return CustomEntityDefinitionCode;
    }

    public void setCustomEntityDefinitionCode(String value) {
        CustomEntityDefinitionCode = value;
    }

    public String getCustomEntityModelType() {
        return CustomEntityModelType;
    }

    public void setCustomEntityModelType(String value) {
        CustomEntityModelType = value;
    }

    public boolean isIsArchived() {
        return IsArchived;
    }

    public void setIsArchived(boolean value) {
        IsArchived = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public List<PageTemplateRegion> getPageTemplateRegions() {
        return PageTemplateRegions;
    }

    public void setPageTemplateRegions(List<PageTemplateRegion> value) {
        PageTemplateRegions = value;
    }

    public List<PageVersion> getPageVersions() {
        return PageVersions;
    }

    public void setPageVersions(List<PageVersion> value) {
        PageVersions = value;
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer value) {
        PageTemplateRegionId = value;
    }

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        PageTemplateId = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        PageTemplate = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public boolean isIsCustomEntityRegion() {
        return IsCustomEntityRegion;
    }

    public void setIsCustomEntityRegion(boolean value) {
        IsCustomEntityRegion = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        PageVersionBlocks = value;
    }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer PageVersionId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title;

    @Column(name = "MetaDescription", length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        PageVersionId = value;
    }

    public Integer getPageId() {
        return PageId;
    }

    public void setPageId(Integer value) {
        PageId = value;
    }

    public Page getPage() {
        return Page;
    }

    public void setPage(Page value) {
        Page = value;
    }

    public Integer getPageTemplateId() {
        return PageTemplateId;
    }

    public void setPageTemplateId(Integer value) {
        PageTemplateId = value;
    }

    public PageTemplate getPageTemplate() {
        return PageTemplate;
    }

    public void setPageTemplate(PageTemplate value) {
        PageTemplate = value;
    }

    public int getDisplayVersion() {
        return DisplayVersion;
    }

    public void setDisplayVersion(int value) {
        DisplayVersion = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public String getMetaDescription() {
        return MetaDescription;
    }

    public void setMetaDescription(String value) {
        MetaDescription = value;
    }

    public int getWorkFlowStatusId() {
        return WorkFlowStatusId;
    }

    public void setWorkFlowStatusId(int value) {
        WorkFlowStatusId = value;
    }

    public boolean isExcludeFromSitemap() {
        return ExcludeFromSitemap;
    }

    public void setExcludeFromSitemap(boolean value) {
        ExcludeFromSitemap = value;
    }

    public String getOpenGraphTitle() {
        return OpenGraphTitle;
    }

    public void setOpenGraphTitle(String value) {
        OpenGraphTitle = value;
    }

    public String getOpenGraphDescription() {
        return OpenGraphDescription;
    }

    public void setOpenGraphDescription(String value) {
        OpenGraphDescription = value;
    }

    public Integer getOpenGraphImageId() {
        return OpenGraphImageId;
    }

    public void setOpenGraphImageId(Integer value) {
        OpenGraphImageId = value;
    }

    public ImageAsset getOpenGraphImageAsset() {
        return OpenGraphImageAsset;
    }

    public void setOpenGraphImageAsset(ImageAsset value) {
        OpenGraphImageAsset = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() {
        return PagePublishStatusQueries;
    }

    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) {
        PagePublishStatusQueries = value;
    }

    public List<PageVersionBlock> getPageVersionBlocks() {
        return PageVersionBlocks;
    }

    public void setPageVersionBlocks(List<PageVersionBlock> value) {
        PageVersionBlocks = value;
    }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", referencedColumnName = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", referencedColumnName = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public Integer getPageVersionBlockId() {
        return PageVersionBlockId;
    }

    public void setPageVersionBlockId(Integer value) {
        PageVersionBlockId = value;
    }

    public Integer getPageVersionId() {
        return PageVersionId;
    }

    public void setPageVersionId(Integer value) {
        PageVersionId = value;
    }

    public PageVersion getPageVersion() {
        return PageVersion;
    }

    public void setPageVersion(PageVersion value) {
        PageVersion = value;
    }

    public Integer getPageTemplateRegionId() {
        return PageTemplateRegionId;
    }

    public void setPageTemplateRegionId(Integer value) {
        PageTemplateRegionId = value;
    }

    public PageTemplateRegion getPageTemplateRegion() {
        return PageTemplateRegion;
    }

    public void setPageTemplateRegion(PageTemplateRegion value) {
        PageTemplateRegion = value;
    }

    public Integer getPageBlockTypeId() {
        return PageBlockTypeId;
    }

    public void setPageBlockTypeId(Integer value) {
        PageBlockTypeId = value;
    }

    public PageBlockType getPageBlockType() {
        return PageBlockType;
    }

    public void setPageBlockType(PageBlockType value) {
        PageBlockType = value;
    }

    public String getSerializedData() {
        return SerializedData;
    }

    public void setSerializedData(String value) {
        SerializedData = value;
    }

    public int getOrdering() {
        return Ordering;
    }

    public void setOrdering(int value) {
        Ordering = value;
    }

    public Integer getPageBlockTypeTemplateId() {
        return PageBlockTypeTemplateId;
    }

    public void setPageBlockTypeTemplateId(Integer value) {
        PageBlockTypeTemplateId = value;
    }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() {
        return PageBlockTypeTemplate;
    }

    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) {
        PageBlockTypeTemplate = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }

    public LocalDateTime getUpdateDate() {
        return UpdateDate;
    }

    public void setUpdateDate(LocalDateTime value) {
        UpdateDate = value;
    }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    @Convert(converter = PaddedChar6Converter.class)
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    @Convert(converter = PaddedChar6Converter.class)
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        PermissionId = value;
    }

    public String getEntityDefinitionCode() {
        return EntityDefinitionCode;
    }

    public void setEntityDefinitionCode(String value) {
        EntityDefinitionCode = value;
    }

    public String getPermissionCode() {
        return PermissionCode;
    }

    public void setPermissionCode(String value) {
        PermissionCode = value;
    }

    public List<RolePermission> getRolePermissions() {
        return RolePermissions;
    }

    public void setRolePermissions(List<RolePermission> value) {
        RolePermissions = value;
    }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title;

    @Column(name = "RoleCode", length = 3)
    @Convert(converter = PaddedChar3Converter.class)
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    @Convert(converter = PaddedChar3Converter.class)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        Title = value;
    }

    public String getRoleCode() {
        return RoleCode;
    }

    public void setRoleCode(String value) {
        RoleCode = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
    }

    public List<RolePermission> getRolePermissions() {
        return RolePermissions;
    }

    public void setRolePermissions(List<RolePermission> value) {
        RolePermissions = value;
    }

    public List<PageAccessRule> getPageAccessRules() {
        return PageAccessRules;
    }

    public void setPageAccessRules(List<PageAccessRule> value) {
        PageAccessRules = value;
    }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() {
        return PageDirectoryAccessRules;
    }

    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) {
        PageDirectoryAccessRules = value;
    }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionKey.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", referencedColumnName = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public Integer getPermissionId() {
        return PermissionId;
    }

    public void setPermissionId(Integer value) {
        PermissionId = value;
    }

    public Permission getPermission() {
        return Permission;
    }

    public void setPermission(Permission value) {
        Permission = value;
    }

    public static class RolePermissionKey implements Serializable {
        private Integer RoleId;
        private Integer PermissionId;

        public RolePermissionKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof RolePermissionKey other
                && Objects.equals(RoleId, other.RoleId)
                && Objects.equals(PermissionId, other.PermissionId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(RoleId, PermissionId);
        }
    }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getTagId() {
        return TagId;
    }

    public void setTagId(Integer value) {
        TagId = value;
    }

    public String getTagText() {
        return TagText;
    }

    public void setTagText(String value) {
        TagText = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private Integer UserId;

    @Column(name = "FirstName", length = 32)
    private String FirstName;

    @Column(name = "LastName", length = 32)
    private String LastName;

    @Column(name = "DisplayName", length = 150)
    private String DisplayName;

    @Column(name = "Email", length = 150)
    private String Email;

    @Column(name = "UniqueEmail", length = 150)
    private String UniqueEmail;

    @Column(name = "Username", nullable = false, length = 150)
    private String Username;

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String UniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", referencedColumnName = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    @Convert(converter = PaddedChar3Converter.class)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        UserId = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        LastName = value;
    }

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String value) {
        DisplayName = value;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String value) {
        Email = value;
    }

    public String getUniqueEmail() {
        return UniqueEmail;
    }

    public void setUniqueEmail(String value) {
        UniqueEmail = value;
    }

    public String getUsername() {
        return Username;
    }

    public void setUsername(String value) {
        Username = value;
    }

    public String getUniqueUsername() {
        return UniqueUsername;
    }

    public void setUniqueUsername(String value) {
        UniqueUsername = value;
    }

    public Integer getEmailDomainId() {
        return EmailDomainId;
    }

    public void setEmailDomainId(Integer value) {
        EmailDomainId = value;
    }

    public EmailDomain getEmailDomain() {
        return EmailDomain;
    }

    public void setEmailDomain(EmailDomain value) {
        EmailDomain = value;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String value) {
        Password = value;
    }

    public Integer getPasswordHashVersion() {
        return PasswordHashVersion;
    }

    public void setPasswordHashVersion(Integer value) {
        PasswordHashVersion = value;
    }

    public String getSecurityStamp() {
        return SecurityStamp;
    }

    public void setSecurityStamp(String value) {
        SecurityStamp = value;
    }

    public LocalDateTime getDeletedDate() {
        return DeletedDate;
    }

    public void setDeletedDate(LocalDateTime value) {
        DeletedDate = value;
    }

    public LocalDateTime getDeactivatedDate() {
        return DeactivatedDate;
    }

    public void setDeactivatedDate(LocalDateTime value) {
        DeactivatedDate = value;
    }

    public LocalDateTime getLastPasswordChangeDate() {
        return LastPasswordChangeDate;
    }

    public void setLastPasswordChangeDate(LocalDateTime value) {
        LastPasswordChangeDate = value;
    }

    public LocalDateTime getLastSignInDate() {
        return LastSignInDate;
    }

    public void setLastSignInDate(LocalDateTime value) {
        LastSignInDate = value;
    }

    public LocalDateTime getPreviousSignInDate() {
        return PreviousSignInDate;
    }

    public void setPreviousSignInDate(LocalDateTime value) {
        PreviousSignInDate = value;
    }

    public boolean isRequirePasswordChange() {
        return RequirePasswordChange;
    }

    public void setRequirePasswordChange(boolean value) {
        RequirePasswordChange = value;
    }

    public Integer getRoleId() {
        return RoleId;
    }

    public void setRoleId(Integer value) {
        RoleId = value;
    }

    public Role getRole() {
        return Role;
    }

    public void setRole(Role value) {
        Role = value;
    }

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public UserArea getUserArea() {
        return UserArea;
    }

    public void setUserArea(UserArea value) {
        UserArea = value;
    }

    public Boolean getIsSystemAccount() {
        return IsSystemAccount;
    }

    public void setIsSystemAccount(Boolean value) {
        IsSystemAccount = value;
    }

    public LocalDateTime getAccountVerifiedDate() {
        return AccountVerifiedDate;
    }

    public void setAccountVerifiedDate(LocalDateTime value) {
        AccountVerifiedDate = value;
    }

    public LocalDateTime getCreateDate() {
        return CreateDate;
    }

    public void setCreateDate(LocalDateTime value) {
        CreateDate = value;
    }

    public Integer getCreatorId() {
        return CreatorId;
    }

    public void setCreatorId(Integer value) {
        CreatorId = value;
    }

    public User getCreator() {
        return Creator;
    }

    public void setCreator(User value) {
        Creator = value;
    }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", length = 3)
    private String UserAreaCode;

    @Column(name = "Name", length = 20)
    private String Name;

    @OneToMany(mappedBy = "UserArea")
    private List<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() {
        return UserAreaCode;
    }

    public void setUserAreaCode(String value) {
        UserAreaCode = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public List<User> getUsers() {
        return Users;
    }

    public void setUsers(List<User> value) {
        Users = value;
    }

    public List<PageAccessRule> getPageAccessRules() {
        return PageAccessRules;
    }

    public void setPageAccessRules(List<PageAccessRule> value) {
        PageAccessRules = value;
    }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() {
        return PageDirectoryAccessRules;
    }

    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) {
        PageDirectoryAccessRules = value;
    }
}
```

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class AuthenticateUserCredentialsQuery {

    public static TypedQuery<User> authenticateUserCredentials(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("""
                select u
                from User u
                where u.UserAreaCode = :userAreaCode
                and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null
                and u.UniqueUsername = :uniqueUsername
                """, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentials.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :userAreaCode
and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null
and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllActiveLocalesQuery {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("""
                select l
                from Locale l
                where l.IsActive = true
                order by l.LocaleName
                """, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```jpql
select l
from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageBlockTypeSummariesQuery {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("""
                select p
                from PageBlockType p
                where p.IsArchived = false
                order by p.Name
                """, PageBlockType.class)
            .setHint("eclipselink.batch", "p.PageBlockTemplates");
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```jpql
select p
from PageBlockType p
where p.IsArchived = false
order by p.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageDirectoryRoutesQuery {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("""
                select d
                from PageDirectory d
                """, PageDirectory.class)
            .setHint("eclipselink.batch", "d.AccessRules")
            .setHint("eclipselink.batch", "d.PageDirectoryLocales");
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupMicroSummariesQuery {

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("""
                select g.GroupName as Name, g.PageGroupId as PageGroupId, g.ParentGroupId as ParentGroupId
                from PageGroup g
                order by g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```jpql
select g.GroupName as Name, g.PageGroupId as PageGroupId, g.ParentGroupId as ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAllPageGroupSummariesQuery {

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("""
                select g as PageGroup, c as Creator,
                (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
                from PageGroup g
                inner join g.Creator c
                order by g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```jpql
select g as PageGroup, c as Creator,
(select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
from PageGroup g
inner join g.Creator c
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAllPageTemplateMicroSummariesQuery {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("""
                select p
                from PageTemplate p
                where p.IsArchived = false
                order by p.FileName
                """, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```jpql
select p
from PageTemplate p
where p.IsArchived = false
order by p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetDetailsByPageIdQuery {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int PageId) {
        return em.createQuery("""
                select p
                from Page p
                where p.PageId = :PageId
                """, Page.class)
            .setParameter("PageId", PageId)
            .setHint("eclipselink.batch", "p.AccessRules");
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```jpql
select p
from Page p
where p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageAccessRuleSetDetailsByPageIdMapInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdMapInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("""
                select d
                from PageDirectoryClosure d
                inner join fetch d.AncestorPageDirectory
                where d.DescendantPageDirectoryId = :PageDirectoryId
                and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
                order by d.Distance desc
                """, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.jpql | JpqlQuery
```jpql
select d
from PageDirectoryClosure d
inner join fetch d.AncestorPageDirectory
where d.DescendantPageDirectoryId = :PageDirectoryId
and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
order by d.Distance desc
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDetailsByIdQuery {

    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int id) {
        return em.createQuery("""
                select v
                from PageVersion v
                inner join fetch v.Creator
                inner join fetch v.PageTemplate
                inner join fetch v.Page
                left join fetch v.OpenGraphImageAsset
                where v.PageTemplate.IsArchived = false
                and v.PageId = :id
                order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
                v.CreateDate desc
                """, PageVersion.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsById.jpql | JpqlQuery
```jpql
select v
from PageVersion v
inner join fetch v.Creator
inner join fetch v.PageTemplate
inner join fetch v.Page
left join fetch v.OpenGraphImageAsset
where v.PageTemplate.IsArchived = false
and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int PageDirectoryId) {
        return em.createQuery("""
                select d
                from PageDirectory d
                where d.PageDirectoryId = :PageDirectoryId
                """, PageDirectory.class)
            .setParameter("PageDirectoryId", PageDirectoryId)
            .setHint("eclipselink.batch", "d.AccessRules");
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRulesQuery {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery("""
                select d
                from PageDirectoryClosure d
                inner join fetch d.AncestorPageDirectory
                where d.DescendantPageDirectoryId = :PageDirectoryId
                and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
                and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
                order by d.Distance desc
                """, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.jpql | JpqlQuery
```jpql
select d
from PageDirectoryClosure d
inner join fetch d.AncestorPageDirectory
where d.DescendantPageDirectoryId = :PageDirectoryId
and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
order by d.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

public final class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageDirectoryIds, String Name, String EntityDefinitionCode) {
        // An empty list would render as "IN ()"; no identity value equals Integer.MIN_VALUE.
        Collection<Integer> ids = PageDirectoryIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageDirectoryIds;
        return em.createQuery("""
                select d.PageDirectoryId as RootEntityId,
                coalesce(d.Name, d.UrlPath) as RootEntityTitle,
                concat(:Name, '') as EntityDefinitionName,
                concat(:EntityDefinitionCode, '') as EntityDefinitionCode
                from PageDirectory d
                where d.PageDirectoryId in :PageDirectoryIds
                """)
            .setParameter("PageDirectoryIds", ids)
            .setParameter("Name", Name)
            .setParameter("EntityDefinitionCode", EntityDefinitionCode);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select d.PageDirectoryId as RootEntityId,
coalesce(d.Name, d.UrlPath) as RootEntityTitle,
concat(:Name, '') as EntityDefinitionName,
concat(:EntityDefinitionCode, '') as EntityDefinitionCode
from PageDirectory d
where d.PageDirectoryId in :PageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageDirectoryTreeQuery {

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery("""
                select c as Creator, d as PageDirectory,
                (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
                from PageDirectory d
                inner join d.Creator c
                """);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```jpql
select c as Creator, d as PageDirectory,
(select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
from PageDirectory d
inner join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRegionDetailsByPageVersionIdQuery {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery("""
                select m
                from PageVersionBlock m
                where m.PageBlockType.IsArchived = false
                and m.PageVersionId = :PageVersionId
                """, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```jpql
select m
from PageVersionBlock m
where m.PageBlockType.IsArchived = false
and m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderDetailsByIdQuery {

    public static TypedQuery<PageVersion> getPageRenderDetailsById(EntityManager em, int PageId, int pageVersionId) {
        return em.createQuery("""
                select v
                from PageVersion v
                inner join fetch v.Page
                left join fetch v.OpenGraphImageAsset
                inner join fetch v.PageTemplate
                where v.PageTemplate.IsArchived = false
                and v.PageId = :PageId
                and v.PageVersionId = :pageVersionId
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("pageVersionId", pageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsById.jpql | JpqlQuery
```jpql
select v
from PageVersion v
inner join fetch v.Page
left join fetch v.OpenGraphImageAsset
inner join fetch v.PageTemplate
where v.PageTemplate.IsArchived = false
and v.PageId = :PageId
and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdGetPageBlocksQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderDetailsByIdGetPageBlocksQuery {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdGetPageBlocks(EntityManager em, int PageVersionId) {
        return em.createQuery("""
                select m
                from PageVersionBlock m
                where m.PageBlockType.IsArchived = false
                and m.PageVersionId = :PageVersionId
                """, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.jpql | JpqlQuery
```jpql
select m
from PageVersionBlock m
where m.PageBlockType.IsArchived = false
and m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.List;

public final class GetPageRenderDetailsByIdRangeQuery {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRange(EntityManager em, Collection<Integer> versionIds) {
        // An empty list would render as "IN ()"; no identity value equals Integer.MIN_VALUE.
        Collection<Integer> ids = versionIds.isEmpty() ? List.of(Integer.MIN_VALUE) : versionIds;
        return em.createQuery("""
                select m
                from PageVersionBlock m
                where m.PageBlockType.IsArchived = false
                and m.PageVersionId in :versionIds
                """, PageVersionBlock.class)
            .setParameter("versionIds", ids);
    }
}
```

FILE: GetPageRenderDetailsByIdRange.jpql | JpqlQuery
```jpql
select m
from PageVersionBlock m
where m.PageBlockType.IsArchived = false
and m.PageVersionId in :versionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRenderSummaryByIdQuery {

    public static TypedQuery<PageVersion> getPageRenderSummaryById(EntityManager em, int PageId, int pageVersionId) {
        return em.createQuery("""
                select v
                from PageVersion v
                left join fetch v.OpenGraphImageAsset
                where v.PageTemplate.IsArchived = false
                and v.PageId = :PageId
                and v.PageVersionId = :pageVersionId
                """, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("pageVersionId", pageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryById.jpql | JpqlQuery
```jpql
select v
from PageVersion v
left join fetch v.OpenGraphImageAsset
where v.PageTemplate.IsArchived = false
and v.PageId = :PageId
and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupGetPagesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRouteLookupGetPagesQuery {

    public static TypedQuery<Page> getPageRouteLookupGetPages(EntityManager em) {
        return em.createQuery("""
                select p
                from Page p
                """, Page.class)
            .setHint("eclipselink.batch", "p.AccessRules");
    }
}
```

FILE: GetPageRouteLookupGetPages.jpql | JpqlQuery
```jpql
select p
from Page p
```

FILE: GetPageRouteLookupGetPageVersionsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageRouteLookupGetPageVersionsQuery {

    public static Query getPageRouteLookupGetPageVersions(EntityManager em) {
        return em.createQuery("""
                select v.PageId as PageId, v.PageVersionId as PageVersionId, v.Title as Title,
                v.WorkFlowStatusId as WorkFlowStatusId, v.CreateDate as CreateDate,
                v.ExcludeFromSitemap as ExcludeFromSitemap, v.PageTemplateId as PageTemplateId
                from PageVersion v
                where v.PageTemplate.IsArchived = false
                """);
    }
}
```

FILE: GetPageRouteLookupGetPageVersions.jpql | JpqlQuery
```jpql
select v.PageId as PageId, v.PageVersionId as PageVersionId, v.Title as Title,
v.WorkFlowStatusId as WorkFlowStatusId, v.CreateDate as CreateDate,
v.ExcludeFromSitemap as ExcludeFromSitemap, v.PageTemplateId as PageTemplateId
from PageVersion v
where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupGetPageTemplatesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageRouteLookupGetPageTemplatesQuery {

    public static Query getPageRouteLookupGetPageTemplates(EntityManager em) {
        return em.createQuery("""
                select t.PageTemplateId as PageTemplateId,
                case when exists (select r.PageTemplateRegionId from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end as HasPageRegions,
                case when exists (select s.PageTemplateRegionId from PageTemplateRegion s where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = true) then true else false end as HasCustomEntityRegions
                from PageTemplate t
                where t.IsArchived = false
                """);
    }
}
```

FILE: GetPageRouteLookupGetPageTemplates.jpql | JpqlQuery
```jpql
select t.PageTemplateId as PageTemplateId,
case when exists (select r.PageTemplateRegionId from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end as HasPageRegions,
case when exists (select s.PageTemplateRegionId from PageTemplateRegion s where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = true) then true else false end as HasCustomEntityRegions
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupGetAccessRulesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageRouteLookupGetAccessRulesQuery {

    public static TypedQuery<PageAccessRule> getPageRouteLookupGetAccessRules(EntityManager em) {
        return em.createQuery("""
                select r
                from PageAccessRule r
                order by r.UserAreaCode, r.RoleId
                """, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupGetAccessRules.jpql | JpqlQuery
```jpql
select r
from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.List;

public final class GetPageSummariesByIdRangeQuery {

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, Collection<Integer> PageIds) {
        // An empty list would render as "IN ()"; no identity value equals Integer.MIN_VALUE.
        Collection<Integer> ids = PageIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageIds;
        return em.createQuery("""
                select p
                from PagePublishStatusQuery q
                inner join q.Page p
                where q.PublishStatusQueryId = :publishStatusQueryId
                and q.PageVersion.PageTemplate.IsArchived = false
                and q.PageId in :PageIds
                """, Page.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("PageIds", ids);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```jpql
select p
from PagePublishStatusQuery q
inner join q.Page p
where q.PublishStatusQueryId = :publishStatusQueryId
and q.PageVersion.PageTemplate.IsArchived = false
and q.PageId in :PageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageTemplateDetailsByIdQuery {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int PageTemplateId) {
        return em.createQuery("""
                select t
                from PageTemplate t
                where t.PageTemplateId = :PageTemplateId
                """, PageTemplate.class)
            .setParameter("PageTemplateId", PageTemplateId)
            .setHint("eclipselink.batch", "t.PageTemplateRegions");
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```jpql
select t
from PageTemplate t
where t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

public final class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionBlockIds, String EntityDefinitionCode, String Name) {
        // An empty list would render as "IN ()"; no identity value equals Integer.MIN_VALUE.
        Collection<Integer> ids = PageVersionBlockIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageVersionBlockIds;
        return em.createQuery("""
                select m.PageVersionBlockId as ChildEntityId,
                v.PageId as RootEntityId,
                v.Title as RootEntityTitle,
                concat(:EntityDefinitionCode, '') as EntityDefinitionCode,
                concat(:Name, '') as EntityDefinitionName,
                case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
                from PageVersionBlock m
                inner join m.PageVersion v
                inner join m.PageBlockType t
                where t.IsArchived = false
                and m.PageVersionBlockId in :PageVersionBlockIds
                """)
            .setParameter("PageVersionBlockIds", ids)
            .setParameter("EntityDefinitionCode", EntityDefinitionCode)
            .setParameter("Name", Name);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select m.PageVersionBlockId as ChildEntityId,
v.PageId as RootEntityId,
v.Title as RootEntityTitle,
concat(:EntityDefinitionCode, '') as EntityDefinitionCode,
concat(:Name, '') as EntityDefinitionName,
case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
from PageVersionBlock m
inner join m.PageVersion v
inner join m.PageBlockType t
where t.IsArchived = false
and m.PageVersionBlockId in :PageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockRenderDetailsByIdQuery {

    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery("""
                select b as PageBlock, t.FileName as BlockTypeFileName
                from PageVersionBlock b
                inner join b.PageBlockType t
                where t.IsArchived = false
                and b.PageVersionBlockId = :pageVersionBlockId
                """)
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```jpql
select b as PageBlock, t.FileName as BlockTypeFileName
from PageVersionBlock b
inner join b.PageBlockType t
where t.IsArchived = false
and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIdsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIdsQuery {

    public static Query getPageVersionBlockRenderDetailsByIdGetOrderedBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        return em.createQuery("""
                select m.PageVersionBlockId as PageVersionBlockId
                from PageVersionBlock m
                where m.PageBlockType.IsArchived = false
                and m.PageVersionId = :PageVersionId and m.PageTemplateRegionId = :PageTemplateRegionId
                order by m.Ordering
                """)
            .setParameter("PageVersionId", PageVersionId)
            .setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.jpql | JpqlQuery
```jpql
select m.PageVersionBlockId as PageVersionBlockId
from PageVersionBlock m
where m.PageBlockType.IsArchived = false
and m.PageVersionId = :PageVersionId and m.PageTemplateRegionId = :PageTemplateRegionId
order by m.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

public final class GetPageVersionEntityMicroSummariesByIdRangeQuery {

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionIds, String EntityDefinitionCode, String Name) {
        // An empty list would render as "IN ()"; no identity value equals Integer.MIN_VALUE.
        Collection<Integer> ids = PageVersionIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageVersionIds;
        return em.createQuery("""
                select v.PageVersionId as ChildEntityId,
                v.PageId as RootEntityId,
                v.Title as RootEntityTitle,
                concat(:EntityDefinitionCode, '') as EntityDefinitionCode,
                concat(:Name, '') as EntityDefinitionName,
                case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
                from PageVersion v
                where v.PageVersionId in :PageVersionIds
                """)
            .setParameter("PageVersionIds", ids)
            .setParameter("EntityDefinitionCode", EntityDefinitionCode)
            .setParameter("Name", Name);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
select v.PageVersionId as ChildEntityId,
v.PageId as RootEntityId,
v.Title as RootEntityTitle,
concat(:EntityDefinitionCode, '') as EntityDefinitionCode,
concat(:Name, '') as EntityDefinitionName,
case when exists (select q.PageId from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then false else true end as IsPreviousVersion
from PageVersion v
where v.PageVersionId in :PageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetPageVersionSummariesByPageIdQuery {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int id) {
        return em.createQuery("""
                select v
                from PageVersion v
                inner join fetch v.Creator
                inner join fetch v.PageTemplate
                left join fetch v.OpenGraphImageAsset
                where v.PageTemplate.IsArchived = false
                and v.PageId = :id
                order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
                """, PageVersion.class)
            .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```jpql
select v
from PageVersion v
inner join fetch v.Creator
inner join fetch v.PageTemplate
left join fetch v.OpenGraphImageAsset
where v.PageTemplate.IsArchived = false
and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRoleDetailsByRoleCodeQuery {

    public static TypedQuery<Role> getRoleDetailsByRoleCode(EntityManager em) {
        return em.createQuery("""
                select r
                from Role r
                where r.RoleCode is not null
                """, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCode.jpql | JpqlQuery
```jpql
select r
from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdateCurrentUserCommandByIdQuery {

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        return em.createQuery("""
                select u.Email as Email, u.FirstName as FirstName, u.LastName as LastName
                from User u
                where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null
                and u.UserId = :userId
                """)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```jpql
select u.Email as Email, u.FirstName as FirstName, u.LastName as LastName
from User u
where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null
and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageAccessRuleSetCommandByIdQuery {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                select p
                from Page p
                where p.PageId = :Id
                """, Page.class)
            .setParameter("Id", Id)
            .setHint("eclipselink.batch", "p.AccessRules");
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```jpql
select p
from Page p
where p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageCommandByIdQuery {

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                select p
                from Page p
                where p.PageId = :Id
                """, Page.class)
            .setParameter("Id", Id)
            .setHint("eclipselink.batch", "p.PageTags");
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```jpql
select p
from Page p
where p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                select d
                from PageDirectory d
                where d.PageDirectoryId = :Id
                """, PageDirectory.class)
            .setParameter("Id", Id)
            .setHint("eclipselink.batch", "d.AccessRules");
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdatePageDirectoryCommandByIdQuery {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                select d
                from PageDirectory d
                where d.PageDirectoryId = :Id
                """, PageDirectory.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageDraftVersionCommandByIdQuery {

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int Id, int draft) {
        return em.createQuery("""
                select v.MetaDescription as MetaDescription,
                v.OpenGraphDescription as OpenGraphDescription,
                v.OpenGraphImageId as OpenGraphImageId,
                v.OpenGraphTitle as OpenGraphTitle,
                v.PageId as PageId,
                case when v.ExcludeFromSitemap = false then true else false end as ShowInSiteMap,
                v.Title as Title
                from PageVersion v
                where v.PageTemplate.IsArchived = false
                and v.PageId = :Id
                and v.WorkFlowStatusId = :draft
                """)
            .setParameter("Id", Id)
            .setParameter("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```jpql
select v.MetaDescription as MetaDescription,
v.OpenGraphDescription as OpenGraphDescription,
v.OpenGraphImageId as OpenGraphImageId,
v.OpenGraphTitle as OpenGraphTitle,
v.PageId as PageId,
case when v.ExcludeFromSitemap = false then true else false end as ShowInSiteMap,
v.Title as Title
from PageVersion v
where v.PageTemplate.IsArchived = false
and v.PageId = :Id
and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageVersionBlockCommandByIdQuery {

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                select b as PageBlock, t.FileName as BlockTypeFileName
                from PageVersionBlock b
                inner join b.PageBlockType t
                where b.PageVersionBlockId = :Id
                """)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```jpql
select b as PageBlock, t.FileName as BlockTypeFileName
from PageVersionBlock b
inner join b.PageBlockType t
where b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdateUserCommandByIdQuery {

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int Id) {
        return em.createQuery("""
                select u
                from User u
                where u.DeletedDate is null
                and u.IsSystemAccount = false
                and u.UserId = :Id
                """, User.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```jpql
select u
from User u
where u.DeletedDate is null
and u.IsSystemAccount = false
and u.UserId = :Id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserDetailsByIdQuery {

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int UserId) {
        return em.createQuery("""
                select u
                from User u
                left join fetch u.Creator
                inner join fetch u.Role
                where u.UserId = :UserId
                """, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```jpql
select u
from User u
left join fetch u.Creator
inner join fetch u.Role
where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByEmailQuery {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String UserAreaCode, String email) {
        return em.createQuery("""
                select u
                from User u
                where u.UserAreaCode = :UserAreaCode
                and u.Email = :email
                """, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :UserAreaCode
and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByIdQuery {

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int UserId) {
        return em.createQuery("""
                select u
                from User u
                where u.UserId = :UserId
                """, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByUsernameQuery {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String UserAreaCode, String uniqueUsername) {
        return em.createQuery("""
                select u
                from User u
                where u.UserAreaCode = :UserAreaCode
                and u.UniqueUsername = :uniqueUsername
                """, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :UserAreaCode
and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserSummaryByIdQuery {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int UserId) {
        return em.createQuery("""
                select u
                from User u
                inner join fetch u.Role
                left join fetch u.Creator
                where u.UserId = :UserId
                """, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```jpql
select u
from User u
inner join fetch u.Role
left join fetch u.Creator
where u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ValidateUserAccountVerificationByEmailQuery {

    public static Query validateUserAccountVerificationByEmail(EntityManager em, int userId) {
        return em.createQuery("""
                select u.Email as Email
                from User u
                where u.UserId = :userId
                """)
            .setParameter("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.jpql | JpqlQuery
```jpql
select u.Email as Email
from User u
where u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (agent identity, a note on time estimates, working directory, platform, shell, current date). It was not used for the translation.",
    "The interface supplied a system reminder with the user's e-mail address. It was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink and Entity Framework Core only.",
    "All classes, the query classes included, are in the package Cofoundry.Domain.Data, the namespace of the entity classes.",
    "Query names: the handler name without 'Handler' names the query. Where a handler holds several queries, the name of the source method is appended (for example GetPageRouteLookupGetPages, ...MapInheritedRules, ...GetPageBlocks, ...GetOrderedBlockIds).",
    "Every value captured by a source query is a method parameter under its variable or property name in the spelling of the source (query.PageId -> PageId, id -> id, query.Id -> Id). This includes the locals draft and publishStatusQueryId, and definition.Name / definition.EntityDefinitionCode, which become the parameters Name / EntityDefinitionCode of the three micro summary queries.",
    "The enum WorkFlowStatus is not part of the input. Its values in the ORDER BY of GetPageDetailsById and GetPageVersionSummariesByPageId are taken from memory as Draft = 1 and Published = 4; please verify them.",
    "Queries that exist only as commented-out code were not translated: GetRegionsAsync in GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count in GetPageTemplateDetailsById. Their results are undefined variables in the input and they depend on filter extensions that are not shown.",
    "FirstOrDefaultAsync became setMaxResults(1). SingleOrDefaultAsync sets no limit, so the caller can still detect more than one row.",
    "ToPagedResultAsync in GetPageVersionSummariesByPageId is not part of the input; the query is translated unpaged and the caller can apply setFirstResult and setMaxResults.",
    "Include of a reference became a join fetch (nested references are loaded by the mapping). Include of a direct collection became the EclipseLink hint eclipselink.batch, which is therefore visible only in the Java file and not in the .jpql file. Nested collections (PageTags in GetPageDetailsById, PageTemplateRegions in GetPageRenderDetailsById, AccessRules in the inherited rules queries) load lazily on access. Collection fetch joins were avoided because they duplicate root rows and conflict with setMaxResults.",
    "Because weaving is off, EclipseLink ignores LAZY on to-one relationships and loads them eagerly with additional statements. The rows returned are the same.",
    "Foreign key columns are mapped twice, as in the source: the scalar property is writable and the relationship is read-only (insertable = false, updatable = false).",
    "The table User is mapped with a quoted name because USER is a reserved word in T-SQL.",
    "EclipseLink trims trailing blanks of CHAR columns on reading. Two attribute converters (PaddedChar3Converter, PaddedChar6Converter) restore the width of the char(3) and char(6) columns, as Entity Framework Core returns them. The primary key UserArea.UserAreaCode has no converter, since JPA does not allow one on an id, and the char(1) column PublishStatusCode is assumed never blank.",
    "User.IsSystemAccount and PageDirectory.AccessRuleViolationActionId are nullable in the database but not in the source model; they are mapped as Boolean and Integer. A NULL would make Entity Framework Core fail on materialization, while here it is returned as null. The filter IsSystemAccount = false excludes NULL as in the source.",
    "PageVersion.MetaDescription and UserArea.Name are nullable in the database although the source marks them as required; no nullable = false was written for them.",
    "datetime2 columns are mapped to LocalDateTime. The IsUtc converter of the source is assumed to set only the DateTimeKind and not to change the value.",
    "An empty id list is replaced by a list holding Integer.MIN_VALUE, because EclipseLink would otherwise render an invalid IN (). It is assumed that no identity column holds this value. An id list is bound with one parameter per element, so it must stay below the 2100 parameter limit of SQL Server.",
    "Constant values in projections are written as concat(:parameter, '') so that the parameter is selected through a function expression, which is assumed to be safer in EclipseLink than a bare parameter in the select list.",
    "Projections return Object[] rows in the order of the members in the source; counts may be returned as Long instead of int.",
    "CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not shown; they are assumed to map Creator by CreatorId and Updater by UpdaterId, with CreateDate and UpdateDate as UTC.",
    "AsNoTracking has no effect on the rows and was not translated. Triggers, DbContext configuration, SettingMap and RewriteRuleMap have no counterpart in the answer.",
    "Helper methods of the entities without mapping meaning (GetId, GetUniqueCode, IsEnabled, CanSignIn, IsAnonymousRole and similar) and the interfaces of the entities were left out."
  ]
}
```