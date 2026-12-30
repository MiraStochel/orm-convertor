FILE: EmailDomain.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A domain used as part of an email address i.e. the part after
/// the '@'. Maps to {{schema}}.[EmailDomain].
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
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents an image file that has been uploaded to the CMS.
/// Maps to {{schema}}.[ImageAsset].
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
    /// Column [ImageCropAnchorLocationId], aliased in the SQL to this name.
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
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps to {{schema}}.[ImageAssetGroup].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[ImageAssetGroupItem].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[ImageAssetTag].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[Locale].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[Page].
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
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps to {{schema}}.[PageAccessRule].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageBlockType].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageBlockTypeTemplate].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageDirectory].
/// </summary>
public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int? AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps to {{schema}}.[PageDirectoryAccessRule].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageDirectoryClosure].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageDirectoryLocale].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageDirectoryPath].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageGroup]. Property ParentGroupId is the column
/// [ParentPageGroupId], aliased in the SQL to this name.
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageGroupItem].
/// </summary>
public class PageGroupItem
{
    public int PageId { get; set; }

    public int PageGroupId { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps to {{schema}}.[PageTag].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageTemplate].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageTemplateRegion].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageVersion].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PageVersionBlock].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[PagePublishStatusQuery].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[Permission].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[Role].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[RolePermission].
/// </summary>
public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Maps to {{schema}}.[Tag].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[User].
/// </summary>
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

/// <summary>
/// Maps to {{schema}}.[UserArea].
/// </summary>
public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the user lookup performed by
/// AuthenticateUserCredentialsQueryHandler.GetUserAsync.
/// </summary>
public static class AuthenticateUserCredentialsQueryHandler
{
    /// <summary>
    /// The source query is a FirstOrDefault, so the list holds zero or one row.
    /// </summary>
    public static List<User> GetUser(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                   [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                   [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate],
                   [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange],
                   [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[IsSystemAccount] = 0
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetAllActiveLocalesQueryHandler.GetAllLocales.
/// </summary>
public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
            FROM [{{schema}}].[Locale] AS [l]
            WHERE [l].[IsActive] = 1
            ORDER BY [l].[LocaleName]
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetAllPageBlockTypeSummariesQueryHandler.Query. The included
/// PageBlockTemplates collection is not materialized by Dapper's flat mapping.
/// </summary>
public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName],
                   [p].[IsArchived], [p].[CreateDate], [p].[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS [p]
            WHERE [p].[IsArchived] = 0
            ORDER BY [p].[Name]
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the page directory query in
/// GetAllPageDirectoryRoutesQueryHandler.ExecuteAsync. The included
/// AccessRules and PageDirectoryLocales collections are not materialized by
/// Dapper's flat mapping.
/// </summary>
public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect],
                   [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in GetAllPageGroupMicroSummariesQueryHandler.ExecuteAsync.
/// </summary>
public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT [g].[GroupName] AS [Name],
                   [g].[PageGroupId],
                   [g].[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS [g]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in GetAllPageGroupSummariesQueryHandler.ExecuteAsync.
/// The included Creator navigation is represented by its foreign key [CreatorId].
/// </summary>
public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT [g].[PageGroupId], [g].[GroupName], [g].[ParentPageGroupId] AS [ParentGroupId],
                   [g].[CreateDate], [g].[CreatorId],
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS [i] WHERE [i].[PageGroupId] = [g].[PageGroupId]) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS [g]
            ORDER BY [g].[GroupName]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the page template query in
/// GetAllPageTemplateMicroSummariesQueryHandler.ExecuteAsync.
/// </summary>
public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name],
                   [t].[Description], [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType],
                   [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = 0
            ORDER BY [t].[FileName]
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translations of the two queries issued by
/// GetPageAccessRuleSetDetailsByPageIdQueryHandler: the page itself and the
/// closure records for its inherited rules. The included AccessRules
/// collection is not materialized by Dapper's flat mapping.
/// </summary>
public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> GetPageAccessRuleSetDetailsByPageId(IDbConnection connection, int pageId)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                   [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                   [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @pageId
            """;

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }

    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT [d].[AncestorPageDirectoryId], [d].[DescendantPageDirectoryId], [d].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [d]
            WHERE [d].[DescendantPageDirectoryId] = @pageDirectoryId
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS [r] WHERE [r].[PageDirectoryId] = [d].[AncestorPageDirectoryId])
            ORDER BY [d].[Distance] DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetPageDetailsByIdQueryHandler.GetPageVersionByIdAsync.
/// WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2. The included
/// navigations are not materialized by Dapper's flat mapping.
/// </summary>
public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageVersionById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                   [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId],
                   [v].[ExcludeFromSitemap], [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [p] ON [v].[PageTemplateId] = [p].[PageTemplateId]
            WHERE [p].[IsArchived] = 0
              AND [v].[PageId] = @id
            ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN [v].[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
                     [v].[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translations of the two queries issued by
/// GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.
/// </summary>
public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect],
                   [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @pageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }

    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = """
            SELECT [d].[AncestorPageDirectoryId], [d].[DescendantPageDirectoryId], [d].[Distance]
            FROM [{{schema}}].[PageDirectoryClosure] AS [d]
            WHERE [d].[DescendantPageDirectoryId] = @pageDirectoryId
              AND [d].[AncestorPageDirectoryId] != [d].[DescendantPageDirectoryId]
              AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] AS [r] WHERE [r].[PageDirectoryId] = [d].[AncestorPageDirectoryId])
            ORDER BY [d].[Distance] DESC
            """;

        return connection.Query<PageDirectoryClosure>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in
/// GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync.
/// EntityDefinitionName and EntityDefinitionCode come from the entity definition
/// repository and are not columns of this database.
/// </summary>
public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId] AS [RootEntityId],
                   ISNULL([d].[Name], [d].[UrlPath]) AS [RootEntityTitle]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] IN @pageDirectoryIds
            """;

        return connection.Query(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in GetPageDirectoryTreeQueryHandler.ExecuteAsync.
/// The included Creator navigation is represented by its foreign key [CreatorId].
/// </summary>
public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect],
                   [d].[CreateDate], [d].[CreatorId],
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS [p] WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS [d]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of
/// GetPageRegionDetailsByPageVersionIdQueryHandler.GetPageVersionBlocksAsync.
/// The regions query in GetRegionsAsync is commented out in the source.
/// </summary>
public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId], [m].[PageVersionId], [m].[PageTemplateRegionId], [m].[PageBlockTypeId],
                   [m].[SerializedData], [m].[Ordering], [m].[PageBlockTypeTemplateId],
                   [m].[CreateDate], [m].[CreatorId], [m].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [p] ON [m].[PageBlockTypeId] = [p].[PageBlockTypeId]
            WHERE [p].[IsArchived] = 0
              AND [m].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translations of the queries in GetPageRenderDetailsByIdQueryHandler:
/// QueryPageAsync (the PublishStatusQuery.SpecificVersion branch) and
/// GetPageBlocksAsync. The other branch of QueryPageAsync is commented out
/// in the source.
/// </summary>
public static class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> QueryPage(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                   [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId],
                   [v].[ExcludeFromSitemap], [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [p] ON [v].[PageTemplateId] = [p].[PageTemplateId]
            WHERE [p].[IsArchived] = 0
              AND [v].[PageId] = @pageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }

    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, int pageVersionId)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId], [m].[PageVersionId], [m].[PageTemplateRegionId], [m].[PageBlockTypeId],
                   [m].[SerializedData], [m].[Ordering], [m].[PageBlockTypeTemplateId],
                   [m].[CreateDate], [m].[CreatorId], [m].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [p] ON [m].[PageBlockTypeId] = [p].[PageBlockTypeId]
            WHERE [p].[IsArchived] = 0
              AND [m].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetPageRenderDetailsByIdRangeQueryHandler.GetPageBlocksAsync.
/// The page query in GetPagesAsync is commented out in the source.
/// </summary>
public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, IEnumerable<int> versionIds)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId], [m].[PageVersionId], [m].[PageTemplateRegionId], [m].[PageBlockTypeId],
                   [m].[SerializedData], [m].[Ordering], [m].[PageBlockTypeTemplateId],
                   [m].[CreateDate], [m].[CreatorId], [m].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [p] ON [m].[PageBlockTypeId] = [p].[PageBlockTypeId]
            WHERE [p].[IsArchived] = 0
              AND [m].[PageVersionId] IN @versionIds
            """;

        return connection.Query<PageVersionBlock>(sql, new { versionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the PublishStatusQuery.SpecificVersion branch of
/// GetPageRenderSummaryByIdQueryHandler.QueryPageAsync. The other branch is
/// commented out in the source. The included OpenGraphImageAsset navigation is
/// represented by its foreign key [OpenGraphImageId].
/// </summary>
public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> QueryPage(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = """
            SELECT [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                   [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId],
                   [v].[ExcludeFromSitemap], [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [p] ON [v].[PageTemplateId] = [p].[PageTemplateId]
            WHERE [p].[IsArchived] = 0
              AND [v].[PageId] = @pageId
              AND [v].[PageVersionId] = @pageVersionId
            """;

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translations of the four database queries issued by
/// GetPageRouteLookupQueryHandler: GetPagesAsync, GetPageVersionsAsync,
/// GetPageTemplatesAsync and GetAccessRulesAsync.
/// </summary>
public static class GetPageRouteLookupQueryHandler
{
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                   [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                   [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            """;

        return connection.Query<Page>(sql).ToList();
    }

    public static List<dynamic> GetPageVersions(IDbConnection connection)
    {
        const string sql = """
            SELECT [v].[PageId], [v].[PageVersionId], [v].[Title], [v].[WorkFlowStatusId], [v].[CreateDate],
                   [v].[ExcludeFromSitemap], [v].[PageTemplateId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [p] ON [v].[PageTemplateId] = [p].[PageTemplateId]
            WHERE [p].[IsArchived] = 0
            """;

        return connection.Query(sql).ToList();
    }

    public static List<dynamic> GetPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT [t].[PageTemplateId],
                   CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS [s] WHERE [s].[PageTemplateId] = [t].[PageTemplateId] AND [s].[IsCustomEntityRegion] = 0) THEN 1 ELSE 0 END AS [HasPageRegions],
                   CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS [s] WHERE [s].[PageTemplateId] = [t].[PageTemplateId] AND [s].[IsCustomEntityRegion] = 1) THEN 1 ELSE 0 END AS [HasCustomEntityRegions]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = 0
            """;

        return connection.Query(sql).ToList();
    }

    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[PageAccessRuleId], [r].[PageId], [r].[UserAreaCode], [r].[RoleId],
                   [r].[CreateDate], [r].[CreatorId]
            FROM [{{schema}}].[PageAccessRule] AS [r]
            ORDER BY [r].[UserAreaCode], [r].[RoleId]
            """;

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetPageSummariesByIdRangeQueryHandler.QueryPages.
/// PublishStatusQuery.Latest = 0. The included Page/Creator navigations are
/// represented by the page row itself.
/// </summary>
public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> QueryPages(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                   [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                   [p].[LastPublishDate]
            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
            INNER JOIN [{{schema}}].[Page] AS [p] ON [q].[PageId] = [p].[PageId]
            INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
            WHERE [q].[PublishStatusQueryId] = 0
              AND [t].[IsArchived] = 0
              AND [p].[PageId] IN @pageIds
            """;

        return connection.Query<Page>(sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the page template query in
/// GetPageTemplateDetailsByIdQueryHandler.ExecuteAsync. The included
/// PageTemplateRegions collection is not materialized by Dapper's flat mapping.
/// </summary>
public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = """
            SELECT [t].[PageTemplateId], [t].[PageTypeId], [t].[FileName], [t].[FullPath], [t].[Name],
                   [t].[Description], [t].[CustomEntityDefinitionCode], [t].[CustomEntityModelType],
                   [t].[IsArchived], [t].[CreateDate], [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[PageTemplateId] = @pageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in
/// GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync.
/// EntityDefinitionCode and EntityDefinitionName come from the entity definition
/// repository and are not columns of this database.
/// </summary>
public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId] AS [ChildEntityId],
                   [pv].[PageId] AS [RootEntityId],
                   [pv].[Title] AS [RootEntityTitle],
                   CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS [q] WHERE [q].[PageVersionId] = [pv].[PageVersionId]) THEN 1 ELSE 0 END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageVersion] AS [pv] ON [m].[PageVersionId] = [pv].[PageVersionId]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [m].[PageBlockTypeId] = [bt].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = 0
              AND [m].[PageVersionBlockId] IN @pageVersionBlockIds
            """;

        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translations of QueryBlock and GetOrderedBlockIds in
/// GetPageVersionBlockRenderDetailsByIdQueryHandler. GetOrderedBlockIds takes
/// the two values read from its PageVersionBlock argument, as Dapper cannot
/// expand a parameter object's members in SQL.
/// </summary>
public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<PageVersionBlock> QueryBlock(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId], [m].[PageVersionId], [m].[PageTemplateRegionId], [m].[PageBlockTypeId],
                   [m].[SerializedData], [m].[Ordering], [m].[PageBlockTypeTemplateId],
                   [m].[CreateDate], [m].[CreatorId], [m].[UpdateDate]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [p] ON [m].[PageBlockTypeId] = [p].[PageBlockTypeId]
            WHERE [p].[IsArchived] = 0
              AND [m].[PageVersionBlockId] = @pageVersionBlockId
            """;

        return connection.Query<PageVersionBlock>(sql, new { pageVersionBlockId }).ToList();
    }

    public static List<int> GetOrderedBlockIds(IDbConnection connection, int pageVersionId, int pageTemplateRegionId)
    {
        const string sql = """
            SELECT [m].[PageVersionBlockId]
            FROM [{{schema}}].[PageVersionBlock] AS [m]
            INNER JOIN [{{schema}}].[PageBlockType] AS [p] ON [m].[PageBlockTypeId] = [p].[PageBlockTypeId]
            WHERE [p].[IsArchived] = 0
              AND [m].[PageVersionId] = @pageVersionId
              AND [m].[PageTemplateRegionId] = @pageTemplateRegionId
            ORDER BY [m].[Ordering]
            """;

        return connection.Query<int>(sql, new { pageVersionId, pageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in
/// GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.ExecuteAsync.
/// EntityDefinitionCode and EntityDefinitionName come from the entity definition
/// repository and are not columns of this database.
/// </summary>
public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = """
            SELECT [v].[PageVersionId] AS [ChildEntityId],
                   [v].[PageId] AS [RootEntityId],
                   [v].[Title] AS [RootEntityTitle],
                   CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS [q] WHERE [q].[PageVersionId] = [v].[PageVersionId]) THEN 1 ELSE 0 END AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            WHERE [v].[PageVersionId] IN @pageVersionIds
            """;

        return connection.Query(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetPageVersionSummariesByPageIdQueryHandler.Query.
/// WorkFlowStatus.Draft = 1. Paging applied by ToPagedResultAsync is not part
/// of the database query and so is not translated.
/// </summary>
public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[DisplayVersion], [v].[Title],
                   [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId],
                   [v].[ExcludeFromSitemap], [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [p] ON [v].[PageTemplateId] = [p].[PageTemplateId]
            WHERE [p].[IsArchived] = 0
              AND [v].[PageId] = @id
            ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                     [v].[CreateDate] DESC
            """;

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetRoleDetailsByRoleCodeQueryHandler.GetRoleCodesAsync,
/// projected as rows of role code and role id.
/// </summary>
public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<dynamic> GetRoleCodes(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[RoleCode], [r].[RoleId]
            FROM [{{schema}}].[Role] AS [r]
            WHERE [r].[RoleCode] IS NOT NULL
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in
/// GetUpdateCurrentUserCommandByIdQueryHandler.ExecuteAsync.
/// </summary>
public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [u].[Email], [u].[FirstName], [u].[LastName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[IsSystemAccount] = 0
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UserId] = @userId
            """;

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the page query in
/// GetUpdatePageAccessRuleSetCommandByIdQueryHandler.ExecuteAsync. The included
/// AccessRules collection is not materialized by Dapper's flat mapping; the page
/// row carries the values used for PageId, UserAreaCodeForSignInRedirect and
/// AccessRuleViolationActionId.
/// </summary>
public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                   [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                   [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the page query in
/// GetUpdatePageCommandByIdQueryHandler.ExecuteAsync. The included PageTags and
/// Tag navigations are not materialized by Dapper's flat mapping.
/// </summary>
public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
                   [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                   [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
                   [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @id
            """;

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the page directory query in
/// GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.ExecuteAsync. The
/// included AccessRules collection is not materialized by Dapper's flat mapping.
/// </summary>
public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect],
                   [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the page directory query in
/// GetUpdatePageDirectoryCommandByIdQueryHandler.ExecuteAsync.
/// </summary>
public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
                   [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect],
                   [d].[CreateDate], [d].[CreatorId]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @id
            """;

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in
/// GetUpdatePageDraftVersionCommandByIdQueryHandler.ExecuteAsync.
/// WorkFlowStatus.Draft = 1.
/// </summary>
public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [v].[MetaDescription], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[OpenGraphTitle],
                   [v].[PageId],
                   CASE WHEN [v].[ExcludeFromSitemap] = 0 THEN 1 ELSE 0 END AS [ShowInSiteMap],
                   [v].[Title]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [p] ON [v].[PageTemplateId] = [p].[PageTemplateId]
            WHERE [p].[IsArchived] = 0
              AND [v].[PageId] = @id
              AND [v].[WorkFlowStatusId] = 1
            """;

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the projection in
/// GetUpdatePageVersionBlockCommandByIdQueryHandler.ExecuteAsync, which reads
/// the block and the file name of its block type.
/// </summary>
public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
                   [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId],
                   [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                   [bt].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt] ON [b].[PageBlockTypeId] = [bt].[PageBlockTypeId]
            WHERE [b].[PageVersionBlockId] = @id
            """;

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the user query in
/// GetUpdateUserCommandByIdQueryHandler.ExecuteAsync.
/// </summary>
public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int id)
    {
        const string sql = """
            SELECT [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                   [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                   [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate],
                   [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange],
                   [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[DeletedDate] IS NULL
              AND [u].[IsSystemAccount] = 0
              AND [u].[UserId] = @id
            """;

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the user query in GetUserDetailsByIdQueryHandler.ExecuteAsync.
/// The included Creator and Role navigations are represented by their foreign
/// keys [CreatorId] and [RoleId].
/// </summary>
public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> GetUserDetailsById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                   [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                   [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate],
                   [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange],
                   [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the user query in
/// GetUserMicroSummaryByEmailQueryHandler.ExecuteAsync.
/// </summary>
public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> GetUserMicroSummaryByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = """
            SELECT [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                   [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                   [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate],
                   [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange],
                   [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[Email] = @email
            """;

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of GetUserMicroSummaryByIdQueryHandler.Query.
/// </summary>
public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> Query(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                   [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                   [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate],
                   [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange],
                   [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the user query in
/// GetUserMicroSummaryByUsernameQueryHandler.ExecuteAsync.
/// </summary>
public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> GetUserMicroSummaryByUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                   [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                   [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate],
                   [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange],
                   [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @userAreaCode
              AND [u].[UniqueUsername] = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the user query in GetUserSummaryByIdQueryHandler.ExecuteAsync.
/// The included Role and Creator navigations are represented by their foreign
/// keys [RoleId] and [CreatorId].
/// </summary>
public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email], [u].[UniqueEmail],
                   [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId], [u].[Password], [u].[PasswordHashVersion],
                   [u].[SecurityStamp], [u].[AccountVerifiedDate], [u].[DeletedDate], [u].[DeactivatedDate],
                   [u].[LastPasswordChangeDate], [u].[LastSignInDate], [u].[PreviousSignInDate], [u].[RequirePasswordChange],
                   [u].[RoleId], [u].[UserAreaCode], [u].[IsSystemAccount], [u].[CreateDate], [u].[CreatorId]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translation of the e-mail lookup in
/// ValidateUserAccountVerificationByEmailQueryHandler.RunAdditionalValidationAsync.
/// </summary>
public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<string?> RunAdditionalValidation(IDbConnection connection, int userId)
    {
        const string sql = """
            SELECT [u].[Email]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @userId
            """;

        return connection.Query<string?>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (the model serving this reply); exact version not stated anywhere in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the two roles exist, so CofoundryDbContext.cs and every *Map.cs EF Core configuration file have no output file of their own. Their content is carried by the translation: the default schema is written as {{schema}} in front of every table in every SQL text, table names are the ToTable names, and column names, key columns and max lengths are reflected in the entity property names and the SELECT lists. No EF attribute could be used because the caller's project references only Dapper.",
    "Namespace: as required by the answer form, every file - entity and query - declares the namespace of the entity classes, i.e. 'namespace Cofoundry.Domain.Data;'. The input query handlers were in Cofoundry.Domain.Internal.",
    "Entity classes are plain classes holding only the scalar column properties (get/set). Navigation properties (Creator, Role, PageTags, AccessRules, ChildPageDirectories, etc.) and domain methods (GetId, IsEnabled, CanSignIn, IsAnonymousRole, IsSuperAdminRole, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode, GetVersionBlockId) are omitted: they are not columns and Dapper cannot materialize an object graph. Navigation data is represented by the foreign key columns, which are all present.",
    "Property types follow the database columns, so nullability comes from the schema. Two properties are therefore nullable although the input classes declared them non-nullable: User.IsSystemAccount ([IsSystemAccount] bit NULL -> bool?) and PageDirectory.AccessRuleViolationActionId ([AccessRuleViolationActionId] int NULL -> int?). Everything else matches the input classes.",
    "Where the EF model renamed a column, the SQL keeps the column name and aliases it to the input property name, because Dapper matches by name: [ImageCropAnchorLocationId] AS [DefaultAnchorLocation] (ImageAsset) and [ParentPageGroupId] AS [ParentGroupId] (PageGroup).",
    "Include/ThenInclude of related entities and collections cannot be materialized by Dapper's flat row mapping, and a join would duplicate root rows. Such queries return the root entity rows only; where the source used a related collection in a projection (counts, Any()), that is translated as a correlated subquery (PageGroupItem count, Page count per directory, PagePublishStatusQuery existence).",
    "Enum constants used in the source LINQ are not in the input, so their values were assumed from the Cofoundry domain: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, PublishStatusQuery.Latest = 0. These literals appear in the ORDER BY and WHERE clauses of the page version and page publish status queries.",
    "FirstOrDefault/FirstOrDefaultAsync/SingleOrDefault/SingleOrDefaultAsync are translated as queries that return a List; the list holds zero or one row for those sources.",
    "Two source queries project a single scalar (Select(u => u.Email) and Select(m => m.PageVersionBlockId)). They return List<string?> and List<int> respectively rather than a projection type, since no entity corresponds to them.",
    "Method naming: where the source built the query inside a named method, the translated method keeps that name with the Async suffix dropped (GetUser, GetAllLocales, Query, GetPageVersionById, QueryPage, GetPageBlocks, QueryBlock, GetOrderedBlockIds, GetPages, GetPageVersions, GetPageTemplates, GetAccessRules, QueryPages, GetRoleCodes, RunAdditionalValidation, MapInheritedRules). Where the query was inline in ExecuteAsync, the method is named after the handler without the 'QueryHandler' suffix.",
    "Parameter names follow the source: query properties, locals and arguments (userAreaCode, uniqueUsername, email, pageId, pageDirectoryId, pageVersionId, pageVersionBlockId, pageTemplateId, id, userId, pageIds, pageDirectoryIds, pageVersionIds, pageVersionBlockIds, versionIds). GetOrderedBlockIds takes pageVersionId and pageTemplateRegionId instead of the PageVersionBlock argument, because Dapper cannot expand a parameter object's members inside SQL text.",
    "GetPageVersionBlockRenderDetailsByIdRangeQueryHandler.GetPagesAsync, GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler's non-SpecificVersion branches, and GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync are commented out in the input, so they were not translated; only the executable queries were.",
    "Framework code outside the database query was not translated: caches, query executor calls, mappers, permission/validation services, user area definitions, ToPagedResultAsync (so no OFFSET/FETCH paging), ToDictionary/ToImmutableDictionary assembly, and the FilterActive/FilterByStatus/FilterByDescendantId extension methods that appear only in the commented-out code.",
    "Handlers that issue more than one database query expose one public static method per query in the single class of the file (GetPageAccessRuleSetDetailsByPageId, GetPageDirectoryAccessDetailsByPageDirectoryId, GetPageRenderDetailsById, GetPageVersionBlockRenderDetailsById, GetPageRouteLookup). This deviates from 'one public static method' so that no source query is lost.",
    "No ORDER BY was added where the source LINQ had none, and no TOP was emitted for FirstOrDefault, so those result sets are unordered in the same way as the source.",
    "[Obsolete] attributes on the image/page grouping classes were dropped, because they would only produce compiler warnings in the translated files and carry no data-access meaning.",
    "char(3)/char(6)/char(1) columns are read as plain strings without trimming, matching what Entity Framework Core does."
  ]
}
```