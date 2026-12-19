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

    public bool IsCustomEntityRegion { get; set; }

    public DateTime CreateDate { get; set; }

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

FILE: GetUserForAuthentication.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserForAuthenticationQuery
{
    public static List<User> GetUserForAuthentication(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @userAreaCode
              AND IsSystemAccount = 0
              AND DeletedDate IS NULL
              AND DeactivatedDate IS NULL
              AND UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocales.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Locale]
            WHERE IsActive = 1
            ORDER BY LocaleName
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummaries.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageBlockType]
            WHERE IsArchived = 0
            ORDER BY Name
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutes.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummaries.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.GroupName AS Name,
                   g.PageGroupId,
                   g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummaries.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.PageGroupId,
                   g.GroupName,
                   g.ParentPageGroupId AS ParentGroupId,
                   g.CreateDate,
                   g.CreatorId,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] i
                    WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE IsArchived = 0
            ORDER BY FileName
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageByIdQuery
{
    public static List<Page> GetPageById(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE PageId = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetInheritedPageAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageAccessRulesQuery
{
    public static List<PageDirectoryClosure> GetInheritedPageAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryByIdQuery
{
    public static List<PageDirectory> GetPageDirectoryById(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetInheritedPageDirectoryAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetInheritedPageDirectoryAccessRulesQuery
{
    public static List<PageDirectoryClosure> GetInheritedPageDirectoryAccessRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT c.*
            FROM [{{schema}}].[PageDirectoryClosure] c
            WHERE c.DescendantPageDirectoryId = @pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (SELECT 1
                          FROM [{{schema}}].[PageDirectoryAccessRule] r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageVersionForDetails.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionForDetailsQuery
{
    // WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 are assumed (see report).
    public static List<PageVersion> GetPageVersionForDetails(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetSpecificPageVersionForRender.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetSpecificPageVersionForRenderQuery
{
    public static List<PageVersion> GetSpecificPageVersionForRender(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdQuery
{
    public static List<PageVersionBlock> GetPageVersionBlocksByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionsByPageVersionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionsByPageVersionIdQuery
{
    public static List<dynamic> GetPageRegionsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT s.PageTemplateRegionId,
                   s.Name
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] s ON s.PageTemplateId = t.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageVersionId = @pageVersionId
              AND s.IsCustomEntityRegion = 0
            ORDER BY s.UpdateDate
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlocksByPageVersionIdsQuery
{
    public static List<PageVersionBlock> GetPageVersionBlocksByPageVersionIds(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId IN @pageVersionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRouteLookupPages.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPagesQuery
{
    public static List<Page> GetPageRouteLookupPages(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageVersions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageVersionsQuery
{
    public static List<dynamic> GetPageRouteLookupPageVersions(IDbConnection connection)
    {
        const string sql = """
            SELECT v.PageId,
                   v.PageVersionId,
                   v.Title,
                   v.WorkFlowStatusId,
                   v.CreateDate,
                   v.ExcludeFromSitemap,
                   v.PageTemplateId
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupPageTemplates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupPageTemplatesQuery
{
    public static List<dynamic> GetPageRouteLookupPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT t.PageTemplateId,
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] s
                                          WHERE s.PageTemplateId = t.PageTemplateId
                                            AND s.IsCustomEntityRegion = 0)
                             THEN 1 ELSE 0 END AS bit) AS HasPageRegions,
                   CAST(CASE WHEN EXISTS (SELECT 1
                                          FROM [{{schema}}].[PageTemplateRegion] s
                                          WHERE s.PageTemplateId = t.PageTemplateId
                                            AND s.IsCustomEntityRegion = 1)
                             THEN 1 ELSE 0 END AS bit) AS HasCustomEntityRegions
            FROM [{{schema}}].[PageTemplate] t
            WHERE t.IsArchived = 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupAccessRulesQuery
{
    public static List<PageAccessRule> GetPageRouteLookupAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageAccessRule]
            ORDER BY UserAreaCode, RoleId
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRange.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    // PublishStatusQuery.Latest = 1 is assumed (see report).
    public static List<Page> GetPageSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT pg.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] pg ON pg.PageId = q.PageId
            WHERE q.PublishStatusQueryId = 1
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds
            """;

        return connection.Query<Page>(sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateByIdQuery
{
    public static List<PageTemplate> GetPageTemplateById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE PageTemplateId = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1
                                              FROM [{{schema}}].[PagePublishStatusQuery] q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] v
            WHERE v.PageVersionId IN @pageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN NOT EXISTS (SELECT 1
                                              FROM [{{schema}}].[PagePublishStatusQuery] q
                                              WHERE q.PageVersionId = v.PageVersionId)
                             THEN 1 ELSE 0 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId IN @pageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockForRender.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockForRenderQuery
{
    public static List<dynamic> GetPageVersionBlockForRender(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*,
                   t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetOrderedPageVersionBlockIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetOrderedPageVersionBlockIdsQuery
{
    public static List<dynamic> GetOrderedPageVersionBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT b.PageVersionBlockId
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId
              AND b.PageTemplateRegionId = @pageTemplateRegionId
            ORDER BY b.Ordering
            """;

        return connection.Query<dynamic>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    // pageNumber is 1-based and pageSize is the page length (assumed, see report).
    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int pageId, int pageNumber, int pageSize)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            OFFSET (@pageNumber - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageNumber, pageSize }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] d
            WHERE d.PageDirectoryId IN @pageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTree.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[Page] p
                    WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] d
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetRoleIdsByRoleCode.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleIdsByRoleCodeQuery
{
    public static List<dynamic> GetRoleIdsByRoleCode(IDbConnection connection)
    {
        const string sql = """
            SELECT r.RoleCode,
                   r.RoleId
            FROM [{{schema}}].[Role] r
            WHERE r.RoleCode IS NOT NULL
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetUserForCurrentUserUpdate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserForCurrentUserUpdateQuery
{
    public static List<dynamic> GetUserForCurrentUserUpdate(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email,
                   u.FirstName,
                   u.LastName
            FROM [{{schema}}].[User] u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserByIdQuery
{
    public static List<User> GetUserById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserForUpdateCommand.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserForUpdateCommandQuery
{
    public static List<User> GetUserForUpdateCommand(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE DeletedDate IS NULL
              AND IsSystemAccount = 0
              AND UserId = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserByEmailQuery
{
    public static List<User> GetUserByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @userAreaCode
              AND Email = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserByUniqueUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserByUniqueUsernameQuery
{
    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @userAreaCode
              AND UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserEmailById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserEmailByIdQuery
{
    public static List<dynamic> GetUserEmailById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT u.Email
            FROM [{{schema}}].[User] u
            WHERE u.UserId = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetPageVersionDraftForUpdate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionDraftForUpdateQuery
{
    // WorkFlowStatus.Draft = 1 is assumed (see report).
    public static List<dynamic> GetPageVersionDraftForUpdate(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.WorkFlowStatusId = 1
            """;

        return connection.Query<dynamic>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageVersionBlockForUpdate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockForUpdateQuery
{
    public static List<dynamic> GetPageVersionBlockForUpdate(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT b.*,
                   t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @pageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No file was produced for CofoundryDbContext.cs or for the *Map.cs mapping files: Dapper has no context and no mapping configuration, and the output roles are only CSharpEntity and CSharpQuery. Their facts are carried over: schema {{schema}} for every table, table names, column names, the HasColumnName change of ImageAsset.DefaultAnchorLocation (ImageCropAnchorLocationId) and of PageGroup.ParentGroupId (ParentPageGroupId, applied as an alias in the SQL). Triggers, value-generation settings, IsUtc, IsCharType, max lengths and key declarations are not carried over.",
    "Entity classes hold only the scalar columns of each table. Navigation properties and collections are not translated. Entity types are placed in the namespace Cofoundry.Domain.Data of the input. The [Obsolete] attributes and the interfaces of the input were dropped.",
    "The ImageAsset entity types DefaultAnchorLocation as int?, as the excerpt's own note states for the column ImageCropAnchorLocationId.",
    "Every query is one static class with one method, named after the handler's query and suffixed with Query for the class. Parameter names follow the handler's query properties or private method parameters (for example pageId, userAreaCode, uniqueUsername). Dapper matches anonymous object properties to @-parameters by name.",
    "SQL uses bracketed identifiers ([{{schema}}].[User] etc.) because USER is a reserved word; the placeholder {{schema}} is written in every SQL text.",
    "Dapper returns lists. Queries that EF ran with FirstOrDefault use TOP (1) (GetUserForAuthentication, GetPageVersionForDetails, GetSpecificPageVersionForRender). Queries that EF ran with SingleOrDefault have no TOP; the caller must take the single element, and no exception is raised on duplicates as EF would do.",
    "WorkFlowStatus.Draft is assumed to be 1 and WorkFlowStatus.Published to be 2 (the enum is not part of the input). These literals appear in GetPageVersionForDetails, GetPageVersionSummariesByPageId, GetPageVersionDraftForUpdate.",
    "PublishStatusQuery.Latest is assumed to be 1 (short), as used in GetPageSummariesByIdRange.",
    "Boolean results of projections are produced as CAST(... AS bit) so that Dapper yields bool values in the dynamic rows.",
    "GetPageVersionSummariesByPageId: the paging of ToPagedResultAsync is not in the input. It is assumed to be 1-based pageNumber and a pageSize, applied with OFFSET/FETCH. The total count query of the paged result is not translated.",
    "Include of collections and navigations is not translated; only the rows of the queried table are returned. Affected: GetAllPageBlockTypeSummaries (PageBlockTemplates), GetAllPageDirectoryRoutes (AccessRules, PageDirectoryLocales), GetPageDetailsById (creators, tags, template, page), GetPageAccessRuleSetDetails and GetUpdatePageAccessRuleSet (AccessRules), GetUpdatePage (PageTags and tags), GetUserDetailsById and GetUserSummaryById (Role, Creator), GetPageDirectoryAccessDetails (AccessRules), GetAllPageGroupSummaries and GetPageDirectoryTree (Creator, which is a required foreign key, so an inner join would not change the rows; the Creator columns are not returned), GetPageRenderDetailsById (regions and template).",
    "GetAllPageGroupSummaries and GetAllPageGroupMicroSummaries: the projection names follow the handler's object initializers (Name, PageGroupId, ParentGroupId, NumPages); the projection classes are not in the input, so dynamic rows are returned.",
    "GetPageRegionDetailsByPageVersionId: the region query that the excerpt left out (its text is a comment in the project) is translated from that comment, with the template's regions joined through the page version and IsCustomEntityRegion = 0. Its ordering is UpdateDate.",
    "GetPageVersionBlockRenderDetailsById: the block-type template lookup is an in-memory LINQ over the block type summary, not a database query, and is not translated. GetOrderedPageVersionBlockIds is the second query of that handler.",
    "Left out, because the query is chosen at run time by FilterByStatus, whose filter is not in the input: the PagePublishStatusQuery branch of GetPageDetailsById (PageVersion lookup), GetPageRenderDetailsById, GetPageRenderSummaryById, and the page list of GetPageRenderDetailsByIdRange. The SpecificVersion branches are translated.",
    "Left out, because they need an entity or repository outside the input: EntityDefinition values (name and code) of the micro summaries, the definition lookup of the access rule set, UserArea and Role lookups through repositories, the AuthorizedTask and role-by-id lookups, the log writes of AuthenticateUserCredentials, the password rehash and its save, the count of pages of GetPageTemplateDetailsById (a scalar count), and the page tag texts of GetPageDetailsById.",
    "GetPageRouteLookup: the grouping, the sorting by OrderByLatest, and the in-memory mapping are not translated. Its four database queries are translated; the version query has no ORDER BY.",
    "GetUserMicroSummaryByEmail: the email is normalized by IUserDataFormatter, which is not in the input; the query receives the already normalized value. GetUserMicroSummaryByUsername likewise receives the already uniquified username.",
    "GetRoleDetailsByRoleCode: only the RoleCode to RoleId lookup is translated; the role details come from a repository outside the input.",
    "GetUpdatePageAccessRuleSetCommand, GetUpdatePageCommand and GetUserDetailsById: the rows of the main table are translated with the same filters; the included collections are not.",
    "The query methods return the rows of the statement as the handler's EF query would return them; the EF query is not run with AsNoTracking in the same way, as Dapper does not track entities.",
    "The DbContext's DbSet names and the derivation of the handler query classes are not used; no repository, configuration or connection string is produced, as required.",
    "Excerpt notes in the input that refer to a README.md in the folder were not available to me; I worked only from the excerpt notes and the code in the message."
  ]
}
```