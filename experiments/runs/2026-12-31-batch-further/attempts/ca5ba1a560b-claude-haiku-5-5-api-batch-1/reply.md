FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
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

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName;
    private String FileNameOnDisk;
    private String FileExtension;
    private String VerificationToken;
    private int WidthInPixels;
    private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private String Title;
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private int UpdaterId;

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
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.Key.class)
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @Id
    private int ImageAssetGroupId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    private int Ordering;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public Key() { }
        public Key(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.Key.class)
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @Id
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int TagId;
        public Key() { }
        public Key(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
    }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;
    private Integer ParentLocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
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

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageId;
    private int PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private int PageTypeId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime LastPublishDate;
    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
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
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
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
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private LocalDateTime CreateDate;
    private boolean IsArchived;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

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

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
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
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private String Name;
    private String UrlPath;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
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
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @Id
    private int DescendantPageDirectoryId;
    private int Distance;
    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }

    public static class Key implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public Key() { }
        public Key(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }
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
    private int LocaleId;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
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
    private String FullUrlPath;
    private int Depth;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;
    private String GroupName;
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.Key.class)
public class PageGroupItem {
    @Id
    private int PageId;
    @Id
    private int PageGroupId;
    private int Ordering;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }

    public static class Key implements Serializable {
        public int PageId;
        public int PageGroupId;
        public Key() { }
        public Key(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }

    public static class Key implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        public Key() { }
        public Key(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.Key.class)
public class PageTag {
    @Id
    private int PageId;
    @Id
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }

    public static class Key implements Serializable {
        public int PageId;
        public int TagId;
        public Key() { }
        public Key(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(PageId, TagId); }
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
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateId;
    private int PageTypeId;
    private String FileName;
    private String FullPath;
    private String Name;
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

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
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    private String Name;
    private LocalDateTime CreateDate;
    private boolean IsCustomEntityRegion;
    private LocalDateTime UpdateDate;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;
    private int PageId;
    private int PageTemplateId;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private int DisplayVersion;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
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
    private int PageTemplateRegionId;
    private int PageBlockTypeId;
    private String SerializedData;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    private Integer PageBlockTypeTemplateId;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;
    private String EntityDefinitionCode;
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

import jakarta.persistence.*;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Key.class)
public class RolePermission {
    @Id
    private int RoleId;
    @Id
    private int PermissionId;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }

    public static class Key implements Serializable {
        public int RoleId;
        public int PermissionId;
        public Key() { }
        public Key(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
    }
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

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username;
    private String UniqueUsername;
    private Integer EmailDomainId;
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
    private String UserAreaCode;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;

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
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
}
```

FILE: GetUserByUniqueUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserByUniqueUsername {
    public static TypedQuery<User> GetUserByUniqueUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername", User.class)
                 .setParameter("userAreaCode", userAreaCode)
                 .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserByUniqueUsername.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> GetAllActiveLocales(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName", Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("SELECT DISTINCT b FROM PageBlockType b LEFT JOIN FETCH b.PageBlockTemplates WHERE b.IsArchived = false ORDER BY b.Name", PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
SELECT DISTINCT b FROM PageBlockType b LEFT JOIN FETCH b.PageBlockTemplates WHERE b.IsArchived = false ORDER BY b.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales", PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query GetAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query GetAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("SELECT g, u, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) FROM PageGroup g JOIN User u ON u.UserId = g.CreatorId ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
SELECT g, u, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) FROM PageGroup g JOIN User u ON u.UserId = g.CreatorId ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName", PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageId(EntityManager em, int PageId) {
        return em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :PageId", Page.class)
                 .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :PageId
```

FILE: GetInheritedPageDirectoryAccessRulesForPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRulesForPage {
    public static TypedQuery<PageDirectoryClosure> GetInheritedPageDirectoryAccessRulesForPage(EntityManager em, int PageDirectoryId) {
        return em.createQuery("SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class)
                 .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRulesForPage.jpql | JpqlQuery
```text
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryAccessRuleSetByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessRuleSetByPageDirectoryId {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessRuleSetByPageDirectoryId(EntityManager em, int PageDirectoryId) {
        return em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :PageDirectoryId", PageDirectory.class)
                 .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessRuleSetByPageDirectoryId.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetInheritedPageDirectoryAccessRulesForPageDirectory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRulesForPageDirectory {
    public static TypedQuery<PageDirectoryClosure> GetInheritedPageDirectoryAccessRulesForPageDirectory(EntityManager em, int PageDirectoryId) {
        return em.createQuery("SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class)
                 .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetInheritedPageDirectoryAccessRulesForPageDirectory.jpql | JpqlQuery
```text
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageVersionByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionByPageId {
    public static TypedQuery<PageVersion> GetPageVersionByPageId(EntityManager em, int PageId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class)
                 .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageVersionByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageDirectoryIds) {
        return em.createQuery("SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds")
                 .setParameter("PageDirectoryIds", PageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query GetPageDirectoryTree(EntityManager em) {
        return em.createQuery("SELECT d, u, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId) FROM PageDirectory d JOIN User u ON u.UserId = d.CreatorId");
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```text
SELECT d, u, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId) FROM PageDirectory d JOIN User u ON u.UserId = d.CreatorId
```

FILE: GetPageRegionDetailsByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRegionDetailsByPageVersionId {
    public static Query GetPageRegionDetailsByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery("SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId JOIN PageTemplateRegion r ON r.PageTemplateId = t.PageTemplateId WHERE v.PageVersionId = :PageVersionId AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate")
                 .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```text
SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId JOIN PageTemplateRegion r ON r.PageTemplateId = t.PageTemplateId WHERE v.PageVersionId = :PageVersionId AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate
```

FILE: GetPageRenderDetailsByIdSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdSpecificVersion {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdSpecificVersion(EntityManager em, int PageId, int PageVersionId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId", PageVersion.class)
                 .setParameter("PageId", PageId)
                 .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdSpecificVersion.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdPublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdPublishStatus {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdPublishStatus(EntityManager em, int PageId, short PublishStatus) {
        return em.createQuery("SELECT v FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId WHERE q.PageId = :PageId AND q.PublishStatusQueryId = :PublishStatus", PageVersion.class)
                 .setParameter("PageId", PageId)
                 .setParameter("PublishStatus", PublishStatus);
    }
}
```

FILE: GetPageRenderDetailsByIdPublishStatus.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId WHERE q.PageId = :PageId AND q.PublishStatusQueryId = :PublishStatus
```

FILE: GetPageRenderDetailsByIdRangePublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangePublishStatus {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdRangePublishStatus(EntityManager em, Collection<Integer> PageIds, short PublishStatus) {
        return em.createQuery("SELECT v FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId WHERE q.PageId IN :PageIds AND q.PublishStatusQueryId = :PublishStatus", PageVersion.class)
                 .setParameter("PageIds", PageIds)
                 .setParameter("PublishStatus", PublishStatus);
    }
}
```

FILE: GetPageRenderDetailsByIdRangePublishStatus.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId WHERE q.PageId IN :PageIds AND q.PublishStatusQueryId = :PublishStatus
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageVersionBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> versionIds) {
        return em.createQuery("SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId IN :versionIds", PageVersionBlock.class)
                 .setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId IN :versionIds
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> GetPageVersionBlocksByPageVersionId(EntityManager em, int PageVersionId) {
        return em.createQuery("SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :PageVersionId", PageVersionBlock.class)
                 .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderSummaryByIdSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdSpecificVersion {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdSpecificVersion(EntityManager em, int PageId, int PageVersionId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId", PageVersion.class)
                 .setParameter("PageId", PageId)
                 .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderSummaryByIdSpecificVersion.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderSummaryByIdPublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdPublishStatus {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdPublishStatus(EntityManager em, int PageId, short PublishStatus) {
        return em.createQuery("SELECT v FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId WHERE q.PageId = :PageId AND q.PublishStatusQueryId = :PublishStatus", PageVersion.class)
                 .setParameter("PageId", PageId)
                 .setParameter("PublishStatus", PublishStatus);
    }
}
```

FILE: GetPageRenderSummaryByIdPublishStatus.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q JOIN PageVersion v ON v.PageVersionId = q.PageVersionId WHERE q.PageId = :PageId AND q.PublishStatusQueryId = :PublishStatus
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> GetPageRouteLookupPages(EntityManager em) {
        return em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules", Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageVersions {
    public static Query GetPageRouteLookupPageVersions(EntityManager em) {
        return em.createQuery("SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupPageVersions.jpql | JpqlQuery
```text
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false
```

FILE: GetPageRouteLookupPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageTemplates {
    public static Query GetPageRouteLookupPageTemplates(EntityManager em) {
        return em.createQuery("SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = true) FROM PageTemplate t WHERE t.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupPageTemplates.jpql | JpqlQuery
```text
SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = true) FROM PageTemplate t WHERE t.IsArchived = false
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    public static TypedQuery<PageAccessRule> GetPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery("SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId", PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```text
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> GetPageSummariesByIdRange(EntityManager em, Collection<Integer> PageIds) {
        return em.createQuery("SELECT p FROM PagePublishStatusQuery q JOIN Page p ON p.PageId = q.PageId JOIN PageVersion v ON v.PageVersionId = q.PageVersionId JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE q.PublishStatusQueryId = 1 AND t.IsArchived = false AND q.PageId IN :PageIds", Page.class)
                 .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```text
SELECT p FROM PagePublishStatusQuery q JOIN Page p ON p.PageId = q.PageId JOIN PageVersion v ON v.PageVersionId = q.PageVersionId JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE q.PublishStatusQueryId = 1 AND t.IsArchived = false AND q.PageId IN :PageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsById(EntityManager em, int PageTemplateId) {
        return em.createQuery("SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :PageTemplateId", PageTemplate.class)
                 .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    public static Query GetPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        return em.createQuery("SELECT b.PageVersionBlockId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) FROM PageVersionBlock b JOIN PageVersion v ON v.PageVersionId = b.PageVersionId JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId IN :PageVersionBlockIds")
                 .setParameter("PageVersionBlockIds", PageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT b.PageVersionBlockId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) FROM PageVersionBlock b JOIN PageVersion v ON v.PageVersionId = b.PageVersionId JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId IN :PageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {
    public static Query GetPageVersionBlockRenderDetailsById(EntityManager em, int PageVersionBlockId) {
        return em.createQuery("SELECT b, t.FileName FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId")
                 .setParameter("PageVersionBlockId", PageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```text
SELECT b, t.FileName FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIds {
    public static TypedQuery<Integer> GetOrderedPageVersionBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        return em.createQuery("SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId ORDER BY b.Ordering", Integer.class)
                 .setParameter("PageVersionId", PageVersionId)
                 .setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
SELECT b.PageVersionBlockId FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE t.IsArchived = false AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRange {
    public static Query GetPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionIds) {
        return em.createQuery("SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) FROM PageVersion v WHERE v.PageVersionId IN :PageVersionIds")
                 .setParameter("PageVersionIds", PageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) FROM PageVersion v WHERE v.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageId(EntityManager em, int PageId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class)
                 .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    public static Query GetRoleCodes(EntityManager em) {
        return em.createQuery("SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL");
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```text
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {
    public static Query GetUpdateCurrentUserCommandById(EntityManager em, int UserId) {
        return em.createQuery("SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :UserId")
                 .setParameter("UserId", UserId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```text
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :UserId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {
    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id", Page.class)
                 .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageCommandById {
    public static Query GetUpdatePageCommandById(EntityManager em, int Id) {
        return em.createQuery("SELECT p.PageId, t.TagText FROM Page p LEFT JOIN PageTag pt ON pt.PageId = p.PageId LEFT JOIN Tag t ON t.TagId = pt.TagId WHERE p.PageId = :Id ORDER BY t.TagText")
                 .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```text
SELECT p.PageId, t.TagText FROM Page p LEFT JOIN PageTag pt ON pt.PageId = p.PageId LEFT JOIN Tag t ON t.TagId = pt.TagId WHERE p.PageId = :Id ORDER BY t.TagText
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id", PageDirectory.class)
                 .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandById(EntityManager em, int Id) {
        return em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id", PageDirectory.class)
                 .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDraftVersionCommandById {
    public static TypedQuery<PageVersion> GetUpdatePageDraftVersionCommandById(EntityManager em, int Id) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = 1", PageVersion.class)
                 .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN PageTemplate t ON t.PageTemplateId = v.PageTemplateId WHERE t.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {
    public static Query GetUpdatePageVersionBlockCommandById(EntityManager em, int Id) {
        return em.createQuery("SELECT b, t.FileName FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE b.PageVersionBlockId = :Id")
                 .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```text
SELECT b, t.FileName FROM PageVersionBlock b JOIN PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId WHERE b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    public static TypedQuery<User> GetUpdateUserCommandById(EntityManager em, int Id) {
        return em.createQuery("SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id", User.class)
                 .setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    public static TypedQuery<User> GetUserDetailsById(EntityManager em, int UserId) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserId = :UserId", User.class)
                 .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    public static TypedQuery<User> GetUserMicroSummaryByEmail(EntityManager em, String UserAreaCode, String Email) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :Email", User.class)
                 .setParameter("UserAreaCode", UserAreaCode)
                 .setParameter("Email", Email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :Email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    public static TypedQuery<User> GetUserMicroSummaryById(EntityManager em, int UserId) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserId = :UserId", User.class)
                 .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    public static TypedQuery<User> GetUserMicroSummaryByUsername(EntityManager em, String UserAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername", User.class)
                 .setParameter("UserAreaCode", UserAreaCode)
                 .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    public static TypedQuery<User> GetUserSummaryById(EntityManager em, int UserId) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserId = :UserId", User.class)
                 .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmailById {
    public static Query GetUserEmailById(EntityManager em, int UserId) {
        return em.createQuery("SELECT u.Email FROM User u WHERE u.UserId = :UserId")
                 .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```text
SELECT u.Email FROM User u WHERE u.UserId = :UserId
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic; the exact model version is not known to me and was not supplied by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes and the query classes keep the input's property, query and parameter names (e.g. field UserId, getter getUserId, method GetAllActiveLocales); the Java classes and methods therefore use PascalCase, which is legal Java but not conventional.",
    "CofoundryDbContext.cs has no counterpart in the output roles: the EntityManager and the persistence unit built from the annotated classes replace it, and its DbSets and default schema are expressed as @Table schema '{{schema}}' on every entity.",
    "The *Map.cs configuration classes are folded into the annotations of the entity they configure. Their table names, key definitions, composite keys and FK columns are reproduced; max-length, IsRequired, IsUtc, IsCharType, IsNVarCharMaxType, ValueGeneratedNever and CreateAuditableMappingHelper/UpdateAuditableMappingHelper have no effect because the caller creates no table and no validation is run; the table triggers (HasTrigger) are not reproduced.",
    "Column names default to the field names, which equal the SQL column names; only the two renamed columns are annotated (ImageCropAnchorLocationId for DefaultAnchorLocation, ParentPageGroupId for ParentGroupId).",
    "Table User is written as \"\\\"User\\\"\" (quoted) because USER is a reserved word in T-SQL.",
    "Only mapped fields have getters and setters. Navigations are mapped only where a fetch join needs them (Page.AccessRules, PageBlockType.PageBlockTemplates, PageDirectory.AccessRules, PageDirectory.PageDirectoryLocales, PageTemplate.PageTemplateRegions, and the read-only ManyToOne sides that these mappedBy relations and PageDirectoryClosure.AncestorPageDirectory require). Other navigations and inverse collections (Creator, Role, Tag, EmailDomain.Users, UserArea collections and similar) are not mapped; the related rows are not loaded by these queries.",
    "Composite keys use @IdClass with a nested public static class named Key inside the entity file (one public top-level class per file is kept). Those Key classes implement equals and hashCode.",
    "Business methods of the entities (IsEnabled, CanSignIn, GetUniqueCode, IsCustomEntityTemplate, GetId and similar) are not translated, because they are not persistence mapping.",
    "Boolean fields that are primitives follow the C# model (bool); the database column IsSystemAccount is nullable, so a NULL row would fail to load into the primitive field.",
    "nvarchar(max) columns (User.Password, User.SecurityStamp, PageVersion.OpenGraphDescription, PageVersionBlock.SerializedData, PageTemplate.Description and others) are mapped as plain String without @Lob.",
    "datetime2 columns are mapped as java.time.LocalDateTime and binary(32) as byte[]; the stored values are taken as UTC as the input's IsUtc configuration indicates.",
    "Queries that EF runs with Include of a single navigation (Creator, Role, Tag, PageTemplate, OpenGraphImageAsset and similar) return the primary rows only; the related values are read through ON joins in projections where the mapper needs them, and are otherwise not fetched.",
    "Queries returning a projection are returned as jakarta.persistence.Query and produce Object[] rows; the caller maps them to PageGroupMicroSummary, PageGroupSummaryQueryModel, PageTemplateMicroSummary and the other projection classes, and performs the dictionary and ToDictionary steps.",
    "Constant values not present in the input are written as literals and must be checked against the real enums: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 (used in the CASE ordering and the draft filter), and PublishStatusQuery.Latest = 1 (used in GetPageSummariesByIdRange).",
    "Two JPQL constructs are used whose acceptance by EclipseLink 5.0.0 I have not verified: a CASE expression in ORDER BY, and a scalar subquery in the SELECT list (in the count columns). If EclipseLink rejects them, those ordering or count columns must be moved to Java.",
    "The EF helpers FilterActive, FilterByStatus (with executionContext.ExecutionDate), FilterByPageId/FilterByPageVersionId and ToPagedResultAsync are not defined in the input, so they are not reproduced: status-based queries filter only by the status id, and the paged summary query returns the whole ordered list without paging.",
    "Handlers that are incomplete in the input (GetPageRegionDetailsByPageVersionIdQueryHandler, GetPageRenderSummaryByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler, GetPageRenderDetailsByIdQueryHandler else branch) do not compile as given; their commented-out LINQ queries are translated instead. The commented-out count in GetPageTemplateDetailsById is not translated.",
    "The email in GetUserMicroSummaryByEmail, the username in GetUserMicroSummaryByUsername (the uniqueUsername parameter) and the email lookups are passed in already normalised by the caller, as the handlers do before running the query.",
    "GetUserMicroSummaryById, GetUserSummaryById, GetUserDetailsById are identical queries and are kept as separate query classes, one per source query.",
    "GetUpdatePageCommandById returns one row per tag; a page without tags yields one row with a NULL tag text, which the caller must skip. GetUpdatePageCommandById and GetPageDirectoryEntityMicroSummariesByIdRange return projections without the definition name and code, which the caller adds from the definition repository.",
    "Where a query takes a collection parameter (IN :Ids), the caller must not pass an empty collection, because the generated SQL would be invalid.",
    "The Java method of every query has the same name as its class (for example class GetAllActiveLocales with method GetAllActiveLocales) and the .jpql file has the same name as the method; the JPQL text in the .jpql file is the same string as in the Java code.",
    "No query uses native SQL, so no SqlQuery file is produced. No persistence.xml, configuration or connection string is produced."
  ]
}
```