FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

public class ImageAsset
{
    public int ImageAssetId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileNameOnDisk { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string VerificationToken { get; set; } = string.Empty;
    public int WidthInPixels { get; set; }
    public int HeightInPixels { get; set; }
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
namespace Cofoundry.Domain.Data;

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
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int? ParentGroupId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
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
namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public int PageTemplateId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreateDate { get; set; }
    public string FullPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? CustomEntityDefinitionCode { get; set; }
    public string? CustomEntityModelType { get; set; }
    public int PageTypeId { get; set; }
    public bool IsArchived { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }
    public int PageTemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public bool IsCustomEntityRegion { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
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
namespace Cofoundry.Domain.Data;

public class PageVersionBlock
{
    public int PageVersionBlockId { get; set; }
    public int PageVersionId { get; set; }
    public int PageTemplateRegionId { get; set; }
    public int PageBlockTypeId { get; set; }
    public string SerializedData { get; set; } = string.Empty;
    public int Ordering { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int? PageBlockTypeTemplateId { get; set; }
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
    public bool? IsSystemAccount { get; set; }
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
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = @"
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = @"
            SELECT bt.*
            FROM [{{schema}}].[PageBlockType] AS bt
            WHERE bt.IsArchived = 0
            ORDER BY bt.Name";

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d";

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.GroupName AS Name, g.PageGroupId AS PageGroupId, g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.*,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = g.CreatorId
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_ExecuteAsync
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @pageId";

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT c.*
            FROM [{{schema}}].[Page] AS p
            INNER JOIN [{{schema}}].[PageDirectoryClosure] AS c ON c.DescendantPageDirectoryId = p.PageDirectoryId
            WHERE p.PageId = @pageId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC";

        return connection.Query<PageDirectoryClosure>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_ExecuteAsync
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @pageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_MapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC";

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = @"
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @pageDirectoryIds";

        return connection.Query(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.*,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = d.CreatorId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageAsync
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocksAsync
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = @"
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId IN @pageVersionIds";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPagesAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPagesAsync
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p";

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersionsAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersionsAsync
{
    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate,
                   v.ExcludeFromSitemap, v.PageTemplateId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplatesAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplatesAsync
{
    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.PageTemplateId,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
                             THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
                             THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRulesAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRulesAsync
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId";

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> QueryPages(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = 1
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds";

        return connection.Query<Page>(sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        const string sql = @"
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.PageTemplateId = @pageTemplateId";

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = @"
            SELECT m.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS m
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = m.PageVersionId
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = m.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND m.PageVersionBlockId IN @pageVersionBlockIds";

        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId";

        return connection.Query(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = @"
            SELECT m.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] AS m
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = m.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND m.PageVersionId = @pageVersionId
              AND m.PageTemplateRegionId = @pageTemplateRegionId
            ORDER BY m.Ordering";

        return connection.Query(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = @"
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @pageVersionIds";

        return connection.Query(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> Query(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> GetRoleCodesAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT r.*
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL";

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email, u.FirstName, u.LastName
            FROM [{{schema}}].[User] AS u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = 1";

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id";

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @id";

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.Email = @email";

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string username)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.UniqueUsername = @username";

        return connection.Query<User>(sql, new { userAreaCode, username }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> GetUserEmail(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email AS Email
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] with brackets, because User is a reserved word in T-SQL. Tables are read only; no DDL is produced.",
    "Entity classes keep the input property names and carry only the columns; navigation properties, collections, methods, EF attributes and the Obsolete attributes are dropped. Column types follow the SQL: nullable columns are nullable, so User.IsSystemAccount is bool? where the input has bool.",
    "Dapper maps columns to properties by name. Where the input property name differs from the column (PageGroup.ParentGroupId maps to ParentPageGroupId; ImageAsset.DefaultAnchorLocation maps to ImageCropAnchorLocationId), the SQL aliases the column. The ImageAsset entity is not read by any translated query.",
    "Include() calls are not translated. The principal rows, their filters, orders and projections are kept; navigated data is not returned. Where an Include was a required reference (Creator, Role, PageTemplate and similar), an inner join was kept only where the source also filtered or projected through it.",
    "Predicate !u.IsSystemAccount is written as IsSystemAccount = 0, so rows with a NULL IsSystemAccount are excluded, which is what EF's negated bool comparison does on a nullable column (assumed).",
    "Enum values not present in the input are assumed: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, PublishStatusQuery.Latest = 1. They are literals in the SQL; the caller must check them against the enums.",
    "Methods of the source files are kept as their active database access; each query file has one public static class named after its handler (or Handler_Method where a handler has several queries) and one public static method. Methods return List<T>, and FirstOrDefault becomes a TOP (1) query returning a list; the caller takes the first element.",
    "Projections (Select with new { ... }) are returned as List<dynamic> with aliases taken from the source projection names. Creator and other navigation values in those projections are not returned; only the join that the required foreign key implies is kept (GetAllPageGroupSummaries, GetPageDirectoryTree).",
    "Source query parameters are named after the source query properties (pageId, pageDirectoryIds, userAreaCode and so on). Nullable source parameters such as PageVersionId are typed int here; the caller supplies a value.",
    "GetUserMicroSummaryByEmail: the caller must pass the email already normalized as the handler's _userDataFormatter.NormalizeEmail would. GetUserMicroSummaryByUsername: the parameter username must be the value returned by UniquifyUsername, which the handler compares against UniqueUsername. The translation normalizes nothing.",
    "IEnumerable<int> parameters are expanded by Dapper into IN lists; an empty list gives no rows, as EF's Contains does.",
    "Not translated because the active code is commented out or does not compile: GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync (commented, and the active code returns an undefined dbRegions); GetPageRenderDetailsByIdQueryHandler status branch (commented, and the active code uses an undefined queryResult); GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync (commented, and the active code uses an undefined dbResults); GetPageRenderSummaryByIdQueryHandler status branch (commented, no active code); GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate (commented). The handlers that depend on them are therefore only partly translated.",
    "GetPageVersionSummariesByPageIdQueryHandler pages its rows with ToPagedResultAsync, whose paging properties are not in the input. The translation returns the full ordered list; the caller must apply paging, and no OFFSET/FETCH is written.",
    "Filters applied through extension methods not present in the input (FilterActive, FilterByStatus, FilterByPageId and similar) are not translated, because their definitions are unknown; only the visible predicates are kept.",
    "GetPageRenderDetailsByIdQueryHandler and GetPageVersionBlockRenderDetailsByIdQueryHandler and the other two-step handlers become separate queries that the caller runs in sequence; the second query's parameters come from the first query's result (for example pageVersionId from the page version).",
    "GetPageAccessRuleSetDetailsByPageIdQueryHandler and GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler: the inherited-rules query for a page joins Page to PageDirectoryClosure, which gives the same rows as the two-step EF code.",
    "Command, authentication-log and other non-query handlers (LogSuccessfulAuthenticationCommand, LogFailedAuthenticationAttemptCommand, HasExceededMaxAuthenticationAttemptsQuery, GetPageRouteByIdQuery and the like) are not part of the input's query code, or are writes, and are not translated.",
    "CofoundryDbContext.cs and the *Map.cs entity configuration files have no Dapper counterpart and no file is generated for them. Their table names, schema, keys and column names are reflected in the SQL; their IsUtc, HasMaxLength, IsCharType, trigger and value-generation settings have no effect on reads.",
    "Dapper runs synchronously here, as Query and Query<T>; the handlers' async signatures are not kept, because the required shape is List<TRow>. Dapper's default type map is used with no custom handlers.",
    "char(n) columns (UserAreaCode, PermissionCode, VerificationToken and others) are returned padded to their length, as EF returns them; no trimming is added.",
    "Timestamps are datetime2 values read as DateTime without conversion; the server and process are in UTC as stated by the caller."
  ]
}
```