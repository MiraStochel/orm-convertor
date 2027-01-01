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

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    public string FileExtension { get; set; } = string.Empty;

    public long FileSizeInBytes { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int? DefaultAnchorLocation { get; set; }

    public int UpdaterId { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime FileUpdateDate { get; set; }

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;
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

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }

    public int Ordering { get; set; }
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

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string PublishStatusCode { get; set; } = string.Empty;

    public DateTime? PublishDate { get; set; }

    public DateTime? LastPublishDate { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }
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

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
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

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public string? Description { get; set; }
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

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }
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

    public string FullUrlPath { get; set; } = string.Empty;

    public int Depth { get; set; }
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

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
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

    public int? PageBlockTypeTemplateId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }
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

    public string? Name { get; set; }
}
```

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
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

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> GetAllPageBlockTypes(IDbConnection connection)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageBlockType] AS b
            WHERE b.IsArchived = 0
            ORDER BY b.Name
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> GetAllPageDirectories(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.GroupName AS Name, g.PageGroupId, g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId AS ParentGroupId, g.CreateDate, g.CreatorId,
                   c.*,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = g.CreatorId
            ORDER BY g.GroupName
            """;

        return connection.Query<PageGroup, User, int, object>(
                sql,
                (group, creator, numPages) => new { PageGroup = group, Creator = creator, NumPages = numPages },
                splitOn: "UserId,NumPages")
            .Cast<dynamic>()
            .ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> GetAllPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> GetPageById(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetInheritedRulesQuery
{
    public static List<PageDirectoryClosure> GetInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> GetPageDirectoryById(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsInheritedRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsInheritedRulesQuery
{
    public static List<PageDirectoryClosure> GetInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (
                  SELECT 1
                  FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                  WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    private const int DraftWorkFlowStatusId = 1;
    private const int PublishedWorkFlowStatusId = 2;

    public static List<PageVersion> GetLatestPageVersionByPageId(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = @publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;

        return connection.Query<PageVersion>(sql, new
        {
            pageId,
            draftWorkFlowStatusId = DraftWorkFlowStatusId,
            publishedWorkFlowStatusId = PublishedWorkFlowStatusId
        }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageDirectoryMicroSummaries(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   c.*,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = d.CreatorId
            """;

        return connection.Query<PageDirectory, User, int, object>(
                sql,
                (directory, creator, numPages) => new { PageDirectory = directory, Creator = creator, NumPages = numPages },
                splitOn: "UserId,NumPages")
            .Cast<dynamic>()
            .ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static List<dynamic> GetPageRegionDetails(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT r.PageTemplateRegionId, r.Name
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.PageTemplateId = t.PageTemplateId
            WHERE v.PageVersionId = @pageVersionId
              AND t.IsArchived = 0
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> GetPageVersionForRender(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdPublishStatusQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdPublishStatusQuery
{
    public static List<PageVersion> GetPageVersionForRenderByPublishStatus(IDbConnection connection, int pageId, short publishStatus)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PageId = @pageId
              AND q.PublishStatusQueryId = @publishStatus
            """;

        return connection.Query<PageVersion>(sql, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdsQuery
{
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQuery
{
    public static List<PageVersion> GetPageVersionsForRender(IDbConnection connection, IEnumerable<int> pageIds, short publishStatus)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PublishStatusQueryId = @publishStatus
              AND q.PageId IN @pageIds
            """;

        return connection.Query<PageVersion>(sql, new { pageIds, publishStatus }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQuery
{
    public static List<PageVersion> GetPageVersionForSummary(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdPublishStatusQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdPublishStatusQuery
{
    public static List<PageVersion> GetPageVersionForSummaryByPublishStatus(IDbConnection connection, int pageId, short publishStatus)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PageId = @pageId
              AND q.PublishStatusQueryId = @publishStatus
            """;

        return connection.Query<PageVersion>(sql, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageRouteLookupPagesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPagesQuery
{
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageVersionsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageVersionsQuery
{
    public static List<dynamic> GetPageVersions(IDbConnection connection)
    {
        const string sql = """
            SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageTemplatesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageTemplatesQuery
{
    public static List<dynamic> GetPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT t.PageTemplateId,
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0)
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions,
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                       WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1)
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupAccessRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupAccessRulesQuery
{
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    private const short LatestPublishStatusQueryId = 1;

    public static List<Page> GetPagesByPublishStatus(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = @publishStatusQueryId
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds
            """;

        return connection.Query<Page>(sql, new { publishStatusQueryId = LatestPublishStatusQueryId, pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static List<PageTemplate> GetPageTemplateById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.PageTemplateId = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionBlockMicroSummaries(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId)
                   THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId IN @pageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> GetPageVersionBlockWithFileName(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsOrderedBlockIdsQuery
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
              AND b.PageTemplateRegionId = @pageTemplateRegionId
            ORDER BY b.Ordering
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionMicroSummaries(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CASE WHEN EXISTS (
                       SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId)
                   THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    private const int DraftWorkFlowStatusId = 1;

    public static List<PageVersion> GetPageVersionsByPageId(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        int skip = (pageNumber - 1) * pageSize;
        int take = pageSize;

        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = @draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """;

        return connection.Query<PageVersion>(sql, new
        {
            pageId,
            draftWorkFlowStatusId = DraftWorkFlowStatusId,
            skip,
            take
        }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static List<dynamic> GetRoleCodes(IDbConnection connection)
    {
        const string sql = """
            SELECT r.RoleCode, r.RoleId
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static List<dynamic> GetCurrentUserForUpdate(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email, u.FirstName, u.LastName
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

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static List<Page> GetPageForAccessRuleSetUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandRulesQuery
{
    public static List<PageAccessRule> GetPageAccessRules(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            WHERE r.PageId = @pageId
            """;

        return connection.Query<PageAccessRule>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    public static List<Page> GetPageForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandTagsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandTagsQuery
{
    public static List<dynamic> GetPageTagTexts(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT t.TagText
            FROM [{{schema}}].[PageTag] AS pt
            INNER JOIN [{{schema}}].[Tag] AS t ON t.TagId = pt.TagId
            WHERE pt.PageId = @pageId
            ORDER BY t.TagText
            """;

        return connection.Query<dynamic>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static List<PageDirectory> GetPageDirectoryForAccessRuleSetUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandRulesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandRulesQuery
{
    public static List<PageDirectoryAccessRule> GetPageDirectoryAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.PageDirectoryId = @pageDirectoryId
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static List<PageDirectory> GetPageDirectoryForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    private const int DraftWorkFlowStatusId = 1;

    public static List<PageVersion> GetPageDraftVersion(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = @draftWorkFlowStatusId
            """;

        return connection.Query<PageVersion>(sql, new { id, draftWorkFlowStatusId = DraftWorkFlowStatusId }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> GetPageVersionBlockForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id
            """;

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> GetUserForUpdate(IDbConnection connection, int id)
    {
        const string sql = """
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

FILE: GetUserDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static List<User> GetUserById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> GetUserByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.Email = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static List<User> GetUserById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    public static List<User> GetUserById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    public static List<dynamic> GetUserEmail(IDbConnection connection, int userId)
    {
        const string sql = """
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
  "model": "Claude, a large language model by Anthropic; exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes mirror the input properties and carry all columns of their tables; nullable columns are nullable in C#; User.IsSystemAccount is bool? because the column is bit NULL; UserArea.Name is string? because the column is NULL.",
    "The two column-name mismatches keep the input property names and are resolved in SQL with aliases: ImageAsset.DefaultAnchorLocation reads ImageCropAnchorLocationId, and PageGroup.ParentGroupId reads ParentPageGroupId. No entity has a property named after the source column in these two cases.",
    "The input predicate !u.IsSystemAccount on a nullable bit is translated as IsSystemAccount = 0, so rows with NULL are excluded, as they would be by EF's comparison with bit 0.",
    "Navigation properties and Include() collections are not returned by the Dapper methods. Only root rows are returned, plus navigation values that the handler selects into a projection (Creator and NumPages in GetAllPageGroupSummaries and GetPageDirectoryTree, which use Dapper multi-mapping). Navigations that the handler only includes (for example PageBlockType.PageBlockTemplates, Page.AccessRules, PageVersion.PageTemplate.PageTemplateRegions, User.Creator and User.Role in the user queries) are not loaded; the caller must load them with its own queries.",
    "The 'FilterActive' extension, which the commented EF code uses, is taken to mean !PageTemplate.IsArchived, because the active handler code repeats that filter explicitly.",
    "'FilterByStatus' is taken to mean equality on PagePublishStatusQuery.PublishStatusQueryId with the numeric value of PublishStatusQuery. The date argument (executionContext.ExecutionDate) is not used, because the lookup table is maintained at publish time. The PublishStatus parameter is typed short because the input casts it to short.",
    "The constant WorkFlowStatus.Draft is taken as 1 and WorkFlowStatus.Published as 2. These values are not given in the input and must be checked against the WorkFlowStatus enum.",
    "The constant PublishStatusQuery.Latest is taken as 1 for GetPageSummariesByIdRangeQuery. This value is not given in the input and must be checked against the PublishStatusQuery enum.",
    "GetPageVersionSummariesByPageIdQuery paging is assumed to use PageNumber (1-based) and PageSize, passed as pageNumber and pageSize. The source paged query is not shown, so this is an assumption. The total count that ToPagedResultAsync may compute is not translated.",
    "Handler code that is commented out in the input (GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, GetPageRenderDetailsByIdQueryHandler status branch, GetPageRenderSummaryByIdQueryHandler status branch, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, GetPageRenderDetailsByIdQueryHandler specific-version branch is live) is translated from the commented EF intent. The live code in those handlers does not compile (undefined variables such as dbRegions, queryResult and dbResults, and an unassigned result), so the commented intent is the only usable definition.",
    "Methods that the spec's Dapper form requires to return a list return List<T> even for single-row handlers (FirstOrDefault, SingleOrDefault); the caller takes the first element. Where the handler used FirstOrDefault without ORDER BY, the SQL uses TOP (1) and no order.",
    "Scalar helper reads (ordered block ids, email, user id lists) are returned as List<dynamic> projections so that every method returns a list.",
    "The ORDER BY of tag texts in GetUpdatePageCommandTagsQuery is done in SQL; the handler's C# OrderBy may give a slightly different order under different collations, but the rows are the same.",
    "The GetAllPageGroupMicroSummaries projection names its columns Name, PageGroupId and ParentGroupId to match the input projection.",
    "CofoundryDbContext.cs and the *Map.cs configuration files have no Dapper counterpart and produce no file. Their facts are carried by table names (with {{schema}}), column names, column nullability, string lengths (not enforced by Dapper), the ImageCropAnchorLocationId and ParentPageGroupId column names, and the primary keys. The triggers (HasTrigger) are not needed for reading and are not translated.",
    "Handler code that is not a database read is not translated: calls to IQueryExecutor, to mappers (IActiveLocaleMapper, IPageDirectoryRouteMapper and others), to caches, to EntityDefinitionRepository, UserAreaDefinitionRepository, IInternalRoleRepository, IDomainRepository commands and queries, PermissionValidationService, and the in-memory projections, dictionaries and ordering after the reads.",
    "The GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate method is commented out in the input and is not translated. Its query of PageBlockTypeTemplate by id is not in the source as live code.",
    "The [Obsolete] attributes on the input entities and queries are not carried over, to avoid compiler warnings.",
    "All SQL uses the table names given in the database listing, bracketed, with {{schema}} as the schema. No table attribute is written on the entity classes, because Dapper does not need one.",
    "The GetRoleDetailsByRoleCodeQuery lookup is returned as all role codes and ids, and the caller builds the dictionary and calls the role repository. The roleCode parameter is not used in SQL and is not a parameter of the method."
  ]
}
```