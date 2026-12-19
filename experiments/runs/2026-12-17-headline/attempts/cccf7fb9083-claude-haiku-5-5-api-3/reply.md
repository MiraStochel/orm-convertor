FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int v) { EmailDomainId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] v) { NameHash = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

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
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public String getFileNameOnDisk() { return FileNameOnDisk; } public void setFileNameOnDisk(String v) { FileNameOnDisk = v; }
    public String getFileExtension() { return FileExtension; } public void setFileExtension(String v) { FileExtension = v; }
    public String getVerificationToken() { return VerificationToken; } public void setVerificationToken(String v) { VerificationToken = v; }
    public int getWidthInPixels() { return WidthInPixels; } public void setWidthInPixels(int v) { WidthInPixels = v; }
    public int getHeightInPixels() { return HeightInPixels; } public void setHeightInPixels(int v) { HeightInPixels = v; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; } public void setDefaultAnchorLocation(Integer v) { DefaultAnchorLocation = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public long getFileSizeInBytes() { return FileSizeInBytes; } public void setFileSizeInBytes(long v) { FileSizeInBytes = v; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; } public void setFileUpdateDate(LocalDateTime v) { FileUpdateDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public int getUpdaterId() { return UpdaterId; } public void setUpdaterId(int v) { UpdaterId = v; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ImageAssetGroupItem.Key.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @Id
    private int ImageAssetGroupId;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public Key() { }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return 31 * ImageAssetId + ImageAssetGroupId; }
    }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(ImageAssetTag.Key.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @Id
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int v) { ImageAssetId = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int TagId;
        public Key() { }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * ImageAssetId + TagId; }
    }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer v) { ParentLocaleId = v; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String v) { LocaleName = v; }
    public boolean getIsActive() { return IsActive; } public void setIsActive(boolean v) { IsActive = v; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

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
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private List<PageTag> PageTags = new ArrayList<>();

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getLocaleId() { return LocaleId; } public void setLocaleId(Integer v) { LocaleId = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getPublishStatusCode() { return PublishStatusCode; } public void setPublishStatusCode(String v) { PublishStatusCode = v; }
    public LocalDateTime getPublishDate() { return PublishDate; } public void setPublishDate(LocalDateTime v) { PublishDate = v; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; } public void setLastPublishDate(LocalDateTime v) { LastPublishDate = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageAccessRule> v) { AccessRules = v; }
    public List<PageTag> getPageTags() { return PageTags; } public void setPageTags(List<PageTag> v) { PageTags = v; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; } public void setPageBlockTemplates(List<PageBlockTypeTemplate> v) { PageBlockTemplates = v; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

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
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageDirectoryAccessRule> v) { AccessRules = v; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; } public void setPageDirectoryLocales(List<PageDirectoryLocale> v) { PageDirectoryLocales = v; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; } public void setPageDirectoryPath(PageDirectoryPath v) { PageDirectoryPath = v; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer v) { RoleId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PageDirectoryClosure.Key.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @Id
    private int DescendantPageDirectoryId;
    private int Distance;
    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
    public int getDistance() { return Distance; } public void setDistance(int v) { Distance = v; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; } public void setAncestorPageDirectory(PageDirectory v) { AncestorPageDirectory = v; }

    public static class Key implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public Key() { }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return 31 * AncestorPageDirectoryId + DescendantPageDirectoryId; }
    }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int PageDirectoryId;
    private int Depth;
    private String FullUrlPath;
    @OneToOne
    @PrimaryKeyJoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId")
    private PageDirectory PageDirectory;

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public int getDepth() { return Depth; } public void setDepth(int v) { Depth = v; }
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String v) { FullUrlPath = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int v) { LocaleId = v; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String v) { UrlPath = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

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
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public String getGroupName() { return GroupName; } public void setGroupName(String v) { GroupName = v; }
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer v) { ParentGroupId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(PageGroupItem.Key.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    private int PageId;
    @Id
    private int PageGroupId;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int v) { PageGroupId = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }

    public static class Key implements Serializable {
        public int PageId;
        public int PageGroupId;
        public Key() { }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return 31 * PageId + PageGroupId; }
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PagePublishStatusQuery.Key.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion v) { PageVersion = v; }

    public static class Key implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        public Key() { }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return 31 * PageId + PublishStatusQueryId; }
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@IdClass(PageTag.Key.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id
    private int PageId;
    @Id
    private int TagId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public Tag getTag() { return Tag; } public void setTag(Tag v) { Tag = v; }

    public static class Key implements Serializable {
        public int PageId;
        public int TagId;
        public Key() { }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return 31 * PageId + TagId; }
    }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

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
    @OneToMany
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int v) { PageTypeId = v; }
    public String getFileName() { return FileName; } public void setFileName(String v) { FileName = v; }
    public String getFullPath() { return FullPath; } public void setFullPath(String v) { FullPath = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public String getDescription() { return Description; } public void setDescription(String v) { Description = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; } public void setPageTemplateRegions(List<PageTemplateRegion> v) { PageTemplateRegions = v; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionId;
    private int PageId;
    private int PageTemplateId;
    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageId() { return PageId; } public void setPageId(int v) { PageId = v; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int v) { PageTemplateId = v; }
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int v) { DisplayVersion = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String v) { MetaDescription = v; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public Page getPage() { return Page; } public void setPage(Page v) { Page = v; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; } public void setOpenGraphImageAsset(ImageAsset v) { OpenGraphImageAsset = v; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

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
    private Integer PageBlockTypeTemplateId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageVersionBlockId() { return PageVersionBlockId; } public void setPageVersionBlockId(int v) { PageVersionBlockId = v; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getSerializedData() { return SerializedData; } public void setSerializedData(String v) { SerializedData = v; }
    public int getOrdering() { return Ordering; } public void setOrdering(int v) { Ordering = v; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer v) { PageBlockTypeTemplateId = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int v) { CreatorId = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion v) { PageVersion = v; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String v) { PermissionCode = v; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public String getTitle() { return Title; } public void setTitle(String v) { Title = v; }
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String v) { RoleCode = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(RolePermission.Key.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id
    private int RoleId;
    @Id
    private int PermissionId;

    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int v) { PermissionId = v; }

    public static class Key implements Serializable {
        public int RoleId;
        public int PermissionId;
        public Key() { }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return 31 * RoleId + PermissionId; }
    }
}
```

FILE: Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; } public void setTagId(int v) { TagId = v; }
    public String getTagText() { return TagText; } public void setTagText(String v) { TagText = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.time.LocalDateTime;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "User", schema = "{{schema}}")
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
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private String UserAreaCode;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; } public void setUserId(int v) { UserId = v; }
    public String getFirstName() { return FirstName; } public void setFirstName(String v) { FirstName = v; }
    public String getLastName() { return LastName; } public void setLastName(String v) { LastName = v; }
    public String getDisplayName() { return DisplayName; } public void setDisplayName(String v) { DisplayName = v; }
    public String getEmail() { return Email; } public void setEmail(String v) { Email = v; }
    public String getUniqueEmail() { return UniqueEmail; } public void setUniqueEmail(String v) { UniqueEmail = v; }
    public String getUsername() { return Username; } public void setUsername(String v) { Username = v; }
    public String getUniqueUsername() { return UniqueUsername; } public void setUniqueUsername(String v) { UniqueUsername = v; }
    public Integer getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(Integer v) { EmailDomainId = v; }
    public String getPassword() { return Password; } public void setPassword(String v) { Password = v; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; } public void setPasswordHashVersion(Integer v) { PasswordHashVersion = v; }
    public String getSecurityStamp() { return SecurityStamp; } public void setSecurityStamp(String v) { SecurityStamp = v; }
    public LocalDateTime getDeletedDate() { return DeletedDate; } public void setDeletedDate(LocalDateTime v) { DeletedDate = v; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; } public void setDeactivatedDate(LocalDateTime v) { DeactivatedDate = v; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime v) { LastPasswordChangeDate = v; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; } public void setLastSignInDate(LocalDateTime v) { LastSignInDate = v; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; } public void setPreviousSignInDate(LocalDateTime v) { PreviousSignInDate = v; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }
    public int getRoleId() { return RoleId; } public void setRoleId(int v) { RoleId = v; }
    public Role getRole() { return Role; } public void setRole(Role v) { Role = v; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public boolean getIsSystemAccount() { return IsSystemAccount; } public void setIsSystemAccount(boolean v) { IsSystemAccount = v; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime v) { AccountVerifiedDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public Integer getCreatorId() { return CreatorId; } public void setCreatorId(Integer v) { CreatorId = v; }
    public User getCreator() { return Creator; } public void setCreator(User v) { Creator = v; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String v) { UserAreaCode = v; }
    public String getName() { return Name; } public void setName(String v) { Name = v; }
}
```

FILE: GetUserAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserAsync {
    public static TypedQuery<User> getUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery("""
                SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
                """, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        return query;
    }
}
```

FILE: GetUserAsync.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("""
                SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName ASC
                """, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName ASC
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = FALSE ORDER BY t.Name ASC
                """, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = FALSE ORDER BY t.Name ASC
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
                """, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName ASC
                """);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName ASC
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT g, g.Creator, COUNT(i) FROM PageGroup g LEFT JOIN PageGroupItem i ON i.PageGroupId = g.PageGroupId GROUP BY g, g.Creator ORDER BY g.GroupName ASC
                """);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, g.Creator, COUNT(i) FROM PageGroup g LEFT JOIN PageGroupItem i ON i.PageGroupId = g.PageGroupId GROUP BY g, g.Creator ORDER BY g.GroupName ASC
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("""
                SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName ASC
                """, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName ASC
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery("""
                SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
                """, Page.class);
        query.setParameter("pageId", pageId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageInheritedAccessRuleClosures.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRuleClosures {
    public static TypedQuery<PageDirectoryClosure> getPageInheritedAccessRuleClosures(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery("""
                SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
                """, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageInheritedAccessRuleClosures.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageVersionByIdAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionByIdAsync {
    public static TypedQuery<PageVersion> getPageVersionByIdAsync(EntityManager em, int id) {
        TypedQuery<PageVersion> query = em.createQuery("""
                SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.Page p LEFT JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset og LEFT JOIN FETCH og.Creator WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
                """, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionByIdAsync.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.Page p LEFT JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset og LEFT JOIN FETCH og.Creator WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
                """, PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryInheritedAccessRuleClosures.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRuleClosures {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryInheritedAccessRuleClosures(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery("""
                SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
                """, PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryInheritedAccessRuleClosures.jpql | JpqlQuery
```
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query query = em.createQuery("""
                SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
                """);
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery("""
                SELECT d, d.Creator, COUNT(p) FROM PageDirectory d LEFT JOIN Page p ON p.PageDirectoryId = d.PageDirectoryId GROUP BY d, d.Creator
                """);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, d.Creator, COUNT(p) FROM PageDirectory d LEFT JOIN Page p ON p.PageDirectoryId = d.PageDirectoryId GROUP BY d, d.Creator
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery("""
                SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
                """, PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRegionsByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRegionsByPageVersionId {
    public static Query getPageRegionsByPageVersionId(EntityManager em, int pageVersionId) {
        Query query = em.createQuery("""
                SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE t.IsArchived = FALSE AND v.PageVersionId = :pageVersionId AND r.IsCustomEntityRegion = FALSE ORDER BY r.UpdateDate ASC
                """);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionsByPageVersionId.jpql | JpqlQuery
```
SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE t.IsArchived = FALSE AND v.PageVersionId = :pageVersionId AND r.IsCustomEntityRegion = FALSE ORDER BY r.UpdateDate ASC
```

FILE: GetPageVersionForRender.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRender {
    public static TypedQuery<PageVersion> getPageVersionForRender(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery("""
                SELECT v FROM PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
                """, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageVersionForRender.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionForSummary.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForSummary {
    public static TypedQuery<PageVersion> getPageVersionForSummary(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery("""
                SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
                """, PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageVersionForSummary.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery("""
                SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
                """, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageVersions {
    public static Query getPageRouteLookupPageVersions(EntityManager em) {
        return em.createQuery("""
                SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
                """);
    }
}
```

FILE: GetPageRouteLookupPageVersions.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageRouteLookupPageTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageTemplates {
    public static Query getPageRouteLookupPageTemplates(EntityManager em) {
        return em.createQuery("""
                SELECT t.PageTemplateId, SUM(CASE WHEN r.IsCustomEntityRegion = FALSE THEN 1 ELSE 0 END), SUM(CASE WHEN r.IsCustomEntityRegion = TRUE THEN 1 ELSE 0 END) FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = FALSE GROUP BY t.PageTemplateId
                """);
    }
}
```

FILE: GetPageRouteLookupPageTemplates.jpql | JpqlQuery
```
SELECT t.PageTemplateId, SUM(CASE WHEN r.IsCustomEntityRegion = FALSE THEN 1 ELSE 0 END), SUM(CASE WHEN r.IsCustomEntityRegion = TRUE THEN 1 ELSE 0 END) FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = FALSE GROUP BY t.PageTemplateId
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery("""
                SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode ASC, r.RoleId ASC
                """, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode ASC, r.RoleId ASC
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery("""
                SELECT pg FROM PagePublishStatusQuery p JOIN p.Page pg LEFT JOIN FETCH pg.Creator WHERE p.PublishStatusQueryId = 1 AND p.PageVersion.PageTemplate.IsArchived = FALSE AND p.PageId IN :pageIds
                """, Page.class);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT pg FROM PagePublishStatusQuery p JOIN p.Page pg LEFT JOIN FETCH pg.Creator WHERE p.PublishStatusQueryId = 1 AND p.PageVersion.PageTemplate.IsArchived = FALSE AND p.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery("""
                SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
                """, PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageTemplateNumPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageTemplateNumPages {
    public static Query getPageTemplateNumPages(EntityManager em, int pageTemplateId) {
        Query query = em.createQuery("""
                SELECT COUNT(DISTINCT v.PageId) FROM PageVersion v WHERE v.PageTemplateId = :pageTemplateId
                """);
        query.setParameter("pageTemplateId", pageTemplateId);
        return query;
    }
}
```

FILE: GetPageTemplateNumPages.jpql | JpqlQuery
```
SELECT COUNT(DISTINCT v.PageId) FROM PageVersion v WHERE v.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {
    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery("""
                SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
                """);
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedBlockIds {
    public static Query getOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query query = em.createQuery("""
                SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering ASC
                """);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetOrderedBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering ASC
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {
    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        Query query = em.createQuery("""
                SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id
                """);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionEntityMicroSummariesByIdRange {
    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionIds) {
        Query query = em.createQuery("""
                SELECT v.PageVersionId, v.PageId, v.Title, COUNT(q) FROM PageVersion v LEFT JOIN PagePublishStatusQuery q ON q.PageVersionId = v.PageVersionId WHERE v.PageVersionId IN :pageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title
                """);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, COUNT(q) FROM PageVersion v LEFT JOIN PagePublishStatusQuery q ON q.PageVersionId = v.PageVersionId WHERE v.PageVersionId IN :pageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query query = em.createQuery("""
                SELECT m.PageVersionBlockId, v.PageId, v.Title, COUNT(q) FROM PageVersionBlock m JOIN m.PageVersion v LEFT JOIN PagePublishStatusQuery q ON q.PageVersionId = v.PageVersionId WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionBlockId IN :pageVersionBlockIds GROUP BY m.PageVersionBlockId, v.PageId, v.Title
                """);
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId, v.PageId, v.Title, COUNT(q) FROM PageVersionBlock m JOIN m.PageVersion v LEFT JOIN PagePublishStatusQuery q ON q.PageVersionId = v.PageVersionId WHERE m.PageBlockType.IsArchived = FALSE AND m.PageVersionBlockId IN :pageVersionBlockIds GROUP BY m.PageVersionBlockId, v.PageId, v.Title
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int id) {
        TypedQuery<PageVersion> query = em.createQuery("""
                SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
                """, PageVersion.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery("""
                SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
                """);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {
    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        Query query = em.createQuery("""
                SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
                """);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery("""
                SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id
                """, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery("""
                SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
                """, Page.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery("""
                SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id
                """, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery("""
                SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
                """, PageDirectory.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {
    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id) {
        Query query = em.createQuery("""
                SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id AND v.WorkFlowStatusId = 1
                """);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id AND v.WorkFlowStatusId = 1
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        TypedQuery<User> query = em.createQuery("""
                SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :id
                """, User.class);
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("""
                SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId
                """, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery("""
                SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
                """, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("""
                SELECT u FROM User u WHERE u.UserId = :userId
                """, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String username) {
        TypedQuery<User> query = em.createQuery("""
                SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :username
                """, User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("username", username);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :username
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("""
                SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
                """, User.class);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: GetUserEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmail {
    public static Query getUserEmail(EntityManager em, int userId) {
        Query query = em.createQuery("""
                SELECT u.Email FROM User u WHERE u.UserId = :userId
                """);
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUserEmail.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionIds(EntityManager em, Collection<Integer> versionIds) {
        TypedQuery<PageVersionBlock> query = em.createQuery("""
                SELECT p FROM PageVersionBlock p WHERE p.PageBlockType.IsArchived = FALSE AND p.PageVersionId IN :versionIds
                """, PageVersionBlock.class);
        query.setParameter("versionIds", versionIds);
        return query;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```
SELECT p FROM PageVersionBlock p WHERE p.PageBlockType.IsArchived = FALSE AND p.PageVersionId IN :versionIds
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No DbContext class is produced: EclipseLink has no DbContext, and the file set allows only JavaEntity, JavaQuery, JpqlQuery and SqlQuery. The 28 DbSet entities are the 28 entity classes; the persistence unit listing them is left to the caller, and no persistence.xml is written.",
    "The Map files (IEntityTypeConfiguration classes) are folded into the annotations of their entity classes; they produce no files of their own.",
    "All tables are in schema {{schema}}. HasTrigger declarations (Cofoundry.*_CascadeDelete) have no JPA equivalent and are not mapped; the tables are not altered.",
    "Only navigations used by a translated query are mapped. Other navigations (for example Users, Pages of a directory, ImageAssetGroupItems, Updater, PageDirectoryClosure descendants, Locale parent, Permission and EntityDefinition) are left out; their foreign-key columns stay as scalar columns. Relationship fields are read-only (insertable and updatable false).",
    "Collections are unidirectional @OneToMany with @JoinColumn on the child's foreign-key column (read-only). PageDirectory.PageDirectoryPath and PageDirectoryPath.PageDirectory form the shared-primary-key one-to-one of the source.",
    "Composite keys use @IdClass with a nested public static class Key inside the entity file (seven of them), so no extra top-level class is needed. Single identity keys use GenerationType.IDENTITY; PageDirectoryPath, UserArea and the composite-key entities have no generator, as in the EF configuration.",
    "Column options of the EF configuration (lengths, unicode, char types, IsUtc value conversion) are not repeated; date columns are java.time.LocalDateTime. Nullability follows the Java type (int versus Integer).",
    "PageGroup.ParentGroupId maps to the column ParentPageGroupId, as the excerpt's marked correction states.",
    "Java package for all classes is Cofoundry.Domain.Data, the namespace of the entity classes in the input; query classes live in the same package although their handlers lived in other namespaces.",
    "WorkFlowStatus values are assumed: Draft = 1, Published = 2. PublishStatusQuery.Latest is assumed to be 1. These enum values are not in the input; the literals appear in the JPQL of GetPageVersionByIdAsync, GetPageVersionSummariesByPageId, GetUpdatePageDraftVersionCommandById and GetPageSummariesByIdRange.",
    "Filter translation: FilterActive of PageVersion is taken as NOT PageTemplate.IsArchived, of PageBlockType-based filters as NOT PageBlockType.IsArchived, of PageTemplate and PageBlockType as NOT IsArchived, of PagePublishStatusQuery as NOT PageVersion.PageTemplate.IsArchived (as the input's own rewrites show), and of Page as no filter (as the input states).",
    "Queries return the source's rows. SingleOrDefault and FirstOrDefault are not applied with setMaxResults; the caller takes getSingleResult or the first element of getResultList. The fetch-join queries that return collections (for example GetPageVersionByIdAsync and GetPageVersionForRender) can repeat root rows; the caller takes the first row as EF does.",
    "Projections return jakarta.persistence.Query and rows as Object[] in the select order; the caller maps them to the DTOs, which are not part of the input.",
    "Subqueries in the SELECT clause, which JPA does not define, are replaced by LEFT JOIN with GROUP BY (counts instead of Count() comparisons); booleans in projections are returned as SUM of CASE 1/0 or as counts, and the caller compares them with zero or the input's expression.",
    "GetPageDirectoryTree, GetAllPageGroupSummaries and GetPageRouteLookupPageTemplates use the LEFT JOIN plus GROUP BY form; GetPageDirectoryTree joins pages by PageDirectoryId, which is the EF relationship.",
    "Paging of GetPageVersionSummariesByPageId (ToPagedResultAsync) is not translated; the query returns all rows, and the caller pages them.",
    "GetUserMicroSummaryByUsername and GetUserAsync take the already uniquified username, and GetUserMicroSummaryByEmail takes the already normalized email, because the UserDataFormatter normalization is code outside the input; the caller supplies these values.",
    "GetPageDirectoryEntityMicroSummariesByIdRange returns the id and title only; the definition name and code come from the entity-definition repository, which is not in the input.",
    "The inherited-rule queries are translated from the rewritten LINQ of the input (EXISTS in place of the Any over the PageDirectoryAccessRules set, the self-reference filter for directories); DISTINCT stands in for EF identity deduplication of the tracked fetch.",
    "Left out, not translated: the else branches of GetPageRenderDetailsByIdQueryHandler.QueryPageAsync and GetPageRenderSummaryByIdQueryHandler.QueryPageAsync, and GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, because FilterByStatus is not in the input and the query depends on run-time choice; GetCustomTemplate and SetPageVersions, which are LINQ over in-memory objects; the HasExceededMaxAuthenticationAttempts query and RehashPasswordIfNeededAsync, which is a write; and the GetByIdAsync of the role repository, which is not in the input.",
    "The GetPageRouteLookup ordering of versions (OrderByLatest) is applied in memory by the input and is not reproduced in the JPQL; the ORDER BY of GetPageRouteLookupAccessRules is OrderBy(UserAreaCode).ThenBy(RoleId), which the input's OrderByDefault is assumed to be.",
    "CASE expressions in ORDER BY are assumed to be supported by EclipseLink's JPQL for the draft-first and published-first orderings.",
    "The shared-key ManyToOne mappings on composite-key entities (for example PagePublishStatusQuery.Page, PageTag.Tag, PageDirectoryClosure.AncestorPageDirectory) are read-only mappings on a column that is also part of the identifier.",
    "Obsolete entities (ImageAssetGroup, ImageAssetGroupItem, PageGroup, PageGroupItem) are mapped as in the input; the [Obsolete] attributes are not repeated."
  ]
}
```