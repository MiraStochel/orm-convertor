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

    public DateTime CreateDate { get; set; }

    public bool IsArchived { get; set; }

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

    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsUser
{
    public static List<User> Execute(IDbConnection connection, string UserAreaCode, string UniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @UniqueUsername;
            """;

        return connection.Query<User>(sql, new { UserAreaCode, UniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocales
{
    public static List<Locale> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName;
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummaries
{
    public static List<PageBlockType> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT bt.*
            FROM [{{schema}}].[PageBlockType] AS bt
            WHERE bt.IsArchived = 0
            ORDER BY bt.Name;
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutes
{
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d;
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummaries
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT g.GroupName AS Name,
                   g.PageGroupId,
                   g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName;
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummaries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummaries
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT g.*,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] AS i
                    WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName;
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummaries
{
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName;
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageById
{
    public static List<Page> Execute(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @PageId;
            """;

        return connection.Query<Page>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetInheritedClosures.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetInheritedClosures
{
    public static List<PageDirectoryClosure> Execute(IDbConnection connection, int DescendantPageDirectoryId)
    {
        const string sql = """
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @DescendantPageDirectoryId
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC;
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { DescendantPageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryById
{
    public static List<PageDirectory> Execute(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @PageDirectoryId;
            """;

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryInheritedClosures.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryInheritedClosures
{
    public static List<PageDirectoryClosure> Execute(IDbConnection connection, int DescendantPageDirectoryId)
    {
        const string sql = """
            SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance
            FROM [{{schema}}].[PageDirectoryClosure] AS c
            WHERE c.DescendantPageDirectoryId = @DescendantPageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC;
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { DescendantPageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRange
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @PageDirectoryIds;
            """;

        return connection.Query(sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTree.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTree
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[Page] AS p
                    WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] AS d;
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionId
{
    public static List<dynamic> Execute(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT r.PageTemplateRegionId, r.Name
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.PageTemplateId = t.PageTemplateId
            WHERE v.PageVersionId = @PageVersionId
              AND t.IsArchived = 0
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate;
            """;

        return connection.Query(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionId
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @PageVersionId;
            """;

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionForRender.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForRender
{
    public static List<PageVersion> Execute(IDbConnection connection, int PageId, int PageVersionId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND v.PageVersionId = @PageVersionId;
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).ToList();
    }
}
```

FILE: GetPagePublishStatusQueryForRender.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPagePublishStatusQueryForRender
{
    public static List<PageVersion> Execute(IDbConnection connection, int PageId, short PublishStatusQueryId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PageId = @PageId
              AND q.PublishStatusQueryId = @PublishStatusQueryId;
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PublishStatusQueryId }).ToList();
    }
}
```

FILE: GetPageVersionsByPublishStatus.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionsByPublishStatus
{
    public static List<PageVersion> Execute(IDbConnection connection, IEnumerable<int> PageIds, short PublishStatusQueryId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PublishStatusQueryId = @PublishStatusQueryId
              AND q.PageId IN @PageIds;
            """;

        return connection.Query<PageVersion>(sql, new { PageIds, PublishStatusQueryId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIds
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId IN @PageVersionIds;
            """;

        return connection.Query<PageVersionBlock>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageRouteLookupPages.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPages
{
    public static List<Page> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[Page] AS p;
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageVersions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageVersions
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT v.PageId,
                   v.PageVersionId,
                   v.Title,
                   v.WorkFlowStatusId,
                   v.CreateDate,
                   v.ExcludeFromSitemap,
                   v.PageTemplateId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0;
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupTemplates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupTemplates
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT t.PageTemplateId,
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.PageTemplateId = t.PageTemplateId
                                            AND r.IsCustomEntityRegion = 0)
                             THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] AS r
                                          WHERE r.PageTemplateId = t.PageTemplateId
                                            AND r.IsCustomEntityRegion = 1)
                             THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0;
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupAccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupAccessRules
{
    public static List<PageAccessRule> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            ORDER BY r.UserAreaCode, r.RoleId;
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRange
{
    public static List<Page> Execute(IDbConnection connection, IEnumerable<int> PageIds)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
            WHERE q.PublishStatusQueryId = 1 -- PublishStatusQuery.Latest (assumed value)
              AND t.IsArchived = 0
              AND q.PageId IN @PageIds;
            """;

        return connection.Query<Page>(sql, new { PageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsById
{
    public static List<PageTemplate> Execute(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.PageTemplateId = @PageTemplateId;
            """;

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRange
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1
                                              FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId IN @PageVersionBlockIds;
            """;

        return connection.Query(sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRange
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1
                                              FROM [{{schema}}].[PagePublishStatusQuery] AS q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @PageVersionIds;
            """;

        return connection.Query(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsById
{
    public static List<dynamic> Execute(IDbConnection connection, int PageVersionBlockId)
    {
        const string sql = """
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId = @PageVersionBlockId;
            """;

        return connection.Query(sql, new { PageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockOrderedIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockOrderedIds
{
    public static List<dynamic> Execute(IDbConnection connection, int PageVersionId, int PageTemplateRegionId)
    {
        const string sql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionId = @PageVersionId
              AND b.PageTemplateRegionId = @PageTemplateRegionId
            ORDER BY b.Ordering;
            """;

        return connection.Query(sql, new { PageVersionId, PageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageId
{
    public static List<PageVersion> Execute(IDbConnection connection, int PageId, int PageNumber, int PageSize)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PageNumber, PageSize }).ToList();
    }
}
```

FILE: GetRoleCodeLookup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleCodeLookup
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = """
            SELECT r.RoleCode, r.RoleId
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL;
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandById
{
    public static List<dynamic> Execute(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.Email, u.FirstName, u.LastName
            FROM [{{schema}}].[User] AS u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @UserId;
            """;

        return connection.Query(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandById
{
    public static List<dynamic> Execute(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND v.WorkFlowStatusId = 1; -- WorkFlowStatus.Draft (assumed value)
            """;

        return connection.Query(sql, new { PageId }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandById
{
    public static List<dynamic> Execute(IDbConnection connection, int PageVersionBlockId)
    {
        const string sql = """
            SELECT b.*, bt.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @PageVersionBlockId;
            """;

        return connection.Query(sql, new { PageVersionBlockId }).ToList();
    }
}
```

FILE: GetUpdateUserCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandById
{
    public static List<User> Execute(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @UserId;
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserByEmail
{
    public static List<User> Execute(IDbConnection connection, string UserAreaCode, string Email)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.Email = @Email;
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Email }).ToList();
    }
}
```

FILE: GetUserById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserById
{
    public static List<User> Execute(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @UserId;
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserByUniqueUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserByUniqueUsername
{
    public static List<User> Execute(IDbConnection connection, string UserAreaCode, string UniqueUsername)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.UniqueUsername = @UniqueUsername;
            """;

        return connection.Query<User>(sql, new { UserAreaCode, UniqueUsername }).ToList();
    }
}
```

FILE: GetUserEmailById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailById
{
    public static List<dynamic> Execute(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT u.Email
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @UserId;
            """;

        return connection.Query(sql, new { UserId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdPageVersion.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdPageVersion
{
    public static List<PageVersion> Execute(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC;
            """;

        return connection.Query<PageVersion>(sql, new { PageId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table reference in the SQL text is [{{schema}}].[Table]; the translation creates, alters and drops nothing.",
    "Entity classes and query classes use the namespace Cofoundry.Domain.Data, the namespace of the input entities. Each query file holds one static class named after the file, with one method Execute(IDbConnection connection, ...) that returns List<Entity> or List<dynamic>.",
    "Entity classes hold only the columns of their table. Navigation properties, collections, the field-backed navigation getters, and the Obsolete attributes are dropped. Entity column types follow the table: nullable columns are nullable types. User.IsSystemAccount is bool? because the column is nullable and Dapper cannot assign NULL to a non-nullable value type.",
    "Input property names are kept. Two of them differ from their columns: ImageAsset.DefaultAnchorLocation (column ImageCropAnchorLocationId) and PageGroup.ParentGroupId (column ParentPageGroupId). The query files alias these columns; Dapper does not map them to the entity properties automatically, so an entity-typed query on those tables would leave them unset. No query in this translation returns those two entities as typed rows.",
    "Map files (*Map.cs) and CofoundryDbContext.cs are not emitted: they have no Dapper equivalent and the rules forbid configuration. Their facts (schema, table names, keys, lengths, trigger names, IsUtc, char types, column names) are carried by the entity types and the SQL text. Triggers are not used by reads and are not reproduced.",
    "Include and navigation data is not loaded. Dapper returns the columns of the main table, and columns of other tables only where a query selects them explicitly (for example Creator is not loaded; NumPages, the template flags and the block type FileName are selected). Collection includes (PageBlockTemplates, AccessRules, PageDirectoryLocales, PageTags, PageDirectory regions and similar) are not loaded by separate queries; the row sets of the main entities are unaffected.",
    "Joins that EF generated from filters over navigations (for example Where(v => !v.PageTemplate.IsArchived)) are written as INNER JOIN, which is equivalent because the foreign keys are required and enforced.",
    "Handlers with several database reads are split into one query file per read. Identical SQL is shared by one file: GetPageById (Page by id, also used by the update-page handlers), GetPageDirectoryById (also used by the directory access and update handlers), GetUserById (also used by the detail, micro summary and summary handlers), GetPageVersionForRender (also used by the render-summary handler), GetPagePublishStatusQueryForRender (also used by the render-summary handler), GetPageVersionBlocksByPageVersionId (also used by the render-details handler).",
    "The EF code that is commented out in the input is translated from its commented intent, because the active code is incomplete: the regions of GetPageRegionDetailsByPageVersionId, the publish-status branch of GetPageRenderDetailsById and GetPageRenderSummaryById, and the page lookup of GetPageRenderDetailsByIdRange. The count query in GetPageTemplateDetailsById and the custom template lookup in GetPageVersionBlockRenderDetailsById (always null in the input) are not translated.",
    "Enum values not present in the input are assumed: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, PublishStatusQuery.Latest = 1. They are written as literals in the SQL with a comment. A caller that uses other values must change them.",
    "PublishStatusQueryId is a short parameter that carries the caller's conversion of the PublishStatusQuery enum to its smallint value.",
    "The extension methods FilterActive, FilterByStatus, FilterByPageId and FilterByPageVersionId are not in the input. FilterActive is assumed to mean PageTemplate.IsArchived = 0. FilterByStatus is assumed to mean equality on PagePublishStatusQuery.PublishStatusQueryId, with no execution-date condition, since the execution date is not translated.",
    "FirstOrDefault queries are translated as SELECT TOP (1) only where the filter does not guarantee one row (AuthenticateUserCredentialsUser, GetPageDetailsByIdPageVersion). Where the primary key guarantees at most one row, no TOP is used. SingleOrDefault queries return a list; the exception EF raises for several rows is not reproduced, and the caller reads the list.",
    "Paging for GetPageVersionSummariesByPageId assumes the base paged query has PageNumber (1-based) and PageSize properties; the count query behind ToPagedResultAsync is not translated.",
    "The email normalization (NormalizeEmail) and the username uniquification (UniquifyUsername) are performed by the caller before the query methods are called, so GetUserByEmail receives the normalized email and GetUserByUniqueUsername receives the unique username.",
    "Permission checks, caches, mappers, query executors, domain repositories and other non-database steps (for example HasExceededMaxAuthenticationAttempts, GetPageRouteById, GetAllPageBlockTypeSummaries called from other handlers) are not translated; only the database reads are.",
    "Boolean predicates on bit columns are written as = 0 or = 1; boolean results computed in the SQL are CAST(... AS bit). ORDER BY expressions that EF computed on the C# side are written in SQL; ties are not ordered deterministically in either version.",
    "Lists are passed to IN clauses as IEnumerable<int> parameters, which Dapper expands; an empty list yields no rows, as EF's Contains does.",
    "Method parameters are named after the PascalCase properties and locals that the EF code used (for example UserAreaCode, UniqueUsername, PageId, PageVersionId, PageIds).",
    "Dapper runs with its defaults; the caller provides the open SqlConnection and its command timeout."
  ]
}
```