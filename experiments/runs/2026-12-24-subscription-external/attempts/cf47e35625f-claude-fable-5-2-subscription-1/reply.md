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

@Entity
@Table(name = "`EmailDomain`", schema = "`{{schema}}`")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private int EmailDomainId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "NameHash")
    private byte[] NameHash;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private Set<User> Users = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`ImageAsset`", schema = "`{{schema}}`")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "FileNameOnDisk")
    private String FileNameOnDisk;

    @Column(name = "FileExtension")
    private String FileExtension;

    @Column(name = "VerificationToken")
    private String VerificationToken;

    @Column(name = "WidthInPixels")
    private int WidthInPixels;

    @Column(name = "HeightInPixels")
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title")
    private String Title;

    @Column(name = "FileSizeInBytes")
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate")
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId")
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset")
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new LinkedHashSet<>();

    @OneToMany(mappedBy = "ImageAsset")
    private Set<ImageAssetTag> ImageAssetTags = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`ImageAssetGroup`", schema = "`{{schema}}`")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;

    @Column(name = "GroupName")
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup")
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new LinkedHashSet<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private Set<ImageAssetGroup> ChildImageAssetGroups = new LinkedHashSet<>();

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
@Table(name = "`ImageAssetGroupItem`", schema = "`{{schema}}`")
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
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

    public static class Key implements Serializable {
        private int ImageAssetId;
        private int ImageAssetGroupId;

        public Key() { }

        public int getImageAssetId() { return ImageAssetId; }
        public void setImageAssetId(int value) { this.ImageAssetId = value; }

        public int getImageAssetGroupId() { return ImageAssetGroupId; }
        public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) { return true; }
            if (!(o instanceof Key)) { return false; }
            Key other = (Key) o;
            return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
        }

        @Override
        public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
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
@Table(name = "`ImageAssetTag`", schema = "`{{schema}}`")
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId")
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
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

    public static class Key implements Serializable {
        private int ImageAssetId;
        private int TagId;

        public Key() { }

        public int getImageAssetId() { return ImageAssetId; }
        public void setImageAssetId(int value) { this.ImageAssetId = value; }

        public int getTagId() { return TagId; }
        public void setTagId(int value) { this.TagId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) { return true; }
            if (!(o instanceof Key)) { return false; }
            Key other = (Key) o;
            return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
        }

        @Override
        public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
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
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`Locale`", schema = "`{{schema}}`")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private int LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag")
    private String IETFLanguageTag;

    @Column(name = "LocaleName")
    private String LocaleName;

    @Column(name = "IsActive")
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale")
    private Set<Locale> ChildLocales = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`Page`", schema = "`{{schema}}`")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private int PageId;

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "PageTypeId")
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode")
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId")
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageAccessRule`", schema = "`{{schema}}`")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private int PageAccessRuleId;

    @Column(name = "PageId")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`PageBlockType`", schema = "`{{schema}}`")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "IsArchived")
    private boolean IsArchived;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageBlockType")
    private Set<PageVersionBlock> PageVersionBlocks = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageBlockTypeTemplate`", schema = "`{{schema}}`")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private int PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "CreateDate")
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
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`PageDirectory`", schema = "`{{schema}}`")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name")
    private String Name;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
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
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { this.ParentPageDirectoryId = value; }

    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { this.ParentPageDirectory = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { this.AccessRuleViolationActionId = value; }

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageDirectoryAccessRule`", schema = "`{{schema}}`")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private int PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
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
@Table(name = "`PageDirectoryClosure`", schema = "`{{schema}}`")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId")
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance")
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

    public static class Key implements Serializable {
        private int AncestorPageDirectoryId;
        private int DescendantPageDirectoryId;

        public Key() { }

        public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
        public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }

        public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
        public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) { return true; }
            if (!(o instanceof Key)) { return false; }
            Key other = (Key) o;
            return AncestorPageDirectoryId == other.AncestorPageDirectoryId
                    && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
        }

        @Override
        public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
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
@Table(name = "`PageDirectoryLocale`", schema = "`{{schema}}`")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private int PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath")
    private String UrlPath;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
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
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "`PageDirectoryPath`", schema = "`{{schema}}`")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth")
    private int Depth;

    @Column(name = "FullUrlPath")
    private String FullUrlPath;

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
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`PageGroup`", schema = "`{{schema}}`")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private int PageGroupId;

    @Column(name = "GroupName")
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup")
    private Set<PageGroupItem> PageGroupItems = new LinkedHashSet<>();

    @OneToMany(mappedBy = "ParentPageGroup")
    private Set<PageGroup> ChildPageGroups = new LinkedHashSet<>();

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
@Table(name = "`PageGroupItem`", schema = "`{{schema}}`")
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId")
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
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

    public static class Key implements Serializable {
        private int PageId;
        private int PageGroupId;

        public Key() { }

        public int getPageId() { return PageId; }
        public void setPageId(int value) { this.PageId = value; }

        public int getPageGroupId() { return PageGroupId; }
        public void setPageGroupId(int value) { this.PageGroupId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) { return true; }
            if (!(o instanceof Key)) { return false; }
            Key other = (Key) o;
            return PageId == other.PageId && PageGroupId == other.PageGroupId;
        }

        @Override
        public int hashCode() { return Objects.hash(PageId, PageGroupId); }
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
@Table(name = "`PagePublishStatusQuery`", schema = "`{{schema}}`")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId")
    private int PageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private short PublishStatusQueryId;

    @Column(name = "PageVersionId")
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY)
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

    public static class Key implements Serializable {
        private int PageId;
        private short PublishStatusQueryId;

        public Key() { }

        public int getPageId() { return PageId; }
        public void setPageId(int value) { this.PageId = value; }

        public short getPublishStatusQueryId() { return PublishStatusQueryId; }
        public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) { return true; }
            if (!(o instanceof Key)) { return false; }
            Key other = (Key) o;
            return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
        }

        @Override
        public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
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
@Table(name = "`PageTag`", schema = "`{{schema}}`")
@IdClass(PageTag.Key.class)
public class PageTag {

    @Id
    @Column(name = "PageId")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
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

    public static class Key implements Serializable {
        private int PageId;
        private int TagId;

        public Key() { }

        public int getPageId() { return PageId; }
        public void setPageId(int value) { this.PageId = value; }

        public int getTagId() { return TagId; }
        public void setTagId(int value) { this.TagId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) { return true; }
            if (!(o instanceof Key)) { return false; }
            Key other = (Key) o;
            return PageId == other.PageId && TagId == other.TagId;
        }

        @Override
        public int hashCode() { return Objects.hash(PageId, TagId); }
    }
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

@Entity
@Table(name = "`PageTemplate`", schema = "`{{schema}}`")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @Column(name = "PageTypeId")
    private int PageTypeId;

    @Column(name = "FileName")
    private String FileName;

    @Column(name = "FullPath")
    private String FullPath;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType")
    private String CustomEntityModelType;

    @Column(name = "IsArchived")
    private boolean IsArchived;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private Set<PageTemplateRegion> PageTemplateRegions = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageTemplate")
    private Set<PageVersion> PageVersions = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`PageTemplateRegion`", schema = "`{{schema}}`")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;

    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name")
    private String Name;

    @Column(name = "IsCustomEntityRegion")
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private Set<PageVersionBlock> PageVersionBlocks = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`PageVersion`", schema = "`{{schema}}`")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private int PageVersionId;

    @Column(name = "PageId")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId")
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion")
    private int DisplayVersion;

    @Column(name = "Title")
    private String Title;

    @Column(name = "MetaDescription")
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId")
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap")
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle")
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion")
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new LinkedHashSet<>();

    @OneToMany(mappedBy = "PageVersion")
    private Set<PageVersionBlock> PageVersionBlocks = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageVersionBlock`", schema = "`{{schema}}`")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private int PageVersionBlockId;

    @Column(name = "PageVersionId")
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData")
    private String SerializedData;

    @Column(name = "Ordering")
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate")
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`Permission`", schema = "`{{schema}}`")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private int PermissionId;

    @Column(name = "EntityDefinitionCode")
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode")
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission")
    private Set<RolePermission> RolePermissions = new LinkedHashSet<>();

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`Role`", schema = "`{{schema}}`")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private int RoleId;

    @Column(name = "Title")
    private String Title;

    @Column(name = "RoleCode")
    private String RoleCode;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private Set<RolePermission> RolePermissions = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Role")
    private Set<PageAccessRule> PageAccessRules = new LinkedHashSet<>();

    @OneToMany(mappedBy = "Role")
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new LinkedHashSet<>();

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
@Table(name = "`RolePermission`", schema = "`{{schema}}`")
@IdClass(RolePermission.Key.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId")
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId")
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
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

    public static class Key implements Serializable {
        private int RoleId;
        private int PermissionId;

        public Key() { }

        public int getRoleId() { return RoleId; }
        public void setRoleId(int value) { this.RoleId = value; }

        public int getPermissionId() { return PermissionId; }
        public void setPermissionId(int value) { this.PermissionId = value; }

        @Override
        public boolean equals(Object o) {
            if (this == o) { return true; }
            if (!(o instanceof Key)) { return false; }
            Key other = (Key) o;
            return RoleId == other.RoleId && PermissionId == other.PermissionId;
        }

        @Override
        public int hashCode() { return Objects.hash(RoleId, PermissionId); }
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
@Table(name = "`Tag`", schema = "`{{schema}}`")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private int TagId;

    @Column(name = "TagText")
    private String TagText;

    @Column(name = "CreateDate")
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "`User`", schema = "`{{schema}}`")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private int UserId;

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "DisplayName")
    private String DisplayName;

    @Column(name = "Email")
    private String Email;

    @Column(name = "UniqueEmail")
    private String UniqueEmail;

    @Column(name = "Username")
    private String Username;

    @Column(name = "UniqueUsername")
    private String UniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp")
    private String SecurityStamp;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate")
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange")
    private boolean RequirePasswordChange;

    @Column(name = "RoleId")
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate")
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

    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean value) { this.IsSystemAccount = value; }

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
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.LinkedHashSet;
import java.util.Set;

@Entity
@Table(name = "`UserArea`", schema = "`{{schema}}`")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode")
    private String UserAreaCode;

    @Column(name = "Name")
    private String Name;

    @OneToMany(mappedBy = "UserArea")
    private Set<User> Users = new LinkedHashSet<>();

    @OneToMany(mappedBy = "UserArea")
    private Set<PageAccessRule> PageAccessRules = new LinkedHashSet<>();

    @OneToMany(mappedBy = "UserArea")
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new LinkedHashSet<>();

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
        String jpql = "select u from User u "
                + "where u.UserAreaCode = :userAreaCode "
                + "and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null "
                + "and u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.jpql | JpqlQuery
```jpql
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
        TypedQuery<Locale> query = em.createQuery(jpql, Locale.class);
        return query;
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.jpql | JpqlQuery
```jpql
select l from Locale l where l.IsActive = true order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler {

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQueryHandler(EntityManager em) {
        String jpql = "select t from PageBlockType t "
                + "left join fetch t.PageBlockTemplates "
                + "where t.IsArchived = false "
                + "order by t.Name, t.PageBlockTypeId";
        TypedQuery<PageBlockType> query = em.createQuery(jpql, PageBlockType.class);
        return query;
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.jpql | JpqlQuery
```jpql
select t from PageBlockType t left join fetch t.PageBlockTemplates where t.IsArchived = false order by t.Name, t.PageBlockTypeId
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler {

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutesQueryHandler(EntityManager em) {
        String jpql = "select d from PageDirectory d "
                + "left join fetch d.AccessRules "
                + "left join fetch d.PageDirectoryLocales "
                + "order by d.PageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        return query;
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.jpql | JpqlQuery
```jpql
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
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.jpql | JpqlQuery
```jpql
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler {

    public static Query getAllPageGroupSummariesQueryHandler(EntityManager em) {
        String jpql = "select g, c, "
                + "(select cast(count(*) as Integer) from PageGroupItem i where i.PageGroupId = g.PageGroupId) "
                + "from PageGroup g join g.Creator c "
                + "order by g.GroupName";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.jpql | JpqlQuery
```jpql
select g, c, (select cast(count(*) as Integer) from PageGroupItem i where i.PageGroupId = g.PageGroupId) from PageGroup g join g.Creator c order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler {

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummariesQueryHandler(EntityManager em) {
        String jpql = "select t from PageTemplate t where t.IsArchived = false order by t.FileName";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        return query;
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.jpql | JpqlQuery
```jpql
select t from PageTemplate t where t.IsArchived = false order by t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync {

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync(EntityManager em, int PageId) {
        String jpql = "select p from Page p left join fetch p.AccessRules where p.PageId = :PageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("PageId", PageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```jpql
select p from Page p left join fetch p.AccessRules where p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules(EntityManager em, int PageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c "
                + "join fetch c.AncestorPageDirectory a "
                + "left join fetch a.AccessRules "
                + "left join fetch a.PageDirectoryPath "
                + "where c.DescendantPageDirectoryId = :PageDirectoryId "
                + "and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) "
                + "order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("PageDirectoryId", PageDirectoryId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :PageDirectoryId and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageDetailsByIdQueryHandler(EntityManager em, int id) {
        String jpql = "select v from PageVersion v "
                + "join fetch v.Creator "
                + "join fetch v.PageTemplate "
                + "join fetch v.Page p "
                + "join fetch p.Creator "
                + "left join fetch p.PageTags pt "
                + "left join fetch pt.Tag "
                + "left join fetch v.OpenGraphImageAsset og "
                + "left join fetch og.Creator "
                + "where v.PageVersionId = ("
                + "select v2.PageVersionId from PageVersion v2 "
                + "where v2.PageTemplate.IsArchived = false and v2.PageId = :id "
                + "order by case when v2.WorkFlowStatusId = 1 then 1 else 0 end desc, "
                + "case when v2.WorkFlowStatusId = 4 then 1 else 0 end desc, "
                + "v2.CreateDate desc "
                + "limit 1)";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.jpql | JpqlQuery
```jpql
select v from PageVersion v join fetch v.Creator join fetch v.PageTemplate join fetch v.Page p join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset og left join fetch og.Creator where v.PageVersionId = (select v2.PageVersionId from PageVersion v2 where v2.PageTemplate.IsArchived = false and v2.PageId = :id order by case when v2.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v2.WorkFlowStatusId = 4 then 1 else 0 end desc, v2.CreateDate desc limit 1)
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync {

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync(EntityManager em, int PageDirectoryId) {
        String jpql = "select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :PageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("PageDirectoryId", PageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```jpql
select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules(EntityManager em, int PageDirectoryId) {
        String jpql = "select c from PageDirectoryClosure c "
                + "join fetch c.AncestorPageDirectory a "
                + "left join fetch a.AccessRules "
                + "left join fetch a.PageDirectoryPath "
                + "where c.DescendantPageDirectoryId = :PageDirectoryId "
                + "and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId "
                + "and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) "
                + "order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("PageDirectoryId", PageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```jpql
select c from PageDirectoryClosure c join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :PageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select 1 from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc, c.AncestorPageDirectoryId, c.DescendantPageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageDirectoryEntityMicroSummariesByIdRangeQueryHandler(EntityManager em, Collection<Integer> PageDirectoryIds) {
        String jpql = "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d "
                + "where d.PageDirectoryId in (:PageDirectoryIds)";
        Query query = em.createQuery(jpql);
        query.setParameter("PageDirectoryIds", PageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```jpql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in (:PageDirectoryIds)
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler {

    public static Query getPageDirectoryTreeQueryHandler(EntityManager em) {
        String jpql = "select c, d, "
                + "(select cast(count(*) as Integer) from Page p where p.PageDirectoryId = d.PageDirectoryId) "
                + "from PageDirectory d join d.Creator c";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.jpql | JpqlQuery
```jpql
select c, d, (select cast(count(*) as Integer) from Page p where p.PageDirectoryId = d.PageDirectoryId) from PageDirectory d join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdQueryHandler(EntityManager em, int PageVersionId) {
        String jpql = "select b from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("PageVersionId", PageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync {

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryHandler_QueryPageAsync(EntityManager em, int PageId, int pageVersionId) {
        String jpql = "select v from PageVersion v "
                + "join fetch v.Page "
                + "left join fetch v.OpenGraphImageAsset "
                + "join fetch v.PageTemplate t "
                + "left join fetch t.PageTemplateRegions "
                + "where t.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("PageId", PageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.jpql | JpqlQuery
```jpql
select v from PageVersion v join fetch v.Page left join fetch v.OpenGraphImageAsset join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync(EntityManager em, int PageVersionId) {
        String jpql = "select b from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("PageVersionId", PageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQueryHandler {

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeQueryHandler(EntityManager em, Collection<Integer> versionIds) {
        String jpql = "select b from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false and b.PageVersionId in (:versionIds)";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler {

    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQueryHandler(EntityManager em, int PageId, int pageVersionId) {
        String jpql = "select v from PageVersion v "
                + "left join fetch v.OpenGraphImageAsset "
                + "where v.PageTemplate.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("PageId", PageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.OpenGraphImageAsset where v.PageTemplate.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetPagesAsync {

    public static TypedQuery<Page> getPageRouteLookupQueryHandler_GetPagesAsync(EntityManager em) {
        String jpql = "select p from Page p left join fetch p.AccessRules order by p.PageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        return query;
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.jpql | JpqlQuery
```jpql
select p from Page p left join fetch p.AccessRules order by p.PageId
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageVersionsAsync {

    public static Query getPageRouteLookupQueryHandler_GetPageVersionsAsync(EntityManager em) {
        String jpql = "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId "
                + "from PageVersion v where v.PageTemplate.IsArchived = false";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.jpql | JpqlQuery
```jpql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync {

    public static Query getPageRouteLookupQueryHandler_GetPageTemplatesAsync(EntityManager em) {
        String jpql = "select t.PageTemplateId, "
                + "case when exists (select 1 from PageTemplateRegion r where r.PageTemplateId = t.PageTemplateId and r.IsCustomEntityRegion = false) then true else false end, "
                + "case when exists (select 1 from PageTemplateRegion r2 where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true) then true else false end "
                + "from PageTemplate t where t.IsArchived = false";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.jpql | JpqlQuery
```jpql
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
        TypedQuery<PageAccessRule> query = em.createQuery(jpql, PageAccessRule.class);
        return query;
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.jpql | JpqlQuery
```jpql
select r from PageAccessRule r order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQueryHandler {

    public static TypedQuery<Page> getPageSummariesByIdRangeQueryHandler(EntityManager em, short publishStatusQueryId, Collection<Integer> PageIds) {
        String jpql = "select p from PagePublishStatusQuery q "
                + "join q.Page p "
                + "join fetch p.Creator "
                + "where q.PublishStatusQueryId = :publishStatusQueryId "
                + "and q.PageVersion.PageTemplate.IsArchived = false "
                + "and q.PageId in (:PageIds)";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("PageIds", PageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```jpql
select p from PagePublishStatusQuery q join q.Page p join fetch p.Creator where q.PublishStatusQueryId = :publishStatusQueryId and q.PageVersion.PageTemplate.IsArchived = false and q.PageId in (:PageIds)
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler {

    public static TypedQuery<PageTemplate> getPageTemplateDetailsByIdQueryHandler(EntityManager em, int PageTemplateId) {
        String jpql = "select t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :PageTemplateId";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("PageTemplateId", PageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.jpql | JpqlQuery
```jpql
select t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        String jpql = "select b.PageVersionBlockId, v.PageId, v.Title, "
                + "case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end "
                + "from PageVersionBlock b join b.PageVersion v "
                + "where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in (:PageVersionBlockIds)";
        Query query = em.createQuery(jpql);
        query.setParameter("PageVersionBlockIds", PageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId, v.PageId, v.Title, case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end from PageVersionBlock b join b.PageVersion v where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in (:PageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync {

    public static Query getPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync(EntityManager em, int pageVersionBlockId) {
        String jpql = "select b, t.FileName from PageVersionBlock b join b.PageBlockType t "
                + "where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId";
        Query query = em.createQuery(jpql);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_ExecuteAsync.jpql | JpqlQuery
```jpql
select b, t.FileName from PageVersionBlock b join b.PageBlockType t where t.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds {

    public static Query getPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        String jpql = "select b.PageVersionBlockId from PageVersionBlock b "
                + "where b.PageBlockType.IsArchived = false "
                + "and b.PageVersionId = :PageVersionId and b.PageTemplateRegionId = :PageTemplateRegionId "
                + "order by b.Ordering";
        Query query = em.createQuery(jpql);
        query.setParameter("PageVersionId", PageVersionId);
        query.setParameter("PageTemplateRegionId", PageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId and b.PageTemplateRegionId = :PageTemplateRegionId order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {

    public static Query getPageVersionEntityMicroSummariesByIdRangeQueryHandler(EntityManager em, Collection<Integer> PageVersionIds) {
        String jpql = "select v.PageVersionId, v.PageId, v.Title, "
                + "case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end "
                + "from PageVersion v where v.PageVersionId in (:PageVersionIds)";
        Query query = em.createQuery(jpql);
        query.setParameter("PageVersionIds", PageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```jpql
select v.PageVersionId, v.PageId, v.Title, case when not exists (select 1 from PagePublishStatusQuery q where q.PageVersionId = v.PageVersionId) then true else false end from PageVersion v where v.PageVersionId in (:PageVersionIds)
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler {

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQueryHandler(EntityManager em, int id) {
        String jpql = "select v from PageVersion v "
                + "join fetch v.Creator "
                + "join fetch v.PageTemplate t "
                + "left join fetch v.OpenGraphImageAsset "
                + "where t.IsArchived = false and v.PageId = :id "
                + "order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.jpql | JpqlQuery
```jpql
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
        TypedQuery<Role> query = em.createQuery(jpql, Role.class);
        return query;
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.jpql | JpqlQuery
```jpql
select r from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler {

    public static Query getUpdateCurrentUserCommandByIdQueryHandler(EntityManager em, int userId) {
        String jpql = "select u.Email, u.FirstName, u.LastName from User u "
                + "where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null "
                + "and u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandByIdQueryHandler(EntityManager em, int Id) {
        String jpql = "select p from Page p left join fetch p.AccessRules where p.PageId = :Id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select p from Page p left join fetch p.AccessRules where p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler {

    public static TypedQuery<Page> getUpdatePageCommandByIdQueryHandler(EntityManager em, int Id) {
        String jpql = "select p from Page p left join fetch p.PageTags t left join fetch t.Tag where p.PageId = :Id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select p from Page p left join fetch p.PageTags t left join fetch t.Tag where p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler(EntityManager em, int Id) {
        String jpql = "select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :Id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler {

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandByIdQueryHandler(EntityManager em, int Id) {
        String jpql = "select d from PageDirectory d where d.PageDirectoryId = :Id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("Id", Id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler {

    public static Query getUpdatePageDraftVersionCommandByIdQueryHandler(EntityManager em, int Id, int draft) {
        String jpql = "select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, "
                + "case when v.ExcludeFromSitemap = false then true else false end, v.Title "
                + "from PageVersion v "
                + "where v.PageTemplate.IsArchived = false and v.PageId = :Id and v.WorkFlowStatusId = :draft";
        Query query = em.createQuery(jpql);
        query.setParameter("Id", Id);
        query.setParameter("draft", draft);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, case when v.ExcludeFromSitemap = false then true else false end, v.Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :Id and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler {

    public static Query getUpdatePageVersionBlockCommandByIdQueryHandler(EntityManager em, int Id) {
        String jpql = "select b, t.FileName from PageVersionBlock b join b.PageBlockType t where b.PageVersionBlockId = :Id";
        Query query = em.createQuery(jpql);
        query.setParameter("Id", Id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select b, t.FileName from PageVersionBlock b join b.PageBlockType t where b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler {

    public static TypedQuery<User> getUpdateUserCommandByIdQueryHandler(EntityManager em, int Id) {
        String jpql = "select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("Id", Id);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.jpql | JpqlQuery
```jpql
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler {

    public static TypedQuery<User> getUserDetailsByIdQueryHandler(EntityManager em, int UserId) {
        String jpql = "select u from User u left join fetch u.Creator join fetch u.Role where u.UserId = :UserId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserId", UserId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.jpql | JpqlQuery
```jpql
select u from User u left join fetch u.Creator join fetch u.Role where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByEmailQueryHandler(EntityManager em, String UserAreaCode, String email) {
        String jpql = "select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserAreaCode", UserAreaCode);
        query.setParameter("email", email);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByIdQueryHandler(EntityManager em, int UserId) {
        String jpql = "select u from User u where u.UserId = :UserId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserId", UserId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByUsernameQueryHandler(EntityManager em, String UserAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserAreaCode", UserAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserSummaryByIdQueryHandler(EntityManager em, int UserId) {
        String jpql = "select u from User u join fetch u.Role left join fetch u.Creator where u.UserId = :UserId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserId", UserId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.jpql | JpqlQuery
```jpql
select u from User u join fetch u.Role left join fetch u.Creator where u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler {

    public static Query validateUserAccountVerificationByEmailQueryHandler(EntityManager em, int userId) {
        String jpql = "select u.Email from User u where u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        query.setMaxResults(2);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.jpql | JpqlQuery
```jpql
select u.Email from User u where u.UserId = :userId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface with the user's e-mail address (userEmail); ignored and not reproduced.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored, except that the model name is reported in the model field."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of EF Core, Hibernate ORM and Cofoundry.",
    "Package: the rule 'package Shop; - the namespace of the input where it has one' is read as 'use the namespace of the input', so every file is in package Cofoundry.Domain.Data, the namespace of the entity classes and the DbContext; the query classes, whose handlers are in Cofoundry.Domain.Internal or Cofoundry.Domain, are placed in the same package as required.",
    "Property names are kept exactly as in the input (PascalCase) as Java field names with field access, so the JPQL attribute names equal the C# property names; getters and setters are getX/setX, boolean ones included (getIsActive).",
    "The *Map.cs configuration files and CofoundryDbContext.cs have no Java file of their own: their content (table, schema, keys, column names such as ImageCropAnchorLocationId and ParentPageGroupId, relationships) is folded into the annotations of the entity classes; the DbSet list corresponds to the set of @Entity classes. SettingMap, RewriteRuleMap and MapCofoundryContent are referenced but not given and are not translated.",
    "Non-persistent helper methods of the entities (GetId, IsEnabled, CanSignIn, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode, IsAnonymousRole, IsSuperAdminRole, GetVersionBlockId) are not translated; several depend on types that are not part of the input.",
    "Each foreign key is mapped twice as in EF: the scalar property is the writable column mapping and the navigation is a lazy @ManyToOne/@OneToOne with insertable=false, updatable=false. Collections are java.util.Set so that several collections can be fetched in one query.",
    "Composite keys use @IdClass with a public static nested class Key inside the entity file.",
    "PageDirectory.PageDirectoryPath is the inverse side (mappedBy) of a one-to-one; without bytecode enhancement Hibernate loads it with one extra select per loaded PageDirectory where it is not join-fetched, which does not change the rows returned.",
    "Columns that are nullable in the database but non-nullable in C# (User.IsSystemAccount, PageDirectory.AccessRuleViolationActionId) are mapped to wrapper types so that a NULL does not fail on load; EF Core would throw on such a row.",
    "datetime2(7) is mapped to java.time.LocalDateTime, binary(32) to byte[], smallint to short, bigint to long, char(n) and nvarchar to String.",
    "Table names and the schema placeholder are quoted with Hibernate backticks, rendered as [..] by the SQL Server dialect; this is required for the reserved word User and harmless for the others.",
    "Query naming: the query class and file carry the name of the handler class; where a handler holds more than one active query the name of the source method is appended after an underscore (for example GetPageRouteLookupQueryHandler_GetPagesAsync). The static method has the same name with a lower-case first letter.",
    "Only queries that are active code in the input are translated. Queries present only as commented-out fragments are not translated: GetRegionsAsync in GetPageRegionDetailsByPageVersionIdQueryHandler, the non-SpecificVersion branches of GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler, GetPagesAsync in GetPageRenderDetailsByIdRangeQueryHandler, and the page count in GetPageTemplateDetailsByIdQueryHandler. Where both a commented original and an inlined replacement exist, the replacement is translated.",
    "Parameter naming: a captured local variable or method parameter keeps its name (id, userId, pageVersionId, email, uniqueUsername, userAreaCode, versionIds, draft, publishStatusQueryId, pageVersionBlockId); a captured member access is named after its last member (query.PageId -> PageId, query.Id -> Id, dbPage.PageDirectoryId -> PageDirectoryId, pageVersionBlock.PageVersionId -> PageVersionId). Parameters appear in the order of their first use in the source query. Collections are java.util.Collection<Integer>.",
    "The locals draft and publishStatusQueryId are parameters of the EF query and are therefore method parameters; from memory of Cofoundry the caller would pass draft = 1 (WorkFlowStatus.Draft) and publishStatusQueryId = 1 (PublishStatusQuery.Latest).",
    "Enum constants written inline in the source are inlined as literals, from memory of Cofoundry's WorkFlowStatus enum: Draft = 1, Published = 4.",
    "All parameters are assumed to be non-null; EF Core would rewrite a comparison with a null parameter to IS NULL.",
    "FirstOrDefault is translated to setMaxResults(1). SingleOrDefault is translated to setMaxResults(2), mirroring EF's TOP(2), where no collection is fetched; where a collection is join-fetched no limit is set because the filter is on the primary key. A second matching row makes EF throw, whereas the Hibernate query returns it.",
    "GetPageDetailsByIdQueryHandler: FirstOrDefault combined with a collection include is expressed with an HQL subquery (order by ... limit 1) that selects the id of the single PageVersion, so the limit is applied in SQL and not in memory; this uses Hibernate's HQL extension for limits in subqueries.",
    "Ordering by a boolean expression is written as a CASE expression yielding 1 or 0, which is what EF Core generates.",
    "Where EF Core adds primary key columns to ORDER BY because of a collection include, the root key is added as a tie-breaker or as the only ordering so that the root rows come in the same order. The order of elements inside fetched collections is not reproduced.",
    "Includes become fetch joins: inner for required references, left for optional references, for collections and for everything below a left join.",
    "Projections are returned through an untyped Query as Object[] (or the single scalar), with the selected items in the order of the members of the source projection and without aliases.",
    "Projection members that EF Core evaluates on the client and does not send to SQL (EntityDefinitionName and EntityDefinitionCode taken from the definition object in the three *EntityMicroSummariesByIdRange handlers) are neither selected nor method parameters; the rows hold only the database columns.",
    "Count() in a projection is a scalar subquery cast to Integer to match the .NET int. Count == 0 is written as NOT EXISTS. Any() is written as a CASE over EXISTS returning a boolean.",
    "GetPageSummariesByIdRangeQueryHandler: the include of Page.Creator is kept as a fetch join on the projected Page; the rows of Page are the same with or without it.",
    "GetPageVersionSummariesByPageIdQueryHandler: the paging of ToPagedResultAsync is not part of the given query and is not applied; the caller can set first and max results on the returned query.",
    "GetRoleDetailsByRoleCodeQueryHandler returns Role entities; the dictionary of RoleCode to RoleId is built on the client in the source as well.",
    "AsNoTracking has no counterpart in the translation; the queries are only read."
  ]
}
```