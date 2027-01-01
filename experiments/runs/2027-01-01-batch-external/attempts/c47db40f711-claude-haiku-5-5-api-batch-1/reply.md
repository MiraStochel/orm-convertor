FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {
    private int emailDomainId; public int getEmailDomainId() { return emailDomainId; } public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    private String name; public String getName() { return name; } public void setName(String name) { this.name = name; }
    private byte[] nameHash; public byte[] getNameHash() { return nameHash; } public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAsset {
    private int imageAssetId; public int getImageAssetId() { return imageAssetId; } public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    private String fileName; public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    private String fileNameOnDisk; public String getFileNameOnDisk() { return fileNameOnDisk; } public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    private String fileExtension; public String getFileExtension() { return fileExtension; } public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    private String verificationToken; public String getVerificationToken() { return verificationToken; } public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    private int widthInPixels; public int getWidthInPixels() { return widthInPixels; } public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    private int heightInPixels; public int getHeightInPixels() { return heightInPixels; } public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    private Integer defaultAnchorLocation; public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; } public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    private String title; public String getTitle() { return title; } public void setTitle(String title) { this.title = title; }
    private long fileSizeInBytes; public long getFileSizeInBytes() { return fileSizeInBytes; } public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    private LocalDateTime fileUpdateDate; public LocalDateTime getFileUpdateDate() { return fileUpdateDate; } public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    private LocalDateTime updateDate; public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    private int updaterId; public int getUpdaterId() { return updaterId; } public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroup {
    private int imageAssetGroupId; public int getImageAssetGroupId() { return imageAssetGroupId; } public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    private String groupName; public String getGroupName() { return groupName; } public void setGroupName(String groupName) { this.groupName = groupName; }
    private Integer parentImageAssetGroupId; public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int imageAssetId; public int getImageAssetId() { return imageAssetId; } public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    private int imageAssetGroupId; public int getImageAssetGroupId() { return imageAssetGroupId; } public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    private int ordering; public int getOrdering() { return ordering; } public void setOrdering(int ordering) { this.ordering = ordering; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int imageAssetId; public int getImageAssetId() { return imageAssetId; } public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    private int tagId; public int getTagId() { return tagId; } public void setTagId(int tagId) { this.tagId = tagId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private int localeId; public int getLocaleId() { return localeId; } public void setLocaleId(int localeId) { this.localeId = localeId; }
    private Integer parentLocaleId; public Integer getParentLocaleId() { return parentLocaleId; } public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    private String iETFLanguageTag; public String getIETFLanguageTag() { return iETFLanguageTag; } public void setIETFLanguageTag(String iETFLanguageTag) { this.iETFLanguageTag = iETFLanguageTag; }
    private String localeName; public String getLocaleName() { return localeName; } public void setLocaleName(String localeName) { this.localeName = localeName; }
    private boolean isActive; public boolean getIsActive() { return isActive; } public void setIsActive(boolean isActive) { this.isActive = isActive; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Page {
    private int pageId; public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    private int pageDirectoryId; public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private Integer localeId; public Integer getLocaleId() { return localeId; } public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    private String urlPath; public String getUrlPath() { return urlPath; } public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    private int pageTypeId; public int getPageTypeId() { return pageTypeId; } public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    private String customEntityDefinitionCode; public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    private String publishStatusCode; public String getPublishStatusCode() { return publishStatusCode; } public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    private LocalDateTime publishDate; public LocalDateTime getPublishDate() { return publishDate; } public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    private LocalDateTime lastPublishDate; public LocalDateTime getLastPublishDate() { return lastPublishDate; } public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    private int accessRuleViolationActionId; public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; } public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    private String userAreaCodeForSignInRedirect; public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int pageAccessRuleId; public int getPageAccessRuleId() { return pageAccessRuleId; } public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    private int pageId; public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    private String userAreaCode; public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private Integer roleId; public Integer getRoleId() { return roleId; } public void setRoleId(Integer roleId) { this.roleId = roleId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {
    private int pageBlockTypeId; public int getPageBlockTypeId() { return pageBlockTypeId; } public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    private String name; public String getName() { return name; } public void setName(String name) { this.name = name; }
    private String description; public String getDescription() { return description; } public void setDescription(String description) { this.description = description; }
    private String fileName; public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    private boolean isArchived; public boolean getIsArchived() { return isArchived; } public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private LocalDateTime updateDate; public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int pageBlockTypeTemplateId; public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    private int pageBlockTypeId; public int getPageBlockTypeId() { return pageBlockTypeId; } public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    private String name; public String getName() { return name; } public void setName(String name) { this.name = name; }
    private String description; public String getDescription() { return description; } public void setDescription(String description) { this.description = description; }
    private String fileName; public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectory {
    private int pageDirectoryId; public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private Integer parentPageDirectoryId; public Integer getParentPageDirectoryId() { return parentPageDirectoryId; } public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    private String name; public String getName() { return name; } public void setName(String name) { this.name = name; }
    private String urlPath; public String getUrlPath() { return urlPath; } public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    private int accessRuleViolationActionId; public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; } public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    private String userAreaCodeForSignInRedirect; public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int pageDirectoryAccessRuleId; public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    private int pageDirectoryId; public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private String userAreaCode; public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private Integer roleId; public Integer getRoleId() { return roleId; } public void setRoleId(Integer roleId) { this.roleId = roleId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private int ancestorPageDirectoryId; public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; } public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    private int descendantPageDirectoryId; public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; } public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    private int distance; public int getDistance() { return distance; } public void setDistance(int distance) { this.distance = distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int pageDirectoryLocaleId; public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    private int pageDirectoryId; public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private int localeId; public int getLocaleId() { return localeId; } public void setLocaleId(int localeId) { this.localeId = localeId; }
    private String urlPath; public String getUrlPath() { return urlPath; } public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private int pageDirectoryId; public int getPageDirectoryId() { return pageDirectoryId; } public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private int depth; public int getDepth() { return depth; } public void setDepth(int depth) { this.depth = depth; }
    private String fullUrlPath; public String getFullUrlPath() { return fullUrlPath; } public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroup {
    private int pageGroupId; public int getPageGroupId() { return pageGroupId; } public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    private String groupName; public String getGroupName() { return groupName; } public void setGroupName(String groupName) { this.groupName = groupName; }
    private Integer parentGroupId; public Integer getParentGroupId() { return parentGroupId; } public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int pageId; public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    private int pageGroupId; public int getPageGroupId() { return pageGroupId; } public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    private int ordering; public int getOrdering() { return ordering; } public void setOrdering(int ordering) { this.ordering = ordering; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private int pageId; public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    private short publishStatusQueryId; public short getPublishStatusQueryId() { return publishStatusQueryId; } public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    private int pageVersionId; public int getPageVersionId() { return pageVersionId; } public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private int pageId; public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    private int tagId; public int getTagId() { return tagId; } public void setTagId(int tagId) { this.tagId = tagId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {
    private int pageTemplateId; public int getPageTemplateId() { return pageTemplateId; } public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    private int pageTypeId; public int getPageTypeId() { return pageTypeId; } public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    private String fileName; public String getFileName() { return fileName; } public void setFileName(String fileName) { this.fileName = fileName; }
    private String fullPath; public String getFullPath() { return fullPath; } public void setFullPath(String fullPath) { this.fullPath = fullPath; }
    private String name; public String getName() { return name; } public void setName(String name) { this.name = name; }
    private String description; public String getDescription() { return description; } public void setDescription(String description) { this.description = description; }
    private String customEntityDefinitionCode; public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    private String customEntityModelType; public String getCustomEntityModelType() { return customEntityModelType; } public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
    private boolean isArchived; public boolean getIsArchived() { return isArchived; } public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private LocalDateTime updateDate; public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {
    private int pageTemplateRegionId; public int getPageTemplateRegionId() { return pageTemplateRegionId; } public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    private int pageTemplateId; public int getPageTemplateId() { return pageTemplateId; } public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    private String name; public String getName() { return name; } public void setName(String name) { this.name = name; }
    private boolean isCustomEntityRegion; public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; } public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private LocalDateTime updateDate; public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersion {
    private int pageVersionId; public int getPageVersionId() { return pageVersionId; } public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    private int pageId; public int getPageId() { return pageId; } public void setPageId(int pageId) { this.pageId = pageId; }
    private int pageTemplateId; public int getPageTemplateId() { return pageTemplateId; } public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    private int displayVersion; public int getDisplayVersion() { return displayVersion; } public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
    private String title; public String getTitle() { return title; } public void setTitle(String title) { this.title = title; }
    private String metaDescription; public String getMetaDescription() { return metaDescription; } public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    private int workFlowStatusId; public int getWorkFlowStatusId() { return workFlowStatusId; } public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    private boolean excludeFromSitemap; public boolean getExcludeFromSitemap() { return excludeFromSitemap; } public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    private String openGraphTitle; public String getOpenGraphTitle() { return openGraphTitle; } public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    private String openGraphDescription; public String getOpenGraphDescription() { return openGraphDescription; } public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    private Integer openGraphImageId; public Integer getOpenGraphImageId() { return openGraphImageId; } public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int pageVersionBlockId; public int getPageVersionBlockId() { return pageVersionBlockId; } public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    private int pageVersionId; public int getPageVersionId() { return pageVersionId; } public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    private int pageTemplateRegionId; public int getPageTemplateRegionId() { return pageTemplateRegionId; } public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    private int pageBlockTypeId; public int getPageBlockTypeId() { return pageBlockTypeId; } public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    private String serializedData; public String getSerializedData() { return serializedData; } public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    private int ordering; public int getOrdering() { return ordering; } public void setOrdering(int ordering) { this.ordering = ordering; }
    private Integer pageBlockTypeTemplateId; public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId; public int getCreatorId() { return creatorId; } public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    private LocalDateTime updateDate; public LocalDateTime getUpdateDate() { return updateDate; } public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private int permissionId; public int getPermissionId() { return permissionId; } public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    private String entityDefinitionCode; public String getEntityDefinitionCode() { return entityDefinitionCode; } public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    private String permissionCode; public String getPermissionCode() { return permissionCode; } public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private int roleId; public int getRoleId() { return roleId; } public void setRoleId(int roleId) { this.roleId = roleId; }
    private String title; public String getTitle() { return title; } public void setTitle(String title) { this.title = title; }
    private String roleCode; public String getRoleCode() { return roleCode; } public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    private String userAreaCode; public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private int roleId; public int getRoleId() { return roleId; } public void setRoleId(int roleId) { this.roleId = roleId; }
    private int permissionId; public int getPermissionId() { return permissionId; } public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Tag {
    private int tagId; public int getTagId() { return tagId; } public void setTagId(int tagId) { this.tagId = tagId; }
    private String tagText; public String getTagText() { return tagText; } public void setTagText(String tagText) { this.tagText = tagText; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class User {
    private int userId; public int getUserId() { return userId; } public void setUserId(int userId) { this.userId = userId; }
    private String firstName; public String getFirstName() { return firstName; } public void setFirstName(String firstName) { this.firstName = firstName; }
    private String lastName; public String getLastName() { return lastName; } public void setLastName(String lastName) { this.lastName = lastName; }
    private String displayName; public String getDisplayName() { return displayName; } public void setDisplayName(String displayName) { this.displayName = displayName; }
    private String email; public String getEmail() { return email; } public void setEmail(String email) { this.email = email; }
    private String uniqueEmail; public String getUniqueEmail() { return uniqueEmail; } public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
    private String username; public String getUsername() { return username; } public void setUsername(String username) { this.username = username; }
    private String uniqueUsername; public String getUniqueUsername() { return uniqueUsername; } public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
    private Integer emailDomainId; public Integer getEmailDomainId() { return emailDomainId; } public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    private String password; public String getPassword() { return password; } public void setPassword(String password) { this.password = password; }
    private Integer passwordHashVersion; public Integer getPasswordHashVersion() { return passwordHashVersion; } public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    private String securityStamp; public String getSecurityStamp() { return securityStamp; } public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    private LocalDateTime deletedDate; public LocalDateTime getDeletedDate() { return deletedDate; } public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    private LocalDateTime deactivatedDate; public LocalDateTime getDeactivatedDate() { return deactivatedDate; } public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    private LocalDateTime lastPasswordChangeDate; public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    private LocalDateTime lastSignInDate; public LocalDateTime getLastSignInDate() { return lastSignInDate; } public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    private LocalDateTime previousSignInDate; public LocalDateTime getPreviousSignInDate() { return previousSignInDate; } public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    private boolean requirePasswordChange; public boolean getRequirePasswordChange() { return requirePasswordChange; } public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    private int roleId; public int getRoleId() { return roleId; } public void setRoleId(int roleId) { this.roleId = roleId; }
    private String userAreaCode; public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private boolean isSystemAccount; public boolean getIsSystemAccount() { return isSystemAccount; } public void setIsSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    private LocalDateTime accountVerifiedDate; public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    private LocalDateTime createDate; public LocalDateTime getCreateDate() { return createDate; } public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private Integer creatorId; public Integer getCreatorId() { return creatorId; } public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String userAreaCode; public String getUserAreaCode() { return userAreaCode; } public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private String name; public String getName() { return name; } public void setName(String name) { this.name = name; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQueryHandler_GetUserAsync">
  <select id="GetUserAsync" resultType="Shop.User">
    SELECT TOP (1) u.* FROM {{schema}}.[User] u
    WHERE u.UserAreaCode = #{userAreaCode}
      AND u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL
      AND u.UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUserAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandler_GetUserAsync {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQueryHandler_GetAllLocales">
  <select id="GetAllLocales" resultType="Shop.Locale">
    SELECT l.* FROM {{schema}}.Locale l
    WHERE l.IsActive = 1
    ORDER BY l.LocaleName
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQueryHandler_GetAllLocales {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQueryHandler_Query">
  <select id="Query" resultType="Shop.PageBlockType">
    SELECT t.* FROM {{schema}}.PageBlockType t
    WHERE t.IsArchived = 0
    ORDER BY t.Name
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandler_Query {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesQueryHandler_Query">
  <select id="Query" resultType="Shop.PageDirectory">
    SELECT d.* FROM {{schema}}.PageDirectory d
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesQueryHandler_Query {
    List<PageDirectory> Query();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT g.GroupName AS Name, g.PageGroupId AS PageGroupId, g.ParentPageGroupId AS ParentGroupId
    FROM {{schema}}.PageGroup g
    ORDER BY g.GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryHandler_Query {
    List<Map<String, Object>> Query();
}
```

FILE: GetAllPageGroupSummariesQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT g.*,
      (SELECT COUNT(*) FROM {{schema}}.PageGroupItem i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
    FROM {{schema}}.PageGroup g
    ORDER BY g.GroupName
  </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQueryHandler_Query {
    List<Map<String, Object>> Query();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQueryHandler_Query">
  <select id="Query" resultType="Shop.PageTemplate">
    SELECT p.* FROM {{schema}}.PageTemplate p
    WHERE p.IsArchived = 0
    ORDER BY p.FileName
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandler_Query {
    List<PageTemplate> Query();
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQueryHandler_Query">
  <select id="Query" resultType="Shop.Page">
    SELECT p.* FROM {{schema}}.Page p
    WHERE p.PageId = #{pageId}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_Query {
    List<Page> Query(@Param("pageId") int pageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules">
  <select id="InheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM {{schema}}.PageDirectoryClosure c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND EXISTS (SELECT 1 FROM {{schema}}.PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules {
    List<PageDirectoryClosure> InheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync">
  <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{id}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
             CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
             v.CreateDate DESC
  </select>
</mapper>
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQueryHandler_GetPageVersionByIdAsync {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Query">
  <select id="Query" resultType="Shop.PageDirectory">
    SELECT d.* FROM {{schema}}.PageDirectory d
    WHERE d.PageDirectoryId = #{pageDirectoryId}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_Query {
    List<PageDirectory> Query(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules">
  <select id="InheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.* FROM {{schema}}.PageDirectoryClosure c
    WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
      AND c.AncestorPageDirectoryId != c.DescendantPageDirectoryId
      AND EXISTS (SELECT 1 FROM {{schema}}.PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
    ORDER BY c.Distance DESC
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules {
    List<PageDirectoryClosure> InheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
    FROM {{schema}}.PageDirectory d
    WHERE <choose><when test="pageDirectoryIds == null or pageDirectoryIds.isEmpty()">1 = 0</when><otherwise>d.PageDirectoryId IN (<foreach collection="pageDirectoryIds" item="item" separator=",">#{item}</foreach>)</otherwise></choose>
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_Query {
    List<Map<String, Object>> Query(@Param("pageDirectoryIds") List<Integer> pageDirectoryIds);
}
```

FILE: GetPageDirectoryTreeQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT d.*,
      (SELECT COUNT(*) FROM {{schema}}.Page p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
    FROM {{schema}}.PageDirectory d
  </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryHandler_Query {
    List<Map<String, Object>> Query();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync">
  <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocksAsync {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryHandler_QueryPageAsync">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{pageId} AND v.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler_QueryPageAsync {
    List<PageVersion> QueryPageAsync(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.* FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND <choose><when test="pageVersionIds == null or pageVersionIds.isEmpty()">1 = 0</when><otherwise>b.PageVersionId IN (<foreach collection="pageVersionIds" item="item" separator=",">#{item}</foreach>)</otherwise></choose>
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocksAsync {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdQueryHandler_QueryPageAsync">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{pageId} AND v.PageVersionId = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQueryHandler_QueryPageAsync {
    List<PageVersion> QueryPageAsync(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_GetPagesAsync">
  <select id="GetPagesAsync" resultType="Shop.Page">
    SELECT p.* FROM {{schema}}.Page p
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryHandler_GetPagesAsync {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_GetPageVersionsAsync">
  <select id="GetPageVersionsAsync" resultType="map">
    SELECT v.PageId AS PageId, v.PageVersionId AS PageVersionId, v.Title AS Title,
      v.WorkFlowStatusId AS WorkFlowStatusId, v.CreateDate AS CreateDate,
      v.ExcludeFromSitemap AS ExcludeFromSitemap, v.PageTemplateId AS PageTemplateId
    FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandler_GetPageVersionsAsync {
    List<Map<String, Object>> GetPageVersionsAsync();
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_GetPageTemplatesAsync">
  <select id="GetPageTemplatesAsync" resultType="map">
    SELECT t.PageTemplateId AS PageTemplateId,
      CASE WHEN EXISTS (SELECT 1 FROM {{schema}}.PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions,
      CASE WHEN EXISTS (SELECT 1 FROM {{schema}}.PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions
    FROM {{schema}}.PageTemplate t
    WHERE t.IsArchived = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQueryHandler_GetPageTemplatesAsync {
    List<Map<String, Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler_GetAccessRulesAsync">
  <select id="GetAccessRulesAsync" resultType="Shop.PageAccessRule">
    SELECT r.* FROM {{schema}}.PageAccessRule r
    ORDER BY r.UserAreaCode, r.RoleId
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryHandler_GetAccessRulesAsync {
    List<PageAccessRule> GetAccessRulesAsync();
}
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQueryHandler_QueryPages">
  <select id="QueryPages" resultType="Shop.Page">
    SELECT p.* FROM {{schema}}.PagePublishStatusQuery q
    INNER JOIN {{schema}}.PageVersion v ON v.PageVersionId = q.PageVersionId
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    INNER JOIN {{schema}}.Page p ON p.PageId = q.PageId
    WHERE q.PublishStatusQueryId = 1 AND t.IsArchived = 0
      AND <choose><when test="pageIds == null or pageIds.isEmpty()">1 = 0</when><otherwise>q.PageId IN (<foreach collection="pageIds" item="item" separator=",">#{item}</foreach>)</otherwise></choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryHandler_QueryPages {
    List<Page> QueryPages(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQueryHandler_Query">
  <select id="Query" resultType="Shop.PageTemplate">
    SELECT p.* FROM {{schema}}.PageTemplate p
    WHERE p.PageTemplateId = #{pageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryHandler_Query {
    List<PageTemplate> Query(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CASE WHEN NOT EXISTS (SELECT 1 FROM {{schema}}.PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageVersion v ON v.PageVersionId = b.PageVersionId
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0
      AND <choose><when test="pageVersionBlockIds == null or pageVersionBlockIds.isEmpty()">1 = 0</when><otherwise>b.PageVersionBlockId IN (<foreach collection="pageVersionBlockIds" item="item" separator=",">#{item}</foreach>)</otherwise></choose>
  </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_Query {
    List<Map<String, Object>> Query(@Param("pageVersionBlockIds") List<Integer> pageVersionBlockIds);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock">
  <select id="QueryBlock" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionBlockId = #{pageVersionBlockId}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock {
    List<Map<String, Object>> QueryBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds">
  <select id="GetOrderedBlockIds" resultType="map">
    SELECT b.PageVersionBlockId AS PageVersionBlockId
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE t.IsArchived = 0 AND b.PageVersionId = #{pageVersionId} AND b.PageTemplateRegionId = #{pageTemplateRegionId}
    ORDER BY b.Ordering
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds {
    List<Map<String, Object>> GetOrderedBlockIds(@Param("pageVersionId") int pageVersionId, @Param("pageTemplateRegionId") int pageTemplateRegionId);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
      CASE WHEN NOT EXISTS (SELECT 1 FROM {{schema}}.PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
    FROM {{schema}}.PageVersion v
    WHERE <choose><when test="pageVersionIds == null or pageVersionIds.isEmpty()">1 = 0</when><otherwise>v.PageVersionId IN (<foreach collection="pageVersionIds" item="item" separator=",">#{item}</foreach>)</otherwise></choose>
  </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_Query {
    List<Map<String, Object>> Query(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageIdQueryHandler_Query">
  <select id="Query" resultType="Shop.PageVersion">
    SELECT v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{pageId}
    ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
    OFFSET (#{pageNumber} - 1) * #{pageSize} ROWS FETCH NEXT #{pageSize} ROWS ONLY
  </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQueryHandler_Query {
    List<PageVersion> Query(@Param("pageId") int pageId, @Param("pageNumber") int pageNumber, @Param("pageSize") int pageSize);
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync">
  <select id="GetRoleCodesAsync" resultType="map">
    SELECT r.RoleCode AS RoleCode, r.RoleId AS RoleId
    FROM {{schema}}.Role r
    WHERE r.RoleCode IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodesAsync {
    List<Map<String, Object>> GetRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT u.Email AS Email, u.FirstName AS FirstName, u.LastName AS LastName
    FROM {{schema}}.[User] u
    WHERE u.IsSystemAccount = 0 AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL
      AND u.UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryHandler_Query {
    List<Map<String, Object>> Query(@Param("userId") int userId);
}
```

FILE: GetUserDetailsByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQueryHandler_Query">
  <select id="Query" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserDetailsByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQueryHandler_Query {
    List<User> Query(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQueryHandler_Query">
  <select id="Query" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserAreaCode = #{userAreaCode} AND u.Email = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQueryHandler_Query {
    List<User> Query(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQueryHandler_Query">
  <select id="Query" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQueryHandler_Query {
    List<User> Query(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQueryHandler_Query">
  <select id="Query" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserAreaCode = #{userAreaCode} AND u.UniqueUsername = #{uniqueUsername}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQueryHandler_Query {
    List<User> Query(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQueryHandler_Query">
  <select id="Query" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```

FILE: GetUserSummaryByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQueryHandler_Query {
    List<User> Query(@Param("userId") int userId);
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT u.Email AS Email
    FROM {{schema}}.[User] u
    WHERE u.UserId = #{userId}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQueryHandler_Query {
    List<Map<String, Object>> Query(@Param("userId") int userId);
}
```

FILE: GetUpdateUserCommandByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdQueryHandler_Query">
  <select id="Query" resultType="Shop.User">
    SELECT u.* FROM {{schema}}.[User] u
    WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = 0 AND u.UserId = #{id}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQueryHandler_Query {
    List<User> Query(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQueryHandler_Query">
  <select id="Query" resultType="Shop.PageDirectory">
    SELECT d.* FROM {{schema}}.PageDirectory d
    WHERE d.PageDirectoryId = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQueryHandler_Query {
    List<PageDirectory> Query(@Param("id") int id);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdQueryHandler_Query">
  <select id="Query" resultType="Shop.PageVersion">
    SELECT v.* FROM {{schema}}.PageVersion v
    INNER JOIN {{schema}}.PageTemplate t ON t.PageTemplateId = v.PageTemplateId
    WHERE t.IsArchived = 0 AND v.PageId = #{id} AND v.WorkFlowStatusId = 1
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQueryHandler_Query {
    List<PageVersion> Query(@Param("id") int id);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandByIdQueryHandler_Query">
  <select id="Query" resultType="map">
    SELECT b.*, t.FileName AS BlockTypeFileName
    FROM {{schema}}.PageVersionBlock b
    INNER JOIN {{schema}}.PageBlockType t ON t.PageBlockTypeId = b.PageBlockTypeId
    WHERE b.PageVersionBlockId = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQueryHandler_Query {
    List<Map<String, Object>> Query(@Param("id") int id);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package Shop is used for all domain classes and mapper interfaces; every mapper namespace is Shop.<MapperName>; every mapper file is named <MapperName>.xml/.java, where MapperName is <Handler>_<Method>.",
    "Scope is partial: 42 data-access queries from 30 handlers are translated (one mapper pair each). Not translated: GetUpdatePageAccessRuleSetCommandByIdQueryHandler (page row and access-rule rows), GetUpdatePageCommandByIdQueryHandler (page row and page tags), GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler (directory row and access-rule rows), and the PublishStatus-dependent branches. The 29 entity classes are translated in full for their scalar columns.",
    "Navigation properties, collections and computed members (for example GetId, GetUniqueCode, IsEnabled, CanSignIn, IsCustomEntityTemplate) are not translated. Entity classes carry only column properties, because resultType maps columns only.",
    "Eager-loading calls (Include/ThenInclude) are not translated into joins or nested results. The root rows of each query are returned unchanged. Required foreign-key joins that only load related data (Creator, Role, Tag, PageTemplate in projections) are omitted; this is assumed not to change the root rows, because the foreign keys are non-nullable and enforced.",
    "Map files (EmailDomainMap, PageMap and the others) produce no output. Their table names, schema, and column overrides are carried by the class names and SQL. The PageGroup.ParentGroupId column is read as ParentPageGroupId with an alias. ImageAsset.DefaultAnchorLocation (column ImageCropAnchorLocationId) is not read by any translated query.",
    "Every table is written as {{schema}}.<Table>. The User table is written as {{schema}}.[User] because USER is a reserved word in T-SQL.",
    "Enum values are assumed: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2; PublishStatusQuery.Latest = 1, used as the literal PublishStatusQueryId in the PagePublishStatusQuery queries.",
    "Methods take only the parameters their SQL uses. Parameters that only select the C# branch (for example PublishStatus in GetPageRenderDetailsByIdQuery) are omitted. Values that C# computes (EntityDefinition name and code, the normalized email, the uniquified username) are not fetched from the database; the caller must supply the normalized email and uniquified username.",
    "Id-list parameters (pageDirectoryIds, pageIds, pageVersionIds, pageVersionBlockIds) use a 1 = 0 branch when the list is empty, matching EF Contains on an empty list.",
    "Every method returns List<TRow> as required, including for queries that EF runs as FirstOrDefault or SingleOrDefault; the caller takes the first element or null for an empty list. TOP (1) is used where EF used FirstOrDefault without an ordering.",
    "Projections use resultType=\"map\" with column aliases equal to the projected property names. Boolean projections are CAST(... AS bit). NumPages uses a correlated COUNT(*).",
    "GetPageVersionSummariesByPageIdQueryHandler: ToPagedResultAsync is assumed to page with PageNumber (1-based) and PageSize, using OFFSET/FETCH. Its separate count query is not translated.",
    "GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync is not translated: its body is commented out and the live code returns an undefined variable. The GetPageVersionBlocksAsync query is translated.",
    "Not translated because the input does not compile or has no live SQL: the else branches of GetPageRenderDetailsByIdQueryHandler.QueryPageAsync (undefined queryResult), GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync (undefined dbResults), and GetPageRenderSummaryByIdQueryHandler.QueryPageAsync (empty, with result never assigned). The commented-out page-count query in GetPageTemplateDetailsByIdQueryHandler is not translated.",
    "GetPageRenderSummaryByIdQueryHandler and GetPageRenderDetailsByIdQueryHandler use the same SpecificVersion SQL, kept as two mapper pairs so that each handler owns its query.",
    "GetPageSummariesByIdRangeQueryHandler translates the Latest branch with the PagePublishStatusQuery join; the FilterActive and FilterByStatus helpers are not in the input and are not translated.",
    "GetPageDetailsByIdQueryHandler: only GetPageVersionByIdAsync is a direct database query. Its PageTags, creator and image includes are not translated.",
    "GetAllPageGroupSummariesQueryHandler: the Creator projection is not loaded (non-filtering required foreign key). Its NumPages count is translated.",
    "Query handlers that call other queries through IQueryExecutor or repositories (for example GetAllPageBlockTypeSummaries in block rendering, GetAllActiveLocales in route lookup, GetPageRouteById) are not translated, because they are not SQL in the input.",
    "Business logic in C# that is not SQL (mappers, PublishStatusMapper.FromCode, EnumParser, UserDataFormatter, the cache, the execution-duration randomizer and the logging calls) is not translated.",
    "Interface method names follow the handler methods; inline handler queries are named Query.",
    "Java field names are the C# property names with the first letter lowercased (iETFLanguageTag for IETFLanguageTag); getters and setters use the C# property name. Boolean properties keep the Is prefix in the getter (getIsActive). MyBatis binds these by case-insensitive property name, as PARTIAL auto-mapping does."
  ]
}
```