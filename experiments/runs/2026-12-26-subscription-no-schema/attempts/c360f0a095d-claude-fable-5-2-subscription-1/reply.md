FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private int EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name = "";

    @Column(name = "NameHash", nullable = false)
    private byte[] NameHash = new byte[0];

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private Set<User> Users = new HashSet<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int value) { this.EmailDomainId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { this.NameHash = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> value) { this.Users = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ImageAsset")
    private Set<ImageAssetTag> ImageAssetTags = new HashSet<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { this.FileNameOnDisk = value; }

    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { this.FileExtension = value; }

    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { this.VerificationToken = value; }

    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { this.WidthInPixels = value; }

    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { this.HeightInPixels = value; }

    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { this.DefaultAnchorLocation = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { this.FileSizeInBytes = value; }

    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { this.FileUpdateDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { this.UpdaterId = value; }

    public User getUpdater() { return Updater; }
    public void setUpdater(User value) { this.Updater = value; }

    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public Set<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Set<ImageAssetTag> value) { this.ImageAssetTags = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private Set<ImageAssetGroup> ChildImageAssetGroups = new HashSet<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { this.ParentImageAssetGroupId = value; }

    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { this.ParentImageAssetGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public Set<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Set<ImageAssetGroup> value) { this.ChildImageAssetGroups = value; }
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemKey implements Serializable {

    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemKey() {
    }

    public ImageAssetGroupItemKey(int imageAssetId, int imageAssetGroupId) {
        this.ImageAssetId = imageAssetId;
        this.ImageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ImageAssetGroupItemKey)) {
            return false;
        }
        ImageAssetGroupItemKey other = (ImageAssetGroupItemKey) o;
        return this.ImageAssetId == other.ImageAssetId && this.ImageAssetGroupId == other.ImageAssetGroupId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { this.ImageAssetGroup = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagKey implements Serializable {

    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagKey() {
    }

    public ImageAssetTagKey(int imageAssetId, int tagId) {
        this.ImageAssetId = imageAssetId;
        this.TagId = tagId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof ImageAssetTagKey)) {
            return false;
        }
        ImageAssetTagKey other = (ImageAssetTagKey) o;
        return this.ImageAssetId == other.ImageAssetId && this.TagId == other.TagId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagKey.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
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
    private Set<Locale> ChildLocales = new HashSet<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }

    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { this.ParentLocaleId = value; }

    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { this.ParentLocale = value; }

    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { this.IETFLanguageTag = value; }

    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { this.LocaleName = value; }

    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean value) { this.IsActive = value; }

    public Set<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Set<Locale> value) { this.ChildLocales = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page")
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PageTag> PageTags = new HashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PageVersion> PageVersions = new HashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "Page")
    private Set<PageAccessRule> AccessRules = new HashSet<>();

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { this.LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { this.PublishStatusCode = value; }

    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { this.PublishDate = value; }

    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { this.LastPublishDate = value; }

    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { this.AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> value) { this.PageGroupItems = value; }

    public Set<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Set<PageTag> value) { this.PageTags = value; }

    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> value) { this.PageVersions = value; }

    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public Set<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageAccessRule> value) { this.AccessRules = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { this.PageAccessRuleId = value; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description")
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
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new HashSet<>();

    @OneToMany(mappedBy = "PageBlockType")
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> value) { this.PageBlockTemplates = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int value) { this.PageBlockTypeTemplateId = value; }

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private Set<Page> Pages = new HashSet<>();

    @OneToMany(mappedBy = "ParentPageDirectory")
    private Set<PageDirectory> ChildPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Set<PageDirectoryLocale> PageDirectoryLocales = new HashSet<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Set<PageDirectoryAccessRule> AccessRules = new HashSet<>();

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private Set<PageDirectoryClosure> AncestorPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private Set<PageDirectoryClosure> DescendantPageDirectories = new HashSet<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { this.ParentPageDirectoryId = value; }

    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { this.ParentPageDirectory = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { this.AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<Page> getPages() { return Pages; }
    public void setPages(Set<Page> value) { this.Pages = value; }

    public Set<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Set<PageDirectory> value) { this.ChildPageDirectories = value; }

    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> value) { this.PageDirectoryLocales = value; }

    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> value) { this.AccessRules = value; }

    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Set<PageDirectoryClosure> value) { this.AncestorPageDirectories = value; }

    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Set<PageDirectoryClosure> value) { this.DescendantPageDirectories = value; }

    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { this.PageDirectoryPath = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { this.PageDirectoryAccessRuleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureKey implements Serializable {

    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureKey() {
    }

    public PageDirectoryClosureKey(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.AncestorPageDirectoryId = ancestorPageDirectoryId;
        this.DescendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }

    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PageDirectoryClosureKey)) {
            return false;
        }
        PageDirectoryClosureKey other = (PageDirectoryClosureKey) o;
        return this.AncestorPageDirectoryId == other.AncestorPageDirectoryId
                && this.DescendantPageDirectoryId == other.DescendantPageDirectoryId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureKey.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }

    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { this.AncestorPageDirectory = value; }

    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { this.DescendantPageDirectory = value; }

    public int getDistance() { return Distance; }
    public void setDistance(int value) { this.Distance = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int value) { this.PageDirectoryLocaleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath = "";

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public int getDepth() { return Depth; }
    public void setDepth(int value) { this.Depth = value; }

    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { this.FullUrlPath = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private Set<PageGroup> ChildPageGroups = new HashSet<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { this.ParentGroupId = value; }

    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { this.ParentPageGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> value) { this.PageGroupItems = value; }

    public Set<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Set<PageGroup> value) { this.ChildPageGroups = value; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemKey implements Serializable {

    private int PageId;
    private int PageGroupId;

    public PageGroupItemKey() {
    }

    public PageGroupItemKey(int pageId, int pageGroupId) {
        this.PageId = pageId;
        this.PageGroupId = pageGroupId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PageGroupItemKey)) {
            return false;
        }
        PageGroupItemKey other = (PageGroupItemKey) o;
        return this.PageId == other.PageId && this.PageGroupId == other.PageGroupId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemKey.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { this.PageGroup = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryKey implements Serializable {

    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryKey() {
    }

    public PagePublishStatusQueryKey(int pageId, short publishStatusQueryId) {
        this.PageId = pageId;
        this.PublishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PagePublishStatusQueryKey)) {
            return false;
        }
        PagePublishStatusQueryKey other = (PagePublishStatusQueryKey) o;
        return this.PageId == other.PageId && this.PublishStatusQueryId == other.PublishStatusQueryId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryKey.class)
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
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageTagKey implements Serializable {

    private int PageId;
    private int TagId;

    public PageTagKey() {
    }

    public PageTagKey(int pageId, int tagId) {
        this.PageId = pageId;
        this.TagId = tagId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof PageTagKey)) {
            return false;
        }
        PageTagKey other = (PageTagKey) o;
        return this.PageId == other.PageId && this.TagId == other.TagId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagKey.class)
public class PageTag {

    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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

    @Column(name = "Description")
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
    private Set<PageTemplateRegion> PageTemplateRegions = new HashSet<>();

    @OneToMany(mappedBy = "PageTemplate")
    private Set<PageVersion> PageVersions = new HashSet<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { this.FullPath = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { this.CustomEntityModelType = value; }

    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Set<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> value) { this.PageTemplateRegions = value; }

    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> value) { this.PageVersions = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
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
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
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
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { this.IsCustomEntityRegion = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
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

    @Column(name = "OpenGraphDescription")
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "PageVersion")
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { this.DisplayVersion = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { this.MetaDescription = value; }

    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { this.WorkFlowStatusId = value; }

    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { this.ExcludeFromSitemap = value; }

    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { this.OpenGraphTitle = value; }

    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { this.OpenGraphDescription = value; }

    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { this.OpenGraphImageId = value; }

    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { this.OpenGraphImageAsset = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false)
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
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { this.PageVersionBlockId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }

    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { this.PageTemplateRegion = value; }

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }

    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { this.SerializedData = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { this.PageBlockTypeTemplateId = value; }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { this.PageBlockTypeTemplate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode = "";

    @OneToMany(mappedBy = "Permission")
    private Set<RolePermission> RolePermissions = new HashSet<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { this.EntityDefinitionCode = value; }

    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { this.PermissionCode = value; }

    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> value) { this.RolePermissions = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title = "";

    @Column(name = "RoleCode", length = 3)
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private Set<RolePermission> RolePermissions = new HashSet<>();

    @OneToMany(mappedBy = "Role")
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "Role")
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { this.RoleCode = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> value) { this.RolePermissions = value; }

    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> value) { this.PageAccessRules = value; }

    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionKey implements Serializable {

    private int RoleId;
    private int PermissionId;

    public RolePermissionKey() {
    }

    public RolePermissionKey(int roleId, int permissionId) {
        this.RoleId = roleId;
        this.PermissionId = permissionId;
    }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof RolePermissionKey)) {
            return false;
        }
        RolePermissionKey other = (RolePermissionKey) o;
        return this.RoleId == other.RoleId && this.PermissionId == other.PermissionId;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionKey.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { this.Permission = value; }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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
    public void setTagId(int value) { this.TagId = value; }

    public String getTagText() { return TagText; }
    public void setTagText(String value) { this.TagText = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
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
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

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

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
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
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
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
    public void setUserId(int value) { this.UserId = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { this.DisplayName = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }

    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { this.UniqueEmail = value; }

    public String getUsername() { return Username; }
    public void setUsername(String value) { this.Username = value; }

    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { this.UniqueUsername = value; }

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { this.EmailDomainId = value; }

    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { this.EmailDomain = value; }

    public String getPassword() { return Password; }
    public void setPassword(String value) { this.Password = value; }

    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { this.PasswordHashVersion = value; }

    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { this.SecurityStamp = value; }

    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { this.DeletedDate = value; }

    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { this.DeactivatedDate = value; }

    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { this.LastPasswordChangeDate = value; }

    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { this.LastSignInDate = value; }

    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { this.PreviousSignInDate = value; }

    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { this.RequirePasswordChange = value; }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean value) { this.IsSystemAccount = value; }

    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { this.AccountVerifiedDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @Column(name = "Name", nullable = false, length = 20)
    private String Name = "";

    @OneToMany(mappedBy = "UserArea")
    private Set<User> Users = new HashSet<>();

    @OneToMany(mappedBy = "UserArea")
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "UserArea")
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> value) { this.Users = value; }

    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> value) { this.PageAccessRules = value; }

    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandler {

    public static TypedQuery<User> authenticateUserCredentialsQueryHandler(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.jpql | JpqlQuery
```
select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandler {

    public static TypedQuery<Locale> getAllActiveLocalesQueryHandler(EntityManager em) {
        String jpql = "select l from Locale l where l.IsActive = true order by l.LocaleName";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.jpql | JpqlQuery
```
select l from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQueryHandler(EntityManager em) {
        String jpql = "select t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name, t.PageBlockTypeId";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.jpql | JpqlQuery
```
select t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name, t.PageBlockTypeId
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutesQueryHandler(EntityManager em) {
        String jpql = "select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales order by d.PageDirectoryId";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.jpql | JpqlQuery
```
select d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales order by d.PageDirectoryId
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandler {

    public static Query getAllPageGroupMicroSummariesQueryHandler(EntityManager em) {
        String jpql = "select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.jpql | JpqlQuery
```
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler {

    public static Query getAllPageGroupSummariesQueryHandler(EntityManager em) {
        String jpql = "select g, c, size(g.PageGroupItems) from PageGroup g join g.Creator c order by g.GroupName";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.jpql | JpqlQuery
```
select g, c, size(g.PageGroupItems) from PageGroup g join g.Creator c order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummariesQueryHandler(EntityManager em) {
        String jpql = "select t from PageTemplate t where t.IsArchived = false order by t.FileName";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.jpql | JpqlQuery
```
select t from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync(EntityManager em, int query_PageId) {
        String jpql = "select p from Page p left join fetch p.AccessRules where p.PageId = :query_PageId";
        return em.createQuery(jpql, Page.class)
                .setParameter("query_PageId", query_PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
select p from Page p left join fetch p.AccessRules where p.PageId = :query_PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules(EntityManager em, int dbPage_PageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :dbPage_PageDirectoryId and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("dbPage_PageDirectoryId", dbPage_PageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :dbPage_PageDirectoryId and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageDetailsByIdQueryHandler(EntityManager em, int id) {
        String jpql = "select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t join fetch v.Page p join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset i left join fetch i.Creator where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 4 then 1 else 0 end desc, v.CreateDate desc";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.jpql | JpqlQuery
```
select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t join fetch v.Page p join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset i left join fetch i.Creator where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 4 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync(EntityManager em, int query_PageDirectoryId) {
        String jpql = "select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :query_PageDirectoryId";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("query_PageDirectoryId", query_PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :query_PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules(EntityManager em, int dbPageDirectory_PageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId";
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("dbPageDirectory_PageDirectoryId", dbPageDirectory_PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :dbPageDirectory_PageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageDirectoryEntityMicroSummariesByIdRangeQueryHandler(EntityManager em, Collection<Integer> query_PageDirectoryIds, String definition_Name, String definition_EntityDefinitionCode) {
        String jpql = "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath), :definition_Name, :definition_EntityDefinitionCode from PageDirectory d where d.PageDirectoryId in (:query_PageDirectoryIds)";
        return em.createQuery(jpql)
                .setParameter("query_PageDirectoryIds", query_PageDirectoryIds)
                .setParameter("definition_Name", definition_Name)
                .setParameter("definition_EntityDefinitionCode", definition_EntityDefinitionCode);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath), :definition_Name, :definition_EntityDefinitionCode from PageDirectory d where d.PageDirectoryId in (:query_PageDirectoryIds)
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler {

    public static Query getPageDirectoryTreeQueryHandler(EntityManager em) {
        String jpql = "select c, d, size(d.Pages) from PageDirectory d join d.Creator c";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.jpql | JpqlQuery
```
select c, d, size(d.Pages) from PageDirectory d join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdQueryHandler(EntityManager em, int query_PageVersionId) {
        String jpql = "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :query_PageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("query_PageVersionId", query_PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.jpql | JpqlQuery
```
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :query_PageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync {

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryHandler_QueryPageAsync(EntityManager em, int query_PageId, int pageVersionId) {
        String jpql = "select v from PageVersion v join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :query_PageId and v.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("query_PageId", query_PageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.jpql | JpqlQuery
```
select v from PageVersion v join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :query_PageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync(EntityManager em, int page_PageVersionId) {
        String jpql = "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :page_PageVersionId";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("page_PageVersionId", page_PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.jpql | JpqlQuery
```
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :page_PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeQueryHandler(EntityManager em, Collection<Integer> versionIds) {
        String jpql = "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in (:versionIds)";
        return em.createQuery(jpql, PageVersionBlock.class)
                .setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.jpql | JpqlQuery
```
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQueryHandler(EntityManager em, int query_PageId, int pageVersionId) {
        String jpql = "select v from PageVersion v left join fetch v.OpenGraphImageAsset where v.PageTemplate.IsArchived = false and v.PageId = :query_PageId and v.PageVersionId = :pageVersionId";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("query_PageId", query_PageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.jpql | JpqlQuery
```
select v from PageVersion v left join fetch v.OpenGraphImageAsset where v.PageTemplate.IsArchived = false and v.PageId = :query_PageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetPagesAsync {

    public static TypedQuery<Page> getPageRouteLookupQueryHandler_GetPagesAsync(EntityManager em) {
        String jpql = "select p from Page p left join fetch p.AccessRules order by p.PageId";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.jpql | JpqlQuery
```
select p from Page p left join fetch p.AccessRules order by p.PageId
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageVersionsAsync {

    public static Query getPageRouteLookupQueryHandler_GetPageVersionsAsync(EntityManager em) {
        String jpql = "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.jpql | JpqlQuery
```
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync {

    public static Query getPageRouteLookupQueryHandler_GetPageTemplatesAsync(EntityManager em) {
        String jpql = "select t.PageTemplateId, case when exists (select 1 from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end, case when exists (select 1 from PageTemplateRegion r2 where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true) then true else false end from PageTemplate t where t.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.jpql | JpqlQuery
```
select t.PageTemplateId, case when exists (select 1 from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end, case when exists (select 1 from PageTemplateRegion r2 where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true) then true else false end from PageTemplate t where t.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetAccessRulesAsync {

    public static TypedQuery<PageAccessRule> getPageRouteLookupQueryHandler_GetAccessRulesAsync(EntityManager em) {
        String jpql = "select r from PageAccessRule r order by r.UserAreaCode, r.RoleId";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.jpql | JpqlQuery
```
select r from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQueryHandler {

    public static TypedQuery<Page> getPageSummariesByIdRangeQueryHandler(EntityManager em, short publishStatusQueryId, Collection<Integer> query_PageIds) {
        String jpql = "select p from PagePublishStatusQuery q join q.Page p join fetch p.Creator where q.PublishStatusQueryId = :publishStatusQueryId and q.PageVersion.PageTemplate.IsArchived = false and q.PageId in (:query_PageIds)";
        return em.createQuery(jpql, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("query_PageIds", query_PageIds);
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```
select p from PagePublishStatusQuery q join q.Page p join fetch p.Creator where q.PublishStatusQueryId = :publishStatusQueryId and q.PageVersion.PageTemplate.IsArchived = false and q.PageId in (:query_PageIds)
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsByIdQueryHandler(EntityManager em, int query_PageTemplateId) {
        String jpql = "select t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :query_PageTemplateId";
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("query_PageTemplateId", query_PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.jpql | JpqlQuery
```
select t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :query_PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler(EntityManager em, Collection<Integer> query_PageVersionBlockIds, String definition_EntityDefinitionCode, String definition_Name) {
        String jpql = "select b.PageVersionBlockId, v.PageId, v.Title, :definition_EntityDefinitionCode, :definition_Name, case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end from PageVersionBlock b join b.PageVersion v where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in (:query_PageVersionBlockIds)";
        return em.createQuery(jpql)
                .setParameter("query_PageVersionBlockIds", query_PageVersionBlockIds)
                .setParameter("definition_EntityDefinitionCode", definition_EntityDefinitionCode)
                .setParameter("definition_Name", definition_Name);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```
select b.PageVersionBlockId, v.PageId, v.Title, :definition_EntityDefinitionCode, :definition_Name, case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end from PageVersionBlock b join b.PageVersion v where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in (:query_PageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync {

    public static Query getPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync(EntityManager em, int pageVersionBlockId) {
        String jpql = "select b, t.FileName from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId";
        return em.createQuery(jpql)
                .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```
select b, t.FileName from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds {

    public static Query getPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds(EntityManager em, int pageVersionBlock_PageVersionId, int pageVersionBlock_PageTemplateRegionId) {
        String jpql = "select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionBlock_PageVersionId and b.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId order by b.Ordering";
        return em.createQuery(jpql)
                .setParameter("pageVersionBlock_PageVersionId", pageVersionBlock_PageVersionId)
                .setParameter("pageVersionBlock_PageTemplateRegionId", pageVersionBlock_PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.jpql | JpqlQuery
```
select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionBlock_PageVersionId and b.PageTemplateRegionId = :pageVersionBlock_PageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersionEntityMicroSummariesByIdRangeQueryHandler(EntityManager em, Collection<Integer> query_PageVersionIds, String definition_EntityDefinitionCode, String definition_Name) {
        String jpql = "select v.PageVersionId, v.PageId, v.Title, :definition_EntityDefinitionCode, :definition_Name, case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end from PageVersion v where v.PageVersionId in (:query_PageVersionIds)";
        return em.createQuery(jpql)
                .setParameter("query_PageVersionIds", query_PageVersionIds)
                .setParameter("definition_EntityDefinitionCode", definition_EntityDefinitionCode)
                .setParameter("definition_Name", definition_Name);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```
select v.PageVersionId, v.PageId, v.Title, :definition_EntityDefinitionCode, :definition_Name, case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end from PageVersion v where v.PageVersionId in (:query_PageVersionIds)
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQueryHandler(EntityManager em, int id) {
        String jpql = "select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc";
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.jpql | JpqlQuery
```
select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeQueryHandler {

    public static TypedQuery<Role> getRoleDetailsByRoleCodeQueryHandler(EntityManager em) {
        String jpql = "select r from Role r where r.RoleCode is not null";
        return em.createQuery(jpql, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.jpql | JpqlQuery
```
select r from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler {

    public static Query getUpdateCurrentUserCommandByIdQueryHandler(EntityManager em, int userId) {
        String jpql = "select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.jpql | JpqlQuery
```
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandByIdQueryHandler(EntityManager em, int query_Id) {
        String jpql = "select p from Page p left join fetch p.AccessRules where p.PageId = :query_Id";
        return em.createQuery(jpql, Page.class)
                .setParameter("query_Id", query_Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.jpql | JpqlQuery
```
select p from Page p left join fetch p.AccessRules where p.PageId = :query_Id
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler {

    public static TypedQuery<Page> getUpdatePageCommandByIdQueryHandler(EntityManager em, int query_Id) {
        String jpql = "select p from Page p left join fetch p.PageTags t left join fetch t.Tag where p.PageId = :query_Id";
        return em.createQuery(jpql, Page.class)
                .setParameter("query_Id", query_Id);
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.jpql | JpqlQuery
```
select p from Page p left join fetch p.PageTags t left join fetch t.Tag where p.PageId = :query_Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler(EntityManager em, int query_Id) {
        String jpql = "select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :query_Id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("query_Id", query_Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.jpql | JpqlQuery
```
select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :query_Id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandByIdQueryHandler(EntityManager em, int query_Id) {
        String jpql = "select d from PageDirectory d where d.PageDirectoryId = :query_Id";
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("query_Id", query_Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.jpql | JpqlQuery
```
select d from PageDirectory d where d.PageDirectoryId = :query_Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler {

    public static Query getUpdatePageDraftVersionCommandByIdQueryHandler(EntityManager em, int query_Id, int draft) {
        String jpql = "select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, case when v.ExcludeFromSitemap = false then true else false end, v.Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :query_Id and v.WorkFlowStatusId = :draft";
        return em.createQuery(jpql)
                .setParameter("query_Id", query_Id)
                .setParameter("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.jpql | JpqlQuery
```
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, case when v.ExcludeFromSitemap = false then true else false end, v.Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :query_Id and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler {

    public static Query getUpdatePageVersionBlockCommandByIdQueryHandler(EntityManager em, int query_Id) {
        String jpql = "select b, t.FileName from PageVersionBlock b join b.PageBlockType t where b.PageVersionBlockId = :query_Id";
        return em.createQuery(jpql)
                .setParameter("query_Id", query_Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.jpql | JpqlQuery
```
select b, t.FileName from PageVersionBlock b join b.PageBlockType t where b.PageVersionBlockId = :query_Id
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler {

    public static TypedQuery<User> getUpdateUserCommandByIdQueryHandler(EntityManager em, int query_Id) {
        String jpql = "select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :query_Id";
        return em.createQuery(jpql, User.class)
                .setParameter("query_Id", query_Id);
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.jpql | JpqlQuery
```
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :query_Id
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler {

    public static TypedQuery<User> getUserDetailsByIdQueryHandler(EntityManager em, int query_UserId) {
        String jpql = "select u from User u left join fetch u.Creator join fetch u.Role where u.UserId = :query_UserId";
        return em.createQuery(jpql, User.class)
                .setParameter("query_UserId", query_UserId);
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.jpql | JpqlQuery
```
select u from User u left join fetch u.Creator join fetch u.Role where u.UserId = :query_UserId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByEmailQueryHandler(EntityManager em, String query_UserAreaCode, String email) {
        String jpql = "select u from User u where u.UserAreaCode = :query_UserAreaCode and u.Email = :email";
        return em.createQuery(jpql, User.class)
                .setParameter("query_UserAreaCode", query_UserAreaCode)
                .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.jpql | JpqlQuery
```
select u from User u where u.UserAreaCode = :query_UserAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByIdQueryHandler(EntityManager em, int query_UserId) {
        String jpql = "select u from User u where u.UserId = :query_UserId";
        return em.createQuery(jpql, User.class)
                .setParameter("query_UserId", query_UserId);
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.jpql | JpqlQuery
```
select u from User u where u.UserId = :query_UserId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByUsernameQueryHandler(EntityManager em, String query_UserAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.UserAreaCode = :query_UserAreaCode and u.UniqueUsername = :uniqueUsername";
        return em.createQuery(jpql, User.class)
                .setParameter("query_UserAreaCode", query_UserAreaCode)
                .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.jpql | JpqlQuery
```
select u from User u where u.UserAreaCode = :query_UserAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserSummaryByIdQueryHandler(EntityManager em, int query_UserId) {
        String jpql = "select u from User u join fetch u.Role left join fetch u.Creator where u.UserId = :query_UserId";
        return em.createQuery(jpql, User.class)
                .setParameter("query_UserId", query_UserId);
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.jpql | JpqlQuery
```
select u from User u join fetch u.Role left join fetch u.Creator where u.UserId = :query_UserId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler {

    public static Query validateUserAccountVerificationByEmailQueryHandler(EntityManager em, int userId) {
        String jpql = "select u.Email from User u where u.UserId = :userId";
        return em.createQuery(jpql)
                .setParameter("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.jpql | JpqlQuery
```
select u.Email from User u where u.UserId = :userId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The system prompt of the interface (agent identity, model name and id, working directory, platform, shell, OS version, date). Only the model name was used, to fill the model field of this report; the rest was ignored.",
    "A userEmail context entry attached automatically by the interface. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Package: all classes are in the package Cofoundry.Domain.Data, the namespace of the input entities, although the query handlers of the input are in Cofoundry.Domain.Internal or Cofoundry.Domain.",
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and Hibernate ORM only.",
    "Property names are kept exactly as in the input (capitalised field names, field access). Getters and setters are getX and setX, including for booleans (getIsActive).",
    "Entities with a composite key use @IdClass with an added class named <Entity>Key (ImageAsset