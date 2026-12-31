FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {
    private Integer EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;
    public Integer getEmailDomainId(){return EmailDomainId;} public void setEmailDomainId(Integer EmailDomainId){this.EmailDomainId=EmailDomainId;}
    public String getName(){return Name;} public void setName(String Name){this.Name=Name;}
    public byte[] getNameHash(){return NameHash;} public void setNameHash(byte[] NameHash){this.NameHash=NameHash;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAsset {
    private Integer ImageAssetId;
    private String FileName;
    private String FileNameOnDisk;
    private String FileExtension;
    private String VerificationToken;
    private Integer WidthInPixels;
    private Integer HeightInPixels;
    private Integer DefaultAnchorLocation;
    private String Title;
    private Long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private LocalDateTime UpdateDate;
    private Integer UpdaterId;
    public Integer getImageAssetId(){return ImageAssetId;} public void setImageAssetId(Integer ImageAssetId){this.ImageAssetId=ImageAssetId;}
    public String getFileName(){return FileName;} public void setFileName(String FileName){this.FileName=FileName;}
    public String getFileNameOnDisk(){return FileNameOnDisk;} public void setFileNameOnDisk(String FileNameOnDisk){this.FileNameOnDisk=FileNameOnDisk;}
    public String getFileExtension(){return FileExtension;} public void setFileExtension(String FileExtension){this.FileExtension=FileExtension;}
    public String getVerificationToken(){return VerificationToken;} public void setVerificationToken(String VerificationToken){this.VerificationToken=VerificationToken;}
    public Integer getWidthInPixels(){return WidthInPixels;} public void setWidthInPixels(Integer WidthInPixels){this.WidthInPixels=WidthInPixels;}
    public Integer getHeightInPixels(){return HeightInPixels;} public void setHeightInPixels(Integer HeightInPixels){this.HeightInPixels=HeightInPixels;}
    public Integer getDefaultAnchorLocation(){return DefaultAnchorLocation;} public void setDefaultAnchorLocation(Integer DefaultAnchorLocation){this.DefaultAnchorLocation=DefaultAnchorLocation;}
    public String getTitle(){return Title;} public void setTitle(String Title){this.Title=Title;}
    public Long getFileSizeInBytes(){return FileSizeInBytes;} public void setFileSizeInBytes(Long FileSizeInBytes){this.FileSizeInBytes=FileSizeInBytes;}
    public LocalDateTime getFileUpdateDate(){return FileUpdateDate;} public void setFileUpdateDate(LocalDateTime FileUpdateDate){this.FileUpdateDate=FileUpdateDate;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
    public LocalDateTime getUpdateDate(){return UpdateDate;} public void setUpdateDate(LocalDateTime UpdateDate){this.UpdateDate=UpdateDate;}
    public Integer getUpdaterId(){return UpdaterId;} public void setUpdaterId(Integer UpdaterId){this.UpdaterId=UpdaterId;}
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroup {
    private Integer ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getImageAssetGroupId(){return ImageAssetGroupId;} public void setImageAssetGroupId(Integer ImageAssetGroupId){this.ImageAssetGroupId=ImageAssetGroupId;}
    public String getGroupName(){return GroupName;} public void setGroupName(String GroupName){this.GroupName=GroupName;}
    public Integer getParentImageAssetGroupId(){return ParentImageAssetGroupId;} public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId){this.ParentImageAssetGroupId=ParentImageAssetGroupId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private Integer ImageAssetId;
    private Integer ImageAssetGroupId;
    private Integer Ordering;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getImageAssetId(){return ImageAssetId;} public void setImageAssetId(Integer ImageAssetId){this.ImageAssetId=ImageAssetId;}
    public Integer getImageAssetGroupId(){return ImageAssetGroupId;} public void setImageAssetGroupId(Integer ImageAssetGroupId){this.ImageAssetGroupId=ImageAssetGroupId;}
    public Integer getOrdering(){return Ordering;} public void setOrdering(Integer Ordering){this.Ordering=Ordering;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private Integer ImageAssetId;
    private Integer TagId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getImageAssetId(){return ImageAssetId;} public void setImageAssetId(Integer ImageAssetId){this.ImageAssetId=ImageAssetId;}
    public Integer getTagId(){return TagId;} public void setTagId(Integer TagId){this.TagId=TagId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private Integer LocaleId;
    private Integer ParentLocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private Boolean IsActive;
    public Integer getLocaleId(){return LocaleId;} public void setLocaleId(Integer LocaleId){this.LocaleId=LocaleId;}
    public Integer getParentLocaleId(){return ParentLocaleId;} public void setParentLocaleId(Integer ParentLocaleId){this.ParentLocaleId=ParentLocaleId;}
    public String getIETFLanguageTag(){return IETFLanguageTag;} public void setIETFLanguageTag(String IETFLanguageTag){this.IETFLanguageTag=IETFLanguageTag;}
    public String getLocaleName(){return LocaleName;} public void setLocaleName(String LocaleName){this.LocaleName=LocaleName;}
    public Boolean getIsActive(){return IsActive;} public void setIsActive(Boolean IsActive){this.IsActive=IsActive;}
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Page {
    private Integer PageId;
    private Integer PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private Integer PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageId(){return PageId;} public void setPageId(Integer PageId){this.PageId=PageId;}
    public Integer getPageDirectoryId(){return PageDirectoryId;} public void setPageDirectoryId(Integer PageDirectoryId){this.PageDirectoryId=PageDirectoryId;}
    public Integer getLocaleId(){return LocaleId;} public void setLocaleId(Integer LocaleId){this.LocaleId=LocaleId;}
    public String getUrlPath(){return UrlPath;} public void setUrlPath(String UrlPath){this.UrlPath=UrlPath;}
    public Integer getPageTypeId(){return PageTypeId;} public void setPageTypeId(Integer PageTypeId){this.PageTypeId=PageTypeId;}
    public String getCustomEntityDefinitionCode(){return CustomEntityDefinitionCode;} public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode){this.CustomEntityDefinitionCode=CustomEntityDefinitionCode;}
    public String getPublishStatusCode(){return PublishStatusCode;} public void setPublishStatusCode(String PublishStatusCode){this.PublishStatusCode=PublishStatusCode;}
    public LocalDateTime getPublishDate(){return PublishDate;} public void setPublishDate(LocalDateTime PublishDate){this.PublishDate=PublishDate;}
    public LocalDateTime getLastPublishDate(){return LastPublishDate;} public void setLastPublishDate(LocalDateTime LastPublishDate){this.LastPublishDate=LastPublishDate;}
    public Integer getAccessRuleViolationActionId(){return AccessRuleViolationActionId;} public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId){this.AccessRuleViolationActionId=AccessRuleViolationActionId;}
    public String getUserAreaCodeForSignInRedirect(){return UserAreaCodeForSignInRedirect;} public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect){this.UserAreaCodeForSignInRedirect=UserAreaCodeForSignInRedirect;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private Integer PageAccessRuleId;
    private Integer PageId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageAccessRuleId(){return PageAccessRuleId;} public void setPageAccessRuleId(Integer PageAccessRuleId){this.PageAccessRuleId=PageAccessRuleId;}
    public Integer getPageId(){return PageId;} public void setPageId(Integer PageId){this.PageId=PageId;}
    public String getUserAreaCode(){return UserAreaCode;} public void setUserAreaCode(String UserAreaCode){this.UserAreaCode=UserAreaCode;}
    public Integer getRoleId(){return RoleId;} public void setRoleId(Integer RoleId){this.RoleId=RoleId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {
    private Integer PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private Boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    public Integer getPageBlockTypeId(){return PageBlockTypeId;} public void setPageBlockTypeId(Integer PageBlockTypeId){this.PageBlockTypeId=PageBlockTypeId;}
    public String getName(){return Name;} public void setName(String Name){this.Name=Name;}
    public String getDescription(){return Description;} public void setDescription(String Description){this.Description=Description;}
    public String getFileName(){return FileName;} public void setFileName(String FileName){this.FileName=FileName;}
    public Boolean getIsArchived(){return IsArchived;} public void setIsArchived(Boolean IsArchived){this.IsArchived=IsArchived;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public LocalDateTime getUpdateDate(){return UpdateDate;} public void setUpdateDate(LocalDateTime UpdateDate){this.UpdateDate=UpdateDate;}
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private Integer PageBlockTypeTemplateId;
    private Integer PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private LocalDateTime CreateDate;
    public Integer getPageBlockTypeTemplateId(){return PageBlockTypeTemplateId;} public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId){this.PageBlockTypeTemplateId=PageBlockTypeTemplateId;}
    public Integer getPageBlockTypeId(){return PageBlockTypeId;} public void setPageBlockTypeId(Integer PageBlockTypeId){this.PageBlockTypeId=PageBlockTypeId;}
    public String getName(){return Name;} public void setName(String Name){this.Name=Name;}
    public String getDescription(){return Description;} public void setDescription(String Description){this.Description=Description;}
    public String getFileName(){return FileName;} public void setFileName(String FileName){this.FileName=FileName;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectory {
    private Integer PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private String Name;
    private String UrlPath;
    private Integer AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageDirectoryId(){return PageDirectoryId;} public void setPageDirectoryId(Integer PageDirectoryId){this.PageDirectoryId=PageDirectoryId;}
    public Integer getParentPageDirectoryId(){return ParentPageDirectoryId;} public void setParentPageDirectoryId(Integer ParentPageDirectoryId){this.ParentPageDirectoryId=ParentPageDirectoryId;}
    public String getName(){return Name;} public void setName(String Name){this.Name=Name;}
    public String getUrlPath(){return UrlPath;} public void setUrlPath(String UrlPath){this.UrlPath=UrlPath;}
    public Integer getAccessRuleViolationActionId(){return AccessRuleViolationActionId;} public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId){this.AccessRuleViolationActionId=AccessRuleViolationActionId;}
    public String getUserAreaCodeForSignInRedirect(){return UserAreaCodeForSignInRedirect;} public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect){this.UserAreaCodeForSignInRedirect=UserAreaCodeForSignInRedirect;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private Integer PageDirectoryAccessRuleId;
    private Integer PageDirectoryId;
    private String UserAreaCode;
    private Integer RoleId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageDirectoryAccessRuleId(){return PageDirectoryAccessRuleId;} public void setPageDirectoryAccessRuleId(Integer PageDirectoryAccessRuleId){this.PageDirectoryAccessRuleId=PageDirectoryAccessRuleId;}
    public Integer getPageDirectoryId(){return PageDirectoryId;} public void setPageDirectoryId(Integer PageDirectoryId){this.PageDirectoryId=PageDirectoryId;}
    public String getUserAreaCode(){return UserAreaCode;} public void setUserAreaCode(String UserAreaCode){this.UserAreaCode=UserAreaCode;}
    public Integer getRoleId(){return RoleId;} public void setRoleId(Integer RoleId){this.RoleId=RoleId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private Integer AncestorPageDirectoryId;
    private Integer DescendantPageDirectoryId;
    private Integer Distance;
    public Integer getAncestorPageDirectoryId(){return AncestorPageDirectoryId;} public void setAncestorPageDirectoryId(Integer AncestorPageDirectoryId){this.AncestorPageDirectoryId=AncestorPageDirectoryId;}
    public Integer getDescendantPageDirectoryId(){return DescendantPageDirectoryId;} public void setDescendantPageDirectoryId(Integer DescendantPageDirectoryId){this.DescendantPageDirectoryId=DescendantPageDirectoryId;}
    public Integer getDistance(){return Distance;} public void setDistance(Integer Distance){this.Distance=Distance;}
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private Integer PageDirectoryLocaleId;
    private Integer PageDirectoryId;
    private Integer LocaleId;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageDirectoryLocaleId(){return PageDirectoryLocaleId;} public void setPageDirectoryLocaleId(Integer PageDirectoryLocaleId){this.PageDirectoryLocaleId=PageDirectoryLocaleId;}
    public Integer getPageDirectoryId(){return PageDirectoryId;} public void setPageDirectoryId(Integer PageDirectoryId){this.PageDirectoryId=PageDirectoryId;}
    public Integer getLocaleId(){return LocaleId;} public void setLocaleId(Integer LocaleId){this.LocaleId=LocaleId;}
    public String getUrlPath(){return UrlPath;} public void setUrlPath(String UrlPath){this.UrlPath=UrlPath;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private Integer PageDirectoryId;
    private Integer Depth;
    private String FullUrlPath;
    public Integer getPageDirectoryId(){return PageDirectoryId;} public void setPageDirectoryId(Integer PageDirectoryId){this.PageDirectoryId=PageDirectoryId;}
    public Integer getDepth(){return Depth;} public void setDepth(Integer Depth){this.Depth=Depth;}
    public String getFullUrlPath(){return FullUrlPath;} public void setFullUrlPath(String FullUrlPath){this.FullUrlPath=FullUrlPath;}
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroup {
    private Integer PageGroupId;
    private String GroupName;
    private Integer ParentGroupId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageGroupId(){return PageGroupId;} public void setPageGroupId(Integer PageGroupId){this.PageGroupId=PageGroupId;}
    public String getGroupName(){return GroupName;} public void setGroupName(String GroupName){this.GroupName=GroupName;}
    public Integer getParentGroupId(){return ParentGroupId;} public void setParentGroupId(Integer ParentGroupId){this.ParentGroupId=ParentGroupId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private Integer PageId;
    private Integer PageGroupId;
    private Integer Ordering;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageId(){return PageId;} public void setPageId(Integer PageId){this.PageId=PageId;}
    public Integer getPageGroupId(){return PageGroupId;} public void setPageGroupId(Integer PageGroupId){this.PageGroupId=PageGroupId;}
    public Integer getOrdering(){return Ordering;} public void setOrdering(Integer Ordering){this.Ordering=Ordering;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private Integer PageId;
    private Short PublishStatusQueryId;
    private Integer PageVersionId;
    public Integer getPageId(){return PageId;} public void setPageId(Integer PageId){this.PageId=PageId;}
    public Short getPublishStatusQueryId(){return PublishStatusQueryId;} public void setPublishStatusQueryId(Short PublishStatusQueryId){this.PublishStatusQueryId=PublishStatusQueryId;}
    public Integer getPageVersionId(){return PageVersionId;} public void setPageVersionId(Integer PageVersionId){this.PageVersionId=PageVersionId;}
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private Integer PageId;
    private Integer TagId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageId(){return PageId;} public void setPageId(Integer PageId){this.PageId=PageId;}
    public Integer getTagId(){return TagId;} public void setTagId(Integer TagId){this.TagId=TagId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {
    private Integer PageTemplateId;
    private Integer PageTypeId;
    private String FileName;
    private String FullPath;
    private String Name;
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private Boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    public Integer getPageTemplateId(){return PageTemplateId;} public void setPageTemplateId(Integer PageTemplateId){this.PageTemplateId=PageTemplateId;}
    public Integer getPageTypeId(){return PageTypeId;} public void setPageTypeId(Integer PageTypeId){this.PageTypeId=PageTypeId;}
    public String getFileName(){return FileName;} public void setFileName(String FileName){this.FileName=FileName;}
    public String getFullPath(){return FullPath;} public void setFullPath(String FullPath){this.FullPath=FullPath;}
    public String getName(){return Name;} public void setName(String Name){this.Name=Name;}
    public String getDescription(){return Description;} public void setDescription(String Description){this.Description=Description;}
    public String getCustomEntityDefinitionCode(){return CustomEntityDefinitionCode;} public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode){this.CustomEntityDefinitionCode=CustomEntityDefinitionCode;}
    public String getCustomEntityModelType(){return CustomEntityModelType;} public void setCustomEntityModelType(String CustomEntityModelType){this.CustomEntityModelType=CustomEntityModelType;}
    public Boolean getIsArchived(){return IsArchived;} public void setIsArchived(Boolean IsArchived){this.IsArchived=IsArchived;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public LocalDateTime getUpdateDate(){return UpdateDate;} public void setUpdateDate(LocalDateTime UpdateDate){this.UpdateDate=UpdateDate;}
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {
    private Integer PageTemplateRegionId;
    private Integer PageTemplateId;
    private String Name;
    private Boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    public Integer getPageTemplateRegionId(){return PageTemplateRegionId;} public void setPageTemplateRegionId(Integer PageTemplateRegionId){this.PageTemplateRegionId=PageTemplateRegionId;}
    public Integer getPageTemplateId(){return PageTemplateId;} public void setPageTemplateId(Integer PageTemplateId){this.PageTemplateId=PageTemplateId;}
    public String getName(){return Name;} public void setName(String Name){this.Name=Name;}
    public Boolean getIsCustomEntityRegion(){return IsCustomEntityRegion;} public void setIsCustomEntityRegion(Boolean IsCustomEntityRegion){this.IsCustomEntityRegion=IsCustomEntityRegion;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public LocalDateTime getUpdateDate(){return UpdateDate;} public void setUpdateDate(LocalDateTime UpdateDate){this.UpdateDate=UpdateDate;}
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersion {
    private Integer PageVersionId;
    private Integer PageId;
    private Integer PageTemplateId;
    private Integer DisplayVersion;
    private String Title;
    private String MetaDescription;
    private Integer WorkFlowStatusId;
    private Boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getPageVersionId(){return PageVersionId;} public void setPageVersionId(Integer PageVersionId){this.PageVersionId=PageVersionId;}
    public Integer getPageId(){return PageId;} public void setPageId(Integer PageId){this.PageId=PageId;}
    public Integer getPageTemplateId(){return PageTemplateId;} public void setPageTemplateId(Integer PageTemplateId){this.PageTemplateId=PageTemplateId;}
    public Integer getDisplayVersion(){return DisplayVersion;} public void setDisplayVersion(Integer DisplayVersion){this.DisplayVersion=DisplayVersion;}
    public String getTitle(){return Title;} public void setTitle(String Title){this.Title=Title;}
    public String getMetaDescription(){return MetaDescription;} public void setMetaDescription(String MetaDescription){this.MetaDescription=MetaDescription;}
    public Integer getWorkFlowStatusId(){return WorkFlowStatusId;} public void setWorkFlowStatusId(Integer WorkFlowStatusId){this.WorkFlowStatusId=WorkFlowStatusId;}
    public Boolean getExcludeFromSitemap(){return ExcludeFromSitemap;} public void setExcludeFromSitemap(Boolean ExcludeFromSitemap){this.ExcludeFromSitemap=ExcludeFromSitemap;}
    public String getOpenGraphTitle(){return OpenGraphTitle;} public void setOpenGraphTitle(String OpenGraphTitle){this.OpenGraphTitle=OpenGraphTitle;}
    public String getOpenGraphDescription(){return OpenGraphDescription;} public void setOpenGraphDescription(String OpenGraphDescription){this.OpenGraphDescription=OpenGraphDescription;}
    public Integer getOpenGraphImageId(){return OpenGraphImageId;} public void setOpenGraphImageId(Integer OpenGraphImageId){this.OpenGraphImageId=OpenGraphImageId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private Integer PageVersionBlockId;
    private Integer PageVersionId;
    private Integer PageTemplateRegionId;
    private Integer PageBlockTypeId;
    private String SerializedData;
    private Integer Ordering;
    private Integer PageBlockTypeTemplateId;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    private LocalDateTime UpdateDate;
    public Integer getPageVersionBlockId(){return PageVersionBlockId;} public void setPageVersionBlockId(Integer PageVersionBlockId){this.PageVersionBlockId=PageVersionBlockId;}
    public Integer getPageVersionId(){return PageVersionId;} public void setPageVersionId(Integer PageVersionId){this.PageVersionId=PageVersionId;}
    public Integer getPageTemplateRegionId(){return PageTemplateRegionId;} public void setPageTemplateRegionId(Integer PageTemplateRegionId){this.PageTemplateRegionId=PageTemplateRegionId;}
    public Integer getPageBlockTypeId(){return PageBlockTypeId;} public void setPageBlockTypeId(Integer PageBlockTypeId){this.PageBlockTypeId=PageBlockTypeId;}
    public String getSerializedData(){return SerializedData;} public void setSerializedData(String SerializedData){this.SerializedData=SerializedData;}
    public Integer getOrdering(){return Ordering;} public void setOrdering(Integer Ordering){this.Ordering=Ordering;}
    public Integer getPageBlockTypeTemplateId(){return PageBlockTypeTemplateId;} public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId){this.PageBlockTypeTemplateId=PageBlockTypeTemplateId;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
    public LocalDateTime getUpdateDate(){return UpdateDate;} public void setUpdateDate(LocalDateTime UpdateDate){this.UpdateDate=UpdateDate;}
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private Integer PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;
    public Integer getPermissionId(){return PermissionId;} public void setPermissionId(Integer PermissionId){this.PermissionId=PermissionId;}
    public String getEntityDefinitionCode(){return EntityDefinitionCode;} public void setEntityDefinitionCode(String EntityDefinitionCode){this.EntityDefinitionCode=EntityDefinitionCode;}
    public String getPermissionCode(){return PermissionCode;} public void setPermissionCode(String PermissionCode){this.PermissionCode=PermissionCode;}
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private Integer RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;
    public Integer getRoleId(){return RoleId;} public void setRoleId(Integer RoleId){this.RoleId=RoleId;}
    public String getTitle(){return Title;} public void setTitle(String Title){this.Title=Title;}
    public String getRoleCode(){return RoleCode;} public void setRoleCode(String RoleCode){this.RoleCode=RoleCode;}
    public String getUserAreaCode(){return UserAreaCode;} public void setUserAreaCode(String UserAreaCode){this.UserAreaCode=UserAreaCode;}
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private Integer RoleId;
    private Integer PermissionId;
    public Integer getRoleId(){return RoleId;} public void setRoleId(Integer RoleId){this.RoleId=RoleId;}
    public Integer getPermissionId(){return PermissionId;} public void setPermissionId(Integer PermissionId){this.PermissionId=PermissionId;}
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Tag {
    private Integer TagId;
    private String TagText;
    private LocalDateTime CreateDate;
    public Integer getTagId(){return TagId;} public void setTagId(Integer TagId){this.TagId=TagId;}
    public String getTagText(){return TagText;} public void setTagText(String TagText){this.TagText=TagText;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class User {
    private Integer UserId;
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
    private Boolean RequirePasswordChange;
    private Integer RoleId;
    private String UserAreaCode;
    private Boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    public Integer getUserId(){return UserId;} public void setUserId(Integer UserId){this.UserId=UserId;}
    public String getFirstName(){return FirstName;} public void setFirstName(String FirstName){this.FirstName=FirstName;}
    public String getLastName(){return LastName;} public void setLastName(String LastName){this.LastName=LastName;}
    public String getDisplayName(){return DisplayName;} public void setDisplayName(String DisplayName){this.DisplayName=DisplayName;}
    public String getEmail(){return Email;} public void setEmail(String Email){this.Email=Email;}
    public String getUniqueEmail(){return UniqueEmail;} public void setUniqueEmail(String UniqueEmail){this.UniqueEmail=UniqueEmail;}
    public String getUsername(){return Username;} public void setUsername(String Username){this.Username=Username;}
    public String getUniqueUsername(){return UniqueUsername;} public void setUniqueUsername(String UniqueUsername){this.UniqueUsername=UniqueUsername;}
    public Integer getEmailDomainId(){return EmailDomainId;} public void setEmailDomainId(Integer EmailDomainId){this.EmailDomainId=EmailDomainId;}
    public String getPassword(){return Password;} public void setPassword(String Password){this.Password=Password;}
    public Integer getPasswordHashVersion(){return PasswordHashVersion;} public void setPasswordHashVersion(Integer PasswordHashVersion){this.PasswordHashVersion=PasswordHashVersion;}
    public String getSecurityStamp(){return SecurityStamp;} public void setSecurityStamp(String SecurityStamp){this.SecurityStamp=SecurityStamp;}
    public LocalDateTime getDeletedDate(){return DeletedDate;} public void setDeletedDate(LocalDateTime DeletedDate){this.DeletedDate=DeletedDate;}
    public LocalDateTime getDeactivatedDate(){return DeactivatedDate;} public void setDeactivatedDate(LocalDateTime DeactivatedDate){this.DeactivatedDate=DeactivatedDate;}
    public LocalDateTime getLastPasswordChangeDate(){return LastPasswordChangeDate;} public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate){this.LastPasswordChangeDate=LastPasswordChangeDate;}
    public LocalDateTime getLastSignInDate(){return LastSignInDate;} public void setLastSignInDate(LocalDateTime LastSignInDate){this.LastSignInDate=LastSignInDate;}
    public LocalDateTime getPreviousSignInDate(){return PreviousSignInDate;} public void setPreviousSignInDate(LocalDateTime PreviousSignInDate){this.PreviousSignInDate=PreviousSignInDate;}
    public Boolean getRequirePasswordChange(){return RequirePasswordChange;} public void setRequirePasswordChange(Boolean RequirePasswordChange){this.RequirePasswordChange=RequirePasswordChange;}
    public Integer getRoleId(){return RoleId;} public void setRoleId(Integer RoleId){this.RoleId=RoleId;}
    public String getUserAreaCode(){return UserAreaCode;} public void setUserAreaCode(String UserAreaCode){this.UserAreaCode=UserAreaCode;}
    public Boolean getIsSystemAccount(){return IsSystemAccount;} public void setIsSystemAccount(Boolean IsSystemAccount){this.IsSystemAccount=IsSystemAccount;}
    public LocalDateTime getAccountVerifiedDate(){return AccountVerifiedDate;} public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate){this.AccountVerifiedDate=AccountVerifiedDate;}
    public LocalDateTime getCreateDate(){return CreateDate;} public void setCreateDate(LocalDateTime CreateDate){this.CreateDate=CreateDate;}
    public Integer getCreatorId(){return CreatorId;} public void setCreatorId(Integer CreatorId){this.CreatorId=CreatorId;}
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String UserAreaCode;
    private String Name;
    public String getUserAreaCode(){return UserAreaCode;} public void setUserAreaCode(String UserAreaCode){this.UserAreaCode=UserAreaCode;}
    public String getName(){return Name;} public void setName(String Name){this.Name=Name;}
}
```

FILE: AuthenticateUserCredentials_GetUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentials_GetUserMapper">
  <select id="GetUserAsync" resultType="Shop.User">
    SELECT TOP (1) u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
           u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
           u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
           u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
           u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
    FROM [{{schema}}].[User] u
    WHERE u.[UserAreaCode] = #{userAreaCode}
      AND u.[IsSystemAccount] = 0
      AND u.[DeletedDate] IS NULL
      AND u.[DeactivatedDate] IS NULL
      AND u.[UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentials_GetUserMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentials_GetUserMapper {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocales_GetAllLocalesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocales_GetAllLocalesMapper">
  <select id="GetAllLocales" resultType="Shop.Locale">
    SELECT l.[LocaleId], l.[ParentLocaleId], l.[IETFLanguageTag], l.[LocaleName], l.[IsActive]
    FROM [{{schema}}].[Locale] l
    WHERE l.[IsActive] = 1
    ORDER BY l.[LocaleName]
  </select>
</mapper>
```

FILE: GetAllActiveLocales_GetAllLocalesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocales_GetAllLocalesMapper {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummaries_QueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummaries_QueryMapper">
  <select id="Query" resultType="Shop.PageBlockType">
    SELECT t.[PageBlockTypeId], t.[Name], t.[Description], t.[FileName], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
    FROM [{{schema}}].[PageBlockType] t
    WHERE t.[IsArchived] = 0
    ORDER BY t.[Name]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummaries_QueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummaries_QueryMapper {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutes_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutes_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
           d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
    FROM [{{schema}}].[PageDirectory] d
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutes_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutes_ExecuteAsyncMapper {
    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummaries_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummaries_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT g.[GroupName] AS [Name], g.[PageGroupId] AS [PageGroupId],
           g.[ParentPageGroupId] AS [ParentGroupId]
    FROM [{{schema}}].[PageGroup] g
    ORDER BY g.[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummaries_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummaries_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummaries_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummaries_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT g.[PageGroupId] AS [PageGroupId], g.[GroupName] AS [GroupName],
           g.[ParentPageGroupId] AS [ParentGroupId], g.[CreateDate] AS [CreateDate],
           g.[CreatorId] AS [CreatorId],
           c.[UserId] AS [Creator_UserId], c.[FirstName] AS [Creator_FirstName],
           c.[LastName] AS [Creator_LastName], c.[DisplayName] AS [Creator_DisplayName],
           c.[Email] AS [Creator_Email], c.[UniqueEmail] AS [Creator_UniqueEmail],
           c.[Username] AS [Creator_Username], c.[UniqueUsername] AS [Creator_UniqueUsername],
           c.[EmailDomainId] AS [Creator_EmailDomainId], c.[Password] AS [Creator_Password],
           c.[PasswordHashVersion] AS [Creator_PasswordHashVersion], c.[SecurityStamp] AS [Creator_SecurityStamp],
           c.[DeletedDate] AS [Creator_DeletedDate], c.[DeactivatedDate] AS [Creator_DeactivatedDate],
           c.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate], c.[LastSignInDate] AS [Creator_LastSignInDate],
           c.[PreviousSignInDate] AS [Creator_PreviousSignInDate], c.[RequirePasswordChange] AS [Creator_RequirePasswordChange],
           c.[RoleId] AS [Creator_RoleId], c.[UserAreaCode] AS [Creator_UserAreaCode],
           c.[IsSystemAccount] AS [Creator_IsSystemAccount], c.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
           c.[CreateDate] AS [Creator_CreateDate], c.[CreatorId] AS [Creator_CreatorId],
           (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
    FROM [{{schema}}].[PageGroup] g
    INNER JOIN [{{schema}}].[User] c ON g.[CreatorId] = c.[UserId]
    ORDER BY g.[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupSummaries_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummaries_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummaries_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummaries_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
           t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[IsArchived] = 0
    ORDER BY t.[FileName]
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummaries_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummaries_ExecuteAsyncMapper {
    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageId_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
           p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
           p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
    FROM [{{schema}}].[Page] p
    WHERE p.[PageId] = #{PageId}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageId_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageId_ExecuteAsyncMapper {
    List<Page> ExecuteAsync(@Param("PageId") Integer PageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesMapper">
  <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
    FROM [{{schema}}].[PageDirectoryClosure] c
    WHERE c.[DescendantPageDirectoryId] = #{PageDirectoryId}
      AND EXISTS (
        SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
        WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
      )
    ORDER BY c.[Distance] DESC
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageId_MapInheritedRulesMapper {
    List<PageDirectoryClosure> MapInheritedRules(@Param("PageDirectoryId") Integer PageDirectoryId);
}
```

FILE: GetPageDetailsById_GetPageVersionByIdMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsById_GetPageVersionByIdMapper">
  <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title],
           v.[MetaDescription], v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle],
           v.[OpenGraphDescription], v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON v.[PageTemplateId] = t.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{id}
    ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
             CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
             v.[CreateDate] DESC
  </select>
</mapper>
```

FILE: GetPageDetailsById_GetPageVersionByIdMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsById_GetPageVersionByIdMapper {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") Integer id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
           d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
    FROM [{{schema}}].[PageDirectory] d
    WHERE d.[PageDirectoryId] = #{PageDirectoryId}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsyncMapper {
    List<PageDirectory> ExecuteAsync(@Param("PageDirectoryId") Integer PageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesMapper">
  <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.[AncestorPageDirectoryId], c.[DescendantPageDirectoryId], c.[Distance]
    FROM [{{schema}}].[PageDirectoryClosure] c
    WHERE c.[DescendantPageDirectoryId] = #{PageDirectoryId}
      AND c.[AncestorPageDirectoryId] != c.[DescendantPageDirectoryId]
      AND EXISTS (
        SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
        WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId]
      )
    ORDER BY c.[Distance] DESC
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRulesMapper {
    List<PageDirectoryClosure> MapInheritedRules(@Param("PageDirectoryId") Integer PageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRange_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT d.[PageDirectoryId] AS [RootEntityId],
           COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle],
           #{EntityDefinitionName} AS [EntityDefinitionName],
           #{EntityDefinitionCode} AS [EntityDefinitionCode]
    FROM [{{schema}}].[PageDirectory] d
    WHERE
    <choose>
      <when test="PageDirectoryIds != null and PageDirectoryIds.size() > 0">
        d.[PageDirectoryId] IN
        <foreach collection="PageDirectoryIds" item="id" open="(" separator="," close=")">#{id}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRange_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync(@Param("PageDirectoryIds") List<Integer> PageDirectoryIds, @Param("EntityDefinitionName") String EntityDefinitionName, @Param("EntityDefinitionCode") String EntityDefinitionCode);
}
```

FILE: GetPageDirectoryTree_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTree_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT d.[PageDirectoryId] AS [PageDirectoryId], d.[ParentPageDirectoryId] AS [ParentPageDirectoryId],
           d.[Name] AS [Name], d.[UrlPath] AS [UrlPath],
           d.[AccessRuleViolationActionId] AS [AccessRuleViolationActionId],
           d.[UserAreaCodeForSignInRedirect] AS [UserAreaCodeForSignInRedirect],
           d.[CreateDate] AS [CreateDate], d.[CreatorId] AS [CreatorId],
           c.[UserId] AS [Creator_UserId], c.[FirstName] AS [Creator_FirstName],
           c.[LastName] AS [Creator_LastName], c.[DisplayName] AS [Creator_DisplayName],
           c.[Email] AS [Creator_Email], c.[UniqueEmail] AS [Creator_UniqueEmail],
           c.[Username] AS [Creator_Username], c.[UniqueUsername] AS [Creator_UniqueUsername],
           c.[EmailDomainId] AS [Creator_EmailDomainId], c.[Password] AS [Creator_Password],
           c.[PasswordHashVersion] AS [Creator_PasswordHashVersion], c.[SecurityStamp] AS [Creator_SecurityStamp],
           c.[DeletedDate] AS [Creator_DeletedDate], c.[DeactivatedDate] AS [Creator_DeactivatedDate],
           c.[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate], c.[LastSignInDate] AS [Creator_LastSignInDate],
           c.[PreviousSignInDate] AS [Creator_PreviousSignInDate], c.[RequirePasswordChange] AS [Creator_RequirePasswordChange],
           c.[RoleId] AS [Creator_RoleId], c.[UserAreaCode] AS [Creator_UserAreaCode],
           c.[IsSystemAccount] AS [Creator_IsSystemAccount], c.[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
           c.[CreateDate] AS [Creator_CreateDate], c.[CreatorId] AS [Creator_CreatorId],
           (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
    FROM [{{schema}}].[PageDirectory] d
    INNER JOIN [{{schema}}].[User] c ON d.[CreatorId] = c.[UserId]
  </select>
</mapper>
```

FILE: GetPageDirectoryTree_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTree_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync();
}
```

FILE: GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksMapper">
  <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
           b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksMapper {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderDetailsById_QueryPageMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsById_QueryPageMapper">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title],
           v.[MetaDescription], v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle],
           v.[OpenGraphDescription], v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON v.[PageTemplateId] = t.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{PageId}
      AND v.[PageVersionId] = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsById_QueryPageMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsById_QueryPageMapper {
    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId, @Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderDetailsById_GetPageBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsById_GetPageBlocksMapper">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
           b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsById_GetPageBlocksMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsById_GetPageBlocksMapper {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocksMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRange_GetPageBlocksMapper">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.[PageVersionBlockId], b.[PageVersionId], b.[PageTemplateRegionId], b.[PageBlockTypeId],
           b.[SerializedData], b.[Ordering], b.[PageBlockTypeTemplateId], b.[CreateDate], b.[CreatorId], b.[UpdateDate]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON b.[PageBlockTypeId] = t.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND
    <choose>
      <when test="versionIds != null and versionIds.size() > 0">
        b.[PageVersionId] IN
        <foreach collection="versionIds" item="id" open="(" separator="," close=")">#{id}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocksMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRange_GetPageBlocksMapper {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderSummaryById_QueryPageMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryById_QueryPageMapper">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title],
           v.[MetaDescription], v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle],
           v.[OpenGraphDescription], v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON v.[PageTemplateId] = t.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{PageId}
      AND v.[PageVersionId] = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderSummaryById_QueryPageMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryById_QueryPageMapper {
    List<PageVersion> QueryPageAsync(@Param("PageId") Integer PageId, @Param("PageVersionId") Integer PageVersionId);
}
```

FILE: GetPageRouteLookup_GetPagesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetPagesMapper">
  <select id="GetPagesAsync" resultType="Shop.Page">
    SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
           p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
           p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
    FROM [{{schema}}].[Page] p
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetPagesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookup_GetPagesMapper {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageRouteLookup_GetPageVersionsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetPageVersionsMapper">
  <select id="GetPageVersionsAsync" resultType="map">
    SELECT v.[PageId] AS [PageId], v.[PageVersionId] AS [PageVersionId], v.[Title] AS [Title],
           v.[WorkFlowStatusId] AS [WorkFlowStatusId], v.[CreateDate] AS [CreateDate],
           v.[ExcludeFromSitemap] AS [ExcludeFromSitemap], v.[PageTemplateId] AS [PageTemplateId]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON v.[PageTemplateId] = t.[PageTemplateId]
    WHERE t.[IsArchived] = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetPageVersionsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookup_GetPageVersionsMapper {
    List<Map<String,Object>> GetPageVersionsAsync();
}
```

FILE: GetPageRouteLookup_GetPageTemplatesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetPageTemplatesMapper">
  <select id="GetPageTemplatesAsync" resultType="map">
    SELECT t.[PageTemplateId] AS [PageTemplateId],
           CAST(CASE WHEN EXISTS (
             SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
             WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 0
           ) THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
           CAST(CASE WHEN EXISTS (
             SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
             WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 1
           ) THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[IsArchived] = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetPageTemplatesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookup_GetPageTemplatesMapper {
    List<Map<String,Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookup_GetAccessRulesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetAccessRulesMapper">
  <select id="GetAccessRulesAsync" resultType="Shop.PageAccessRule">
    SELECT r.[PageAccessRuleId], r.[PageId], r.[UserAreaCode], r.[RoleId], r.[CreateDate], r.[CreatorId]
    FROM [{{schema}}].[PageAccessRule] r
    ORDER BY r.[UserAreaCode], r.[RoleId]
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetAccessRulesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookup_GetAccessRulesMapper {
    List<PageAccessRule> GetAccessRulesAsync();
}
```

FILE: GetPageSummariesByIdRange_QueryPagesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRange_QueryPagesMapper">
  <select id="QueryPages" resultType="Shop.Page">
    SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
           p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
           p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
    FROM [{{schema}}].[PagePublishStatusQuery] q
    INNER JOIN [{{schema}}].[Page] p ON q.[PageId] = p.[PageId]
    INNER JOIN [{{schema}}].[PageVersion] v ON q.[PageVersionId] = v.[PageVersionId]
    INNER JOIN [{{schema}}].[PageTemplate] t ON v.[PageTemplateId] = t.[PageTemplateId]
    WHERE q.[PublishStatusQueryId] = 1
      AND t.[IsArchived] = 0
      AND
    <choose>
      <when test="PageIds != null and PageIds.size() > 0">
        q.[PageId] IN
        <foreach collection="PageIds" item="id" open="(" separator="," close=")">#{id}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRange_QueryPagesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRange_QueryPagesMapper {
    List<Page> QueryPages(@Param("PageIds") List<Integer> PageIds);
}
```

FILE: GetPageTemplateDetailsById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT t.[PageTemplateId], t.[PageTypeId], t.[FileName], t.[FullPath], t.[Name], t.[Description],
           t.[CustomEntityDefinitionCode], t.[CustomEntityModelType], t.[IsArchived], t.[CreateDate], t.[UpdateDate]
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[PageTemplateId] = #{PageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsById_ExecuteAsyncMapper {
    List<PageTemplate> ExecuteAsync(@Param("PageTemplateId") Integer PageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRange_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT b.[PageVersionBlockId] AS [ChildEntityId],
           v.[PageId] AS [RootEntityId],
           v.[Title] AS [RootEntityTitle],
           #{EntityDefinitionCode} AS [EntityDefinitionCode],
           #{EntityDefinitionName} AS [EntityDefinitionName],
           CAST(CASE WHEN NOT EXISTS (
             SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
             WHERE q.[PageVersionId] = v.[PageVersionId]
           ) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] bt ON b.[PageBlockTypeId] = bt.[PageBlockTypeId]
    INNER JOIN [{{schema}}].[PageVersion] v ON b.[PageVersionId] = v.[PageVersionId]
    WHERE bt.[IsArchived] = 0
      AND
    <choose>
      <when test="PageVersionBlockIds != null and PageVersionBlockIds.size() > 0">
        b.[PageVersionBlockId] IN
        <foreach collection="PageVersionBlockIds" item="id" open="(" separator="," close=")">#{id}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRange_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync(@Param("PageVersionBlockIds") List<Integer> PageVersionBlockIds, @Param("EntityDefinitionName") String EntityDefinitionName, @Param("EntityDefinitionCode") String EntityDefinitionCode);
}
```

FILE: GetPageVersionBlockRenderDetailsById_QueryBlockMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsById_QueryBlockMapper">
  <select id="QueryBlock" resultType="map">
    SELECT b.*, bt.[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] bt ON b.[PageBlockTypeId] = bt.[PageBlockTypeId]
    WHERE bt.[IsArchived] = 0
      AND b.[PageVersionBlockId] = #{pageVersionBlockId}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsById_QueryBlockMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsById_QueryBlockMapper {
    List<Map<String,Object>> QueryBlock(@Param("pageVersionBlockId") Integer pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsMapper">
  <select id="GetOrderedBlockIds" resultType="map">
    SELECT b.[PageVersionBlockId] AS [PageVersionBlockId]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] bt ON b.[PageBlockTypeId] = bt.[PageBlockTypeId]
    WHERE bt.[IsArchived] = 0
      AND b.[PageVersionId] = #{PageVersionId}
      AND b.[PageTemplateRegionId] = #{PageTemplateRegionId}
    ORDER BY b.[Ordering]
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsById_GetOrderedBlockIdsMapper {
    List<Map<String,Object>> GetOrderedBlockIds(@Param("PageVersionId") Integer PageVersionId, @Param("PageTemplateRegionId") Integer PageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRange_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT v.[PageVersionId] AS [ChildEntityId],
           v.[PageId] AS [RootEntityId],
           v.[Title] AS [RootEntityTitle],
           #{EntityDefinitionCode} AS [EntityDefinitionCode],
           #{EntityDefinitionName} AS [EntityDefinitionName],
           CAST(CASE WHEN NOT EXISTS (
             SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
             WHERE q.[PageVersionId] = v.[PageVersionId]
           ) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersion] v
    WHERE
    <choose>
      <when test="PageVersionIds != null and PageVersionIds.size() > 0">
        v.[PageVersionId] IN
        <foreach collection="PageVersionIds" item="id" open="(" separator="," close=")">#{id}</foreach>
      </when>
      <otherwise>1 = 0</otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRange_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRange_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync(@Param("PageVersionIds") List<Integer> PageVersionIds, @Param("EntityDefinitionName") String EntityDefinitionName, @Param("EntityDefinitionCode") String EntityDefinitionCode);
}
```

FILE: GetPageVersionSummariesByPageId_QueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageId_QueryMapper">
  <select id="Query" resultType="Shop.PageVersion">
    SELECT v.[PageVersionId], v.[PageId], v.[PageTemplateId], v.[DisplayVersion], v.[Title],
           v.[MetaDescription], v.[WorkFlowStatusId], v.[ExcludeFromSitemap], v.[OpenGraphTitle],
           v.[OpenGraphDescription], v.[OpenGraphImageId], v.[CreateDate], v.[CreatorId]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON v.[PageTemplateId] = t.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{id}
    ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, v.[CreateDate] DESC
  </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageId_QueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageId_QueryMapper {
    List<PageVersion> Query(@Param("id") Integer id);
}
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCode_GetRoleCodesMapper">
  <select id="GetRoleCodesAsync" resultType="map">
    SELECT r.[RoleCode] AS [RoleCode], r.[RoleId] AS [RoleId]
    FROM [{{schema}}].[Role] r
    WHERE r.[RoleCode] IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodesMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCode_GetRoleCodesMapper {
    List<Map<String,Object>> GetRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT u.[Email] AS [Email], u.[FirstName] AS [FirstName], u.[LastName] AS [LastName]
    FROM [{{schema}}].[User] u
    WHERE u.[IsSystemAccount] = 0
      AND u.[DeletedDate] IS NULL
      AND u.[DeactivatedDate] IS NULL
      AND u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandById_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync(@Param("userId") Integer userId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
           p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
           p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
    FROM [{{schema}}].[Page] p
    WHERE p.[PageId] = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandById_ExecuteAsyncMapper {
    List<Page> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT p.[PageId], p.[PageDirectoryId], p.[LocaleId], p.[UrlPath], p.[PageTypeId],
           p.[CustomEntityDefinitionCode], p.[PublishStatusCode], p.[PublishDate], p.[LastPublishDate],
           p.[AccessRuleViolationActionId], p.[UserAreaCodeForSignInRedirect], p.[CreateDate], p.[CreatorId]
    FROM [{{schema}}].[Page] p
    WHERE p.[PageId] = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandById_ExecuteAsyncMapper {
    List<Page> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
           d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
    FROM [{{schema}}].[PageDirectory] d
    WHERE d.[PageDirectoryId] = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsyncMapper {
    List<PageDirectory> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageDirectoryCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.[PageDirectoryId], d.[ParentPageDirectoryId], d.[Name], d.[UrlPath],
           d.[AccessRuleViolationActionId], d.[UserAreaCodeForSignInRedirect], d.[CreateDate], d.[CreatorId]
    FROM [{{schema}}].[PageDirectory] d
    WHERE d.[PageDirectoryId] = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandById_ExecuteAsyncMapper {
    List<PageDirectory> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageDraftVersionCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT v.[MetaDescription] AS [MetaDescription],
           v.[OpenGraphDescription] AS [OpenGraphDescription],
           v.[OpenGraphImageId] AS [OpenGraphImageId],
           v.[OpenGraphTitle] AS [OpenGraphTitle],
           v.[PageId] AS [PageId],
           CAST(CASE WHEN v.[ExcludeFromSitemap] = 0 THEN 1 ELSE 0 END AS bit) AS [ShowInSiteMap],
           v.[Title] AS [Title]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON v.[PageTemplateId] = t.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{Id}
      AND v.[WorkFlowStatusId] = 1
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandById_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdatePageVersionBlockCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="map">
    SELECT b.*, bt.[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] bt ON b.[PageBlockTypeId] = bt.[PageBlockTypeId]
    WHERE b.[PageVersionBlockId] = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandById_ExecuteAsyncMapper {
    List<Map<String,Object>> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUpdateUserCommandById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
           u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
           u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
           u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
           u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
    FROM [{{schema}}].[User] u
    WHERE u.[DeletedDate] IS NULL
      AND u.[IsSystemAccount] = 0
      AND u.[UserId] = #{Id}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandById_ExecuteAsyncMapper {
    List<User> ExecuteAsync(@Param("Id") Integer Id);
}
```

FILE: GetUserDetailsById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
           u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
           u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
           u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
           u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{UserId}
  </select>
</mapper>
```

FILE: GetUserDetailsById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsById_ExecuteAsyncMapper {
    List<User> ExecuteAsync(@Param("UserId") Integer UserId);
}
```

FILE: GetUserMicroSummaryByEmail_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmail_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
           u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
           u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
           u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
           u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
    FROM [{{schema}}].[User] u
    WHERE u.[UserAreaCode] = #{UserAreaCode}
      AND u.[Email] = #{Email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmail_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmail_ExecuteAsyncMapper {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("Email") String Email);
}
```

FILE: GetUserMicroSummaryById_QueryMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryById_QueryMapper">
  <select id="Query" resultType="Shop.User">
    SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
           u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
           u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
           u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
           u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{UserId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryById_QueryMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryById_QueryMapper {
    List<User> Query(@Param("UserId") Integer UserId);
}
```

FILE: GetUserMicroSummaryByUsername_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsername_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
           u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
           u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
           u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
           u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
    FROM [{{schema}}].[User] u
    WHERE u.[UserAreaCode] = #{UserAreaCode}
      AND u.[UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsername_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsername_ExecuteAsyncMapper {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryById_ExecuteAsyncMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryById_ExecuteAsyncMapper">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.[UserId], u.[FirstName], u.[LastName], u.[DisplayName], u.[Email], u.[UniqueEmail],
           u.[Username], u.[UniqueUsername], u.[EmailDomainId], u.[Password], u.[PasswordHashVersion],
           u.[SecurityStamp], u.[DeletedDate], u.[DeactivatedDate], u.[LastPasswordChangeDate],
           u.[LastSignInDate], u.[PreviousSignInDate], u.[RequirePasswordChange], u.[RoleId],
           u.[UserAreaCode], u.[IsSystemAccount], u.[AccountVerifiedDate], u.[CreateDate], u.[CreatorId]
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{UserId}
  </select>
</mapper>
```

FILE: GetUserSummaryById_ExecuteAsyncMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryById_ExecuteAsyncMapper {
    List<User> ExecuteAsync(@Param("UserId") Integer UserId);
}
```

FILE: ValidateUserAccountVerificationByEmail_RunAdditionalValidationMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmail_RunAdditionalValidationMapper">
  <select id="RunAdditionalValidationAsync" resultType="map">
    SELECT u.[Email] AS [Email]
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmail_RunAdditionalValidationMapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmail_RunAdditionalValidationMapper {
    List<Map<String,Object>> RunAdditionalValidationAsync(@Param("userId") Integer userId);
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All Java types use package Shop, as required by the answer format; schema placeholders are written literally as {{schema}}.",
    "Only scalar table columns are represented by the JavaEntity classes; navigation properties, collections, helper methods and EF Core configuration classes do not map to columns and were not added to the entities.",
    "Only executable, uncommented DbContext queries were translated. Commented-out query chains, undefined branches/variables, and client-side query composition were ignored.",
    "One mapper document and interface were generated for each distinct executable database query; mapper names were derived from the handler and source method name, and method names preserve the source method names where present.",
    "Where an EF projection returned an anonymous or nested object, resultType=\"map\" and flat column aliases were used.",
    "Captured entity-definition constants used in projections (EntityDefinitionCode and EntityDefinitionName) were exposed as mapper parameters so their runtime values are preserved.",
    "WorkFlowStatus.Draft was assumed to be 1 and WorkFlowStatus.Published to be 2, and PublishStatusQuery.Latest was assumed to be 1, because the enum definitions were not included in the input.",
    "Pagination applied by ToPagedResultAsync was not translated because the paging parameters and implementation were not included in the input; the ordered matching query was returned.",
    "EF Include/ThenInclude collection loading was not represented because each mapper document can contain only one select and resultType rather than a nested result map; base-row filtering and columns are preserved.",
    "FirstOrDefault queries use TOP (1) to preserve EF's single-row result; SingleOrDefault queries rely on the uniqueness implied by the source query."
  ]
}
```