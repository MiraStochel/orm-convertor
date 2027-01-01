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

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "EmailDomainId") private int EmailDomainId;
    @Column(name = "Name") private String Name;
    @Column(name = "NameHash") private byte[] NameHash;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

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

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetId") private int ImageAssetId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "WidthInPixels") private int WidthInPixels;
    @Column(name = "HeightInPixels") private int HeightInPixels;
    @Column(name = "FileExtension") private String FileExtension;
    @Column(name = "FileSizeInBytes") private long FileSizeInBytes;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @Column(name = "ImageCropAnchorLocationId") private Integer DefaultAnchorLocation;
    @Column(name = "UpdaterId") private int UpdaterId;
    @ManyToOne @JoinColumn(name = "UpdaterId", insertable = false, updatable = false) private User Updater;
    @Column(name = "Title") private String Title;
    @Column(name = "FileUpdateDate") private LocalDateTime FileUpdateDate;
    @Column(name = "FileNameOnDisk") private String FileNameOnDisk;
    @Column(name = "VerificationToken") private String VerificationToken;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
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

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentImageAssetGroupId") private Integer ParentImageAssetGroupId;
    @ManyToOne @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ParentImageAssetGroup;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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

    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @Id @Column(name = "ImageAssetGroupId") private int ImageAssetGroupId;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "Ordering") private int Ordering;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @ManyToOne @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false) private ImageAssetGroup ImageAssetGroup;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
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
    public ImageAssetGroupItemId(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetGroupItemId other && ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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

    @Id @Column(name = "ImageAssetId") private int ImageAssetId;
    @Id @Column(name = "TagId") private int TagId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false) private ImageAsset ImageAsset;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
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
    public ImageAssetTagId(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }
    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof ImageAssetTagId other && ImageAssetId == other.ImageAssetId && TagId == other.TagId;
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

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "LocaleId") private int LocaleId;
    @Column(name = "ParentLocaleId") private Integer ParentLocaleId;
    @ManyToOne @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false) private Locale ParentLocale;
    @Column(name = "IETFLanguageTag") private String IETFLanguageTag;
    @Column(name = "LocaleName") private String LocaleName;
    @Column(name = "IsActive") private boolean IsActive;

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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageId") private int PageId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "LocaleId") private Integer LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "PublishStatusCode") private String PublishStatusCode;
    @Column(name = "PublishDate") private LocalDateTime PublishDate;
    @Column(name = "AccessRuleViolationActionId") private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @Column(name = "LastPublishDate") private LocalDateTime LastPublishDate;
    @OneToMany(mappedBy = "Page") private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Page") private List<PageTag> PageTags = new ArrayList<>();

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
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
}
```

FILE: PageAccessRule.java | JavaEntity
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
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageAccessRuleId") private int PageAccessRuleId;
    @Column(name = "PageId") private int PageId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "RoleId") private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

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
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @Column(name = "Name") private String Name;
    @Column(name = "Description") private String Description;
    @Column(name = "FileName") private String FileName;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType") private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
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

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageBlockTypeTemplateId") private int PageBlockTypeTemplateId;
    @Column(name = "PageBlockTypeId") private int PageBlockTypeId;
    @ManyToOne @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false) private PageBlockType PageBlockType;
    @Column(name = "Name") private String Name;
    @Column(name = "FileName") private String FileName;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "Description") private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "ParentPageDirectoryId") private Integer ParentPageDirectoryId;
    @ManyToOne @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false) private PageDirectory ParentPageDirectory;
    @Column(name = "Name") private String Name;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "AccessRuleViolationActionId") private Integer AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect") private String UserAreaCodeForSignInRedirect;
    @ManyToOne @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false) private UserArea UserAreaForSignInRedirect;
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory") private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory") private PageDirectoryPath PageDirectoryPath;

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
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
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

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryAccessRuleId") private int PageDirectoryAccessRuleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "UserAreaCode") private String UserAreaCode;
    @ManyToOne @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false) private UserArea UserArea;
    @Column(name = "RoleId") private Integer RoleId;
    @ManyToOne @JoinColumn(name = "RoleId", insertable = false, updatable = false) private Role Role;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;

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
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id @Column(name = "AncestorPageDirectoryId") private int AncestorPageDirectoryId;
    @Id @Column(name = "DescendantPageDirectoryId") private int DescendantPageDirectoryId;
    @Column(name = "Distance") private int Distance;
    @ManyToOne @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false) private PageDirectory AncestorPageDirectory;
    @ManyToOne @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false) private PageDirectory DescendantPageDirectory;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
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
    public PageDirectoryClosureId(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageDirectoryClosureId other && AncestorPageDirectoryId == other.AncestorPageDirectoryId && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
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

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageDirectoryLocaleId") private int PageDirectoryLocaleId;
    @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @ManyToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;
    @Column(name = "LocaleId") private int LocaleId;
    @ManyToOne @JoinColumn(name = "LocaleId", insertable = false, updatable = false) private Locale Locale;
    @Column(name = "UrlPath") private String UrlPath;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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

    @Id @Column(name = "PageDirectoryId") private int PageDirectoryId;
    @Column(name = "FullUrlPath") private String FullUrlPath;
    @Column(name = "Depth") private int Depth;
    @OneToOne @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false) private PageDirectory PageDirectory;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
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

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageGroupId") private int PageGroupId;
    @Column(name = "GroupName") private String GroupName;
    @Column(name = "ParentPageGroupId") private Integer ParentGroupId;
    @ManyToOne @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false) private PageGroup ParentPageGroup;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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

    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "PageGroupId") private int PageGroupId;
    @Column(name = "Ordering") private int Ordering;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageGroupId", insertable = false, updatable = false) private PageGroup PageGroup;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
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
    public PageGroupItemId(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageGroupItemId other && PageId == other.PageId && PageGroupId == other.PageGroupId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PageGroupId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "PublishStatusQueryId") private short PublishStatusQueryId;
    @Column(name = "PageVersionId") private int PageVersionId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "PageVersionId", insertable = false, updatable = false) private PageVersion PageVersion;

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

import java.util.Objects;

public class PagePublishStatusQueryId implements java.io.Serializable {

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
        return o instanceof PagePublishStatusQueryId other && PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    @Override
    public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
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

    @Id @Column(name = "PageId") private int PageId;
    @Id @Column(name = "TagId") private int TagId;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "CreatorId") private int CreatorId;
    @ManyToOne @JoinColumn(name = "PageId", insertable = false, updatable = false) private Page Page;
    @ManyToOne @JoinColumn(name = "TagId", insertable = false, updatable = false) private Tag Tag;
    @ManyToOne @JoinColumn(name = "CreatorId", insertable = false, updatable = false) private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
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
    public PageTagId(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        return o instanceof PageTagId other && PageId == other.PageId && TagId == other.TagId;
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
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id @GeneratedValue(strategy = GenerationType.IDENTITY) @Column(name = "PageTemplateId") private int PageTemplateId;
    @Column(name = "FileName") private String FileName;
    @Column(name = "Description") private String Description;
    @Column(name = "CreateDate") private LocalDateTime CreateDate;
    @Column(name = "FullPath") private String FullPath;
    @Column(name = "Name") private String Name;
    @Column(name = "CustomEntityDefinitionCode") private String CustomEntityDefinitionCode;
    @Column(name = "CustomEntityModelType") private String CustomEntityModelType;
    @Column(name = "PageTypeId") private int PageTypeId;
    @Column(name = "IsArchived") private boolean IsArchived;
    @Column(name = "UpdateDate") private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate") private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = F