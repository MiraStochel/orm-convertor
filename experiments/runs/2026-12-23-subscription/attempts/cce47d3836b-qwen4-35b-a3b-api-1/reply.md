FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A domain used as part of an email address.
/// </summary>
public class EmailDomain
{
    public int EmailDomainId { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte[] NameHash { get; set; } = [];
    public DateTime CreateDate { get; set; }
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents an image file that has been uploaded to the CMS.
/// </summary>
public class ImageAsset
{
    public int ImageAssetId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileNameOnDisk { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string VerificationToken { get; set; } = string.Empty;
    public int WidthInPixels { get; set; }
    public int HeightInPixels { get; set; }

    /// <summary>
    /// Mapped to the ImageCropAnchorLocationId column.
    /// </summary>
    public int? DefaultAnchorLocation { get; set; }

    public string Title { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTime FileUpdateDate { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int UpdaterId { get; set; }
}
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int? ParentImageAssetGroupId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }
    public int ImageAssetGroupId { get; set; }
    public int Ordering { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    public int ImageAssetId { get; set; }
    public int TagId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: Locale.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    public int LocaleId { get; set; }
    public int? ParentLocaleId { get; set; }
    public string IETFLanguageTag { get; set; } = string.Empty;
    public string LocaleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
```

FILE: Page.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Pages represent the dynamically navigable pages of your website.
/// </summary>
public class Page
{
    public int PageId { get; set; }
    public int PageDirectoryId { get; set; }
    public int? LocaleId { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public int PageTypeId { get; set; }
    public string? CustomEntityDefinitionCode { get; set; }
    public string PublishStatusCode { get; set; } = string.Empty;
    public DateTime? PublishDate { get; set; }
    public DateTime? LastPublishDate { get; set; }
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageAccessRule
{
    public int PageAccessRuleId { get; set; }
    public int PageId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? RoleId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageBlockType
{
    public int PageBlockTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileName { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }
    public int PageBlockTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectory
{
    public int PageDirectoryId { get; set; }
    public int? ParentPageDirectoryId { get; set; }
    public string? Name { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }
    public int PageDirectoryId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? RoleId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }
    public int DescendantPageDirectoryId { get; set; }
    public int Distance { get; set; }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }
    public int PageDirectoryId { get; set; }
    public int LocaleId { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }
    public int Depth { get; set; }
    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Mapped to the ParentPageGroupId column.
    /// </summary>
    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageGroupItem
{
    public int PageId { get; set; }
    public int PageGroupId { get; set; }
    public int Ordering { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PagePublishStatusQuery.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PagePublishStatusQuery
{
    public int PageId { get; set; }
    public short PublishStatusQueryId { get; set; }
    public int PageVersionId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageTag
{
    public int PageId { get; set; }
    public int TagId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public int PageTemplateId { get; set; }
    public int PageTypeId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CustomEntityDefinitionCode { get; set; }
    public string? CustomEntityModelType { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }
    public int PageTemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCustomEntityRegion { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageVersion
{
    public int PageVersionId { get; set; }
    public int PageId { get; set; }
    public int PageTemplateId { get; set; }
    public int DisplayVersion { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? MetaDescription { get; set; }
    public int WorkFlowStatusId { get; set; }
    public bool ExcludeFromSitemap { get; set; }
    public string? OpenGraphTitle { get; set; }
    public string? OpenGraphDescription { get; set; }
    public int? OpenGraphImageId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageVersionBlock.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageVersionBlock
{
    public int PageVersionBlockId { get; set; }
    public int PageVersionId { get; set; }
    public int PageTemplateRegionId { get; set; }
    public int PageBlockTypeId { get; set; }
    public string SerializedData { get; set; } = string.Empty;
    public int Ordering { get; set; }
    public int? PageBlockTypeTemplateId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: Permission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Permission
{
    public int PermissionId { get; set; }
    public string? EntityDefinitionCode { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
}
```

FILE: Role.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Role
{
    public int RoleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? RoleCode { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
}
```

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class Tag
{
    public int TagId { get; set; }
    public string TagText { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
}
```

FILE: User.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class User
{
    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? DisplayName { get; set; }
    public string? Email { get; set; }
    public string? UniqueEmail { get; set; }
    public string Username { get; set; } = string.Empty;
    public string UniqueUsername { get; set; } = string.Empty;
    public int? EmailDomainId { get; set; }
    public string? Password { get; set; }
    public int? PasswordHashVersion { get; set; }
    public string SecurityStamp { get; set; } = string.Empty;
    public DateTime? DeletedDate { get; set; }
    public DateTime? DeactivatedDate { get; set; }
    public DateTime LastPasswordChangeDate { get; set; }
    public DateTime? LastSignInDate { get; set; }
    public DateTime? PreviousSignInDate { get; set; }
    public bool RequirePasswordChange { get; set; }
    public int RoleId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public bool IsSystemAccount { get; set; }
    public DateTime? AccountVerifiedDate { get; set; }
    public DateTime CreateDate { get; set; }
    public int? CreatorId { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUser(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND ISNULL(u.IsSystemAccount, 0) = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = @"
            SELECT l.*
            FROM {{schema}}.[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.*
            FROM {{schema}}.[PageBlockType] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.Name";

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> GetAllPageDirectories(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.[PageDirectory] AS d";

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroups(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.GroupName AS Name,
                   g.PageGroupId AS PageGroupId,
                   g.ParentPageGroupId AS ParentGroupId
            FROM {{schema}}.[PageGroup] AS g
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroups(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.PageGroupId AS PageGroupId,
                   g.GroupName AS GroupName,
                   g.ParentPageGroupId AS ParentGroupId,
                   g.CreateDate AS CreateDate,
                   g.CreatorId AS CreatorId,
                   (SELECT COUNT(*)
                    FROM {{schema}}.[PageGroupItem] AS i
                    WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM {{schema}}.[PageGroup] AS g
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> GetAllPageTemplates(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[PageTemplate] AS p
            WHERE p.IsArchived = 0
            ORDER BY p.FileName";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> GetPage(IDbConnection connection, int PageId)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[Page] AS p
            WHERE p.PageId = @PageId";

        return connection.Query<Page>(sql, new { PageId }).ToList();
    }

    public static List<PageDirectoryClosure> GetInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.[PageDirectoryClosure] AS c
            INNER JOIN {{schema}}.[PageDirectory] AS d
                ON d.PageDirectoryId = c.AncestorPageDirectoryId
            WHERE c.DescendantPageDirectoryId = @PageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM {{schema}}.[PageDirectoryAccessRule] AS r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC";

        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).ToList();
    }

    public static List<PageAccessRule> GetPageAccessRules(IDbConnection connection, int PageId)
    {
        const string sql = @"
            SELECT r.*
            FROM {{schema}}.[PageAccessRule] AS r
            WHERE r.PageId = @PageId";

        return connection.Query<PageAccessRule>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionById(
        IDbConnection connection,
        int id,
        int draftWorkFlowStatusId,
        int publishedWorkFlowStatusId)
    {
        const string sql = @"
            SELECT v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
            ORDER BY CASE WHEN v.WorkFlowStatusId = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = @publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { id, draftWorkFlowStatusId, publishedWorkFlowStatusId }).ToList();
    }

    public static List<string> GetPageTagTexts(IDbConnection connection, int PageId)
    {
        const string sql = @"
            SELECT t.TagText
            FROM {{schema}}.[PageTag] AS pt
            INNER JOIN {{schema}}.[Tag] AS t
                ON t.TagId = pt.TagId
            WHERE pt.PageId = @PageId
            ORDER BY t.TagText";

        return connection.Query<string>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> GetPageDirectory(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.[PageDirectory] AS d
            WHERE d.PageDirectoryId = @PageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
    }

    public static List<PageDirectoryClosure> GetInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.[PageDirectoryClosure] AS c
            INNER JOIN {{schema}}.[PageDirectory] AS d
                ON d.PageDirectoryId = c.AncestorPageDirectoryId
            WHERE c.DescendantPageDirectoryId = @PageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM {{schema}}.[PageDirectoryAccessRule] AS r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC";

        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).ToList();
    }

    public static List<PageDirectoryAccessRule> GetPageDirectoryAccessRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
            SELECT r.*
            FROM {{schema}}.[PageDirectoryAccessRule] AS r
            WHERE r.PageDirectoryId = @PageDirectoryId";

        return connection.Query<PageDirectoryAccessRule>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummaries(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = @"
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM {{schema}}.[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @PageDirectoryIds";

        return connection.Query(sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.PageDirectoryId AS PageDirectoryId,
                   d.ParentPageDirectoryId AS ParentPageDirectoryId,
                   d.Name AS Name,
                   d.UrlPath AS UrlPath,
                   d.AccessRuleViolationActionId AS AccessRuleViolationActionId,
                   d.UserAreaCodeForSignInRedirect AS UserAreaCodeForSignInRedirect,
                   d.CreateDate AS CreateDate,
                   d.CreatorId AS CreatorId,
                   (SELECT COUNT(*)
                    FROM {{schema}}.[Page] AS p
                    WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM {{schema}}.[PageDirectory] AS d";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
            SELECT b.*
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @PageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionById(
        IDbConnection connection,
        int PageId,
        int PageVersionId)
    {
        const string sql = @"
            SELECT v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND v.PageVersionId = @PageVersionId";

        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).ToList();
    }

    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
            SELECT b.*
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @PageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = @"
            SELECT b.*
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId IN @PageVersionIds";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionById(
        IDbConnection connection,
        int PageId,
        int PageVersionId)
    {
        const string sql = @"
            SELECT v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND v.PageVersionId = @PageVersionId";

        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler
{
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[Page] AS p";

        return connection.Query<Page>(sql).ToList();
    }

    public static List<dynamic> GetPageVersions(IDbConnection connection)
    {
        const string sql = @"
            SELECT v.PageId AS PageId,
                   v.PageVersionId AS PageVersionId,
                   v.Title AS Title,
                   v.WorkFlowStatusId AS WorkFlowStatusId,
                   v.CreateDate AS CreateDate,
                   v.ExcludeFromSitemap AS ExcludeFromSitemap,
                   v.PageTemplateId AS PageTemplateId
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }

    public static List<dynamic> GetPageTemplates(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.PageTemplateId AS PageTemplateId,
                   CASE WHEN EXISTS (
                       SELECT 1 FROM {{schema}}.[PageTemplateRegion] AS r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
                   THEN 1 ELSE 0 END AS HasPageRegions,
                   CASE WHEN EXISTS (
                       SELECT 1 FROM {{schema}}.[PageTemplateRegion] AS r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
                   THEN 1 ELSE 0 END AS HasCustomEntityRegions
            FROM {{schema}}.[PageTemplate] AS t
            WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }

    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.*
            FROM {{schema}}.[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId";

        return connection.Query<PageAccessRule>(sql).ToList();
    }

    public static List<PageDirectoryClosure> GetPageDirectoryClosures(IDbConnection connection, int DescendantPageDirectoryId)
    {
        const string sql = @"
            SELECT c.*
            FROM {{schema}}.[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @DescendantPageDirectoryId";

        return connection.Query<PageDirectoryClosure>(sql, new { DescendantPageDirectoryId }).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> QueryPages(
        IDbConnection connection,
        IEnumerable<int> PageIds,
        short publishStatusQueryId)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[PagePublishStatusQuery] AS q
            INNER JOIN {{schema}}.[Page] AS p
                ON p.PageId = q.PageId
            INNER JOIN {{schema}}.[PageVersion] AS pv
                ON pv.PageVersionId = q.PageVersionId
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = pv.PageTemplateId
            WHERE q.PublishStatusQueryId = @publishStatusQueryId
              AND t.IsArchived = 0
              AND p.PageId IN @PageIds";

        return connection.Query<Page>(sql, new { PageIds, publishStatusQueryId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> GetPageTemplate(IDbConnection connection, int PageTemplateId)
    {
        const string sql = @"
            SELECT t.*
            FROM {{schema}}.[PageTemplate] AS t
            WHERE t.PageTemplateId = @PageTemplateId";

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }

    public static List<PageTemplateRegion> GetPageTemplateRegions(IDbConnection connection, int PageTemplateId)
    {
        const string sql = @"
            SELECT r.*
            FROM {{schema}}.[PageTemplateRegion] AS r
            WHERE r.PageTemplateId = @PageTemplateId";

        return connection.Query<PageTemplateRegion>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummaries(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = @"
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CASE WHEN NOT EXISTS (
                       SELECT 1 FROM {{schema}}.[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId)
                   THEN 1 ELSE 0 END AS IsPreviousVersion
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageVersion] AS v
                ON v.PageVersionId = b.PageVersionId
            INNER JOIN {{schema}}.[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId IN @PageVersionBlockIds";

        return connection.Query(sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
            SELECT b.*,
                   t.FileName AS BlockTypeFileName
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId";

        return connection.Query(sql, new { pageVersionBlockId }).ToList();
    }

    public static List<int> GetOrderedBlockIds(
        IDbConnection connection,
        int PageVersionId,
        int PageTemplateRegionId)
    {
        const string sql = @"
            SELECT b.PageVersionBlockId
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @PageVersionId
              AND b.PageTemplateRegionId = @PageTemplateRegionId
            ORDER BY b.Ordering";

        return connection.Query<int>(sql, new { PageVersionId, PageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionEntityMicroSummaries(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = @"
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CASE WHEN NOT EXISTS (
                       SELECT 1 FROM {{schema}}.[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId)
                   THEN 1 ELSE 0 END AS IsPreviousVersion
            FROM {{schema}}.[PageVersion] AS v
            WHERE v.PageVersionId IN @PageVersionIds";

        return connection.Query(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> Query(IDbConnection connection, int id, int draftWorkFlowStatusId)
    {
        const string sql = @"
            SELECT v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
            ORDER BY CASE WHEN v.WorkFlowStatusId = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { id, draftWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<dynamic> GetRoleCodes(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.RoleCode AS RoleCode,
                   r.RoleId AS RoleId
            FROM {{schema}}.[Role] AS r
            WHERE r.RoleCode IS NOT NULL";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdateCurrentUserCommand(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email AS Email,
                   u.FirstName AS FirstName,
                   u.LastName AS LastName
            FROM {{schema}}.[User] AS u
            WHERE ISNULL(u.IsSystemAccount, 0) = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageAccessRuleSetCommand(IDbConnection connection, int Id)
    {
        const string sql = @"
            SELECT p.PageId AS PageId,
                   p.UserAreaCodeForSignInRedirect AS UserAreaCodeForSignInRedirect,
                   p.AccessRuleViolationActionId AS AccessRuleViolationActionId,
                   r.PageAccessRuleId AS PageAccessRuleId,
                   r.UserAreaCode AS UserAreaCode,
                   r.RoleId AS RoleId
            FROM {{schema}}.[Page] AS p
            LEFT JOIN {{schema}}.[PageAccessRule] AS r
                ON r.PageId = p.PageId
            WHERE p.PageId = @Id";

        return connection.Query(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageCommand(IDbConnection connection, int Id)
    {
        const string sql = @"
            SELECT p.PageId AS PageId,
                   t.TagText AS TagText
            FROM {{schema}}.[Page] AS p
            INNER JOIN {{schema}}.[PageTag] AS pt
                ON pt.PageId = p.PageId
            INNER JOIN {{schema}}.[Tag] AS t
                ON t.TagId = pt.TagId
            WHERE p.PageId = @Id
            ORDER BY t.TagText";

        return connection.Query(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDirectoryAccessRuleSetCommand(IDbConnection connection, int Id)
    {
        const string sql = @"
            SELECT d.PageDirectoryId AS PageDirectoryId,
                   d.UserAreaCodeForSignInRedirect AS UserAreaCodeForSignInRedirect,
                   d.AccessRuleViolationActionId AS AccessRuleViolationActionId,
                   r.PageDirectoryAccessRuleId AS PageDirectoryAccessRuleId,
                   r.UserAreaCode AS UserAreaCode,
                   r.RoleId AS RoleId
            FROM {{schema}}.[PageDirectory] AS d
            LEFT JOIN {{schema}}.[PageDirectoryAccessRule] AS r
                ON r.PageDirectoryId = d.PageDirectoryId
            WHERE d.PageDirectoryId = @Id";

        return connection.Query(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> GetPageDirectory(IDbConnection connection, int Id)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id";

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDraftVersionCommand(IDbConnection connection, int Id, int draftWorkFlowStatusId)
    {
        const string sql = @"
            SELECT v.MetaDescription AS MetaDescription,
                   v.OpenGraphDescription AS OpenGraphDescription,
                   v.OpenGraphImageId AS OpenGraphImageId,
                   v.OpenGraphTitle AS OpenGraphTitle,
                   v.PageId AS PageId,
                   CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS ShowInSiteMap,
                   v.Title AS Title
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @Id
              AND v.WorkFlowStatusId = @draftWorkFlowStatusId";

        return connection.Query(sql, new { Id, draftWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageVersionBlockCommand(IDbConnection connection, int Id)
    {
        const string sql = @"
            SELECT b.*,
                   t.FileName AS BlockTypeFileName
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @Id";

        return connection.Query(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> GetUser(IDbConnection connection, int Id)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.DeletedDate IS NULL
              AND ISNULL(u.IsSystemAccount, 0) = 0
              AND u.UserId = @Id";

        return connection.Query<User>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> GetUser(IDbConnection connection, int UserId)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> GetUser(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.Email = @email";

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Query(IDbConnection connection, int UserId)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> GetUser(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.UniqueUsername = @uniqueUsername";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> GetUser(IDbConnection connection, int UserId)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> GetUserEmails(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email AS Email
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (claude-opus-4-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the roles CSharpEntity and CSharpQuery exist. Files that are neither - CofoundryDbContext.cs (DbSet declarations, no data access) and every *Map.cs (EF Core IEntityTypeConfiguration classes) - emit no file: their table/schema/column/relationship information is expressed by the entity classes and by the SQL text. Table names and the {{schema}} schema appear in every SQL statement.",
    "Entity classes carry only the properties that correspond to columns. Navigation properties, collection properties, entity interfaces and all methods (IsEnabled, CanSignIn, GetId, GetUniqueCode, IsAnonymousRole, IsCustomEntityTemplate, etc.) were dropped: they have no column and several reference types that are not part of the input (AnonymousRole, SuperAdminRole, CofoundryAdminUserArea, NavigationPropertyNotInitializedException, IUpdateAuditable, ...). Property names and types are kept as in the input, including nullability annotations.",
    "Dapper has no column-mapping attribute, so property/column name differences from the EF configuration are resolved in SQL: ImageAsset.DefaultAnchorLocation is read from ImageCropAnchorLocationId and PageGroup.ParentGroupId from ParentPageGroupId, using explicit column lists/aliases. Where the whole entity is read (SELECT u.*, SELECT v.*, ...) the column names already match the property names.",
    "EF Core Include/ThenInclude has no Dapper equivalent and is not part of the root row set. Those are translated as the root entity query only, except where an Include was materialised through an explicit Select projection in the source (NumPages, Tags, HasPageRegions/HasCustomEntityRegions, RootEntityId/RootEntityTitle, IsPreviousVersion, BlockTypeFileName), which is reproduced with joins, correlated subqueries or EXISTS. Where a handler consumed a navigated collection outside a projection (page access rules, page directory access rules, page template regions, page tags, closure lookups), a separate query method for that collection was added so that the same rows are still reachable.",
    "The numeric values of the WorkFlowStatus and PublishStatusQuery domain enums are not given in the input and were not invented. Comparisons against WorkFlowStatus.Draft, WorkFlowStatus.Published and PublishStatusQuery.Latest are translated as parameters: draftWorkFlowStatusId, publishedWorkFlowStatusId and publishStatusQueryId, added to the corresponding method signatures.",
    "!u.IsSystemAccount on the nullable [IsSystemAccount] bit column is translated as ISNULL(u.IsSystemAccount, 0) = 0, so NULL rows are treated as not-a-system-account, matching the non-nullable bool property.",
    "SingleOrDefault/FirstOrDefault/Single return a List in the translation (the shape required for a Dapper method); the WHERE/ORDER BY clauses are kept so the first row of the list is the row the source query would have returned. Methods that the source turned into a dictionary or a scalar projection return List<dynamic> (or List<int> for the PageVersionBlockId list), with the projection member names kept as in the source.",
    "Where the source ordered by a boolean expression (WorkFlowStatusId == (int)WorkFlowStatus.Draft, ThenByDescending on CreateDate) the SQL uses CASE WHEN ... THEN 1 ELSE 0 END DESC to keep the same ordering; string ordering uses the column's own collation as EF does.",
    "List-valued parameters (query.PageIds, PageDirectoryIds, PageVersionIds, PageVersionBlockIds) are passed as IEnumerable<int> and expanded by Dapper's 'IN @name' support.",
    "LINQ that is commented out in the input and has no executing code (GetRegionsAsync's body, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, the FilterByStatus branches, the page-version count in GetPageTemplateDetailsByIdQueryHandler) is not translated, since there is no query to translate.",
    "Query files are placed in the entity namespace Cofoundry.Domain.Data and keep the input class names (…QueryHandler); method names follow the private source method that built the query (GetUser, GetAllLocales, Query, GetPageVersionById, GetPageBlocks, GetOrderedBlockIds, …), or the source query's own name when the query was inline in ExecuteAsync. Each input query-handler file produced one query file holding the one or more methods that correspond to its data-access operations; where a single file contained several distinct queries (for example GetPageAccessRuleSetDetailsByPageIdQueryHandler and GetPageRouteLookupQueryHandler) each is a separate method, because the answer form allows only entity and query files and the input file names had to be kept.",
    "No web, repository, file or code-execution tool was used; nothing outside this message was consulted."
  ]
}
```