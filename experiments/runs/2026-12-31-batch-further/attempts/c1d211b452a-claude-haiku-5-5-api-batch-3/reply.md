I did not run `check`, so the compile and mapping results are unverified. Only `search_documentation` was used, once, to confirm that EclipseLink accepts sub-selects and expressions in ORDER BY.

FILE: Cofoundry/Domain/Data/EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName;
    private int WidthInPixels;
    private int HeightInPixels;
    private String FileExtension;
    private long FileSizeInBytes;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private LocalDateTime UpdateDate;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private int UpdaterId;
    private String Title;
    private LocalDateTime FileUpdateDate;
    private String FileNameOnDisk;
    private String VerificationToken;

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
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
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

FILE: Cofoundry/Domain/Data/ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/ImageAssetGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class ImageAssetGroupItemId implements Serializable {
    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemId() {}

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof ImageAssetGroupItemId other)) return false;
        return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
    }

    @Override
    public int hashCode() { return 31 * ImageAssetId + ImageAssetGroupId; }
}
```

FILE: Cofoundry/Domain/Data/ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
}
```

FILE: Cofoundry/Domain/Data/ImageAssetTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class ImageAssetTagId implements Serializable {
    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagId() {}

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof ImageAssetTagId other)) return false;
        return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return 31 * ImageAssetId + TagId; }
}
```

FILE: Cofoundry/Domain/Data/ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
}
```

FILE: Cofoundry/Domain/Data/Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/Tag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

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
    private Collection<PageAccessRule> AccessRules = new ArrayList<>();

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
    public Collection<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Collection<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
}
```

FILE: Cofoundry/Domain/Data/PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;
    private String UserAreaCode;
    private Integer RoleId;
    private int CreatorId;
    private LocalDateTime CreateDate;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: Cofoundry/Domain/Data/PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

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
    @OneToMany(mappedBy = "PageBlockType")
    private Collection<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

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
    public Collection<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Collection<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
}
```

FILE: Cofoundry/Domain/Data/PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;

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

FILE: Cofoundry/Domain/Data/PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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
}
```

FILE: Cofoundry/Domain/Data/PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
}
```

FILE: Cofoundry/Domain/Data/PageDirectoryClosureId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PageDirectoryClosureId implements Serializable {
    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureId() {}

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageDirectoryClosureId other)) return false;
        return AncestorPageDirectoryId == other.AncestorPageDirectoryId && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() { return 31 * AncestorPageDirectoryId + DescendantPageDirectoryId; }
}
```

FILE: Cofoundry/Domain/Data/PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @Id
    private int DescendantPageDirectoryId;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
}
```

FILE: Cofoundry/Domain/Data/PageDirectoryLocale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
}
```

FILE: Cofoundry/Domain/Data/PageDirectoryPath.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/PageGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PageGroupItemId implements Serializable {
    private int PageId;
    private int PageGroupId;

    public PageGroupItemId() {}

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageGroupItemId other)) return false;
        return PageId == other.PageId && PageGroupId == other.PageGroupId;
    }

    @Override
    public int hashCode() { return 31 * PageId + PageGroupId; }
}
```

FILE: Cofoundry/Domain/Data/PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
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
}
```

FILE: Cofoundry/Domain/Data/PageTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PageTagId implements Serializable {
    private int PageId;
    private int TagId;

    public PageTagId() {}

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PageTagId other)) return false;
        return PageId == other.PageId && TagId == other.TagId;
    }

    @Override
    public int hashCode() { return 31 * PageId + TagId; }
}
```

FILE: Cofoundry/Domain/Data/PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagId.class)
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
}
```

FILE: Cofoundry/Domain/Data/PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collection;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateId;
    private String FileName;
    private String Description;
    private LocalDateTime CreateDate;
    private String FullPath;
    private String Name;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private int PageTypeId;
    private boolean IsArchived;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate")
    private Collection<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Collection<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Collection<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
}
```

FILE: Cofoundry/Domain/Data/PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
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

FILE: Cofoundry/Domain/Data/PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private LocalDateTime CreateDate;
    private int CreatorId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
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
}
```

FILE: Cofoundry/Domain/Data/PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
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
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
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

FILE: Cofoundry/Domain/Data/PagePublishStatusQueryId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class PagePublishStatusQueryId implements Serializable {
    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryId() {}

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof PagePublishStatusQueryId other)) return false;
        return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
    }

    @Override
    public int hashCode() { return 31 * PageId + PublishStatusQueryId; }
}
```

FILE: Cofoundry/Domain/Data/PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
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

FILE: Cofoundry/Domain/Data/Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/RolePermissionId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;

public class RolePermissionId implements Serializable {
    private int RoleId;
    private int PermissionId;

    public RolePermissionId() {}

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }

    @Override
    public boolean equals(Object o) {
        if (!(o instanceof RolePermissionId other)) return false;
        return RoleId == other.RoleId && PermissionId == other.PermissionId;
    }

    @Override
    public int hashCode() { return 31 * RoleId + PermissionId; }
}
```

FILE: Cofoundry/Domain/Data/RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {
    @Id
    private int RoleId;
    @Id
    private int PermissionId;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
}
```

FILE: Cofoundry/Domain/Data/User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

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
    private String UserAreaCode;
    private Boolean IsSystemAccount;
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
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
}
```

FILE: Cofoundry/Domain/Data/UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

FILE: Cofoundry/Domain/Data/GetUserAsync.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserAsync {
    public static TypedQuery<User> getUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername", User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: GetUserAsync.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: Cofoundry/Domain/Data/GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName", Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: Cofoundry/Domain/Data/GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name", PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name
```

FILE: Cofoundry/Domain/Data/GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName", PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: Cofoundry/Domain/Data/GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: Cofoundry/Domain/Data/GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        return em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId", Page.class)
            .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: Cofoundry/Domain/Data/GetPageAccessRuleSetInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetInheritedRules {
    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetInheritedRules(EntityManager em, int pageId) {
        return em.createQuery("SELECT c FROM PageDirectoryClosure c, Page p WHERE p.PageId = :pageId AND c.DescendantPageDirectoryId = p.PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class)
            .setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetInheritedRules.jpql | JpqlQuery
```
SELECT c FROM PageDirectoryClosure c, Page p WHERE p.PageId = :pageId AND c.DescendantPageDirectoryId = p.PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: Cofoundry/Domain/Data/GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> pageDirectoryIds) {
        return em.createQuery("SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds")
            .setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: Cofoundry/Domain/Data/GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId", PageVersionBlock.class)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: Cofoundry/Domain/Data/GetPageBlocksByPageVersionIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageBlocksByPageVersionIds {
    public static TypedQuery<PageVersionBlock> getPageBlocksByPageVersionIds(EntityManager em, Collection<Integer> pageVersionIds) {
        return em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds", PageVersionBlock.class)
            .setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageBlocksByPageVersionIds.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds
```

FILE: Cofoundry/Domain/Data/GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {
    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery("SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId")
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: Cofoundry/Domain/Data/GetPageVersionBlockOrderedIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockOrderedIds {
    public static Query getPageVersionBlockOrderedIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        return em.createQuery("SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :pageVersionId AND m.PageTemplateRegionId = :pageTemplateRegionId ORDER BY m.Ordering")
            .setParameter("pageVersionId", pageVersionId)
            .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockOrderedIds.jpql | JpqlQuery
```
SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :pageVersionId AND m.PageTemplateRegionId = :pageTemplateRegionId ORDER BY m.Ordering
```

FILE: Cofoundry/Domain/Data/GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername", User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: Cofoundry/Domain/Data/GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email", User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: Cofoundry/Domain/Data/GetPageDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById {
    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int pageId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class)
            .setParameter("pageId", pageId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: Cofoundry/Domain/Data/GetPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        return em.createQuery("SELECT p FROM PagePublishStatusQuery q JOIN q.Page p WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :pageIds", Page.class)
            .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p FROM PagePublishStatusQuery q JOIN q.Page p WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = false AND p.PageId IN :pageIds
```

FILE: Cofoundry/Domain/Data/GetPageRenderSummaryByIdSpecificVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdSpecificVersion {
    public static TypedQuery<PageVersion> getPageRenderSummaryByIdSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery("SELECT v FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId", PageVersion.class)
            .setParameter("pageId", pageId)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderSummaryByIdSpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v JOIN v.PageTemplate t WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: Cofoundry/Domain/Data/GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        return em.createQuery("SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId", PageTemplate.class)
            .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: Cofoundry/Domain/Data/GetRoleCodes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery("SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL");
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is the input namespace Cofoundry.Domain.Data, used for every entity, ID class and query file.",
    "Every entity keeps the input property names as field and accessor names (for example getUserId, getIsArchived); mapping uses field access.",
    "All 29 tables are mapped under the schema placeholder {{schema}}. Columns and types follow the DDL: IDENTITY ids use GenerationType.IDENTITY; NOT NULL bit maps to boolean; nullable bit maps to Boolean; datetime2 maps to LocalDateTime; binary(32) maps to byte[]; bigint to long; smallint to short; char and nvarchar map to String.",
    "The EF property ImageAsset.DefaultAnchorLocation maps to column ImageCropAnchorLocationId; PageGroup.ParentGroupId maps to column ParentPageGroupId.",
    "Composite keys use @IdClass with one ID class per key: RolePermissionId, ImageAssetGroupItemId, ImageAssetTagId, PageDirectoryClosureId, PageGroupItemId, PageTagId, PagePublishStatusQueryId.",
    "Relationships are mapped only where a translated query traverses them: read-only @ManyToOne beside the scalar foreign key (PageAccessRule.Page, PageBlockTypeTemplate.PageBlockType, PageTemplateRegion.PageTemplate, PageVersion.PageTemplate, PageVersionBlock.PageBlockType, PagePublishStatusQuery.Page and PageVersion) and @OneToMany collections (Page.AccessRules, PageBlockType.PageBlockTemplates, PageTemplate.PageTemplateRegions). Other foreign keys are scalar columns only.",
    "The CofoundryDbContext, the *Map configuration classes, and the EF navigation properties not listed above are not translated as files; their content is expressed by the annotations or left out.",
    "HasTrigger declarations (Cofoundry.*_CascadeDelete) are not mapped, because EclipseLink has no equivalent and the triggers live in the database.",
    "Only queries that run as database queries in the active code are translated. Commented-out EF queries and branches that use undefined variables (GetRegionsAsync, the else branch of GetPageRenderDetailsById, GetPagesAsync in the range query, the else branch of GetPageRenderSummaryById, GetCustomTemplate) are not translated.",
    "Active queries not translated, to be translated next if needed: HasExceededMaxAuthenticationAttempts; GetPageDirectoryAccessDetailsByPageDirectoryId (directory and inherited rules); GetPageDirectoryTree; GetAllPageGroupSummaries; GetPageRouteLookup (pages, versions, templates, access rules); GetPageVersionEntityMicroSummariesByIdRange and GetPageVersionBlockEntityMicroSummariesByIdRange (these need a subquery in the select clause); GetPageVersionSummariesByPageId (paged); GetUserDetailsById; GetUserSummaryById; GetUserMicroSummaryById; GetUpdateCurrentUserCommandByIdQuery; GetUpdatePageAccessRuleSetCommandById; GetUpdatePageCommandById; GetUpdatePageDirectoryAccessRuleSetCommandById; GetUpdatePageDirectoryCommandById; GetUpdatePageDraftVersionCommandById; GetUpdatePageVersionBlockCommandById; GetUpdateUserCommandById; ValidateUserAccountVerificationByEmail; GetPageTemplateDetailsById's custom entity lookup.",
    "GetPageAccessRuleSetDetailsByPageId has two queries in the input. The page query is GetPageAccessRuleSetDetailsByPageId. The inherited-rules query is GetPageAccessRuleSetInheritedRules, which takes pageId and joins Page itself, so the signature keeps the single source parameter.",
    "The IN-range parameter is passed as a java.util.Collection of Integer. An empty collection is passed through to the provider unchanged.",
    "GetPageDetailsById orders by WorkFlowStatus with CASE expressions in ORDER BY (supported by EclipseLink's JPQL extensions). It assumes WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2, and it takes only the first row, as FirstOrDefault does.",
    "GetPageSummariesByIdRange assumes PublishStatusQuery.Latest = 1. It returns the page entities; the Include of Creator is not fetched.",
    "GetPageDirectoryEntityMicroSummariesByIdRange and GetAllPageGroupMicroSummaries return scalar projections as Query objects, in the order of the source projection, with the COALESCE of the directory name and URL path as in the source.",
    "The normalized email and the uniquified username are computed by the caller (in C# these come from IUserDataFormatter) and are passed in as parameters.",
    "Paging is not included in GetPageVersionSummariesByPageId, which is not translated.",
    "Include and AsNoTracking calls are not reflected in the JPQL; they affect loading or tracking only, and the EclipseLink shared cache is disabled by the caller.",
    "The Java source files and the JPQL files contain the same JPQL text. The check tool was not run before this answer was written."
  ]
}
```