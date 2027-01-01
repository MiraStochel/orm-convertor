FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;

    @Column(nullable = false, length = 255)
    private String Name;

    @Column(nullable = false)
    private byte[] NameHash;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> Users) { this.Users = Users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;

    @Column(nullable = false, length = 130)
    private String FileName;

    @Column(nullable = false, length = 50)
    private String FileNameOnDisk;

    @Column(nullable = false, length = 30)
    private String FileExtension;

    @Column(nullable = false, length = 6)
    private String VerificationToken;

    private int WidthInPixels;

    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(nullable = false, length = 130)
    private String Title;

    private long FileSizeInBytes;

    @Column(nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(nullable = false)
    private LocalDateTime UpdateDate;

    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetTag> ImageAssetTags = new HashSet<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public Set<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Set<ImageAssetTag> ImageAssetTags) { this.ImageAssetTags = ImageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;

    @Column(nullable = false, length = 64)
    private String GroupName;

    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroup> ChildImageAssetGroups = new HashSet<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public Set<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Set<ImageAssetGroup> ChildImageAssetGroups) { this.ChildImageAssetGroups = ChildImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;

    @Id
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    private int Ordering;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Shop;

import java.util.Objects;

public class ImageAssetGroupItemId implements java.io.Serializable {
    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemId() { }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemId other)) return false;
        return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {
    @Id
    private int ImageAssetId;

    @Id
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Shop;

import java.util.Objects;

public class ImageAssetTagId implements java.io.Serializable {
    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagId() { }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagId other)) return false;
        return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;

    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(nullable = false, length = 64)
    private String LocaleName;

    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale", fetch = FetchType.LAZY)
    private Set<Locale> ChildLocales = new HashSet<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
    public Set<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Set<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageId;

    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(nullable = false, length = 200)
    private String UrlPath;

    private int PageTypeId;

    @Column(length = 6)
    private String CustomEntityDefinitionCode;

    @Column(nullable = false, length = 1)
    private String PublishStatusCode;

    private LocalDateTime PublishDate;

    private LocalDateTime LastPublishDate;

    private int AccessRuleViolationActionId;

    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageTag> PageTags = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageVersion> PageVersions = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageAccessRule> AccessRules = new HashSet<>();

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public Set<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Set<PageTag> PageTags) { this.PageTags = PageTags; }
    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public Set<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;

    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;

    @Column(nullable = false, length = 50)
    private String Name;

    private String Description;

    @Column(nullable = false, length = 50)
    private String FileName;

    private boolean IsArchived;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    @Column(nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new HashSet<>();

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;

    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(nullable = false, length = 50)
    private String Name;

    private String Description;

    @Column(nullable = false, length = 50)
    private String FileName;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryId;

    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(length = 200)
    private String Name;

    @Column(nullable = false, length = 200)
    private String UrlPath;

    private int AccessRuleViolationActionId;

    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<Page> Pages = new HashSet<>();

    @OneToMany(mappedBy = "ParentPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectory> ChildPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryLocale> PageDirectoryLocales = new HashSet<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> AccessRules = new HashSet<>();

    @OneToMany(mappedBy = "DescendantPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> AncestorPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "AncestorPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> DescendantPageDirectories = new HashSet<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<Page> getPages() { return Pages; }
    public void setPages(Set<Page> Pages) { this.Pages = Pages; }
    public Set<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Set<PageDirectory> ChildPageDirectories) { this.ChildPageDirectories = ChildPageDirectories; }
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Set<PageDirectoryClosure> AncestorPageDirectories) { this.AncestorPageDirectories = AncestorPageDirectories; }
    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Set<PageDirectoryClosure> DescendantPageDirectories) { this.DescendantPageDirectories = DescendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryAccessRuleId;

    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
}
```

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Shop;

import java.util.Objects;

public class PageDirectoryClosureId implements java.io.Serializable {
    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureId() { }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureId other)) return false;
        return AncestorPageDirectoryId == other.AncestorPageDirectoryId && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryLocaleId;

    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(nullable = false, length = 64)
    private String UrlPath;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "PageDirectoryId")
    private PageDirectory PageDirectory;

    private int Depth;

    @Column(nullable = false)
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;

    @Column(nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup", fetch = FetchType.LAZY)
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentPageGroup", fetch = FetchType.LAZY)
    private Set<PageGroup> ChildPageGroups = new HashSet<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public Set<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Set<PageGroup> ChildPageGroups) { this.ChildPageGroups = ChildPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {
    @Id
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    private int Ordering;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageGroupItemId.java | JavaEntity
```java
package Shop;

import java.util.Objects;

public class PageGroupItemId implements java.io.Serializable {
    private int PageId;
    private int PageGroupId;

    public PageGroupItemId() { }

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemId other)) return false;
        return PageId == other.PageId && PageGroupId == other.PageGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PageGroupId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {
    @Id
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTagId.java | JavaEntity
```java
package Shop;

import java.util.Objects;

public class PageTagId implements java.io.Serializable {
    private int PageId;
    private int TagId;

    public PageTagId() { }

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagId other)) return false;
        return PageId == other.PageId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, TagId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
    @Id
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    private short PublishStatusQueryId;

    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Shop;

import java.util.Objects;

public class PagePublishStatusQueryId implements java.io.Serializable {
    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryId() { }

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryId other)) return false;
        return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateId;

    private int PageTypeId;

    @Column(nullable = false, length = 100)
    private String FileName;

    @Column(nullable = false, length = 400)
    private String FullPath;

    @Column(nullable = false, length = 100)
    private String Name;

    private String Description;

    @Column(length = 6)
    private String CustomEntityDefinitionCode;

    @Column(length = 400)
    private String CustomEntityModelType;

    private boolean IsArchived;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    @Column(nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageTemplateRegion> PageTemplateRegions = new HashSet<>();

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageVersion> PageVersions = new HashSet<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Set<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;

    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(nullable = false, length = 50)
    private String Name;

    private boolean IsCustomEntityRegion;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    @Column(nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;

    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    private int DisplayVersion;

    @Column(nullable = false, length = 300)
    private String Title;

    @Column(nullable = false, length = 300)
    private String MetaDescription;

    private int WorkFlowStatusId;

    private boolean ExcludeFromSitemap;

    @Column(length = 300)
    private String OpenGraphTitle;

    private String OpenGraphDescription;

    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionBlockId;

    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(nullable = false)
    private String SerializedData;

    private int Ordering;

    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @Column(nullable = false)
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;

    @Column(length = 6)
    private String EntityDefinitionCode;

    @Column(nullable = false, length = 6)
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;

    @Column(nullable = false, length = 50)
    private String Title;

    @Column(length = 3)
    private String RoleCode;

    @Column(nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {
    @Id
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Id
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }
}
```

FILE: RolePermissionId.java | JavaEntity
```java
package Shop;

import java.util.Objects;

public class RolePermissionId implements java.io.Serializable {
    private int RoleId;
    private int PermissionId;

    public RolePermissionId() { }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionId other)) return false;
        return RoleId == other.RoleId && PermissionId == other.PermissionId;
    }

    @Override
    public int hashCode() { return Objects.hash(RoleId, PermissionId); }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int TagId;

    @Column(nullable = false, length = 32)
    private String TagText;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`User`", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;

    @Column(length = 32)
    private String FirstName;

    @Column(length = 32)
    private String LastName;

    @Column(length = 150)
    private String DisplayName;

    @Column(length = 150)
    private String Email;

    @Column(length = 150)
    private String UniqueEmail;

    @Column(nullable = false, length = 150)
    private String Username;

    @Column(nullable = false, length = 150)
    private String UniqueUsername;

    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    private String Password;

    private Integer PasswordHashVersion;

    @Column(nullable = false)
    private String SecurityStamp;

    private LocalDateTime DeletedDate;

    private LocalDateTime DeactivatedDate;

    @Column(nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    private LocalDateTime LastSignInDate;

    private LocalDateTime PreviousSignInDate;

    private boolean RequirePasswordChange;

    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(nullable = false, length = 3)
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    private boolean IsSystemAccount;

    private LocalDateTime AccountVerifiedDate;

    @Column(nullable = false)
    private LocalDateTime CreateDate;

    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUsername() { return Username; }
    public void setUsername(String Username) { this.Username = Username; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
    public String getPassword() { return Password; }
    public void setPassword(String Password) { this.Password = Password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(nullable = false, length = 3)
    private String UserAreaCode;

    @Column(nullable = false, length = 20)
    private String Name;

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> Users) { this.Users = Users; }
    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: GetUserForAuthentication.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForAuthentication {
    public static TypedQuery<User> getUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            select u from User u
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

FILE: GetUserForAuthentication.jpql | JpqlQuery
```
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = """
            select l from Locale l
            where l.IsActive = true
            order by l.LocaleName
            """;
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
select l from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypes {
    public static TypedQuery<PageBlockType> getAllPageBlockTypes(EntityManager em) {
        String jpql = """
            select t from PageBlockType t
            left join fetch t.PageBlockTemplates
            where t.IsArchived = false
            order by t.Name
            """;
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypes.jpql | JpqlQuery
```
select t from PageBlockType t
left join fetch t.PageBlockTemplates
where t.IsArchived = false
order by t.Name
```

FILE: GetAllPageDirectoriesWithRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoriesWithRules {
    public static TypedQuery<PageDirectory> getAllPageDirectoriesWithRules(EntityManager em) {
        String jpql = """
            select d from PageDirectory d
            left join fetch d.AccessRules
            left join fetch d.PageDirectoryLocales
            """;
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoriesWithRules.jpql | JpqlQuery
```
select d from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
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
```
select g.GroupName, g.PageGroupId, g.ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        String jpql = """
            select g, g.Creator,
                   (select count(i) from PageGroupItem i where i.PageGroup = g)
            from PageGroup g
            order by g.GroupName
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
select g, g.Creator,
       (select count(i) from PageGroupItem i where i.PageGroup = g)
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplates {
    public static TypedQuery<PageTemplate> getAllPageTemplates(EntityManager em) {
        String jpql = """
            select p from PageTemplate p
            where p.IsArchived = false
            order by p.FileName
            """;
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplates.jpql | JpqlQuery
```
select p from PageTemplate p
where p.IsArchived = false
order by p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = """
            select p from Page p
            left join fetch p.AccessRules
            where p.PageId = :pageId
            """;
        return em.createQuery(jpql, Page.class)
                 .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
select p from Page p
left join fetch p.AccessRules
where p.PageId = :pageId
```

FILE: GetPageInheritedAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> getPageInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            select c from PageDirectoryClosure c
            join fetch c.AncestorPageDirectory a
            left join fetch a.AccessRules
            left join fetch a.PageDirectoryPath
            where c.DescendantPageDirectoryId = :pageDirectoryId
              and exists (select r from PageDirectoryAccessRule r
                          where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                 .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select r from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            select c from PageDirectoryClosure c
            join fetch c.AncestorPageDirectory a
            left join fetch a.AccessRules
            left join fetch a.PageDirectoryPath
            where c.DescendantPageDirectoryId = :pageDirectoryId
              and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              and exists (select r from PageDirectoryAccessRule r
                          where r.PageDirectoryId = c.AncestorPageDirectoryId)
            order by c.Distance desc
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                 .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```
select c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = """
            select d from PageDirectory d
            left join fetch d.AccessRules
            where d.PageDirectoryId = :pageDirectoryId
            """;
        return em.createQuery(jpql, PageDirectory.class)
                 .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
select d from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        String jpql = """
            select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
            from PageDirectory d
            where d.PageDirectoryId in :pageDirectoryIds
            """;
        return em.createQuery(jpql)
                 .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
from PageDirectory d
where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query getPageDirectoryTree(EntityManager em) {
        String jpql = """
            select d, d.Creator,
                   (select count(p) from Page p where p.PageDirectory = d)
            from PageDirectory d
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
select d, d.Creator,
       (select count(p) from Page p where p.PageDirectory = d)
from PageDirectory d
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        String jpql = """
            select b from PageVersionBlock b
            where b.PageBlockType.IsArchived = false
              and b.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
                 .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
select b from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageVersionBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionIds(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = """
            select b from PageVersionBlock b
            where b.PageBlockType.IsArchived = false
              and b.PageVersionId in :pageVersionIds
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
                 .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```
select b from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionForRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRender {
    public static TypedQuery<PageVersion> getPageVersionForRender(EntityManager em, int pageId, int pageVersionId) {
        String jpql = """
            select v from PageVersion v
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
                 .setMaxResults(1);
    }
}
```

FILE: GetPageVersionForRender.jpql | JpqlQuery
```
select v from PageVersion v
join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionForRenderSummary.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRenderSummary {
    public static TypedQuery<PageVersion> getPageVersionForRenderSummary(EntityManager em, int pageId, int pageVersionId) {
        String jpql = """
            select v from PageVersion v
            left join fetch v.OpenGraphImageAsset
            join v.PageTemplate t
            where t.IsArchived = false
              and v.PageId = :pageId
              and v.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
                 .setParameter("pageId", pageId)
                 .setParameter("pageVersionId", pageVersionId)
                 .setMaxResults(1);
    }
}
```

FILE: GetPageVersionForRenderSummary.jpql | JpqlQuery
```
select v from PageVersion v
left join fetch v.OpenGraphImageAsset
join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        String jpql = """
            select p from Page p
            left join fetch p.AccessRules
            """;
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```
select p from Page p
left join fetch p.AccessRules
```

FILE: GetPageRouteLookupVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupVersions {
    public static Query getPageRouteLookupVersions(EntityManager em) {
        String jpql = """
            select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId,
                   v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
            from PageVersion v
            where v.PageTemplate.IsArchived = false
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupVersions.jpql | JpqlQuery
```
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId,
       v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
from PageVersion v
where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupTemplates {
    public static Query getPageRouteLookupTemplates(EntityManager em) {
        String jpql = """
            select t.PageTemplateId,
                   (select count(r) from PageTemplateRegion r
                    where r.PageTemplate = t and r.IsCustomEntityRegion = false),
                   (select count(r) from PageTemplateRegion r
                    where r.PageTemplate = t and r.IsCustomEntityRegion = true)
            from PageTemplate t
            where t.IsArchived = false
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupTemplates.jpql | JpqlQuery
```
select t.PageTemplateId,
       (select count(r) from PageTemplateRegion r
        where r.PageTemplate = t and r.IsCustomEntityRegion = false),
       (select count(r) from PageTemplateRegion r
        where r.PageTemplate = t and r.IsCustomEntityRegion = true)
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        String jpql = """
            select r from PageAccessRule r
            order by r.UserAreaCode, r.RoleId
            """;
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```
select r from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, List<Integer> pageIds) {
        String jpql = """
            select pg from PagePublishStatusQuery q
            join q.Page pg
            join fetch pg.Creator
            where q.PublishStatusQueryId = 1
              and q.PageVersion.PageTemplate.IsArchived = false
              and q.PageId in :pageIds
            """;
        return em.createQuery(jpql, Page.class)
                 .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
select pg from PagePublishStatusQuery q
join q.Page pg
join fetch pg.Creator
where q.PublishStatusQueryId = 1
  and q.PageVersion.PageTemplate.IsArchived = false
  and q.PageId in :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = """
            select t from PageTemplate t
            left join fetch t.PageTemplateRegions
            where t.PageTemplateId = :pageTemplateId
            """;
        return em.createQuery(jpql, PageTemplate.class)
                 .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
select t from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummaries {
    public static Query getPageVersionEntityMicroSummaries(EntityManager em, List<Integer> pageVersionIds) {
        String jpql = """
            select v.PageVersionId, v.PageId, v.Title,
                   (select count(q) from PagePublishStatusQuery q where q.PageVersion = v)
            from PageVersion v
            where v.PageVersionId in :pageVersionIds
            """;
        return em.createQuery(jpql)
                 .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummaries.jpql | JpqlQuery
```
select v.PageVersionId, v.PageId, v.Title,
       (select count(q) from PagePublishStatusQuery q where q.PageVersion = v)
from PageVersion v
where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionBlockEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummaries {
    public static Query getPageVersionBlockEntityMicroSummaries(EntityManager em, List<Integer> pageVersionBlockIds) {
        String jpql = """
            select b.PageVersionBlockId, v.PageId, v.Title,
                   (select count(q) from PagePublishStatusQuery q where q.PageVersion = v)
            from PageVersionBlock b
            join b.PageVersion v
            where b.PageBlockType.IsArchived = false
              and b.PageVersionBlockId in :pageVersionBlockIds
            """;
        return em.createQuery(jpql)
                 .setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummaries.jpql | JpqlQuery
```
select b.PageVersionBlockId, v.PageId, v.Title,
       (select count(q) from PagePublishStatusQuery q where q.PageVersion = v)
from PageVersionBlock b
join b.PageVersion v
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetails.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetails {
    public static Query getPageVersionBlockRenderDetails(EntityManager em, int pageVersionBlockId) {
        String jpql = """
            select b, b.PageBlockType.FileName
            from PageVersionBlock b
            where b.PageBlockType.IsArchived = false
              and b.PageVersionBlockId = :pageVersionBlockId
            """;
        return em.createQuery(jpql)
                 .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetails.jpql | JpqlQuery
```
select b, b.PageBlockType.FileName
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIds {
    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        String jpql = """
            select b.PageVersionBlockId
            from PageVersionBlock b
            where b.PageBlockType.IsArchived = false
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

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```
select b.PageVersionBlockId
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId
  and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

FILE: GetPageVersionForDetails.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForDetails {
    public static TypedQuery<PageVersion> getPageVersionForDetails(EntityManager em, int id) {
        String jpql = """
            select v from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            join fetch v.Page p
            join fetch p.Creator
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            left join fetch v.OpenGraphImageAsset oga
            left join fetch oga.Creator
            where t.IsArchived = false
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     case when v.WorkFlowStatusId = 2 then 1 else 0 end desc,
                     v.CreateDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
                 .setParameter("id", id)
                 .setMaxResults(1);
    }
}
```

FILE: GetPageVersionForDetails.jpql | JpqlQuery
```
select v from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
join fetch v.Page p
join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset oga
left join fetch oga.Creator
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         case when v.WorkFlowStatusId = 2 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId) {
        String jpql = """
            select v from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            left join fetch v.OpenGraphImageAsset
            where t.IsArchived = false
              and v.PageId = :pageId
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     v.CreateDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
                 .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
select v from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :pageId
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    public static Query getRoleCodes(EntityManager em) {
        String jpql = """
            select r.RoleCode, r.RoleId
            from Role r
            where r.RoleCode is not null
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```
select r.RoleCode, r.RoleId
from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserFields.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserFields {
    public static Query getUpdateCurrentUserFields(EntityManager em, int userId) {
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

FILE: GetUpdateCurrentUserFields.jpql | JpqlQuery
```
select u.Email, u.FirstName, u.LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageTags.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageTags {
    public static TypedQuery<Page> getUpdatePageTags(EntityManager em, int id) {
        String jpql = """
            select p from Page p
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            where p.PageId = :id
            """;
        return em.createQuery(jpql, Page.class)
                 .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageTags.jpql | JpqlQuery
```
select p from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :id
```

FILE: GetUpdatePageDirectory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectory {
    public static TypedQuery<PageDirectory> getUpdatePageDirectory(EntityManager em, int id) {
        String jpql = """
            select d from PageDirectory d
            where d.PageDirectoryId = :id
            """;
        return em.createQuery(jpql, PageDirectory.class)
                 .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageDirectory.jpql | JpqlQuery
```
select d from PageDirectory d
where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersion {
    public static Query getUpdatePageDraftVersion(EntityManager em, int id) {
        String jpql = """
            select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId,
                   v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title
            from PageVersion v
            where v.PageTemplate.IsArchived = false
              and v.PageId = :id
              and v.WorkFlowStatusId = 1
            """;
        return em.createQuery(jpql)
                 .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageDraftVersion.jpql | JpqlQuery
```
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId,
       v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title
from PageVersion v
where v.PageTemplate.IsArchived = false
  and v.PageId = :id
  and v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlock.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlock {
    public static Query getUpdatePageVersionBlock(EntityManager em, int id) {
        String jpql = """
            select b, b.PageBlockType.FileName
            from PageVersionBlock b
            where b.PageVersionBlockId = :id
            """;
        return em.createQuery(jpql)
                 .setParameter("id", id);
    }
}
```

FILE: GetUpdatePageVersionBlock.jpql | JpqlQuery
```
select b, b.PageBlockType.FileName
from PageVersionBlock b
where b.PageVersionBlockId = :id
```

FILE: GetUpdateUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUser {
    public static TypedQuery<User> getUpdateUser(EntityManager em, int id