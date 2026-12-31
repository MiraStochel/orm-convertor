FILE: EmailDomain.cs | CSharpEntity
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
namespace Cofoundry.Domain.Data;

public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }
    public int DescendantPageDirectoryId { get; set; }
    public int Distance { get; set; }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity
```cs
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
```cs
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }
    public int Depth { get; set; }
    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity
```cs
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
```cs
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
```cs
namespace Cofoundry.Domain.Data;

public class PagePublishStatusQuery
{
    public int PageId { get; set; }
    public short PublishStatusQueryId { get; set; }
    public int PageVersionId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity
```cs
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
```cs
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
```cs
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
```cs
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
```cs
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
```cs
namespace Cofoundry.Domain.Data;

public class Permission
{
    public int PermissionId { get; set; }
    public string? EntityDefinitionCode { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
}
```

FILE: Role.cs | CSharpEntity
```cs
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
```cs
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity
```cs
namespace Cofoundry.Domain.Data;

public class Tag
{
    public int TagId { get; set; }
    public string TagText { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
}
```

FILE: User.cs | CSharpEntity
```cs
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
```cs
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> GetUserAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        var sql = """
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        var sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName
            """;

        return connection.Query<Locale>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        var sql = """
            SELECT p.*
            FROM [{{schema}}].[PageBlockType] AS p
            WHERE p.IsArchived = 0
            ORDER BY p.Name
            """;

        return connection.Query<PageBlockType>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        var sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            """;

        return connection.Query<PageDirectory>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        var sql = """
            SELECT
                g.GroupName AS Name,
                g.PageGroupId,
                g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        var sql = """
            SELECT
                g.PageGroupId,
                g.GroupName,
                g.ParentPageGroupId AS ParentGroupId,
                g.CreateDate,
                g.CreatorId,
                c.UserId AS Creator_UserId,
                c.FirstName AS Creator_FirstName,
                c.LastName AS Creator_LastName,
                c.DisplayName AS Creator_DisplayName,
                c.Email AS Creator_Email,
                c.Username AS Creator_Username,
                c.UserAreaCode AS Creator_UserAreaCode,
                c.IsSystemAccount AS Creator_IsSystemAccount,
                (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS gi WHERE gi.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] AS g
            LEFT JOIN [{{schema}}].[User] AS c ON c.UserId = g.CreatorId
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        var sql = """
            SELECT p.*
            FROM [{{schema}}].[PageTemplate] AS p
            WHERE p.IsArchived = 0
            ORDER BY p.FileName
            """;

        return connection.Query<PageTemplate>(sql, new { }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int pageId)
    {
        var sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.MapInheritedRules.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        var sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
              )
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionByIdAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int pageDirectoryId)
    {
        var sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.MapInheritedRules.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        var sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
              )
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        var sql = """
            SELECT
                d.PageDirectoryId AS RootEntityId,
                COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        var sql = """
            SELECT
                d.PageDirectoryId,
                d.ParentPageDirectoryId,
                d.Name,
                d.UrlPath,
                d.AccessRuleViolationActionId,
                d.UserAreaCodeForSignInRedirect,
                d.CreateDate,
                d.CreatorId,
                c.UserId AS Creator_UserId,
                c.FirstName AS Creator_FirstName,
                c.LastName AS Creator_LastName,
                c.DisplayName AS Creator_DisplayName,
                c.Email AS Creator_Email,
                c.Username AS Creator_Username,
                c.UserAreaCode AS Creator_UserAreaCode,
                (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] AS d
            LEFT JOIN [{{schema}}].[User] AS c ON c.UserId = d.CreatorId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<dynamic> GetRegionsAsync(IDbConnection connection, int pageVersionId)
    {
        var sql = """
            SELECT
                r.PageTemplateRegionId,
                r.Name
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r
                ON r.PageTemplateId = t.PageTemplateId
            WHERE v.PageVersionId = @pageVersionId
              AND t.IsArchived = 0
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.GetPageVersionBlocksAsync.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        var sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            WHERE b.PageVersionId = @pageVersionId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageBlockType] AS t
                  WHERE t.PageBlockTypeId = b.PageBlockTypeId
                    AND t.IsArchived = 0
              )
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int publishStatus, int? pageVersionId)
    {
        var sql = """
            IF @publishStatus = 3
            BEGIN
                SELECT TOP (1) v.*
                FROM [{{schema}}].[PageVersion] AS v
                INNER JOIN [{{schema}}].[PageTemplate] AS t
                    ON t.PageTemplateId = v.PageTemplateId
                WHERE t.IsArchived = 0
                  AND v.PageId = @pageId
                  AND v.PageVersionId = @pageVersionId;
            END
            ELSE
            BEGIN
                SELECT TOP (1) v.*
                FROM [{{schema}}].[PagePublishStatusQuery] AS q
                INNER JOIN [{{schema}}].[PageVersion] AS v
                    ON v.PageVersionId = q.PageVersionId
                   AND v.PageId = q.PageId
                INNER JOIN [{{schema}}].[PageTemplate] AS t
                    ON t.PageTemplateId = v.PageTemplateId
                WHERE q.PageId = @pageId
                  AND q.PublishStatusQueryId = @publishStatus
                  AND t.IsArchived = 0;
            END
            """;

        return connection.Query<PageVersion>(sql, new { pageId, publishStatus, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.GetPageBlocksAsync.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int pageVersionId)
    {
        var sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            WHERE b.PageVersionId = @pageVersionId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageBlockType] AS t
                  WHERE t.PageBlockTypeId = b.PageBlockTypeId
                    AND t.IsArchived = 0
              )
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersion> GetPagesAsync(IDbConnection connection, int publishStatus, IEnumerable<int> pageIds)
    {
        var sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v
                ON v.PageVersionId = q.PageVersionId
               AND v.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = @publishStatus
              AND q.PageId IN @pageIds
              AND t.IsArchived = 0
            """;

        return connection.Query<PageVersion>(sql, new { publishStatus, pageIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.GetPageBlocksAsync.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> versionIds)
    {
        var sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            WHERE b.PageVersionId IN @versionIds
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageBlockType] AS t
                  WHERE t.PageBlockTypeId = b.PageBlockTypeId
                    AND t.IsArchived = 0
              )
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> QueryPageAsync(IDbConnection connection, int pageId, int publishStatus, int? pageVersionId)
    {
        var sql = """
            IF @publishStatus = 3
            BEGIN
                SELECT TOP (1) v.*
                FROM [{{schema}}].[PageVersion] AS v
                INNER JOIN [{{schema}}].[PageTemplate] AS t
                    ON t.PageTemplateId = v.PageTemplateId
                WHERE t.IsArchived = 0
                  AND v.PageId = @pageId
                  AND v.PageVersionId = @pageVersionId;
            END
            ELSE
            BEGIN
                SELECT TOP (1) v.*
                FROM [{{schema}}].[PagePublishStatusQuery] AS q
                INNER JOIN [{{schema}}].[PageVersion] AS v
                    ON v.PageVersionId = q.PageVersionId
                   AND v.PageId = q.PageId
                INNER JOIN [{{schema}}].[PageTemplate] AS t
                    ON t.PageTemplateId = v.PageTemplateId
                WHERE q.PageId = @pageId
                  AND q.PublishStatusQueryId = @publishStatus
                  AND t.IsArchived = 0;
            END
            """;

        return connection.Query<PageVersion>(sql, new { pageId, publishStatus, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<Page> GetPagesAsync(IDbConnection connection)
    {
        var sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            """;

        return connection.Query<Page>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.GetPageVersionsAsync.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<dynamic> GetPageVersionsAsync(IDbConnection connection)
    {
        var sql = """
            SELECT
                v.PageId,
                v.PageVersionId,
                v.Title,
                v.WorkFlowStatusId,
                v.CreateDate,
                v.ExcludeFromSitemap,
                v.PageTemplateId
            FROM [{{schema}}].[PageVersion] AS v
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageTemplate] AS t
                WHERE t.PageTemplateId = v.PageTemplateId
                  AND t.IsArchived = 0
            )
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.GetPageTemplatesAsync.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<dynamic> GetPageTemplatesAsync(IDbConnection connection)
    {
        var sql = """
            SELECT
                t.PageTemplateId,
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS r
                    WHERE r.PageTemplateId = t.PageTemplateId
                      AND r.IsCustomEntityRegion = 0
                ) THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PageTemplateRegion] AS r
                    WHERE r.PageTemplateId = t.PageTemplateId
                      AND r.IsCustomEntityRegion = 1
                ) THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.GetAccessRulesAsync.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<PageAccessRule> GetAccessRulesAsync(IDbConnection connection)
    {
        var sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId
            """;

        return connection.Query<PageAccessRule>(sql, new { }).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> QueryPages(IDbConnection connection, IEnumerable<int> pageIds)
    {
        var sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v
                ON v.PageVersionId = q.PageVersionId
               AND v.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] AS p
                ON p.PageId = q.PageId
            WHERE q.PublishStatusQueryId = 0
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds
            """;

        return connection.Query<Page>(sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection, int pageTemplateId)
    {
        var sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.PageTemplateId = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.Count.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<dynamic> ExecuteAsyncCount(IDbConnection connection, int pageTemplateId)
    {
        var sql = """
            SELECT COUNT(DISTINCT v.PageId) AS NumPages
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageTemplateId = @pageTemplateId
            """;

        return connection.Query<dynamic>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        var sql = """
            SELECT
                b.PageVersionBlockId AS ChildEntityId,
                v.PageId AS RootEntityId,
                v.Title AS RootEntityTitle,
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS q
                    WHERE q.PageVersionId = v.PageVersionId
                ) THEN 0 ELSE 1 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageVersion] AS v
                ON v.PageVersionId = b.PageVersionId
            WHERE b.PageVersionBlockId IN @pageVersionBlockIds
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageBlockType] AS t
                  WHERE t.PageBlockTypeId = b.PageBlockTypeId
                    AND t.IsArchived = 0
              )
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        var sql = """
            SELECT
                b.*,
                t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @pageVersionBlockId
              AND t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.GetOrderedBlockIds.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static partial class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        var sql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] AS b
            WHERE b.PageVersionId = @pageVersionId
              AND b.PageTemplateRegionId = @pageTemplateRegionId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageBlockType] AS t
                  WHERE t.PageBlockTypeId = b.PageBlockTypeId
                    AND t.IsArchived = 0
              )
            ORDER BY b.Ordering
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        var sql = """
            SELECT
                v.PageVersionId AS ChildEntityId,
                v.PageId AS RootEntityId,
                v.Title AS RootEntityTitle,
                CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[PagePublishStatusQuery] AS q
                    WHERE q.PageVersionId = v.PageVersionId
                ) THEN 0 ELSE 1 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        var sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageId = @id
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageTemplate] AS t
                  WHERE t.PageTemplateId = v.PageTemplateId
                    AND t.IsArchived = 0
              )
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<dynamic> GetRoleCodesAsync(IDbConnection connection)
    {
        var sql = """
            SELECT r.RoleCode, r.RoleId
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int userId)
    {
        var sql = """
            SELECT
                u.Email,
                u.FirstName,
                u.LastName
            FROM [{{schema}}].[User] AS u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT
                v.MetaDescription,
                v.OpenGraphDescription,
                v.OpenGraphImageId,
                v.OpenGraphTitle,
                v.PageId,
                CAST(CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS bit) AS ShowInSiteMap,
                v.Title
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = 1
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT
                b.*,
                t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t
                ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int id)
    {
        var sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        var sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string email)
    {
        var sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.Email = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        var sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        var sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, int userId)
    {
        var sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```cs
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> RunAdditionalValidationAsync(IDbConnection connection, int userId)
    {
        var sql = """
            SELECT u.Email
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only scalar table columns are represented on entity classes; navigation properties, collection properties and domain methods are omitted because Dapper maps result columns, not EF navigation graphs.",
    "Includes and ThenIncludes are treated as EF materialization concerns and do not change the root rows returned by the corresponding EF query; therefore the translated queries select the root entity rows and apply only filters that depend on related tables.",
    "Each distinct database access expression in the supplied handlers is translated as a query method. Methods that share a source handler class are emitted as partial static-class declarations in the namespace of the entity classes.",
    "For inline EF queries, method parameter names are the primitive values used by the query (for example pageId, pageIds, userAreaCode and uniqueUsername); private helper method parameter names are retained where present.",
    "Projection queries return List<dynamic> with aliases matching the projection property names where the source projection names them.",
    "External values supplied by repositories rather than by the database (for example EntityDefinitionCode and EntityDefinitionName on RootEntityMicroSummary projections) are not fabricated in SQL and are therefore omitted from those dynamic rows.",
    "Where navigation-property objects were projected, the dynamic row contains flattened columns, with joined User columns prefixed by Creator_ to avoid duplicate column names.",
    "The numeric enum values used in SQL are assumed to be WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, PublishStatusQuery.Latest = 0 and PublishStatusQuery.SpecificVersion = 3, based on the usages visible in the supplied code.",
    "FilterByStatus is translated as a filter on PagePublishStatusQuery.PublishStatusQueryId; the execution date argument is not applied because no date-dependent SQL expression is visible in the supplied source.",
    "The two direct EF queries in GetPageTemplateDetailsByIdQueryHandler (the template query and the commented distinct-page count) are emitted separately; the second method is named ExecuteAsyncCount because the source provides no method name for it.",
    "For queries whose source returns SingleOrDefault or FirstOrDefault, uniqueness is assumed for primary-key and unique-column lookups; FirstOrDefault queries use TOP (1), while SingleOrDefault queries retain all matching rows for Dapper to return as a list."
  ]
}
```