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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.Length;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private int EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name = "";

    @Column(name = "NameHash", nullable = false, length = Length.LONG32)
    private byte[] NameHash = new byte[0];

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private Set<User> Users = new LinkedHashSet<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int value) { EmailDomainId = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { NameHash = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> value) { Users = value; }
}
```

FILE: ImageAsset.java | JavaEntity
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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName = "";

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk = "";

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension = "";

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String VerificationToken = "";

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title = "";

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UpdaterId", nullable = false, insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new LinkedHashSet<>();

    @OneToMany(mappedBy = "ImageAsset")
    private Set<ImageAssetTag> ImageAssetTags = new LinkedHashSet<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { FileNameOnDisk = value; }

    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { FileExtension = value; }

    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { VerificationToken = value; }

    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { WidthInPixels = value; }

    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { HeightInPixels = value; }

    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { DefaultAnchorLocation = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { FileSizeInBytes = value; }

    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { FileUpdateDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { UpdaterId = value; }

    public User getUpdater() { return Updater; }
    public void setUpdater(User value) { Updater = value; }

    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> value) { ImageAssetGroupItems = value; }

    public Set<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Set<ImageAssetTag> value) { ImageAssetTags = value; }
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
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName = "";

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new LinkedHashSet<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private Set<ImageAssetGroup> ChildImageAssetGroups = new LinkedHashSet<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { ParentImageAssetGroupId = value; }

    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { ParentImageAssetGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> value) { ImageAssetGroupItems = value; }

    public Set<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Set<ImageAssetGroup> value) { ChildImageAssetGroups = value; }
}
```

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemId() {
    }

    public ImageAssetGroupItemId(int imageAssetId, int imageAssetGroupId) {
        ImageAssetId = imageAssetId;
        ImageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetGroupItemId other
            && ImageAssetId == other.ImageAssetId
            && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, ImageAssetGroupId);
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
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", nullable = false, insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetGroupId", nullable = false, insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { ImageAssetGroupId = value; }

    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { ImageAssetGroup = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagId() {
    }

    public ImageAssetTagId(int imageAssetId, int tagId) {
        ImageAssetId = imageAssetId;
        TagId = tagId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetTagId other
            && ImageAssetId == other.ImageAssetId
            && TagId == other.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, TagId);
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
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", nullable = false, insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", nullable = false, insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { ImageAsset = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag = "";

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName = "";

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale")
    private Set<Locale> ChildLocales = new LinkedHashSet<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }

    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { ParentLocaleId = value; }

    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { ParentLocale = value; }

    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { IETFLanguageTag = value; }

    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { LocaleName = value; }

    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean value) { IsActive = value; }

    public Set<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Set<Locale> value) { ChildLocales = value; }
}
```

FILE: Page.java | JavaEntity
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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String PublishStatusCode = "";

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page")
    private Set<PageGroupItem> PageGroupItems = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PageTag> PageTags = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PageVersion> PageVersions = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PageAccessRule> AccessRules = new LinkedHashSet<>();

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }

    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { PublishStatusCode = value; }

    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { PublishDate = value; }

    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { LastPublishDate = value; }

    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> value) { PageGroupItems = value; }

    public Set<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Set<PageTag> value) { PageTags = value; }

    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> value) { PageVersions = value; }

    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> value) { PagePublishStatusQueries = value; }

    public Set<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageAccessRule> value) { AccessRules = value; }
}
```

FILE: PageAccessRule.java | JavaEntity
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId", nullable = false)
    private int PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { PageAccessRuleId = value; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.Length;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description", length = Length.LONG32)
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName = "";

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageBlockType")
    private Set<PageVersionBlock> PageVersionBlocks = new LinkedHashSet<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> value) { PageBlockTemplates = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { PageVersionBlocks = value; }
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
import org.hibernate.Length;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId", nullable = false)
    private int PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", nullable = false, insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description", length = Length.LONG32)
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int value) { PageBlockTypeTemplateId = value; }

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: PageDirectory.java | JavaEntity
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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private Set<Page> Pages = new LinkedHashSet<>();

    @OneToMany(mappedBy = "ParentPageDirectory")
    private Set<PageDirectory> ChildPageDirectories = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Set<PageDirectoryLocale> PageDirectoryLocales = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Set<PageDirectoryAccessRule> AccessRules = new LinkedHashSet<>();

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private Set<PageDirectoryClosure> AncestorPageDirectories = new LinkedHashSet<>();

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private Set<PageDirectoryClosure> DescendantPageDirectories = new LinkedHashSet<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { ParentPageDirectoryId = value; }

    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { ParentPageDirectory = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public Set<Page> getPages() { return Pages; }
    public void setPages(Set<Page> value) { Pages = value; }

    public Set<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Set<PageDirectory> value) { ChildPageDirectories = value; }

    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> value) { PageDirectoryLocales = value; }

    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> value) { AccessRules = value; }

    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Set<PageDirectoryClosure> value) { AncestorPageDirectories = value; }

    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Set<PageDirectoryClosure> value) { DescendantPageDirectories = value; }

    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { PageDirectoryPath = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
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
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId", nullable = false)
    private int PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { PageDirectoryAccessRuleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureId() {
    }

    public PageDirectoryClosureId(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        AncestorPageDirectoryId = ancestorPageDirectoryId;
        DescendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { AncestorPageDirectoryId = value; }

    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { DescendantPageDirectoryId = value; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageDirectoryClosureId other
            && AncestorPageDirectoryId == other.AncestorPageDirectoryId
            && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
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

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "DescendantPageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { AncestorPageDirectoryId = value; }

    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { AncestorPageDirectory = value; }

    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { DescendantPageDirectoryId = value; }

    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { DescendantPageDirectory = value; }

    public int getDistance() { return Distance; }
    public void setDistance(int value) { Distance = value; }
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
    @Column(name = "PageDirectoryLocaleId", nullable = false)
    private int PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "LocaleId", nullable = false, insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int value) { PageDirectoryLocaleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { UrlPath = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.Length;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @MapsId
    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", nullable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    @Column(name = "FullUrlPath", nullable = false, length = Length.LONG32)
    private String FullUrlPath = "";

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { PageDirectory = value; }

    public int getDepth() { return Depth; }
    public void setDepth(int value) { Depth = value; }

    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { FullUrlPath = value; }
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
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId", nullable = false)
    private int PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName = "";

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private Set<PageGroupItem> PageGroupItems = new LinkedHashSet<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private Set<PageGroup> ChildPageGroups = new LinkedHashSet<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { GroupName = value; }

    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { ParentGroupId = value; }

    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { ParentPageGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> value) { PageGroupItems = value; }

    public Set<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Set<PageGroup> value) { ChildPageGroups = value; }
}
```

FILE: PageGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PageId;
    private int PageGroupId;

    public PageGroupItemId() {
    }

    public PageGroupItemId(int pageId, int pageGroupId) {
        PageId = pageId;
        PageGroupId = pageGroupId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageGroupItemId other
            && PageId == other.PageId
            && PageGroupId == other.PageGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PageGroupId);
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
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageGroupId", nullable = false, insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { PageGroupId = value; }

    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { PageGroup = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryId() {
    }

    public PagePublishStatusQueryId(int pageId, short publishStatusQueryId) {
        PageId = pageId;
        PublishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { PublishStatusQueryId = value; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PagePublishStatusQueryId other
            && PageId == other.PageId
            && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PublishStatusQueryId);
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

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", nullable = false, insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { PublishStatusQueryId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }
}
```

FILE: PageTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int PageId;
    private int TagId;

    public PageTagId() {
    }

    public PageTagId(int pageId, int tagId) {
        PageId = pageId;
        TagId = tagId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageTagId other
            && PageId == other.PageId
            && TagId == other.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, TagId);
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
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", nullable = false, insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
}
```

FILE: PageTemplate.java | JavaEntity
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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.Length;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName = "";

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath = "";

    @Column(name = "Name", nullable = false, length = 100)
    private String Name = "";

    @Column(name = "Description", length = Length.LONG32)
    private String Description;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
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
    private Set<PageTemplateRegion> PageTemplateRegions = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageTemplate")
    private Set<PageVersion> PageVersions = new LinkedHashSet<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { PageTypeId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { FileName = value; }

    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { FullPath = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { Description = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { CustomEntityDefinitionCode = value; }

    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { CustomEntityModelType = value; }

    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public Set<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> value) { PageTemplateRegions = value; }

    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> value) { PageVersions = value; }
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
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", nullable = false, insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private Set<PageVersionBlock> PageVersionBlocks = new LinkedHashSet<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { IsCustomEntityRegion = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { PageVersionBlocks = value; }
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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.Length;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", nullable = false, insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title = "";

    @Column(name = "MetaDescription", nullable = false, length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription", length = Length.LONG32)
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageVersion")
    private Set<PageVersionBlock> PageVersionBlocks = new LinkedHashSet<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { Page = value; }

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { PageTemplate = value; }

    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { DisplayVersion = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { MetaDescription = value; }

    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { WorkFlowStatusId = value; }

    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { ExcludeFromSitemap = value; }

    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { OpenGraphTitle = value; }

    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { OpenGraphDescription = value; }

    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { OpenGraphImageId = value; }

    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { OpenGraphImageAsset = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> value) { PagePublishStatusQueries = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { PageVersionBlocks = value; }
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
import org.hibernate.Length;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId", nullable = false)
    private int PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", nullable = false, insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateRegionId", nullable = false, insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", nullable = false, insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false, length = Length.LONG32)
    private String SerializedData = "";

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { PageVersionBlockId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { PageVersionId = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { PageVersion = value; }

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { PageTemplateRegionId = value; }

    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { PageTemplateRegion = value; }

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { PageBlockType = value; }

    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { SerializedData = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { Ordering = value; }

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { PageBlockTypeTemplateId = value; }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { PageBlockTypeTemplate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { UpdateDate = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode = "";

    @OneToMany(mappedBy = "Permission")
    private Set<RolePermission> RolePermissions = new LinkedHashSet<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }

    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { EntityDefinitionCode = value; }

    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { PermissionCode = value; }

    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> value) { RolePermissions = value; }
}
```

FILE: Role.java | JavaEntity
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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title = "";

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "RoleCode", length = 3)
    private String RoleCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private Set<RolePermission> RolePermissions = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Role")
    private Set<PageAccessRule> PageAccessRules = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Role")
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new LinkedHashSet<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { Title = value; }

    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { RoleCode = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> value) { RolePermissions = value; }

    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> value) { PageAccessRules = value; }

    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> value) { PageDirectoryAccessRules = value; }
}
```

FILE: RolePermissionId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int RoleId;
    private int PermissionId;

    public RolePermissionId() {
    }

    public RolePermissionId(int roleId, int permissionId) {
        RoleId = roleId;
        PermissionId = permissionId;
    }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }

    @Override
    public boolean equals(Object o) {
        return o instanceof RolePermissionId other
            && RoleId == other.RoleId
            && PermissionId == other.PermissionId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(RoleId, PermissionId);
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

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", nullable = false, insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PermissionId", nullable = false, insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { PermissionId = value; }

    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { Permission = value; }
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
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int value) { TagId = value; }

    public String getTagText() { return TagText; }
    public void setTagText(String value) { TagText = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }
}
```

FILE: User.java | JavaEntity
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
import org.hibernate.Length;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "`User`", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
    private int UserId;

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
    private String Username = "";

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String UniqueUsername = "";

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password", length = Length.LONG32)
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false, length = Length.LONG32)
    private String SecurityStamp = "";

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
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", nullable = false, insertable = false, updatable = false)
    private Role Role;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "IsSystemAccount", nullable = false)
    private boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int value) { UserId = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { LastName = value; }

    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { DisplayName = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { Email = value; }

    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { UniqueEmail = value; }

    public String getUsername() { return Username; }
    public void setUsername(String value) { Username = value; }

    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { UniqueUsername = value; }

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { EmailDomainId = value; }

    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { EmailDomain = value; }

    public String getPassword() { return Password; }
    public void setPassword(String value) { Password = value; }

    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { PasswordHashVersion = value; }

    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { SecurityStamp = value; }

    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { DeletedDate = value; }

    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { DeactivatedDate = value; }

    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { LastPasswordChangeDate = value; }

    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { LastSignInDate = value; }

    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { PreviousSignInDate = value; }

    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { RequirePasswordChange = value; }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { Role = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { UserArea = value; }

    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean value) { IsSystemAccount = value; }

    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { AccountVerifiedDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { Creator = value; }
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
import java.util.LinkedHashSet;
import java.util.Set;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @Column(name = "Name", nullable = false, length = 20)
    private String Name = "";

    @OneToMany(mappedBy = "UserArea")
    private Set<User> Users = new LinkedHashSet<>();

    @OneToMany(mappedBy = "UserArea")
    private Set<PageAccessRule> PageAccessRules = new LinkedHashSet<>();

    @OneToMany(mappedBy = "UserArea")
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new LinkedHashSet<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { UserAreaCode = value; }

    public String getName() { return Name; }
    public void setName(String value) { Name = value; }

    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> value) { Users = value; }

    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> value) { PageAccessRules = value; }

    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> value) { PageDirectoryAccessRules = value; }
}
```

FILE: AuthenticateUserCredentials.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentials {

    public static TypedQuery<User> authenticateUserCredentials(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            select u
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentials.jpql | JpqlQuery
```sql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = """
            select l
            from Locale l
            where l.IsActive = true
            order by l.LocaleName
            """;
        return em.createQuery(jpql, Locale.class)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```sql
select l
from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = """
            select t
            from PageBlockType t
            left join fetch t.PageBlockTemplates
            where t.IsArchived = false
            order by t.Name
            """;
        return em.createQuery(jpql, PageBlockType.class)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```sql
select t
from PageBlockType t
left join fetch t.PageBlockTemplates
where t.IsArchived = false
order by t.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        String jpql = """
            select d
            from PageDirectory d
            left join fetch d.AccessRules
            left join fetch d.PageDirectoryLocales
            """;
        return em.createQuery(jpql, PageDirectory.class)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```sql
select d
from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {

    /** Columns: Name, PageGroupId, ParentGroupId. */
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        String jpql = """
            select g.GroupName, g.PageGroupId, g.ParentGroupId
            from PageGroup g
            order by g.GroupName
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```sql
select g.GroupName, g.PageGroupId, g.ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {

    /** Columns: PageGroup, Creator, NumPages. */
    public static Query getAllPageGroupSummaries(EntityManager em) {
        String jpql = """
            select g,
                   c,
                   (select count(*) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
            from PageGroup g
            join g.Creator c
            order by g.GroupName
            """;
        return em.createQuery(jpql)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```sql
select g,
       c,
       (select count(*) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
from PageGroup g
join g.Creator c
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = """
            select p
            from PageTemplate p
            where p.IsArchived = false
            order by p.FileName
            """;
        return em.createQuery(jpql, PageTemplate.class)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```sql
select p
from PageTemplate p
where p.IsArchived = false
order by p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = """
            select p
            from Page p
            left join fetch p.AccessRules
            where p.PageId = :pageId
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("pageId", pageId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```sql
select p
from Page p
left join fetch p.AccessRules
where p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            select d
            from PageDirectoryClosure d
            join fetch d.AncestorPageDirectory a
            left join fetch a.AccessRules
            left join fetch a.PageDirectoryPath
            where d.DescendantPageDirectoryId = :pageDirectoryId
              and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
            order by d.Distance desc
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdMapInheritedRules.jpql | JpqlQuery
```sql
select d
from PageDirectoryClosure d
join fetch d.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where d.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
order by d.Distance desc
```

FILE: GetPageDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById {

    /** WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4. */
    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int id) {
        String jpql = """
            select v
            from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            join fetch v.Page p
            join fetch p.Creator
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            left join fetch v.OpenGraphImageAsset o
            left join fetch o.Creator
            where t.IsArchived = false
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
                     v.CreateDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true)
            .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsById.jpql | JpqlQuery
```sql
select v
from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
join fetch v.Page p
join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset o
left join fetch o.Creator
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = """
            select d
            from PageDirectory d
            left join fetch d.AccessRules
            where d.PageDirectoryId = :pageDirectoryId
            """;
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("pageDirectoryId", pageDirectoryId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```sql
select d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            select d
            from PageDirectoryClosure d
            join fetch d.AncestorPageDirectory a
            left join fetch a.AccessRules
            left join fetch a.PageDirectoryPath
            where d.DescendantPageDirectoryId = :pageDirectoryId
              and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
              and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
            order by d.Distance desc
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
            .setParameter("pageDirectoryId", pageDirectoryId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdMapInheritedRules.jpql | JpqlQuery
```sql
select d
from PageDirectoryClosure d
join fetch d.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where d.DescendantPageDirectoryId = :pageDirectoryId
  and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
  and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId)
order by d.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRange {

    /** Columns: RootEntityId, RootEntityTitle, EntityDefinitionName, EntityDefinitionCode. */
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(
            EntityManager em,
            Collection<Integer> pageDirectoryIds,
            String definitionName,
            String entityDefinitionCode) {
        String jpql = """
            select d.PageDirectoryId,
                   coalesce(d.Name, d.UrlPath),
                   cast(:definitionName as String),
                   cast(:entityDefinitionCode as String)
            from PageDirectory d
            where d.PageDirectoryId in :pageDirectoryIds
            """;
        return em.createQuery(jpql)
            .setParameter("pageDirectoryIds", pageDirectoryIds)
            .setParameter("definitionName", definitionName)
            .setParameter("entityDefinitionCode", entityDefinitionCode);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```sql
select d.PageDirectoryId,
       coalesce(d.Name, d.UrlPath),
       cast(:definitionName as String),
       cast(:entityDefinitionCode as String)
from PageDirectory d
where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {

    /** Columns: Creator, PageDirectory, NumPages. */
    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = """
            select c,
                   d,
                   (select count(*) from Page p where p.PageDirectoryId = d.PageDirectoryId)
            from PageDirectory d
            join d.Creator c
            """;
        return em.createQuery(jpql)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```sql
select c,
       d,
       (select count(*) from Page p where p.PageDirectoryId = d.PageDirectoryId)
from PageDirectory d
join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionId {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionId(EntityManager em, int pageVersionId) {
        String jpql = """
            select b
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```sql
select b
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryPage.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryPage {

    /** The filter on the primary key leaves at most one PageVersion, so no row limit is needed. */
    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryPage(EntityManager em, int pageId, int pageVersionId) {
        String jpql = """
            select v
            from PageVersion v
            join fetch v.Page
            left join fetch v.OpenGraphImageAsset
            join fetch v.PageTemplate t
            left join fetch t.PageTemplateRegions
            where t.IsArchived = false
              and v.PageId = :pageId
              and v.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryPage.jpql | JpqlQuery
```sql
select v
from PageVersion v
join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdGetPageBlocks {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdGetPageBlocks(EntityManager em, int pageVersionId) {
        String jpql = """
            select b
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageRenderDetailsByIdGetPageBlocks.jpql | JpqlQuery
```sql
select b
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRange {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRange(EntityManager em, Collection<Integer> versionIds) {
        String jpql = """
            select b
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId in :versionIds
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("versionIds", versionIds)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageRenderDetailsByIdRange.jpql | JpqlQuery
```sql
select b
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId in :versionIds
```

FILE: GetPageRenderSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryById {

    public static TypedQuery<PageVersion> getPageRenderSummaryById(EntityManager em, int pageId, int pageVersionId) {
        String jpql = """
            select v
            from PageVersion v
            left join fetch v.OpenGraphImageAsset
            join v.PageTemplate t
            where t.IsArchived = false
              and v.PageId = :pageId
              and v.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId)
            .setHint("org.hibernate.readOnly", true)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryById.jpql | JpqlQuery
```sql
select v
from PageVersion v
left join fetch v.OpenGraphImageAsset
join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupGetPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetPages {

    public static TypedQuery<Page> getPageRouteLookupGetPages(EntityManager em) {
        String jpql = """
            select p
            from Page p
            left join fetch p.AccessRules
            """;
        return em.createQuery(jpql, Page.class)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageRouteLookupGetPages.jpql | JpqlQuery
```sql
select p
from Page p
left join fetch p.AccessRules
```

FILE: GetPageRouteLookupGetPageVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageVersions {

    /** Columns: PageId, PageVersionId, Title, WorkFlowStatusId, CreateDate, ExcludeFromSitemap, PageTemplateId. */
    public static Query getPageRouteLookupGetPageVersions(EntityManager em) {
        String jpql = """
            select v.PageId,
                   v.PageVersionId,
                   v.Title,
                   v.WorkFlowStatusId,
                   v.CreateDate,
                   v.ExcludeFromSitemap,
                   v.PageTemplateId
            from PageVersion v
            join v.PageTemplate t
            where t.IsArchived = false
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupGetPageVersions.jpql | JpqlQuery
```sql
select v.PageId,
       v.PageVersionId,
       v.Title,
       v.WorkFlowStatusId,
       v.CreateDate,
       v.ExcludeFromSitemap,
       v.PageTemplateId
from PageVersion v
join v.PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupGetPageTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupGetPageTemplates {

    /** Columns: PageTemplateId, HasPageRegions, HasCustomEntityRegions. */
    public static Query getPageRouteLookupGetPageTemplates(EntityManager em) {
        String jpql = """
            select t.PageTemplateId,
                   case when exists (select 1 from PageTemplateRegion s where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = false) then true else false end,
                   case when exists (select 1 from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) then true else false end
            from PageTemplate t
            where t.IsArchived = false
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupGetPageTemplates.jpql | JpqlQuery
```sql
select t.PageTemplateId,
       case when exists (select 1 from PageTemplateRegion s where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = false) then true else false end,
       case when exists (select 1 from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = true) then true else false end
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupGetAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupGetAccessRules {

    public static TypedQuery<PageAccessRule> getPageRouteLookupGetAccessRules(EntityManager em) {
        String jpql = """
            select r
            from PageAccessRule r
            order by r.UserAreaCode, r.RoleId
            """;
        return em.createQuery(jpql, PageAccessRule.class)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageRouteLookupGetAccessRules.jpql | JpqlQuery
```sql
select r
from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRange {

    /** The source always passes (short)PublishStatusQuery.Latest as publishStatusQueryId. */
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        String jpql = """
            select pg
            from PagePublishStatusQuery q
            join q.Page pg
            join fetch pg.Creator
            join q.PageVersion v
            join v.PageTemplate t
            where q.PublishStatusQueryId = :publishStatusQueryId
              and t.IsArchived = false
              and q.PageId in :pageIds
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("pageIds", pageIds)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```sql
select pg
from PagePublishStatusQuery q
join q.Page pg
join fetch pg.Creator
join q.PageVersion v
join v.PageTemplate t
where q.PublishStatusQueryId = :publishStatusQueryId
  and t.IsArchived = false
  and q.PageId in :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = """
            select t
            from PageTemplate t
            left join fetch t.PageTemplateRegions
            where t.PageTemplateId = :pageTemplateId
            """;
        return em.createQuery(jpql, PageTemplate.class)
            .setParameter("pageTemplateId", pageTemplateId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```sql
select t
from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {

    /** Columns: ChildEntityId, RootEntityId, RootEntityTitle, EntityDefinitionCode, EntityDefinitionName, IsPreviousVersion. */
    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(
            EntityManager em,
            Collection<Integer> pageVersionBlockIds,
            String entityDefinitionCode,
            String definitionName) {
        String jpql = """
            select b.PageVersionBlockId,
                   v.PageId,
                   v.Title,
                   cast(:entityDefinitionCode as String),
                   cast(:definitionName as String),
                   case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end
            from PageVersionBlock b
            join b.PageBlockType t
            join b.PageVersion v
            where t.IsArchived = false
              and b.PageVersionBlockId in :pageVersionBlockIds
            """;
        return em.createQuery(jpql)
            .setParameter("pageVersionBlockIds", pageVersionBlockIds)
            .setParameter("entityDefinitionCode", entityDefinitionCode)
            .setParameter("definitionName", definitionName);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```sql
select b.PageVersionBlockId,
       v.PageId,
       v.Title,
       cast(:entityDefinitionCode as String),
       cast(:definitionName as String),
       case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end
from PageVersionBlock b
join b.PageBlockType t
join b.PageVersion v
where t.IsArchived = false
  and b.PageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {

    /** Columns: PageBlock, BlockTypeFileName. */
    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        String jpql = """
            select b, t.FileName
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionBlockId = :pageVersionBlockId
            """;
        return em.createQuery(jpql)
            .setParameter("pageVersionBlockId", pageVersionBlockId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```sql
select b, t.FileName
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds {

    /** Column: PageVersionBlockId. */
    public static Query getPageVersionBlockRenderDetailsByIdGetOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = """
            select b.PageVersionBlockId
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionId = :pageVersionId
              and b.PageTemplateRegionId = :pageTemplateRegionId
            order by b.Ordering
            """;
        return em.createQuery(jpql)
            .setParameter("pageVersionId", pageVersionId)
            .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdGetOrderedBlockIds.jpql | JpqlQuery
```sql
select b.PageVersionBlockId
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionId = :pageVersionId
  and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRange {

    /** Columns: ChildEntityId, RootEntityId, RootEntityTitle, EntityDefinitionCode, EntityDefinitionName, IsPreviousVersion. */
    public static Query getPageVersionEntityMicroSummariesByIdRange(
            EntityManager em,
            Collection<Integer> pageVersionIds,
            String entityDefinitionCode,
            String definitionName) {
        String jpql = """
            select v.PageVersionId,
                   v.PageId,
                   v.Title,
                   cast(:entityDefinitionCode as String),
                   cast(:definitionName as String),
                   case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end
            from PageVersion v
            where v.PageVersionId in :pageVersionIds
            """;
        return em.createQuery(jpql)
            .setParameter("pageVersionIds", pageVersionIds)
            .setParameter("entityDefinitionCode", entityDefinitionCode)
            .setParameter("definitionName", definitionName);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```sql
select v.PageVersionId,
       v.PageId,
       v.Title,
       cast(:entityDefinitionCode as String),
       cast(:definitionName as String),
       case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end
from PageVersion v
where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {

    /** WorkFlowStatus.Draft = 1. Paging is left to the caller (setFirstResult / setMaxResults). */
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int id) {
        String jpql = """
            select v
            from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            left join fetch v.OpenGraphImageAsset
            where t.IsArchived = false
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     v.CreateDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```sql
select v
from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCode.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCode {

    public static TypedQuery<Role> getRoleDetailsByRoleCode(EntityManager em) {
        String jpql = """
            select r
            from Role r
            where r.RoleCode is not null
            """;
        return em.createQuery(jpql, Role.class)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetRoleDetailsByRoleCode.jpql | JpqlQuery
```sql
select r
from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {

    /** Columns: Email, FirstName, LastName. */
    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        String jpql = """
            select u.Email, u.FirstName, u.LastName
            from User u
            where u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UserId = :userId
            """;
        return em.createQuery(jpql)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```sql
select u.Email, u.FirstName, u.LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = """
            select p
            from Page p
            left join fetch p.AccessRules
            where p.PageId = :id
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```sql
select p
from Page p
left join fetch p.AccessRules
where p.PageId = :id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        String jpql = """
            select p
            from Page p
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            where p.PageId = :id
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```sql
select p
from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        String jpql = """
            select d
            from PageDirectory d
            left join fetch d.AccessRules
            where d.PageDirectoryId = :id
            """;
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```sql
select d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        String jpql = """
            select d
            from PageDirectory d
            where d.PageDirectoryId = :id
            """;
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```sql
select d
from PageDirectory d
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {

    /**
     * Columns: MetaDescription, OpenGraphDescription, OpenGraphImageId, OpenGraphTitle, PageId, ShowInSiteMap, Title.
     * The source always passes (int)WorkFlowStatus.Draft as draft.
     */
    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id, int draft) {
        String jpql = """
            select v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   case when v.ExcludeFromSitemap = false then true else false end,
                   v.Title
            from PageVersion v
            join v.PageTemplate t
            where t.IsArchived = false
              and v.PageId = :id
              and v.WorkFlowStatusId = :draft
            """;
        return em.createQuery(jpql)
            .setParameter("id", id)
            .setParameter("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```sql
select v.MetaDescription,
       v.OpenGraphDescription,
       v.OpenGraphImageId,
       v.OpenGraphTitle,
       v.PageId,
       case when v.ExcludeFromSitemap = false then true else false end,
       v.Title
from PageVersion v
join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :id
  and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {

    /** Columns: PageBlock, BlockTypeFileName. */
    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        String jpql = """
            select b, t.FileName
            from PageVersionBlock b
            join b.PageBlockType t
            where b.PageVersionBlockId = :id
            """;
        return em.createQuery(jpql)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```sql
select b, t.FileName
from PageVersionBlock b
join b.PageBlockType t
where b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        String jpql = """
            select u
            from User u
            where u.DeletedDate is null
              and u.IsSystemAccount = false
              and u.UserId = :id
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("id", id)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```sql
select u
from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        String jpql = """
            select u
            from User u
            left join fetch u.Creator
            join fetch u.Role
            where u.UserId = :userId
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("userId", userId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```sql
select u
from User u
left join fetch u.Creator
join fetch u.Role
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        String jpql = """
            select u
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.Email = :email
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("email", email)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```sql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        String jpql = """
            select u
            from User u
            where u.UserId = :userId
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("userId", userId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```sql
select u
from User u
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            select u
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.UniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```sql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        String jpql = """
            select u
            from User u
            join fetch u.Role
            left join fetch u.Creator
            where u.UserId = :userId
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("userId", userId)
            .setHint("org.hibernate.readOnly", true);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```sql
select u
from User u
join fetch u.Role
left join fetch u.Creator
where u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmail {

    /** Column: Email. */
    public static Query validateUserAccountVerificationByEmail(EntityManager em, int userId) {
        String jpql = """
            select u.Email
            from User u
            where u.UserId = :userId
            """;
        return em.createQuery(jpql)
            .setParameter("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.jpql | JpqlQuery
```sql
select u.Email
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
    "A system prompt of the interface (Claude Agent SDK): general agent instructions, including a note on stating time estimates; not used for the translation",
    "Environment details supplied by the interface: working directory, platform, shell, OS version, model name, current date; not used for the translation",
    "The user's e-mail address, attached automatically by the interface; ignored"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and Hibernate ORM only.",
    "Naming: a query is named after its handler without the suffix QueryHandler. Where a handler holds several live queries, the further ones (or all of them, for GetPageRouteLookup and GetPageRenderDetailsById) carry the name of the source method as a suffix. The class has that name and the static method the same name with a lower-case first letter.",
    "Entity and query classes are all in the package Cofoundry.Domain.Data. Attribute names keep the C# spelling (PageId, Creator, ...) through field access, and the JPQL uses that spelling.",
    "Queries that are only present as comments in the input were not translated: the regions query of GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count of GetPageTemplateDetailsById. Where a commented original stands beside a live rewrite, the live rewrite was translated.",
    "Parameters written as members of an object take the member name in camel case (query.PageId -> pageId, query.Id -> id, dbPage.PageDirectoryId -> pageDirectoryId). definition.Name became definitionName and definition.EntityDefinitionCode became entityDefinitionCode. They follow the order in which the source query uses them.",
    "The captured locals publishStatusQueryId and draft are parameters of the source queries and therefore method parameters. The source always passes PublishStatusQuery.Latest (believed to be 1) and WorkFlowStatus.Draft (believed to be 1).",
    "The enum WorkFlowStatus is not part of the input. The inlined constants use Draft = 1 and Published = 4, from memory of Cofoundry.",
    "The extension methods and helpers missing from the input were read as follows: IsCharType(n) is a non-Unicode char(n), IsNVarCharMaxType is nvarchar(max), IsUtc only sets the DateTime kind, and the auditable mapping helpers map Creator and Updater as required associations over CreatorId and UpdaterId.",
    "SettingMap, RewriteRuleMap and other entities that MapCofoundryContent may register are not in the input and were not translated. The DbContext and the *Map classes have no file of their own; their content is in the annotations. Trigger declarations have no Hibernate counterpart and were dropped.",
    "Single int keys are treated as identity columns by EF convention. The key of PageDirectoryPath comes from its PageDirectory (@MapsId), and composite keys and UserAreaCode are assigned.",
    "Each foreign key is mapped twice, as in the source: the scalar property is writable and the association is read-only (insertable = false, updatable = false). All to-one associations are lazy.",
    "Collections are java.util.Set instead of a list, because Hibernate rejects the simultaneous join fetch of two bags, which GetAllPageDirectoryRoutes would need.",
    "PageDirectory.PageDirectoryPath is the inverse side of a one-to-one. Without bytecode enhancement Hibernate cannot load it lazily, so queries returning PageDirectory without fetching it issue an extra select per directory. The rows returned are not affected.",
    "The table User is quoted with backticks because USER is a reserved word in T-SQL. No other table or column name needed quoting.",
    "nvarchar columns are mapped as plain String without @Nationalized. The driver sends string parameters as Unicode, and a plain mapping also reads columns that are really char or varchar.",
    "DateTime is mapped to LocalDateTime; values are UTC by convention, as in the source.",
    "AsNoTracking is represented by the hint org.hibernate.readOnly on queries that return entities. Within one entity manager Hibernate still resolves equal keys to one instance.",
    "FirstOrDefault became setMaxResults(1). GetPageDetailsById also fetches the PageTags collection, so Hibernate applies that limit in memory and logs a warning. GetPageRenderDetailsByIdQueryPage sets no limit because its filter on the primary key leaves at most one entity.",
    "SingleOrDefault sets no limit; the caller is expected to use getSingleResultOrNull.",
    "ToPagedResultAsync in GetPageVersionSummariesByPageId is not defined in the input. The translation returns the ordered query without paging and without the count query.",
    "Counts in projections are returned as Long, where the source has int.",
    "The values definition.Name and definition.EntityDefinitionCode are selected through cast(... as String), so that Hibernate knows their type. They are assumed to hold no characters outside the code page of the database.",
    "String parameters are assumed to be non-null, as the source checks them before running the queries; the null semantics of EF Core for a null parameter are not reproduced.",
    "GetRoleDetailsByRoleCode returns Role entities, because the source builds its dictionary on the client from whole entities.",
    "Unmapped helper methods of the entities (GetId, GetVersionBlockId, IsEnabled, CanSignIn, IsAnonymousRole, IsSuperAdminRole, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode), the implemented interfaces, the Obsolete attributes and the exceptions thrown by uninitialised navigations were left out, as they do not affect the mapping or the queries."
  ]
}
```