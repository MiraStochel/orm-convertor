FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {
    private int emailDomainId;
    private String name;
    private byte[] nameHash;
    private LocalDateTime createDate;

    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAsset {
    private int imageAssetId;
    private String fileName;
    private String fileNameOnDisk;
    private String fileExtension;
    private String verificationToken;
    private int widthInPixels;
    private int heightInPixels;
    private Integer defaultAnchorLocation;
    private String title;
    private long fileSizeInBytes;
    private LocalDateTime fileUpdateDate;
    private LocalDateTime createDate;
    private int creatorId;
    private LocalDateTime updateDate;
    private int updaterId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroup {
    private int imageAssetGroupId;
    private String groupName;
    private Integer parentImageAssetGroupId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int imageAssetId;
    private int imageAssetGroupId;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int imageAssetId;
    private int tagId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private int localeId;
    private Integer parentLocaleId;
    private String ietfLanguageTag;
    private String localeName;
    private boolean isActive;

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public String getIETFLanguageTag() { return ietfLanguageTag; }
    public void setIETFLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Page {
    private int pageId;
    private int pageDirectoryId;
    private Integer localeId;
    private String urlPath;
    private int pageTypeId;
    private String customEntityDefinitionCode;
    private String publishStatusCode;
    private LocalDateTime publishDate;
    private LocalDateTime lastPublishDate;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int pageAccessRuleId;
    private int pageId;
    private String userAreaCode;
    private Integer roleId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {
    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int pageBlockTypeTemplateId;
    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private LocalDateTime createDate;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectory {
    private int pageDirectoryId;
    private Integer parentPageDirectoryId;
    private String name;
    private String urlPath;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int pageDirectoryAccessRuleId;
    private int pageDirectoryId;
    private String userAreaCode;
    private Integer roleId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int pageDirectoryLocaleId;
    private int pageDirectoryId;
    private int localeId;
    private String urlPath;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private int pageDirectoryId;
    private int depth;
    private String fullUrlPath;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroup {
    private int pageGroupId;
    private String groupName;
    private Integer parentGroupId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int pageId;
    private int pageGroupId;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private int pageId;
    private int tagId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {
    private int pageTemplateId;
    private int pageTypeId;
    private String fileName;
    private String fullPath;
    private String name;
    private String description;
    private String customEntityDefinitionCode;
    private String customEntityModelType;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getCustomEntityModelType() { return customEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {
    private int pageTemplateRegionId;
    private int pageTemplateId;
    private String name;
    private boolean isCustomEntityRegion;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersion {
    private int pageVersionId;
    private int pageId;
    private int pageTemplateId;
    private int displayVersion;
    private String title;
    private String metaDescription;
    private int workFlowStatusId;
    private boolean excludeFromSitemap;
    private String openGraphTitle;
    private String openGraphDescription;
    private Integer openGraphImageId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public boolean getExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int pageVersionBlockId;
    private int pageVersionId;
    private int pageTemplateRegionId;
    private int pageBlockTypeId;
    private String serializedData;
    private int ordering;
    private Integer pageBlockTypeTemplateId;
    private LocalDateTime createDate;
    private int creatorId;
    private LocalDateTime updateDate;

    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private int pageId;
    private short publishStatusQueryId;
    private int pageVersionId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private int permissionId;
    private String entityDefinitionCode;
    private String permissionCode;

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private int roleId;
    private String title;
    private String roleCode;
    private String userAreaCode;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private int roleId;
    private int permissionId;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Tag {
    private int tagId;
    private String tagText;
    private LocalDateTime createDate;

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class User {
    private int userId;
    private String firstName;
    private String lastName;
    private String displayName;
    private String email;
    private String uniqueEmail;
    private String username;
    private String uniqueUsername;
    private Integer emailDomainId;
    private String password;
    private Integer passwordHashVersion;
    private String securityStamp;
    private LocalDateTime deletedDate;
    private LocalDateTime deactivatedDate;
    private LocalDateTime lastPasswordChangeDate;
    private LocalDateTime lastSignInDate;
    private LocalDateTime previousSignInDate;
    private boolean requirePasswordChange;
    private int roleId;
    private String userAreaCode;
    private boolean isSystemAccount;
    private LocalDateTime accountVerifiedDate;
    private LocalDateTime createDate;
    private Integer creatorId;

    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    public String getDisplayName() { return displayName; }
    public void setDisplayName(String displayName) { this.displayName = displayName; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public String getUniqueEmail() { return uniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    public LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    public boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String userAreaCode;
    private String name;

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQueryHandler">
  <select id="GetUserAsync" resultType="Shop.User">
    SELECT TOP (1) * FROM [{{schema}}].[User]
    WHERE UserAreaCode = #{userAreaCode}
      AND IsSystemAccount != 1
      AND DeletedDate IS NULL
      AND DeactivatedDate IS NULL
      AND UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandler {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQueryHandler">
  <select id="GetAllLocales" resultType="Shop.Locale">
    SELECT * FROM [{{schema}}].[Locale]
    WHERE IsActive = 1
    ORDER BY LocaleName
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQueryHandler {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQueryHandler">
  <select id="Query" resultType="Shop.PageBlockType">
    SELECT * FROM [{{schema}}].[PageBlockType]
    WHERE IsArchived = 0
    ORDER BY [Name]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandler {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryHandler {
    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT GroupName AS Name, PageGroupId, ParentPageGroupId AS ParentGroupId
    FROM [{{schema}}].[PageGroup]
    ORDER BY GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryHandler {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId, g.CreateDate, g.CreatorId,
      (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
    FROM [{{schema}}].[PageGroup] g
    ORDER BY g.GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryHandler {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT * FROM [{{schema}}].[PageTemplate]
    WHERE IsArchived = 0
    ORDER BY FileName
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandler {
    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
    WHERE PageId = #{PageId}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler {
    List<Page> ExecuteAsync(@Param("PageId") int PageId);
}
```

FILE: GetPageDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdQueryHandler">
  <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{id}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
      CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
      v.CreateDate DESC
  </select>
</mapper>
```

FILE: GetPageDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryHandler {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
    WHERE PageDirectoryId = #{PageDirectoryId}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler {
    List<PageDirectory> ExecuteAsync(@Param("PageDirectoryId") int PageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
    FROM [{{schema}}].[PageDirectory] d
    WHERE 1 = 1
    <if test="PageDirectoryIds.size() == 0">AND 1 = 0</if>
    <if test="PageDirectoryIds.size() != 0">AND d.PageDirectoryId IN
      <foreach collection="PageDirectoryIds" item="pid" open="(" separator="," close=")">#{pid}</foreach>
    </if>
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("PageDirectoryIds") List<Integer> PageDirectoryIds);
}
```

FILE: GetPageDirectoryTreeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT d.*,
      (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
    FROM [{{schema}}].[PageDirectory] d
  </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryHandler {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQueryHandler">
  <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionId = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandler {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryHandler">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{PageId}
      AND v.PageVersionId = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler {
    List<PageVersion> QueryPageAsync(@Param("PageId") int PageId, @Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQueryHandler">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
    <if test="versionIds.size() == 0">AND 1 = 0</if>
    <if test="versionIds.size() != 0">AND b.PageVersionId IN
      <foreach collection="versionIds" item="vid" open="(" separator="," close=")">#{vid}</foreach>
    </if>
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryHandler {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdQueryHandler">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{PageId}
      AND v.PageVersionId = #{PageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryHandler {
    List<PageVersion> QueryPageAsync(@Param("PageId") int PageId, @Param("PageVersionId") int PageVersionId);
}
```

FILE: GetPageRouteLookupQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler">
  <select id="GetPagesAsync" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryHandler {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQueryHandler">
  <select id="QueryPages" resultType="Shop.Page">
    SELECT p.* FROM [{{schema}}].[PagePublishStatusQuery] q
    INNER JOIN [{{schema}}].[Page] p ON p.PageId = q.PageId
    INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE q.PublishStatusQueryId = 1
      AND t.IsArchived = 0
    <if test="PageIds.size() == 0">AND 1 = 0</if>
    <if test="PageIds.size() != 0">AND q.PageId IN
      <foreach collection="PageIds" item="pid" open="(" separator="," close=")">#{pid}</foreach>
    </if>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryHandler {
    List<Page> QueryPages(@Param("PageIds") List<Integer> PageIds);
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT * FROM [{{schema}}].[PageTemplate]
    WHERE PageTemplateId = #{PageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryHandler {
    List<PageTemplate> ExecuteAsync(@Param("PageTemplateId") int PageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT m.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId)
        THEN 1 ELSE 0 END AS IsPreviousVersion
    FROM [{{schema}}].[PageVersionBlock] m
    INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = m.PageVersionId
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = m.PageBlockTypeId
    WHERE t.IsArchived = 0
    <if test="PageVersionBlockIds.size() == 0">AND 1 = 0</if>
    <if test="PageVersionBlockIds.size() != 0">AND m.PageVersionBlockId IN
      <foreach collection="PageVersionBlockIds" item="bid" open="(" separator="," close=")">#{bid}</foreach>
    </if>
  </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("PageVersionBlockIds") List<Integer> PageVersionBlockIds);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryHandler">
  <select id="QueryBlock" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND b.PageVersionBlockId = #{PageVersionBlockId}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler {
    List<Map<String, Object>> QueryBlock(@Param("PageVersionBlockId") int PageVersionBlockId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId)
        THEN 1 ELSE 0 END AS IsPreviousVersion
    FROM [{{schema}}].[PageVersion] v
    WHERE 1 = 1
    <if test="PageVersionIds.size() == 0">AND 1 = 0</if>
    <if test="PageVersionIds.size() != 0">AND v.PageVersionId IN
      <foreach collection="PageVersionIds" item="vid" open="(" separator="," close=")">#{vid}</foreach>
    </if>
  </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("PageVersionIds") List<Integer> PageVersionIds);
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageIdQueryHandler">
  <select id="Query" resultType="Shop.PageVersion">
    SELECT v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{id}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
      v.CreateDate DESC
  </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQueryHandler {
    List<PageVersion> Query(@Param("id") int id);
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQueryHandler">
  <select id="GetRoleCodesAsync" resultType="map">
    SELECT r.RoleCode, r.RoleId
    FROM [{{schema}}].[Role] r
    WHERE r.RoleCode IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCodeQueryHandler {
    List<Map<String, Object>> GetRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT u.Email, u.FirstName, u.LastName
    FROM [{{schema}}].[User] u
    WHERE u.IsSystemAccount != 1
      AND u.DeletedDate IS NULL
      AND u.DeactivatedDate IS NULL
      AND u.UserId = #{UserId}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("UserId") int UserId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
    WHERE PageId = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdQueryHandler {
    List<Page> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT * FROM [{{schema}}].[Page]
    WHERE PageId = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQueryHandler {
    List<Page> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
    WHERE PageDirectoryId = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler {
    List<PageDirectory> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT * FROM [{{schema}}].[PageDirectory]
    WHERE PageDirectoryId = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQueryHandler {
    List<PageDirectory> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.PageVersion">
    SELECT v.* FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
      AND v.PageId = #{Id}
      AND v.WorkFlowStatusId = 1
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQueryHandler {
    List<PageVersion> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE b.PageVersionBlockId = #{Id}
  </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE DeletedDate IS NULL
      AND IsSystemAccount != 1
      AND UserId = #{Id}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryHandler {
    List<User> ExecuteAsync(@Param("Id") int Id);
}
```

FILE: GetUserDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserId = #{UserId}
  </select>
</mapper>
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryHandler {
    List<User> ExecuteAsync(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserAreaCode = #{UserAreaCode}
      AND Email = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryHandler {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQueryHandler">
  <select id="Query" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserId = #{UserId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryHandler {
    List<User> Query(@Param("UserId") int UserId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserAreaCode = #{UserAreaCode}
      AND UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryHandler {
    List<User> ExecuteAsync(@Param("UserAreaCode") String UserAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQueryHandler">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT * FROM [{{schema}}].[User]
    WHERE UserId = #{UserId}
  </select>
</mapper>
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryHandler {
    List<User> ExecuteAsync(@Param("UserId") int UserId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailQueryHandler">
  <select id="ExecuteAsync" resultType="map">
    SELECT Email FROM [{{schema}}].[User]
    WHERE UserId = #{userId}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryHandler {
    List<Map<String, Object>> ExecuteAsync(@Param("userId") int userId);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Domain classes carry only scalar columns as properties. Navigation properties, collections, Include-only relations and the behaviour methods (IsEnabled, CanSignIn, IsAnonymousRole, IsSuperAdminRole, GetUniqueCode, GetRequiredUniqueCode, IsCustomEntityTemplate, GetId, GetVersionBlockId) are not translated; the methods depend on types outside the input.",
    "Boolean properties use getIsX/setIsX names so that MyBatis maps the IsX columns; MyBatis matches property and column names case-insensitively, so IETFLanguageTag maps to the getter getIETFLanguageTag.",
    "Mapping of types: int to int or Integer when nullable, bit to boolean, datetime2 to LocalDateTime, char/varchar/nvarchar to String, binary(32) to byte[], bigint to long, smallint to short.",
    "Column aliases are used where the C# property name differs from the column: ParentPageGroupId to ParentGroupId, ImageCropAnchorLocationId to DefaultAnchorLocation (ImageAsset has no query here, the alias is a mapping rule only).",
    "One mapper per handler file. Each mapper holds the primary database statement of that handler, the one that returns the main rows. Secondary statements are not translated: inherited access rules of GetPageAccessRuleSetDetailsByPageId and GetPageDirectoryAccessDetailsByPageDirectoryId, the commented-out region, page and route queries, the page-route, page-template and access-rule lookups of GetPageRouteLookup, the ordered block id list of GetPageVersionBlockRenderDetailsById, the tags of GetUpdatePageCommandByIdQueryHandler and the access-rule rows of the two access-rule command handlers.",
    "Include calls that load collections or navigations are dropped, because resultType is the entity class and its rows are unchanged by the Include.",
    "Projections returned by resultType map keep the column aliases as keys. Creator columns of GetAllPageGroupSummaries and GetPageDirectoryTree are not joined; the creator is a required foreign key, so the row set is unchanged, but the creator fields are not returned.",
    "GetPageVersionSummariesByPageId: the paging extension ToPagedResultAsync is not in the input, so the mapper returns all rows in the source order and the paging is not applied.",
    "Entity definition name and code (IEntityDefinitionRepository) are not in the input; the micro summaries return only ids and titles.",
    "WorkFlowStatus.Draft is assumed to be 1 and WorkFlowStatus.Published 2; PublishStatusQuery.Latest is assumed to be 1. The enum values are not in the input and are hard-coded in the SQL.",
    "FirstOrDefaultAsync is translated as SELECT TOP (1); SingleOrDefaultAsync is translated without TOP and its at-most-one-row behaviour is assumed from the key. All queries return lists.",
    "The EF predicate !x.IsSystemAccount on a nullable bit column is translated as IsSystemAccount != 1, which excludes NULL rows as EF does. Empty collection parameters are translated as AND 1 = 0, as EF does.",
    "Parameter names are the identifiers the input uses at the point of use (query.PageId becomes PageId, local variables keep their names, Id comes from GetPatchableCommandByIdQuery). Collection parameters are List<Integer>.",
    "userId in GetUpdateCurrentUserCommandByIdQueryHandler comes from executionContext.UserContext.UserId and is passed as the parameter UserId; the email in GetUserMicroSummaryByEmailQueryHandler is the normalized value computed by the formatter and is passed as email; the uniqueUsername values are computed by the formatter and passed in as parameters.",
    "The DateTime values are returned as stored. The IsUtc mapping and any other value conversion of the Cofoundry configuration are not applied in the SQL or in the domain classes.",
    "CofoundryDbContext and the *Map.cs configuration files have no file of their own, because the role set has no role for them. Their information is carried by the table and column names in the SQL, the entity classes and the aliases; string lengths, IsCharType, IsNVarCharMaxType, HasTrigger and ValueGeneratedNever are not enforced by MyBatis.",
    "Mapper namespace and interface name equal the handler file name without .cs; the statement id and interface method name are the private helper name of the handler where one exists (for example GetAllLocales, Query, QueryPages), otherwise ExecuteAsync. Helper names are kept from the input.",
    "Cache wrappers (_cache, _pageCache, _pageBlockTypeCache, _roleCache), the mapping services and the permission and command parts of the handlers are not translated; they belong to the caller.",
    "Source code that does not compile or is commented out is not translated: GetPageRegionDetails GetRegions (undefined dbRegions), GetPageRenderDetailsById else branch (undefined queryResult), GetPageRenderDetailsByIdRange GetPages (undefined dbResults), GetPageRenderSummaryById else branch (empty).",
    "Mapper documents use the public identifier -//mybatis.org//DTD Mapper 3.0//EN so that MyBatis resolves the DTD locally for validation.",
    "Java 25 classes are in package Shop; the interfaces import java.util.List, java.util.Map and org.apache.ibatis.annotations.Param only when they use them."
  ]
}
```