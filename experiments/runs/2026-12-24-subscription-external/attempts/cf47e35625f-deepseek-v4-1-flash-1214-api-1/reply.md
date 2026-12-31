FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`EmailDomain`", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`EmailDomainId`")
    private int EmailDomainId;

    @Column(name = "`Name`", nullable = false, length = 255)
    private String Name;

    @Column(name = "`NameHash`", nullable = false, columnDefinition = "binary(32)")
    private byte[] NameHash;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain", fetch = FetchType.LAZY)
    private List<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> Users) { this.Users = Users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`ImageAsset`", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`ImageAssetId`")
    private int ImageAssetId;

    @Column(name = "`FileName`", nullable = false, length = 130)
    private String FileName;

    @Column(name = "`FileNameOnDisk`", nullable = false, columnDefinition = "varchar(50)")
    private String FileNameOnDisk;

    @Column(name = "`FileExtension`", nullable = false, length = 30)
    private String FileExtension;

    @Column(name = "`VerificationToken`", nullable = false, columnDefinition = "char(6)")
    private String VerificationToken;

    @Column(name = "`WidthInPixels`", nullable = false)
    private int WidthInPixels;

    @Column(name = "`HeightInPixels`", nullable = false)
    private int HeightInPixels;

    @Column(name = "`ImageCropAnchorLocationId`")
    private Integer DefaultAnchorLocation;

    @Column(name = "`Title`", nullable = false, length = 130)
    private String Title;

    @Column(name = "`FileSizeInBytes`", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "`FileUpdateDate`", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "`UpdateDate`", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "`UpdaterId`", nullable = false)
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`UpdaterId`", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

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
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> ImageAssetTags) { this.ImageAssetTags = ImageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`ImageAssetGroup`", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`ImageAssetGroupId`")
    private int ImageAssetGroupId;

    @Column(name = "`GroupName`", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "`ParentImageAssetGroupId`")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`ParentImageAssetGroupId`", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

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
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> ChildImageAssetGroups) { this.ChildImageAssetGroups = ChildImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`ImageAssetGroupItem`", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {
    @Id
    @Column(name = "`ImageAssetId`")
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`ImageAssetId`", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "`ImageAssetGroupId`")
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`ImageAssetGroupId`", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "`Ordering`", nullable = false)
    private int Ordering;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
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

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {
    public int ImageAssetId;
    public int ImageAssetGroupId;

    public ImageAssetGroupItemId() { }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetGroupItemId)) return false;
        ImageAssetGroupItemId that = (ImageAssetGroupItemId) o;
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`ImageAssetTag`", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {
    @Id
    @Column(name = "`ImageAssetId`")
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`ImageAssetId`", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "`TagId`")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`TagId`", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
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

FILE: ImageAssetTagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {
    public int ImageAssetId;
    public int TagId;

    public ImageAssetTagId() { }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof ImageAssetTagId)) return false;
        ImageAssetTagId that = (ImageAssetTagId) o;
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
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`Locale`", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`LocaleId`")
    private int LocaleId;

    @Column(name = "`ParentLocaleId`")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`ParentLocaleId`", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "`IETFLanguageTag`", nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(name = "`LocaleName`", nullable = false, length = 64)
    private String LocaleName;

    @Column(name = "`IsActive`", nullable = false)
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale", fetch = FetchType.LAZY)
    private List<Locale> ChildLocales = new ArrayList<>();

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
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`Page`", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageId`")
    private int PageId;

    @Column(name = "`PageDirectoryId`", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageDirectoryId`", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "`LocaleId`")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`LocaleId`", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "`UrlPath`", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "`PageTypeId`", nullable = false)
    private int PageTypeId;

    @Column(name = "`CustomEntityDefinitionCode`", columnDefinition = "char(6)")
    private String CustomEntityDefinitionCode;

    @Column(name = "`PublishStatusCode`", nullable = false, columnDefinition = "char(1)")
    private String PublishStatusCode;

    @Column(name = "`PublishDate`")
    private LocalDateTime PublishDate;

    @Column(name = "`LastPublishDate`")
    private LocalDateTime LastPublishDate;

    @Column(name = "`AccessRuleViolationActionId`", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "`UserAreaCodeForSignInRedirect`", columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`UserAreaCodeForSignInRedirect`", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageVersion> PageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageAccessRule> AccessRules = new ArrayList<>();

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
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageAccessRule`", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageAccessRuleId`")
    private int PageAccessRuleId;

    @Column(name = "`PageId`", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageId`", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "`UserAreaCode`", nullable = false, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`UserAreaCode`", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "`RoleId`")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`RoleId`", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`PageBlockType`", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageBlockTypeId`")
    private int PageBlockTypeId;

    @Column(name = "`Name`", nullable = false, length = 50)
    private String Name;

    @Column(name = "`Description`", columnDefinition = "nvarchar(max)")
    private String Description;

    @Column(name = "`FileName`", nullable = false, length = 50)
    private String FileName;

    @Column(name = "`IsArchived`", nullable = false)
    private boolean IsArchived;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`UpdateDate`", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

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
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageBlockTypeTemplate`", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageBlockTypeTemplateId`")
    private int PageBlockTypeTemplateId;

    @Column(name = "`PageBlockTypeId`", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageBlockTypeId`", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "`Name`", nullable = false, length = 50)
    private String Name;

    @Column(name = "`Description`", columnDefinition = "nvarchar(max)")
    private String Description;

    @Column(name = "`FileName`", nullable = false, length = 50)
    private String FileName;

    @Column(name = "`CreateDate`", nullable = false)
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`PageDirectory`", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageDirectoryId`")
    private int PageDirectoryId;

    @Column(name = "`ParentPageDirectoryId`")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`ParentPageDirectoryId`", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "`Name`", length = 200)
    private String Name;

    @Column(name = "`UrlPath`", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "`AccessRuleViolationActionId`")
    private Integer AccessRuleViolationActionId;

    @Column(name = "`UserAreaCodeForSignInRedirect`", columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`UserAreaCodeForSignInRedirect`", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "DescendantPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "AncestorPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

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
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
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
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> Pages) { this.Pages = Pages; }
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> ChildPageDirectories) { this.ChildPageDirectories = ChildPageDirectories; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> AncestorPageDirectories) { this.AncestorPageDirectories = AncestorPageDirectories; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> DescendantPageDirectories) { this.DescendantPageDirectories = DescendantPageDirectories; }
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
@Table(name = "`PageDirectoryAccessRule`", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageDirectoryAccessRuleId`")
    private int PageDirectoryAccessRuleId;

    @Column(name = "`PageDirectoryId`", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageDirectoryId`", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "`UserAreaCode`", nullable = false, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`UserAreaCode`", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "`RoleId`")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`RoleId`", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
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
@Table(name = "`PageDirectoryClosure`", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {
    @Id
    @Column(name = "`AncestorPageDirectoryId`")
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`AncestorPageDirectoryId`", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "`DescendantPageDirectoryId`")
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`DescendantPageDirectoryId`", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "`Distance`", nullable = false)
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

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {
    public int AncestorPageDirectoryId;
    public int DescendantPageDirectoryId;

    public PageDirectoryClosureId() { }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureId)) return false;
        PageDirectoryClosureId that = (PageDirectoryClosureId) o;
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
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageDirectoryLocale`", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageDirectoryLocaleId`")
    private int PageDirectoryLocaleId;

    @Column(name = "`PageDirectoryId`", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageDirectoryId`", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "`LocaleId`", nullable = false)
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`LocaleId`", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "`UrlPath`", nullable = false, length = 64)
    private String UrlPath;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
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
@Table(name = "`PageDirectoryPath`", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    @Column(name = "`PageDirectoryId`")
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageDirectoryId`", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "`Depth`", nullable = false)
    private int Depth;

    @Column(name = "`FullUrlPath`", nullable = false, columnDefinition = "nvarchar(max)")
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`PageGroup`", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageGroupId`")
    private int PageGroupId;

    @Column(name = "`GroupName`", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "`ParentPageGroupId`")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`ParentPageGroupId`", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup", fetch = FetchType.LAZY)
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup", fetch = FetchType.LAZY)
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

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
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> ChildPageGroups) { this.ChildPageGroups = ChildPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageGroupItem`", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {
    @Id
    @Column(name = "`PageId`")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageId`", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "`PageGroupId`")
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageGroupId`", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "`Ordering`", nullable = false)
    private int Ordering;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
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

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {
    public int PageId;
    public int PageGroupId;

    public PageGroupItemId() { }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageGroupItemId)) return false;
        PageGroupItemId that = (PageGroupItemId) o;
        return PageId == that.PageId && PageGroupId == that.PageGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PageGroupId);
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "`PagePublishStatusQuery`", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
    @Id
    @Column(name = "`PageId`")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageId`", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "`PublishStatusQueryId`")
    private short PublishStatusQueryId;

    @Column(name = "`PageVersionId`", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageVersionId`", insertable = false, updatable = false)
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

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {
    public int PageId;
    public short PublishStatusQueryId;

    public PagePublishStatusQueryId() { }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PagePublishStatusQueryId)) return false;
        PagePublishStatusQueryId that = (PagePublishStatusQueryId) o;
        return PageId == that.PageId && PublishStatusQueryId == that.PublishStatusQueryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PublishStatusQueryId);
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageTag`", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {
    @Id
    @Column(name = "`PageId`")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageId`", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "`TagId`")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`TagId`", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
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

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {
    public int PageId;
    public int TagId;

    public PageTagId() { }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageTagId)) return false;
        PageTagId that = (PageTagId) o;
        return PageId == that.PageId && TagId == that.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, TagId);
    }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`PageTemplate`", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageTemplateId`")
    private int PageTemplateId;

    @Column(name = "`PageTypeId`", nullable = false)
    private int PageTypeId;

    @Column(name = "`FileName`", nullable = false, length = 100)
    private String FileName;

    @Column(name = "`FullPath`", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "`Name`", nullable = false, length = 100)
    private String Name;

    @Column(name = "`Description`", columnDefinition = "nvarchar(max)")
    private String Description;

    @Column(name = "`CustomEntityDefinitionCode`", columnDefinition = "char(6)")
    private String CustomEntityDefinitionCode;

    @Column(name = "`CustomEntityModelType`", length = 400)
    private String CustomEntityModelType;

    @Column(name = "`IsArchived`", nullable = false)
    private boolean IsArchived;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`UpdateDate`", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private List<PageVersion> PageVersions = new ArrayList<>();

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
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`PageTemplateRegion`", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageTemplateRegionId`")
    private int PageTemplateRegionId;

    @Column(name = "`PageTemplateId`", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageTemplateId`", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "`Name`", nullable = false, length = 50)
    private String Name;

    @Column(name = "`IsCustomEntityRegion`", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`UpdateDate`", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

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
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`PageVersion`", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageVersionId`")
    private int PageVersionId;

    @Column(name = "`PageId`", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageId`", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "`PageTemplateId`", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageTemplateId`", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "`DisplayVersion`", nullable = false)
    private int DisplayVersion;

    @Column(name = "`Title`", nullable = false, length = 300)
    private String Title;

    @Column(name = "`MetaDescription`", length = 300)
    private String MetaDescription;

    @Column(name = "`WorkFlowStatusId`", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "`ExcludeFromSitemap`", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "`OpenGraphTitle`", length = 300)
    private String OpenGraphTitle;

    @Column(name = "`OpenGraphDescription`", columnDefinition = "nvarchar(max)")
    private String OpenGraphDescription;

    @Column(name = "`OpenGraphImageId`")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`OpenGraphImageId`", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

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
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`PageVersionBlock`", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PageVersionBlockId`")
    private int PageVersionBlockId;

    @Column(name = "`PageVersionId`", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageVersionId`", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "`PageTemplateRegionId`", nullable = false)
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageTemplateRegionId`", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "`PageBlockTypeId`", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageBlockTypeId`", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "`SerializedData`", nullable = false, columnDefinition = "nvarchar(max)")
    private String SerializedData;

    @Column(name = "`Ordering`", nullable = false)
    private int Ordering;

    @Column(name = "`PageBlockTypeTemplateId`")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PageBlockTypeTemplateId`", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "`UpdateDate`", nullable = false)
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`Permission`", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`PermissionId`")
    private int PermissionId;

    @Column(name = "`EntityDefinitionCode`", columnDefinition = "char(6)")
    private String EntityDefinitionCode;

    @Column(name = "`PermissionCode`", nullable = false, columnDefinition = "char(6)")
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission", fetch = FetchType.LAZY)
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`Role`", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`RoleId`")
    private int RoleId;

    @Column(name = "`Title`", nullable = false, length = 50)
    private String Title;

    @Column(name = "`RoleCode`", columnDefinition = "char(3)")
    private String RoleCode;

    @Column(name = "`UserAreaCode`", nullable = false, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`UserAreaCode`", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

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
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "`RolePermission`", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {
    @Id
    @Column(name = "`RoleId`")
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`RoleId`", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "`PermissionId`")
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`PermissionId`", insertable = false, updatable = false)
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

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {
    public int RoleId;
    public int PermissionId;

    public RolePermissionId() { }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof RolePermissionId)) return false;
        RolePermissionId that = (RolePermissionId) o;
        return RoleId == that.RoleId && PermissionId == that.PermissionId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(RoleId, PermissionId);
    }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "`Tag`", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "`TagId`")
    private int TagId;

    @Column(name = "`TagText`", nullable = false, length = 32)
    private String TagText;

    @Column(name = "`CreateDate`", nullable = false)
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
    @Column(name = "`UserId`")
    private int UserId;

    @Column(name = "`FirstName`", length = 32)
    private String FirstName;

    @Column(name = "`LastName`", length = 32)
    private String LastName;

    @Column(name = "`DisplayName`", length = 150)
    private String DisplayName;

    @Column(name = "`Email`", length = 150)
    private String Email;

    @Column(name = "`UniqueEmail`", length = 150)
    private String UniqueEmail;

    @Column(name = "`Username`", nullable = false, length = 150)
    private String Username;

    @Column(name = "`UniqueUsername`", nullable = false, length = 150)
    private String UniqueUsername;

    @Column(name = "`EmailDomainId`")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`EmailDomainId`", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "`Password`", columnDefinition = "nvarchar(max)")
    private String Password;

    @Column(name = "`PasswordHashVersion`")
    private Integer PasswordHashVersion;

    @Column(name = "`SecurityStamp`", nullable = false, columnDefinition = "nvarchar(max)")
    private String SecurityStamp;

    @Column(name = "`DeletedDate`")
    private LocalDateTime DeletedDate;

    @Column(name = "`DeactivatedDate`")
    private LocalDateTime DeactivatedDate;

    @Column(name = "`LastPasswordChangeDate`", nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "`LastSignInDate`")
    private LocalDateTime LastSignInDate;

    @Column(name = "`PreviousSignInDate`")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "`RequirePasswordChange`", nullable = false)
    private boolean RequirePasswordChange;

    @Column(name = "`RoleId`", nullable = false)
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`RoleId`", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "`UserAreaCode`", nullable = false, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`UserAreaCode`", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "`IsSystemAccount`")
    private boolean IsSystemAccount;

    @Column(name = "`AccountVerifiedDate`")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "`CreateDate`", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "`CreatorId`")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "`CreatorId`", insertable = false, updatable = false)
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "`UserArea`", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "`UserAreaCode`", columnDefinition = "char(3)")
    private String UserAreaCode;

    @Column(name = "`Name`", nullable = false, length = 20)
    private String Name;

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> Users) { this.Users = Users; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandler {
    public static TypedQuery<User> GetUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.jpql | JpqlQuery
```text
select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandler {
    public static TypedQuery<Locale> GetAllLocales(EntityManager em) {
        String jpql = "select l from Locale l where l.IsActive = true order by l.LocaleName asc";
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.jpql | JpqlQuery
```text
select l from Locale l where l.IsActive = true order by l.LocaleName asc
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandler {
    public static TypedQuery<PageBlockType> Query(EntityManager em) {
        String jpql = "select p from PageBlockType p where p.IsArchived = false order by p.Name asc";
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.jpql | JpqlQuery
```text
select p from PageBlockType p where p.IsArchived = false order by p.Name asc
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em) {
        String jpql = "select d from PageDirectory d";
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.jpql | JpqlQuery
```text
select d from PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandler {
    public static Query ExecuteAsync(EntityManager em) {
        String jpql = "select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName asc";
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.jpql | JpqlQuery
```text
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName asc
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandler {
    public static Query ExecuteAsync(EntityManager em) {
        String sql = """
SELECT g.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
FROM [{{schema}}].[PageGroup] g
INNER JOIN [{{schema}}].[User] c ON c.UserId = g.CreatorId
ORDER BY g.GroupName
""";
        return em.createNativeQuery(sql);
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.sql | SqlQuery
```sql
SELECT g.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
FROM [{{schema}}].[PageGroup] g
INNER JOIN [{{schema}}].[User] c ON c.UserId = g.CreatorId
ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandler {
    public static TypedQuery<PageTemplate> ExecuteAsync(EntityManager em) {
        String jpql = "select p from PageTemplate p where p.IsArchived = false order by p.FileName asc";
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.jpql | JpqlQuery
```text
select p from PageTemplate p where p.IsArchived = false order by p.FileName asc
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler {
    public static TypedQuery<Page> ExecuteAsync(EntityManager em, int PageId) {
        String jpql = "select p from Page p where p.PageId = :PageId";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("PageId", PageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.jpql | JpqlQuery
```text
select p from Page p where p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> MapInheritedRules(EntityManager em, int DescendantPageDirectoryId) {
        String jpql = "select d from PageDirectoryClosure d where d.DescendantPageDirectoryId = :DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId) order by d.Distance desc";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("DescendantPageDirectoryId", DescendantPageDirectoryId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```text
select d from PageDirectoryClosure d where d.DescendantPageDirectoryId = :DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId) order by d.Distance desc
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandler {
    public static TypedQuery<PageVersion> GetPageVersionByIdAsync(EntityManager em, int id) {
        String jpql = "select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.jpql | JpqlQuery
```text
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em, int PageDirectoryId) {
        String jpql = "select d from PageDirectory d where d.PageDirectoryId = :PageDirectoryId";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("PageDirectoryId", PageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.jpql | JpqlQuery
```text
select d from PageDirectory d where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> MapInheritedRules(EntityManager em, int DescendantPageDirectoryId) {
        String jpql = "select d from PageDirectoryClosure d where d.DescendantPageDirectoryId = :DescendantPageDirectoryId and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId) order by d.Distance desc";
        TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
        query.setParameter("DescendantPageDirectoryId", DescendantPageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.jpql | JpqlQuery
```text
select d from PageDirectoryClosure d where d.DescendantPageDirectoryId = :DescendantPageDirectoryId and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = d.AncestorPageDirectoryId) order by d.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {
    public static Query ExecuteAsync(EntityManager em, Collection<Integer> PageDirectoryIds) {
        String jpql = "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :PageDirectoryIds";
        Query query = em.createQuery(jpql);
        query.setParameter("PageDirectoryIds", PageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```text
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :PageDirectoryIds
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandler {
    public static Query ExecuteAsync(EntityManager em) {
        String sql = """
SELECT d.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
FROM [{{schema}}].[PageDirectory] d
INNER JOIN [{{schema}}].[User] c ON c.UserId = d.CreatorId
""";
        return em.createNativeQuery(sql);
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.sql | SqlQuery
```sql
SELECT d.*, c.*, (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
FROM [{{schema}}].[PageDirectory] d
INNER JOIN [{{schema}}].[User] c ON c.UserId = d.CreatorId
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandler {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksAsync(EntityManager em, int PageVersionId) {
        String jpql = "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("PageVersionId", PageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler {
    public static TypedQuery<PageVersion> QueryPageAsync(EntityManager em, int PageId, int PageVersionId) {
        String jpql = "select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :PageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("PageId", PageId);
        query.setParameter("PageVersionId", PageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.jpql | JpqlQuery
```text
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync {
    public static TypedQuery<PageVersionBlock> GetPageBlocksAsync(EntityManager em, int PageVersionId) {
        String jpql = "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("PageVersionId", PageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQueryHandler {
    public static TypedQuery<PageVersionBlock> GetPageBlocksAsync(EntityManager em, Collection<Integer> versionIds) {
        String jpql = "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in :versionIds";
        TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.jpql | JpqlQuery
```text
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in :versionIds
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandler {
    public static TypedQuery<PageVersion> QueryPageAsync(EntityManager em, int PageId, int PageVersionId) {
        String jpql = "select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :PageVersionId";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("PageId", PageId);
        query.setParameter("PageVersionId", PageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.jpql | JpqlQuery
```text
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :PageId and v.PageVersionId = :PageVersionId
```

FILE: GetPageRouteLookupQueryHandler_GetPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetPages {
    public static TypedQuery<Page> GetPagesAsync(EntityManager em) {
        String jpql = "select p from Page p";
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPages.jpql | JpqlQuery
```text
select p from Page p
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageVersions {
    public static Query GetPageVersionsAsync(EntityManager em) {
        String jpql = "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false";
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersions.jpql | JpqlQuery
```text
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v where v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandler_GetPageTemplates {
    public static Query GetPageTemplatesAsync(EntityManager em) {
        String sql = """
SELECT t.PageTemplateId,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions
FROM [{{schema}}].[PageTemplate] t
WHERE t.IsArchived = 0
""";
        return em.createNativeQuery(sql);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplates.sql | SqlQuery
```sql
SELECT t.PageTemplateId,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions,
       CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions
FROM [{{schema}}].[PageTemplate] t
WHERE t.IsArchived = 0
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandler_GetAccessRules {
    public static TypedQuery<PageAccessRule> GetAccessRulesAsync(EntityManager em) {
        String jpql = "select r from PageAccessRule r order by r.UserAreaCode asc, r.RoleId asc";
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRules.jpql | JpqlQuery
```text
select r from PageAccessRule r order by r.UserAreaCode asc, r.RoleId asc
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQueryHandler {
    public static TypedQuery<Page> QueryPages(EntityManager em, Collection<Integer> PageIds) {
        String jpql = "select p.Page from PagePublishStatusQuery p where p.PublishStatusQueryId = 1 and p.PageVersion.PageTemplate.IsArchived = false and p.PageId in :PageIds";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("PageIds", PageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```text
select p.Page from PagePublishStatusQuery p where p.PublishStatusQueryId = 1 and p.PageVersion.PageTemplate.IsArchived = false and p.PageId in :PageIds
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandler {
    public static TypedQuery<PageTemplate> ExecuteAsync(EntityManager em, int PageTemplateId) {
        String jpql = "select t from PageTemplate t where t.PageTemplateId = :PageTemplateId";
        TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
        query.setParameter("PageTemplateId", PageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.jpql | JpqlQuery
```text
select t from PageTemplate t where t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {
    public static Query ExecuteAsync(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        String sql = """
SELECT b.PageVersionBlockId,
       v.PageId,
       v.Title,
       CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0 AND b.PageVersionBlockId IN (:PageVersionBlockIds)
""";
        Query query = em.createNativeQuery(sql);
        query.setParameter("PageVersionBlockIds", PageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.sql | SqlQuery
```sql
SELECT b.PageVersionBlockId,
       v.PageId,
       v.Title,
       CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0 AND b.PageVersionBlockId IN (:PageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler {
    public static Query ExecuteAsync(EntityManager em, int PageVersionBlockId) {
        String jpql = "select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId = :PageVersionBlockId";
        Query query = em.createQuery(jpql);
        query.setParameter("PageVersionBlockId", PageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.jpql | JpqlQuery
```text
select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds {
    public static Query GetOrderedBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        String jpql = "select m.PageVersionBlockId from PageVersionBlock m where m.PageBlockType.IsArchived = false and m.PageVersionId = :PageVersionId and m.PageTemplateRegionId = :PageTemplateRegionId order by m.Ordering asc";
        Query query = em.createQuery(jpql);
        query.setParameter("PageVersionId", PageVersionId);
        query.setParameter("PageTemplateRegionId", PageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.jpql | JpqlQuery
```text
select m.PageVersionBlockId from PageVersionBlock m where m.PageBlockType.IsArchived = false and m.PageVersionId = :PageVersionId and m.PageTemplateRegionId = :PageTemplateRegionId order by m.Ordering asc
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {
    public static Query ExecuteAsync(EntityManager em, Collection<Integer> PageVersionIds) {
        String sql = """
SELECT v.PageVersionId,
       v.PageId,
       v.Title,
       CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
FROM [{{schema}}].[PageVersion] v
WHERE v.PageVersionId IN (:PageVersionIds)
""";
        Query query = em.createNativeQuery(sql);
        query.setParameter("PageVersionIds", PageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.sql | SqlQuery
```sql
SELECT v.PageVersionId,
       v.PageId,
       v.Title,
       CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId) = 0 THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
FROM [{{schema}}].[PageVersion] v
WHERE v.PageVersionId IN (:PageVersionIds)
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandler {
    public static TypedQuery<PageVersion> Query(EntityManager em, int id) {
        String jpql = "select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc";
        TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.jpql | JpqlQuery
```text
select v from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQueryHandler {
    public static Query GetRoleCodesAsync(EntityManager em) {
        String jpql = "select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null";
        return em.createQuery(jpql);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.jpql | JpqlQuery
```text
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler {
    public static Query ExecuteAsync(EntityManager em, int userId) {
        String jpql = "select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.jpql | JpqlQuery
```text
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandler {
    public static TypedQuery<Page> ExecuteAsync(EntityManager em, int Id) {
        String jpql = "select p from Page p where p.PageId = :Id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.jpql | JpqlQuery
```text
select p from Page p where p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandler {
    public static TypedQuery<Page> ExecuteAsync(EntityManager em, int Id) {
        String jpql = "select p from Page p where p.PageId = :Id";
        TypedQuery<Page> query = em.createQuery(jpql, Page.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.jpql | JpqlQuery
```text
select p from Page p where p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em, int Id) {
        String jpql = "select d from PageDirectory d where d.PageDirectoryId = :Id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.jpql | JpqlQuery
```text
select d from PageDirectory d where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandler {
    public static TypedQuery<PageDirectory> ExecuteAsync(EntityManager em, int Id) {
        String jpql = "select d from PageDirectory d where d.PageDirectoryId = :Id";
        TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.jpql | JpqlQuery
```text
select d from PageDirectory d where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler {
    public static Query ExecuteAsync(EntityManager em, int Id) {
        String jpql = "select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, case when v.ExcludeFromSitemap = false then true else false end, v.Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :Id and v.WorkFlowStatusId = 1";
        Query query = em.createQuery(jpql);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.jpql | JpqlQuery
```text
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, case when v.ExcludeFromSitemap = false then true else false end, v.Title from PageVersion v where v.PageTemplate.IsArchived = false and v.PageId = :Id and v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler {
    public static Query ExecuteAsync(EntityManager em, int Id) {
        String jpql = "select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageVersionBlockId = :Id";
        Query query = em.createQuery(jpql);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.jpql | JpqlQuery
```text
select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, int Id) {
        String jpql = "select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("Id", Id);
        return query;
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.jpql | JpqlQuery
```text
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, int UserId) {
        String jpql = "select u from User u where u.UserId = :UserId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserId", UserId);
        return query;
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.jpql | JpqlQuery
```text
select u from User u where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, String UserAreaCode, String email) {
        String jpql = "select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserAreaCode", UserAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.jpql | JpqlQuery
```text
select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQueryHandler {
    public static TypedQuery<User> Query(EntityManager em, int UserId) {
        String jpql = "select u from User u where u.UserId = :UserId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserId", UserId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.jpql | JpqlQuery
```text
select u from User u where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, String UserAreaCode, String uniqueUsername) {
        String jpql = "select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserAreaCode", UserAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.jpql | JpqlQuery
```text
select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandler {
    public static TypedQuery<User> ExecuteAsync(EntityManager em, int UserId) {
        String jpql = "select u from User u where u.UserId = :UserId";
        TypedQuery<User> query = em.createQuery(jpql, User.class);
        query.setParameter("UserId", UserId);
        return query;
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.jpql | JpqlQuery
```text
select u from User u where u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQueryHandler {
    public static Query RunAdditionalValidationAsync(EntityManager em, int userId) {
        String jpql = "select u.Email from User u where u.UserId = :userId";
        Query query = em.createQuery(jpql);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.jpql | JpqlQuery
```text
select u.Email from User u where u.UserId = :userId
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is used verbatim in every table annotation and native SQL statement.",
    "Explicit Hibernate identifier quoting with backticks is used on table and column names so the default physical naming strategy does not convert PascalCase names to snake_case.",
    "Composite-key helper classes are emitted as additional JavaEntity-role files and referenced through @IdClass so the original property names remain available in JPQL.",
    "The enum values not present in the input are assumed to be WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, and PublishStatusQuery.Latest = 1.",
    "EF Core Include calls were not converted to fetch joins because the returned root-row sets, rather than eager object graphs, are the preserved behavior; joins required by predicates remain in the queries.",
    "Queries that exist only in commented-out or missing code in the input (for example the PublishStatusQuery branches and several GetRegions/GetPages implementations) were not translated because no executable EF query was supplied.",
    "Projection queries use JPQL scalar projections where equivalent and native T-SQL for projections involving entity graphs, correlated counts, EXISTS expressions, or native boolean bit results.",
    "Multiple database queries within one handler are emitted as separate query classes with a handler-name prefix plus the source helper method name to keep each query file and class unique.",
    "DateTime properties use java.time.LocalDateTime to match SQL Server datetime2(7) under the UTC environment."
  ]
}
```