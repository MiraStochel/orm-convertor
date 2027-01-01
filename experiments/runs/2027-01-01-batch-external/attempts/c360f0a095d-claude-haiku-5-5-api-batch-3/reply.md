FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;

    @Column(length = 255)
    private String Name;

    private byte[] NameHash;

    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;

    @Column(length = 130)
    private String FileName;

    @Column(length = 50)
    private String FileNameOnDisk;

    @Column(length = 30)
    private String FileExtension;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 6)
    private String VerificationToken;

    private int WidthInPixels;

    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(length = 130)
    private String Title;

    private long FileSizeInBytes;

    private LocalDateTime FileUpdateDate;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    private LocalDateTime UpdateDate;

    private int UpdaterId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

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
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;

    @Column(length = 64)
    private String GroupName;

    private Integer ParentImageAssetGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemId.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {

    @Id
    private int ImageAssetId;

    @Id
    private int ImageAssetGroupId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    private int Ordering;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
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

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {

    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemId() { }
    public ImageAssetGroupItemId(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof ImageAssetGroupItemId that)) return false;
        return ImageAssetId == that.ImageAssetId && ImageAssetGroupId == that.ImageAssetGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetTagId.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {

    @Id
    private int ImageAssetId;

    @Id
    private int TagId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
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

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {

    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagId() { }
    public ImageAssetTagId(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof ImageAssetTagId that)) return false;
        return ImageAssetId == that.ImageAssetId && TagId == that.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;

    private Integer ParentLocaleId;

    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(length = 16)
    private String IETFLanguageTag;

    @Column(length = 64)
    private String LocaleName;

    private boolean IsActive;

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
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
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

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    private Integer LocaleId;

    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(length = 200)
    private String UrlPath;

    private int PageTypeId;

    @Column(length = 6)
    private String CustomEntityDefinitionCode;

    @Column(length = 1)
    private String PublishStatusCode;

    private LocalDateTime PublishDate;

    private LocalDateTime LastPublishDate;

    private int AccessRuleViolationActionId;

    private String UserAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page")
    private Set<PageTag> PageTags = new HashSet<>();

    @OneToMany(mappedBy = "Page")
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
    public Set<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Set<PageTag> PageTags) { this.PageTags = PageTags; }
    public Set<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;
import jakarta.persistence.Column;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;

    private int PageId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String UserAreaCode;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    private Integer RoleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;

    @Column(length = 50)
    private String Name;

    private String Description;

    @Column(length = 50)
    private String FileName;

    private boolean IsArchived;

    private LocalDateTime CreateDate;

    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new HashSet<>();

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
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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
    private int PageBlockTypeTemplateId;

    private int PageBlockTypeId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(length = 50)
    private String Name;

    private String Description;

    @Column(length = 50)
    private String FileName;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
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
    private int PageDirectoryId;

    private Integer ParentPageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(length = 200)
    private String Name;

    @Column(length = 200)
    private String UrlPath;

    private int AccessRuleViolationActionId;

    private String UserAreaCodeForSignInRedirect;

    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory")
    private Set<PageDirectoryLocale> PageDirectoryLocales = new HashSet<>();

    @OneToMany(mappedBy = "PageDirectory")
    private Set<PageDirectoryAccessRule> AccessRules = new HashSet<>();

    @OneToOne(mappedBy = "PageDirectory")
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
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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
    private int PageDirectoryAccessRuleId;

    private int PageDirectoryId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String UserAreaCode;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    private Integer RoleId;

    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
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

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PageDirectoryClosureId.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {

    @Id
    private int AncestorPageDirectoryId;

    @Id
    private int DescendantPageDirectoryId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @ManyToOne(optional = false)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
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

    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureId() { }
    public PageDirectoryClosureId(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageDirectoryClosureId that)) return false;
        return AncestorPageDirectoryId == that.AncestorPageDirectoryId && DescendantPageDirectoryId == that.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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
    private int PageDirectoryLocaleId;

    private int PageDirectoryId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    private int LocaleId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(length = 64)
    private String UrlPath;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    private int PageDirectoryId;

    @OneToOne(optional = false)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    private int Depth;

    @Column(columnDefinition = "nvarchar(max)")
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;

    @Column(length = 64)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemId.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {

    @Id
    private int PageId;

    @Id
    private int PageGroupId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    private int Ordering;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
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

    private int PageId;
    private int PageGroupId;

    public PageGroupItemId() { }
    public PageGroupItemId(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageGroupItemId that)) return false;
        return PageId == that.PageId && PageGroupId == that.PageGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PageGroupId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PagePublishStatusQueryId.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {

    @Id
    private int PageId;

    @Id
    private short PublishStatusQueryId;

    private int PageVersionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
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

    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryId() { }
    public PagePublishStatusQueryId(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PagePublishStatusQueryId that)) return false;
        return PageId == that.PageId && PublishStatusQueryId == that.PublishStatusQueryId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(PageTagId.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {

    @Id
    private int PageId;

    @Id
    private int TagId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(optional = false)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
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

    private int PageId;
    private int TagId;

    public PageTagId() { }
    public PageTagId(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageTagId that)) return false;
        return PageId == that.PageId && TagId == that.TagId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, TagId); }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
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

    @Column(length = 100)
    private String FileName;

    @Column(length = 400)
    private String FullPath;

    @Column(length = 100)
    private String Name;

    private String Description;

    @Column(length = 6)
    private String CustomEntityDefinitionCode;

    @Column(length = 400)
    private String CustomEntityModelType;

    private boolean IsArchived;

    private LocalDateTime CreateDate;

    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private Set<PageTemplateRegion> PageTemplateRegions = new HashSet<>();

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
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;

    private int PageTemplateId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(length = 50)
    private String Name;

    private boolean IsCustomEntityRegion;

    private LocalDateTime CreateDate;

    private LocalDateTime UpdateDate;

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
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;

    private int PageId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    private int PageTemplateId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    private int DisplayVersion;

    @Column(length = 300)
    private String Title;

    @Column(length = 300)
    private String MetaDescription;

    private int WorkFlowStatusId;

    private boolean ExcludeFromSitemap;

    @Column(length = 300)
    private String OpenGraphTitle;

    private String OpenGraphDescription;

    private Integer OpenGraphImageId;

    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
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
    private int PageVersionBlockId;

    private int PageVersionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    private int PageTemplateRegionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    private int PageBlockTypeId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    private String SerializedData;

    private int Ordering;

    private Integer PageBlockTypeTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    private LocalDateTime CreateDate;

    private int CreatorId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 6)
    private String EntityDefinitionCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 6)
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;

    @Column(length = 50)
    private String Title;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String RoleCode;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String UserAreaCode;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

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
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(RolePermissionId.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {

    @Id
    private int RoleId;

    @Id
    private int PermissionId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne(optional = false)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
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

    private int RoleId;
    private int PermissionId;

    public RolePermissionId() { }
    public RolePermissionId(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof RolePermissionId that)) return false;
        return RoleId == that.RoleId && PermissionId == that.PermissionId;
    }

    @Override
    public int hashCode() { return Objects.hash(RoleId, PermissionId); }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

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
    private int TagId;

    @Column(length = 32)
    private String TagText;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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

    @Column(length = 150)
    private String Username;

    @Column(length = 150)
    private String UniqueUsername;

    private Integer EmailDomainId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    private String Password;

    private Integer PasswordHashVersion;

    private String SecurityStamp;

    private LocalDateTime DeletedDate;

    private LocalDateTime DeactivatedDate;

    private LocalDateTime LastPasswordChangeDate;

    private LocalDateTime LastSignInDate;

    private LocalDateTime PreviousSignInDate;

    private boolean RequirePasswordChange;

    private int RoleId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String UserAreaCode;

    @ManyToOne(optional = false)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    private boolean IsSystemAccount;

    private LocalDateTime AccountVerifiedDate;

    private LocalDateTime CreateDate;

    private Integer CreatorId;

    @ManyToOne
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.type.SqlTypes;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @JdbcTypeCode(SqlTypes.CHAR)
    @Column(length = 3)
    private String UserAreaCode;

    @Column(length = 20)
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: GetUserAsync.java | JavaQuery
Note: the file name below is the query name; the handler method is AuthenticateUserCredentialsQueryHandler.GetUserAsync.

FILE: AuthenticateUserCredentialsGetUserAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsGetUserAsync {

    public static TypedQuery<User> AuthenticateUserCredentialsGetUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery("""
                select u from User u
                where u.UserAreaCode = :userAreaCode
                  and u.IsSystemAccount = false
                  and u.DeletedDate is null
                  and u.DeactivatedDate is null
                  and u.UniqueUsername = :uniqueUsername
                """, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsGetUserAsync.jpql | JpqlQuery
```text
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

    public static TypedQuery<Locale> GetAllActiveLocales(EntityManager em) {
        return em.createQuery("""
                select l from Locale l
                where l.IsActive = true
                order by l.LocaleName
                """, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```text
select l from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {

    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("""
                select b from PageBlockType b
                left join fetch b.PageBlockTemplates
                where b.IsArchived = false
                order by b.Name
                """, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
select b from PageBlockType b
left join fetch b.PageBlockTemplates
where b.IsArchived = false
order by b.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {

    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("""
                select d from PageDirectory d
                left join fetch d.AccessRules
                left join fetch d.PageDirectoryLocales
                """, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```text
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

    public static Query GetAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("""
                select g.GroupName, g.PageGroupId, g.ParentGroupId
                from PageGroup g
                order by g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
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

    public static Query GetAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("""
                select g, g.Creator,
                       (select count(i) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
                from PageGroup g
                order by g.GroupName
                """);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
select g, g.Creator,
       (select count(i) from PageGroupItem i where i.PageGroupId = g.PageGroupId)
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {

    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("""
                select t from PageTemplate t
                where t.IsArchived = false
                order by t.FileName
                """, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
select t from PageTemplate t
where t.IsArchived = false
order by t.FileName
```

FILE: GetPageAccessRulesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRulesByPageId {

    public static TypedQuery<Page> GetPageAccessRulesByPageId(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery("""
                select p from Page p
                left join fetch p.AccessRules
                where p.PageId = :pageId
                """, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageAccessRulesByPageId.jpql | JpqlQuery
```text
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

    public static TypedQuery<PageDirectoryClosure> GetPageInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery("""
                select c from PageDirectoryClosure c
                join fetch c.AncestorPageDirectory a
                left join fetch a.AccessRules
                left join fetch a.PageDirectoryPath
                where c.DescendantPageDirectoryId = :pageDirectoryId
                  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
                              where r.PageDirectoryId = c.AncestorPageDirectoryId)
                order by c.Distance desc
                """, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {

    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery("""
                select c from PageDirectoryClosure c
                join fetch c.AncestorPageDirectory a
                left join fetch a.AccessRules
                left join fetch a.PageDirectoryPath
                where c.DescendantPageDirectoryId = :pageDirectoryId
                  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
                  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
                              where r.PageDirectoryId = c.AncestorPageDirectoryId)
                order by c.Distance desc
                """, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```text
select c from PageDirectoryClosure c
join fetch c.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where c.DescendantPageDirectoryId = :pageDirectoryId
  and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  and exists (select r.PageDirectoryAccessRuleId from PageDirectoryAccessRule r
              where r.PageDirectoryId = c.AncestorPageDirectoryId)
order by c.Distance desc
```

FILE: GetPageDirectoryAccessRulesByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessRulesByPageDirectoryId {

    public static TypedQuery<PageDirectory> GetPageDirectoryAccessRulesByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery("""
                select d from PageDirectory d
                left join fetch d.AccessRules
                where d.PageDirectoryId = :pageDirectoryId
                """, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessRulesByPageDirectoryId.jpql | JpqlQuery
```text
select d from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRange {

    public static Query GetPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query query = em.createQuery("""
                select d.PageDirectoryId, coalesce(d.Name, d.UrlPath)
                from PageDirectory d
                where d.PageDirectoryId in :pageDirectoryIds
                """);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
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

    public static Query GetPageDirectoryTree(EntityManager em) {
        return em.createQuery("""
                select d, c,
                       (select count(p) from Page p where p.PageDirectoryId = d.PageDirectoryId)
                from PageDirectory d
                join d.Creator c
                """);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```text
select d, c,
       (select count(p) from Page p where p.PageDirectoryId = d.PageDirectoryId)
from PageDirectory d
join d.Creator c
```

FILE: GetPageVersionByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionByPageId {

    public static TypedQuery<PageVersion> GetPageVersionByPageId(EntityManager em, int pageId, int draftWorkFlowStatusId, int publishedWorkFlowStatusId) {
        TypedQuery<PageVersion> query = em.createQuery("""
                select v from PageVersion v
                join fetch v.Creator
                join fetch v.PageTemplate t
                join fetch v.Page p
                join fetch p.Creator
                left join fetch p.PageTags pt
                left join fetch pt.Tag
                left join fetch v.OpenGraphImageAsset og
                left join fetch og.Creator
                where t.IsArchived = false
                  and v.PageId = :pageId
                order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc,
                         case when v.WorkFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc,
                         v.CreateDate desc
                """, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
        query.setParameter("publishedWorkFlowStatusId", publishedWorkFlowStatusId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageVersionByPageId.jpql | JpqlQuery
```text
select v from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
join fetch v.Page p
join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset og
left join fetch og.Creator
where t.IsArchived = false
  and v.PageId = :pageId
order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc,
         case when v.WorkFlowStatusId = :publishedWorkFlowStatusId then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {

    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery("""
                select b from PageVersionBlock b
                where b.PageBlockType.IsArchived = false
                  and b.PageVersionId = :pageVersionId
                """, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
select b from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageVersionBlocksByPageVersionIds {

    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> pageVersionIds) {
        TypedQuery<PageVersionBlock> query = em.createQuery("""
                select b from PageVersionBlock b
                where b.PageBlockType.IsArchived = false
                  and b.PageVersionId in :pageVersionIds
                """, PageVersionBlock.class);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```text
select b from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId in :pageVersionIds
```

FILE: GetPageRenderDetailsSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsSpecificVersion {

    public static TypedQuery<PageVersion> GetPageRenderDetailsSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery("""
                select v from PageVersion v
                join fetch v.Page
                left join fetch v.OpenGraphImageAsset
                join fetch v.PageTemplate t
                left join fetch t.PageTemplateRegions
                where t.IsArchived = false
                  and v.PageId = :pageId
                  and v.PageVersionId = :pageVersionId
                """, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderDetailsSpecificVersion.jpql | JpqlQuery
```text
select v from PageVersion v
join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderSummarySpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummarySpecificVersion {

    public static TypedQuery<PageVersion> GetPageRenderSummarySpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery("""
                select v from PageVersion v
                left join fetch v.OpenGraphImageAsset
                where v.PageTemplate.IsArchived = false
                  and v.PageId = :pageId
                  and v.PageVersionId = :pageVersionId
                """, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderSummarySpecificVersion.jpql | JpqlQuery
```text
select v from PageVersion v
left join fetch v.OpenGraphImageAsset
where v.PageTemplate.IsArchived = false
  and v.PageId = :pageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {

    public static TypedQuery<Page> GetPageRouteLookupPages(EntityManager em) {
        return em.createQuery("""
                select distinct p from Page p
                left join fetch p.AccessRules
                """, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```text
select distinct p from Page p
left join fetch p.AccessRules
```

FILE: GetPageRouteLookupVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupVersions {

    public static Query GetPageRouteLookupVersions(EntityManager em) {
        return em.createQuery("""
                select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId,
                       v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
                from PageVersion v
                where v.PageTemplate.IsArchived = false
                """);
    }
}
```

FILE: GetPageRouteLookupVersions.jpql | JpqlQuery
```text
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

    public static Query GetPageRouteLookupTemplates(EntityManager em) {
        return em.createQuery("""
                select t.PageTemplateId,
                       (select count(s) from PageTemplateRegion s
                        where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = false),
                       (select count(s) from PageTemplateRegion s
                        where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = true)
                from PageTemplate t
                where t.IsArchived = false
                """);
    }
}
```

FILE: GetPageRouteLookupTemplates.jpql | JpqlQuery
```text
select t.PageTemplateId,
       (select count(s) from PageTemplateRegion s
        where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = false),
       (select count(s) from PageTemplateRegion s
        where s.PageTemplateId = t.PageTemplateId and s.IsCustomEntityRegion = true)
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {

    public static TypedQuery<PageAccessRule> GetPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery("""
                select r from PageAccessRule r
                order by r.UserAreaCode, r.RoleId
                """, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```text
select r from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRange {

    public static TypedQuery<Page> GetPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, Collection<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery("""
                select p from PagePublishStatusQuery q
                join q.Page p
                join fetch p.Creator
                where q.PublishStatusQueryId = :publishStatusQueryId
                  and q.PageVersion.PageTemplate.IsArchived = false
                  and q.PageId in :pageIds
                """, Page.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```text
select p from PagePublishStatusQuery q
join q.Page p
join fetch p.Creator
where q.PublishStatusQueryId = :publishStatusQueryId
  and q.PageVersion.PageTemplate.IsArchived = false
  and q.PageId in :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {

    public static TypedQuery<PageTemplate> GetPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery("""
                select t from PageTemplate t
                left join fetch t.PageTemplateRegions
                where t.PageTemplateId = :pageTemplateId
                """, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```text
select t from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {

    public static Query GetPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query query = em.createQuery("""
                select b.PageVersionBlockId, v.PageId, v.Title,
                       (select count(s) from PagePublishStatusQuery s where s.PageVersionId = v.PageVersionId)
                from PageVersionBlock b
                join b.PageVersion v
                where b.PageBlockType.IsArchived = false
                  and b.PageVersionBlockId in :pageVersionBlockIds
                """);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
select b.PageVersionBlockId, v.PageId, v.Title,
       (select count(s) from PagePublishStatusQuery s where s.PageVersionId = v.PageVersionId)
from PageVersionBlock b
join b.PageVersion v
where b.PageBlockType.IsArchived = false
  and b.PageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {

    public static Query GetPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery("""
                select b, b.PageBlockType.FileName
                from PageVersionBlock b
                where b.PageBlockType.IsArchived = false
                  and b.PageVersionBlockId = :pageVersionBlockId
                """);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```text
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

    public static Query GetOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query query = em.createQuery("""
                select b.PageVersionBlockId
                from PageVersionBlock b
                where b.PageBlockType.IsArchived = false
                  and b.PageVersionId = :pageVersionId
                  and b.PageTemplateRegionId = :pageTemplateRegionId
                order by b.Ordering
                """);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
select b.PageVersionBlockId
from PageVersionBlock b
where b.PageBlockType.IsArchived = false
  and b.PageVersionId = :pageVersionId
  and b.PageTemplateRegionId = :pageTemplateRegionId
order by b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRange {

    public static Query GetPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        Query query = em.createQuery("""
                select v.PageVersionId, v.PageId, v.Title,
                       (select count(s) from PagePublishStatusQuery s where s.PageVersionId = v.PageVersionId)
                from PageVersion v
                where v.PageVersionId in :pageVersionIds
                """);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
select v.PageVersionId, v.PageId, v.Title,
       (select count(s) from PagePublishStatusQuery s where s.PageVersionId = v.PageVersionId)
from PageVersion v
where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {

    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageId(EntityManager em, int pageId, int draftWorkFlowStatusId) {
        TypedQuery<PageVersion> query = em.createQuery("""
                select v from PageVersion v
                join fetch v.Creator
                join fetch v.PageTemplate t
                left join fetch v.OpenGraphImageAsset
                where t.IsArchived = false
                  and v.PageId = :pageId
                order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc,
                         v.CreateDate desc
                """, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```text
select v from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :pageId
order by case when v.WorkFlowStatusId = :draftWorkFlowStatusId then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {

    public static Query GetRoleCodes(EntityManager em) {
        return em.createQuery("""
                select r.RoleCode, r.RoleId
                from Role r
                where r.RoleCode is not null
                """);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```text
select r.RoleCode, r.RoleId
from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {

    public static Query GetUpdateCurrentUserCommandById(EntityManager em, int userId) {
        Query query = em.createQuery("""
                select u.Email, u.FirstName, u.LastName
                from User u
                where u.IsSystemAccount = false
                  and u.DeletedDate is null
                  and u.DeactivatedDate is null
                  and u.UserId = :userId
                """);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```text
select u.Email, u.FirstName, u.LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {

    public static TypedQuery<Page> GetUpdatePageCommandById(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery("""
                select p from Page p
                left join fetch p.PageTags pt
                left join fetch pt.Tag
                where p.PageId = :pageId
                """, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```text
select p from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :pageId
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {

    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandById(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery("""
                select d from PageDirectory d
                where d.PageDirectoryId = :pageDirectoryId
                """, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```text
select d from PageDirectory d
where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {

    public static Query GetUpdatePageDraftVersionCommandById(EntityManager em, int pageId, int draftWorkFlowStatusId) {
        Query query = em.createQuery("""
                select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId,
                       v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title
                from PageVersion v
                where v.PageTemplate.IsArchived = false
                  and v.PageId = :pageId
                  and v.WorkFlowStatusId = :draftWorkFlowStatusId
                """);
        query.setParameter("pageId", pageId);
        query.setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```text
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId,
       v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title
from PageVersion v
where v.PageTemplate.IsArchived = false
  and v.PageId = :pageId
  and v.WorkFlowStatusId = :draftWorkFlowStatusId
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {

    public static Query GetUpdatePageVersionBlockCommandById(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery("""
                select b, b.PageBlockType.FileName
                from PageVersionBlock b
                where b.PageVersionBlockId = :pageVersionBlockId
                """);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```text
select b, b.PageBlockType.FileName
from PageVersionBlock b
where b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {

    public static TypedQuery<User> GetUpdateUserCommandById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("""
                select u from User u
                where u.DeletedDate is null
                  and u.IsSystemAccount = false
                  and u.UserId = :userId
                """, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```text
select u from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :userId
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {

    public static TypedQuery<User> GetUserDetailsById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("""
                select u from User u
                left join fetch u.Creator
                join fetch u.Role
                where u.UserId = :userId
                """, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```text
select u from User u
left join fetch u.Creator
join fetch u.Role
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {

    public static TypedQuery<User> GetUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery("""
                select u from User u
                where u.UserAreaCode = :userAreaCode
                  and u.Email = :email
                """, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```text
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {

    public static TypedQuery<User> GetUserMicroSummaryById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("""
                select u from User u
                where u.UserId = :userId
                """, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```text
select u from User u
where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {

    public static TypedQuery<User> GetUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery("""
                select u from User u
                where u.UserAreaCode = :userAreaCode
                  and u.UniqueUsername = :uniqueUsername
                """, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```text
select u from User u
where u.UserAreaCode = :userAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {

    public static TypedQuery<User> GetUserSummaryById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("""
                select u from User u
                left join fetch u.Creator
                join fetch u.Role
                where u.UserId = :userId
                """, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```text
select u from User u
left join fetch u.Creator
join fetch u.Role
where u.UserId = :userId
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmailById {

    public static Query GetUserEmailById(EntityManager em, int userId) {
        Query query = em.createQuery("""
                select u.Email from User u
                where u.UserId = :userId
                """);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```text
select u.Email from User u
where u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not reported to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the data-access parts of the input are translated: the entity classes (with their Map files folded into annotations), the composite-key id classes needed by @IdClass, and the database queries that the handlers actually execute. Business methods of entities (IsEnabled, CanSignIn, GetUniqueCode, IsCustomEntityTemplate and similar), the mapper and cache classes, and the permission and event classes are not translated because they are not data access.",
    "CofoundryDbContext.cs has no file in the answer: the persistence unit is built in code from the classes marked @Entity, and the DbSet properties correspond to the entity classes. Its OnModelCreating configuration is represented by the annotations and the hibernate.dialect property of the caller.",
    "The Map files (EmailDomainMap, ImageAssetMap, and the others) are not separate files: their table, key, column, length, char-type, relation and read-only settings are expressed as annotations on the entity classes. The trigger declarations (HasTrigger) are not modelled, because Hibernate has no mapping for triggers; the translated code performs no inserts, updates or deletes, so they have no effect on the queries.",
    "The audit helper mappings (CreateAuditableMappingHelper, UpdateAuditableMappingHelper) are not in the input; I assumed they map CreateDate, CreatorId and Creator, and for ImageAsset also UpdateDate, UpdaterId and Updater, onto the property names with Creator and Updater reached through CreatorId and UpdaterId.",
    "Table names are the entity class names, as in the Map files; the schema is written as {{schema}} in every @Table annotation. The table User is written as the backtick-quoted name `User`, because USER is a reserved word in SQL Server and Hibernate does not quote keywords automatically; no other table or column name needed quoting.",
    "Property and field names keep the input's PascalCase spelling, so the JPQL uses the same names; the entity names are the class names.",
    "int primary keys that EF maps as identity columns use GenerationType.IDENTITY. Composite keys and the shared primary key of PageDirectoryPath are not generated, as in the EF mapping (ValueGeneratedNever or dependent key). Identity generation matters only for inserts, which the translation does not perform.",
    "DateTime properties are mapped to java.time.LocalDateTime. The server and the session run in UTC, and the EF IsUtc setting stores UTC values, so the LocalDateTime values read are the UTC values stored in the datetime2 columns.",
    "string properties without a length are plain String; the nvarchar(max) and varchar columns need no annotation for reading. char(n) columns (IsCharType) are mapped with JdbcTypeCode CHAR and the length n. The PageDirectoryPath.FullUrlPath column is given the nvarchar(max) column definition, which is used only for schema generation, and that is not performed.",
    "Boolean columns are mapped to primitive boolean, and nullable int columns to Integer. The EF nullability of MetaDescription in PageVersion is required in the mapping, while the C# property is nullable; the Java field is a plain String without a nullable marker.",
    "Navigation properties: owning many-to-one sides are mapped for every foreign key in the input, as read-only associations (insertable and updatable false) beside the writable scalar foreign key field. Inverse collections and inverse one-to-one navigations are mapped only where a translated query uses them (PageDirectoryPath on PageDirectory, PageTags and AccessRules on Page, PageBlockTemplates on PageBlockType, PageTemplateRegions on PageTemplate, PageDirectoryLocales and AccessRules on PageDirectory). The other inverse collections (ImageAsset, ImageAssetGroup, ImageAssetGroupItem, Locale, PageDirectory Pages and child directories, PageGroup and its items, PageTemplate versions, PageVersion blocks and publish status queries, Role, User, UserArea and EmailDomain users) are not mapped, and the counts the C# code takes over them are expressed as subqueries.",
    "Collections are java.util.Set rather than List, because several collection associations are fetched in one query (for example PageDirectory AccessRules and PageDirectoryLocales) and Hibernate rejects multiple bag fetches.",
    "Many-to-one associations keep the default EAGER fetch of JPA, so navigation properties the C# mappers read but the EF query did not include (for example UserArea of a user) are loaded by Hibernate and are available after the entity manager is closed.",
    "Composite keys use @IdClass with a separate id class file per entity (ImageAssetGroupItemId, ImageAssetTagId, PageDirectoryClosureId, PageGroupItemId, PagePublishStatusQueryId, PageTagId, RolePermissionId). These id classes are plain Serializable classes that are not marked @Entity.",
    "Each query is one Java file holding one public static method, whose name is the query name, and its JPQL is written as a text block in that method and also as the JpqlQuery file of the same base name. Query names are derived from the handler and method names; where a query is identical in two handlers, one file serves both handlers: GetPageAccessRulesByPageId (page access rules and update page access rule set), GetPageDirectoryAccessRulesByPageDirectoryId (page directory access rules and update page directory access rule set) and GetPageVersionBlocksByPageVersionId (page region details and render details by id).",
    "Queries return TypedQuery<Entity> when the EF query returned entities and Query when it returned a projection (an anonymous object or a scalar), because no DTO classes are part of the answer; projection results are Object arrays to be mapped by the caller in the same column order as the select list.",
    "FirstOrDefault and SingleOrDefault are translated as setMaxResults(1) for FirstOrDefault; for SingleOrDefault the caller uses getSingleResult or getResultList, since the key is unique. Queries with collection fetches and setMaxResults (GetPageVersionByPageId, GetPageRenderDetailsSpecificVersion) make Hibernate page in memory, which returns the same first root entity but logs a warning.",
    "Ordering by a boolean in EF (OrderByDescending of a comparison) is translated as order by case when ... then 1 else 0 end desc, which orders rows in the same way on SQL Server.",
    "The WorkFlowStatus enum values are not in the input; the queries that compare WorkFlowStatusId take the draft and published values as int parameters (draftWorkFlowStatusId, publishedWorkFlowStatusId) that the caller passes with the values of the WorkFlowStatus enum.",
    "PublishStatusQuery.Latest is passed as the short parameter publishStatusQueryId, matching the (short) cast in the input.",
    "GetPageVersionSummariesByPageId is translated only as its base query: the paging (ToPagedResultAsync) and the count it performs are not in the input, so the caller applies setFirstResult and setMaxResults and any count query. The query has no collection fetch, so paging in SQL is exact.",
    "Collection parameters (pageDirectoryIds, pageIds, pageVersionIds, pageVersionBlockIds) are bound as Collection<Integer>. An empty collection is not guarded: the EF Contains on an empty list yields no rows, and the caller should not pass an empty collection to these queries unless the Hibernate version in use renders an empty IN list as no rows.",
    "GetPageRouteLookupTemplates returns the count of page regions and of custom entity regions per template; the C# Any() becomes count greater than zero, which the caller computes from the returned Long values.",
    "GetUserDetailsById and GetUserSummaryById fetch Creator (left join, because it is nullable) and Role (join); UserArea, which the EF code reads without including it, is loaded by the EAGER default.",
    "GetUserMicroSummaryByEmail takes the already normalized email as the parameter email; the normalization performed by the input's NormalizeEmail is not translated and must be done by the caller, as the input does before the query.",
    "GetUserMicroSummaryByUsername and GetUserAsync take the uniquified username as uniqueUsername, which the input computes with UniquifyUsername before the query; that computation is not translated.",
    "The EF queries that the input leaves commented out are not translated: the region details query for a page version (GetRegionsAsync, which references an undefined dbRegions), the two page-render queries' not-specific-version branches (which use FilterActive, FilterByStatus and an undefined queryResult), the page-render-range pages query (which references an undefined dbResults), GetPageVersion