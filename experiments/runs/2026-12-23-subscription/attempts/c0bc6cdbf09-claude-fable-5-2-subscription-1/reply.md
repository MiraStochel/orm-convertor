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
import java.util.Collection;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private int EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name = "";

    @Column(name = "NameHash", nullable = false, length = 32)
    private byte[] NameHash = new byte[0];

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private Collection<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int value) { this.EmailDomainId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { this.NameHash = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Collection<User> getUsers() { return Users; }
    public void setUsers(Collection<User> value) { this.Users = value; }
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
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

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

    @Column(name = "VerificationToken", nullable = false, length = 6, columnDefinition = "char(6)")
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private Collection<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset")
    private Collection<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    @PostLoad
    private void restoreFixedLengthPadding() {
        VerificationToken = padRight(VerificationToken, 6);
    }

    private static String padRight(String value, int length) {
        if (value == null || value.length() >= length) {
            return value;
        }
        StringBuilder builder = new StringBuilder(value);
        while (builder.length() < length) {
            builder.append(' ');
        }
        return builder.toString();
    }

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

    public Collection<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Collection<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public Collection<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Collection<ImageAssetTag> value) { this.ImageAssetTags = value; }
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
import java.util.Collection;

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
    @JoinColumn(name = "ParentImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private Collection<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private Collection<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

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

    public Collection<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Collection<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public Collection<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Collection<ImageAssetGroup> value) { this.ChildImageAssetGroups = value; }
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
@IdClass(ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ImageAssetGroupItemKey)) {
            return false;
        }
        ImageAssetGroupItemKey that = (ImageAssetGroupItemKey) other;
        return ImageAssetId == that.ImageAssetId && ImageAssetGroupId == that.ImageAssetGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, ImageAssetGroupId);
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
@IdClass(ImageAssetTagKey.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ImageAssetTagKey)) {
            return false;
        }
        ImageAssetTagKey that = (ImageAssetTagKey) other;
        return ImageAssetId == that.ImageAssetId && TagId == that.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, TagId);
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
import java.util.Collection;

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
    @JoinColumn(name = "ParentLocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag = "";

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName = "";

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale")
    private Collection<Locale> ChildLocales = new ArrayList<>();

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

    public Collection<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Collection<Locale> value) { this.ChildLocales = value; }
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
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6, columnDefinition = "char(6)")
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1, columnDefinition = "char(1)")
    private String PublishStatusCode = "";

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page")
    private Collection<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PageVersion> PageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "Page")
    private Collection<PageAccessRule> AccessRules = new ArrayList<>();

    @PostLoad
    private void restoreFixedLengthPadding() {
        CustomEntityDefinitionCode = padRight(CustomEntityDefinitionCode, 6);
        PublishStatusCode = padRight(PublishStatusCode, 1);
        UserAreaCodeForSignInRedirect = padRight(UserAreaCodeForSignInRedirect, 3);
    }

    private static String padRight(String value, int length) {
        if (value == null || value.length() >= length) {
            return value;
        }
        StringBuilder builder = new StringBuilder(value);
        while (builder.length() < length) {
            builder.append(' ');
        }
        return builder.toString();
    }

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

    public Collection<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Collection<PageGroupItem> value) { this.PageGroupItems = value; }

    public Collection<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Collection<PageTag> value) { this.PageTags = value; }

    public Collection<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Collection<PageVersion> value) { this.PageVersions = value; }

    public Collection<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Collection<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public Collection<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Collection<PageAccessRule> value) { this.AccessRules = value; }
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
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId", nullable = false)
    private int PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode = "";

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
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @PostLoad
    private void restoreFixedLengthPadding() {
        UserAreaCode = padRight(UserAreaCode, 3);
    }

    private static String padRight(String value, int length) {
        if (value == null || value.length() >= length) {
            return value;
        }
        StringBuilder builder = new StringBuilder(value);
        while (builder.length() < length) {
            builder.append(' ');
        }
        return builder.toString();
    }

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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description", columnDefinition = "nvarchar(max)")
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
    private Collection<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType")
    private Collection<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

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

    public Collection<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Collection<PageBlockTypeTemplate> value) { this.PageBlockTemplates = value; }

    public Collection<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Collection<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
    @Column(name = "PageBlockTypeTemplateId", nullable = false)
    private int PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description", columnDefinition = "nvarchar(max)")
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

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
    @JoinColumn(name = "ParentPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    @Column(name = "AccessRuleViolationActionId")
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private Collection<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory")
    private Collection<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Collection<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Collection<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private Collection<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private Collection<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    @PostLoad
    private void restoreFixedLengthPadding() {
        UserAreaCodeForSignInRedirect = padRight(UserAreaCodeForSignInRedirect, 3);
    }

    private static String padRight(String value, int length) {
        if (value == null || value.length() >= length) {
            return value;
        }
        StringBuilder builder = new StringBuilder(value);
        while (builder.length() < length) {
            builder.append(' ');
        }
        return builder.toString();
    }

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

    public Collection<Page> getPages() { return Pages; }
    public void setPages(Collection<Page> value) { this.Pages = value; }

    public Collection<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Collection<PageDirectory> value) { this.ChildPageDirectories = value; }

    public Collection<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Collection<PageDirectoryLocale> value) { this.PageDirectoryLocales = value; }

    public Collection<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Collection<PageDirectoryAccessRule> value) { this.AccessRules = value; }

    public Collection<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Collection<PageDirectoryClosure> value) { this.AncestorPageDirectories = value; }

    public Collection<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Collection<PageDirectoryClosure> value) { this.DescendantPageDirectories = value; }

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId", nullable = false)
    private int PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode = "";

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
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @PostLoad
    private void restoreFixedLengthPadding() {
        UserAreaCode = padRight(UserAreaCode, 3);
    }

    private static String padRight(String value, int length) {
        if (value == null || value.length() >= length) {
            return value;
        }
        StringBuilder builder = new StringBuilder(value);
        while (builder.length() < length) {
            builder.append(' ');
        }
        return builder.toString();
    }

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
@IdClass(PageDirectoryClosureKey.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PageDirectoryClosureKey)) {
            return false;
        }
        PageDirectoryClosureKey that = (PageDirectoryClosureKey) other;
        return AncestorPageDirectoryId == that.AncestorPageDirectoryId
                && DescendantPageDirectoryId == that.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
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
    @Column(name = "PageDirectoryLocaleId", nullable = false)
    private int PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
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
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    @Column(name = "FullUrlPath", nullable = false, columnDefinition = "nvarchar(max)")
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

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
    @JoinColumn(name = "ParentPageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private Collection<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private Collection<PageGroup> ChildPageGroups = new ArrayList<>();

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

    public Collection<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Collection<PageGroupItem> value) { this.PageGroupItems = value; }

    public Collection<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Collection<PageGroup> value) { this.ChildPageGroups = value; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;