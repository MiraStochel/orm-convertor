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
    public int? ImageCropAnchorLocationId { get; set; }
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
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public DateTime? LastPublishDate { get; set; }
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
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public int? AccessRuleViolationActionId { get; set; }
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
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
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
    public int? ParentPageGroupId { get; set; }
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
    public string Title { get; set; } = string.Empty;
    public string? MetaDescription { get; set; }
    public int WorkFlowStatusId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public bool ExcludeFromSitemap { get; set; }
    public string? OpenGraphTitle { get; set; }
    public string? OpenGraphDescription { get; set; }
    public int? OpenGraphImageId { get; set; }
    public int DisplayVersion { get; set; }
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
    public string? Email { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Password { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime LastPasswordChangeDate { get; set; }
    public DateTime? PreviousSignInDate { get; set; }
    public DateTime? LastSignInDate { get; set; }
    public bool RequirePasswordChange { get; set; }
    public int? CreatorId { get; set; }
    public int RoleId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? PasswordHashVersion { get; set; }
    public bool? IsSystemAccount { get; set; }
    public int? EmailDomainId { get; set; }
    public string? UniqueEmail { get; set; }
    public string UniqueUsername { get; set; } = string.Empty;
    public string SecurityStamp { get; set; } = string.Empty;
    public DateTime? AccountVerifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public DateTime? DeactivatedDate { get; set; }
    public string? DisplayName { get; set; }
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

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> AuthenticateUserCredentialsQuery(IDbConnection connection, string UserAreaCode, string Username)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username],
                [u].[Password], [u].[CreateDate], [u].[LastPasswordChangeDate],
                [u].[PreviousSignInDate], [u].[LastSignInDate], [u].[RequirePasswordChange],
                [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate],
                [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @UserAreaCode
              AND [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UniqueUsername] = LTRIM(RTRIM(@Username));
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Username }).ToList();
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
    public static List<Locale> GetAllActiveLocalesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag],
                [l].[LocaleName], [l].[IsActive]
            FROM [{{schema}}].[Locale] AS [l]
            WHERE [l].[IsActive] = CAST(1 AS bit)
            ORDER BY [l].[LocaleName];
            """;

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
    public static List<PageBlockType> GetAllPageBlockTypeSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName],
                [p].[CreateDate], [p].[IsArchived], [p].[UpdateDate]
            FROM [{{schema}}].[PageBlockType] AS [p]
            WHERE [p].[IsArchived] = CAST(0 AS bit)
            ORDER BY [p].[Name];
            """;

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
    public static List<PageDirectory> GetAllPageDirectoryRoutesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name],
                [d].[UrlPath], [d].[CreateDate], [d].[CreatorId],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d];
            """;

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
    public static List<dynamic> GetAllPageGroupMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [g].[GroupName] AS [Name],
                [g].[PageGroupId],
                [g].[ParentPageGroupId] AS [ParentGroupId]
            FROM [{{schema}}].[PageGroup] AS [g]
            ORDER BY [g].[GroupName];
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> GetAllPageGroupSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [g].[PageGroupId], [g].[GroupName], [g].[ParentPageGroupId],
                [g].[CreateDate], [g].[CreatorId],
                [c].[UserId] AS [Creator_UserId],
                [c].[FirstName] AS [Creator_FirstName],
                [c].[LastName] AS [Creator_LastName],
                [c].[Email] AS [Creator_Email],
                [c].[Username] AS [Creator_Username],
                [c].[Password] AS [Creator_Password],
                [c].[CreateDate] AS [Creator_CreateDate],
                [c].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                [c].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                [c].[LastSignInDate] AS [Creator_LastSignInDate],
                [c].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                [c].[CreatorId] AS [Creator_CreatorId],
                [c].[RoleId] AS [Creator_RoleId],
                [c].[UserAreaCode] AS [Creator_UserAreaCode],
                [c].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                [c].[IsSystemAccount] AS [Creator_IsSystemAccount],
                [c].[EmailDomainId] AS [Creator_EmailDomainId],
                [c].[UniqueEmail] AS [Creator_UniqueEmail],
                [c].[UniqueUsername] AS [Creator_UniqueUsername],
                [c].[SecurityStamp] AS [Creator_SecurityStamp],
                [c].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                [c].[DeletedDate] AS [Creator_DeletedDate],
                [c].[DeactivatedDate] AS [Creator_DeactivatedDate],
                [c].[DisplayName] AS [Creator_DisplayName],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[PageGroupItem] AS [i]
                    WHERE [i].[PageGroupId] = [g].[PageGroupId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageGroup] AS [g]
            INNER JOIN [{{schema}}].[User] AS [c] ON [c].[UserId] = [g].[CreatorId]
            ORDER BY [g].[GroupName];
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<PageTemplate> GetAllPageTemplateMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [t].[PageTemplateId], [t].[FileName], [t].[Description], [t].[CreateDate],
                [t].[FullPath], [t].[Name], [t].[CustomEntityDefinitionCode],
                [t].[CustomEntityModelType], [t].[PageTypeId], [t].[IsArchived],
                [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
            ORDER BY [t].[FileName];
            """;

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
    public static List<Page> GetPageAccessRuleSetDetailsByPageIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT TOP (1)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath],
                [p].[PageTypeId], [p].[CreateDate], [p].[CreatorId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId],
                [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @PageId;
            """;

        return connection.Query<Page>(sql, new { PageId }).ToList();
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
    public static List<PageVersion> GetPageDetailsByIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT TOP (1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate],
                [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t]
                ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @PageId
            ORDER BY
                CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN [v].[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
                [v].[CreateDate] DESC;
            """;

        return connection.Query<PageVersion>(sql, new { PageId }).ToList();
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
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT TOP (1)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name],
                [d].[UrlPath], [d].[CreateDate], [d].[CreatorId],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @PageDirectoryId;
            """;

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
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
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = """
            SELECT
                [d].[PageDirectoryId] AS [RootEntityId],
                COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle],
                'Page Directory' AS [EntityDefinitionName],
                'PAGDIR' AS [EntityDefinitionCode]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] IN @PageDirectoryIds;
            """;

        return connection.Query<dynamic>(sql, new { PageDirectoryIds }).ToList();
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
    public static List<dynamic> GetPageDirectoryTreeQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name],
                [d].[UrlPath], [d].[CreateDate], [d].[CreatorId],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect],
                [c].[UserId] AS [Creator_UserId],
                [c].[FirstName] AS [Creator_FirstName],
                [c].[LastName] AS [Creator_LastName],
                [c].[Email] AS [Creator_Email],
                [c].[Username] AS [Creator_Username],
                [c].[Password] AS [Creator_Password],
                [c].[CreateDate] AS [Creator_CreateDate],
                [c].[LastPasswordChangeDate] AS [Creator_LastPasswordChangeDate],
                [c].[PreviousSignInDate] AS [Creator_PreviousSignInDate],
                [c].[LastSignInDate] AS [Creator_LastSignInDate],
                [c].[RequirePasswordChange] AS [Creator_RequirePasswordChange],
                [c].[CreatorId] AS [Creator_CreatorId],
                [c].[RoleId] AS [Creator_RoleId],
                [c].[UserAreaCode] AS [Creator_UserAreaCode],
                [c].[PasswordHashVersion] AS [Creator_PasswordHashVersion],
                [c].[IsSystemAccount] AS [Creator_IsSystemAccount],
                [c].[EmailDomainId] AS [Creator_EmailDomainId],
                [c].[UniqueEmail] AS [Creator_UniqueEmail],
                [c].[UniqueUsername] AS [Creator_UniqueUsername],
                [c].[SecurityStamp] AS [Creator_SecurityStamp],
                [c].[AccountVerifiedDate] AS [Creator_AccountVerifiedDate],
                [c].[DeletedDate] AS [Creator_DeletedDate],
                [c].[DeactivatedDate] AS [Creator_DeactivatedDate],
                [c].[DisplayName] AS [Creator_DisplayName],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[Page] AS [p]
                    WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]
                ) AS [NumPages]
            FROM [{{schema}}].[PageDirectory] AS [d]
            INNER JOIN [{{schema}}].[User] AS [c] ON [c].[UserId] = [d].[CreatorId];
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQuery(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT
                [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId],
                [b].[PageBlockTypeId], [b].[SerializedData], [b].[Ordering],
                [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                [b].[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt]
                ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [bt].[IsArchived] = CAST(0 AS bit)
              AND [b].[PageVersionId] = @PageVersionId;
            """;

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
    public static List<PageVersion> GetPageRenderDetailsByIdQuery(IDbConnection connection, int PageId, object PublishStatus, int? PageVersionId)
    {
        const string sql = """
            SELECT TOP (1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate],
                [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t]
                ON [t].[PageTemplateId] = [v].[PageTemplateId]
            LEFT JOIN [{{schema}}].[PagePublishStatusQuery] AS [q]
                ON [q].[PageId] = [v].[PageId]
               AND [q].[PageVersionId] = [v].[PageVersionId]
               AND [q].[PublishStatusQueryId] = @PublishStatus
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @PageId
              AND (
                    (@PageVersionId IS NOT NULL AND [v].[PageVersionId] = @PageVersionId)
                    OR
                    (@PageVersionId IS NULL AND [q].[PageId] IS NOT NULL)
                  )
            ORDER BY [v].[PageVersionId] DESC;
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PublishStatus, PageVersionId }).ToList();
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
    public static List<PageVersionBlock> GetPageRenderDetailsByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageIds, object PublishStatus)
    {
        const string sql = """
            SELECT
                [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId],
                [b].[PageBlockTypeId], [b].[SerializedData], [b].[Ordering],
                [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                [b].[PageBlockTypeTemplateId]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt]
                ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
               AND [bt].[IsArchived] = CAST(0 AS bit)
            INNER JOIN [{{schema}}].[PageVersion] AS [v]
                ON [v].[PageVersionId] = [b].[PageVersionId]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t]
                ON [t].[PageTemplateId] = [v].[PageTemplateId]
               AND [t].[IsArchived] = CAST(0 AS bit)
            INNER JOIN [{{schema}}].[PagePublishStatusQuery] AS [q]
                ON [q].[PageId] = [v].[PageId]
               AND [q].[PageVersionId] = [v].[PageVersionId]
               AND [q].[PublishStatusQueryId] = @PublishStatus
            WHERE [q].[PageId] IN @PageIds;
            """;

        return connection.Query<PageVersionBlock>(sql, new { PageIds, PublishStatus }).ToList();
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
    public static List<PageVersion> GetPageRenderSummaryByIdQuery(IDbConnection connection, int PageId, object PublishStatus, int? PageVersionId)
    {
        const string sql = """
            SELECT TOP (1)
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate],
                [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t]
                ON [t].[PageTemplateId] = [v].[PageTemplateId]
            LEFT JOIN [{{schema}}].[PagePublishStatusQuery] AS [q]
                ON [q].[PageId] = [v].[PageId]
               AND [q].[PageVersionId] = [v].[PageVersionId]
               AND [q].[PublishStatusQueryId] = @PublishStatus
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @PageId
              AND (
                    (@PageVersionId IS NOT NULL AND [v].[PageVersionId] = @PageVersionId)
                    OR
                    (@PageVersionId IS NULL AND [q].[PageId] IS NOT NULL)
                  )
            ORDER BY [v].[PageVersionId] DESC;
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PublishStatus, PageVersionId }).ToList();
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
    public static List<Page> GetPageRouteLookupQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath],
                [p].[PageTypeId], [p].[CreateDate], [p].[CreatorId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId],
                [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p];
            """;

        return connection.Query<Page>(sql).ToList();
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
    public static List<Page> GetPageSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageIds)
    {
        const string sql = """
            SELECT
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath],
                [p].[PageTypeId], [p].[CreateDate], [p].[CreatorId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId],
                [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            CROSS APPLY (
                SELECT TOP (1)
                    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId],
                    [v].[WorkFlowStatusId], [v].[CreateDate]
                FROM [{{schema}}].[PageVersion] AS [v]
                WHERE [v].[PageId] = [p].[PageId]
                ORDER BY
                    CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                    [v].[CreateDate] DESC
            ) AS [lv]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t]
                ON [t].[PageTemplateId] = [lv].[PageTemplateId]
            WHERE [p].[PageId] IN @PageIds
              AND [t].[IsArchived] = CAST(0 AS bit);
            """;

        return connection.Query<Page>(sql, new { PageIds }).ToList();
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
    public static List<PageTemplate> GetPageTemplateDetailsByIdQuery(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT TOP (1)
                [t].[PageTemplateId], [t].[FileName], [t].[Description], [t].[CreateDate],
                [t].[FullPath], [t].[Name], [t].[CustomEntityDefinitionCode],
                [t].[CustomEntityModelType], [t].[PageTypeId], [t].[IsArchived],
                [t].[UpdateDate]
            FROM [{{schema}}].[PageTemplate] AS [t]
            WHERE [t].[PageTemplateId] = @PageTemplateId;
            """;

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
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
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = """
            SELECT
                [b].[PageVersionBlockId] AS [ChildEntityId],
                [v].[PageId] AS [RootEntityId],
                [v].[Title] AS [RootEntityTitle],
                'PAGE' AS [EntityDefinitionCode],
                'Page' AS [EntityDefinitionName],
                CAST(
                    CASE
                        WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId]
                        )
                        THEN 1 ELSE 0
                    END AS bit
                ) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt]
                ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
               AND [bt].[IsArchived] = CAST(0 AS bit)
            INNER JOIN [{{schema}}].[PageVersion] AS [v]
                ON [v].[PageVersionId] = [b].[PageVersionId]
            WHERE [b].[PageVersionBlockId] IN @PageVersionBlockIds;
            """;

        return connection.Query<dynamic>(sql, new { PageVersionBlockIds }).ToList();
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
    public static List<dynamic> GetPageVersionBlockRenderDetailsByIdQuery(IDbConnection connection, int PageVersionBlockId)
    {
        const string sql = """
            SELECT TOP (1)
                [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId],
                [b].[PageBlockTypeId], [b].[SerializedData], [b].[Ordering],
                [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                [b].[PageBlockTypeTemplateId],
                [bt].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt]
                ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
               AND [bt].[IsArchived] = CAST(0 AS bit)
            WHERE [b].[PageVersionBlockId] = @PageVersionBlockId;
            """;

        return connection.Query<dynamic>(sql, new { PageVersionBlockId }).ToList();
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
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = """
            SELECT
                [v].[PageVersionId] AS [ChildEntityId],
                [v].[PageId] AS [RootEntityId],
                [v].[Title] AS [RootEntityTitle],
                'PAGE' AS [EntityDefinitionCode],
                'Page' AS [EntityDefinitionName],
                CAST(
                    CASE
                        WHEN NOT EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                            WHERE [q].[PageVersionId] = [v].[PageVersionId]
                        )
                        THEN 1 ELSE 0
                    END AS bit
                ) AS [IsPreviousVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            WHERE [v].[PageVersionId] IN @PageVersionIds;
            """;

        return connection.Query<dynamic>(sql, new { PageVersionIds }).ToList();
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
    public static List<PageVersion> GetPageVersionSummariesByPageIdQuery(IDbConnection connection, int PageId, int PageNumber, int PageSize)
    {
        const string sql = """
            SELECT
                [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title],
                [v].[MetaDescription], [v].[WorkFlowStatusId], [v].[CreateDate],
                [v].[CreatorId], [v].[ExcludeFromSitemap], [v].[OpenGraphTitle],
                [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t]
                ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @PageId
            ORDER BY
                CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
                [v].[CreateDate] DESC
            OFFSET ((@PageNumber - 1) * @PageSize) ROWS
            FETCH NEXT @PageSize ROWS ONLY;
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PageNumber, PageSize }).ToList();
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
    public static List<dynamic> GetRoleDetailsByRoleCodeQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[RoleCode], [r].[RoleId]
            FROM [{{schema}}].[Role] AS [r]
            WHERE [r].[RoleCode] IS NOT NULL;
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> GetPatchableCommandQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[Email], [u].[FirstName], [u].[LastName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[DeletedDate] IS NULL
              AND [u].[DeactivatedDate] IS NULL
              AND [u].[UserId] = @UserId;
            """;

        return connection.Query<dynamic>(sql, new { UserId }).ToList();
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
    public static List<Page> GetPatchableCommandQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (1)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath],
                [p].[PageTypeId], [p].[CreateDate], [p].[CreatorId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId],
                [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @Id;
            """;

        return connection.Query<Page>(sql, new { Id }).ToList();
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
    public static List<Page> GetPatchableCommandQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (1)
                [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath],
                [p].[PageTypeId], [p].[CreateDate], [p].[CreatorId],
                [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
                [p].[PublishDate], [p].[AccessRuleViolationActionId],
                [p].[UserAreaCodeForSignInRedirect], [p].[LastPublishDate]
            FROM [{{schema}}].[Page] AS [p]
            WHERE [p].[PageId] = @Id;
            """;

        return connection.Query<Page>(sql, new { Id }).ToList();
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
    public static List<PageDirectory> GetPatchableCommandQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (1)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name],
                [d].[UrlPath], [d].[CreateDate], [d].[CreatorId],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @Id;
            """;

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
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
    public static List<PageDirectory> GetPatchableCommandQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (1)
                [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name],
                [d].[UrlPath], [d].[CreateDate], [d].[CreatorId],
                [d].[AccessRuleViolationActionId], [d].[UserAreaCodeForSignInRedirect]
            FROM [{{schema}}].[PageDirectory] AS [d]
            WHERE [d].[PageDirectoryId] = @Id;
            """;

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
    public static List<dynamic> GetPatchableCommandQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (1)
                [v].[MetaDescription],
                [v].[OpenGraphDescription],
                [v].[OpenGraphImageId],
                [v].[OpenGraphTitle],
                [v].[PageId],
                CAST(CASE WHEN [v].[ExcludeFromSitemap] = CAST(0 AS bit) THEN 1 ELSE 0 END AS bit) AS [ShowInSiteMap],
                [v].[Title]
            FROM [{{schema}}].[PageVersion] AS [v]
            INNER JOIN [{{schema}}].[PageTemplate] AS [t]
                ON [t].[PageTemplateId] = [v].[PageTemplateId]
            WHERE [t].[IsArchived] = CAST(0 AS bit)
              AND [v].[PageId] = @Id
              AND [v].[WorkFlowStatusId] = 1;
            """;

        return connection.Query<dynamic>(sql, new { Id }).ToList();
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
    public static List<dynamic> GetPatchableCommandQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (1)
                [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId],
                [b].[PageBlockTypeId], [b].[SerializedData], [b].[Ordering],
                [b].[CreateDate], [b].[CreatorId], [b].[UpdateDate],
                [b].[PageBlockTypeTemplateId],
                [bt].[FileName] AS [BlockTypeFileName]
            FROM [{{schema}}].[PageVersionBlock] AS [b]
            INNER JOIN [{{schema}}].[PageBlockType] AS [bt]
                ON [bt].[PageBlockTypeId] = [b].[PageBlockTypeId]
            WHERE [b].[PageVersionBlockId] = @Id;
            """;

        return connection.Query<dynamic>(sql, new { Id }).ToList();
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
    public static List<User> GetPatchableCommandQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username],
                [u].[Password], [u].[CreateDate], [u].[LastPasswordChangeDate],
                [u].[PreviousSignInDate], [u].[LastSignInDate], [u].[RequirePasswordChange],
                [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate],
                [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[DeletedDate] IS NULL
              AND [u].[IsSystemAccount] = CAST(0 AS bit)
              AND [u].[UserId] = @Id;
            """;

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
    public static List<User> GetUserDetailsByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username],
                [u].[Password], [u].[CreateDate], [u].[LastPasswordChangeDate],
                [u].[PreviousSignInDate], [u].[LastSignInDate], [u].[RequirePasswordChange],
                [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate],
                [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @UserId;
            """;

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
    public static List<User> GetUserMicroSummaryByEmailQuery(IDbConnection connection, string UserAreaCode, string? Email)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username],
                [u].[Password], [u].[CreateDate], [u].[LastPasswordChangeDate],
                [u].[PreviousSignInDate], [u].[LastSignInDate], [u].[RequirePasswordChange],
                [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate],
                [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @UserAreaCode
              AND [u].[Email] = LTRIM(RTRIM(@Email));
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Email }).ToList();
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
    public static List<User> GetUserMicroSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username],
                [u].[Password], [u].[CreateDate], [u].[LastPasswordChangeDate],
                [u].[PreviousSignInDate], [u].[LastSignInDate], [u].[RequirePasswordChange],
                [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate],
                [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @UserId;
            """;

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
    public static List<User> GetUserMicroSummaryByUsernameQuery(IDbConnection connection, string UserAreaCode, string? Username)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username],
                [u].[Password], [u].[CreateDate], [u].[LastPasswordChangeDate],
                [u].[PreviousSignInDate], [u].[LastSignInDate], [u].[RequirePasswordChange],
                [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate],
                [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserAreaCode] = @UserAreaCode
              AND [u].[UniqueUsername] = LTRIM(RTRIM(@Username));
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Username }).ToList();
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
    public static List<User> GetUserSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (1)
                [u].[UserId], [u].[FirstName], [u].[LastName], [u].[Email], [u].[Username],
                [u].[Password], [u].[CreateDate], [u].[LastPasswordChangeDate],
                [u].[PreviousSignInDate], [u].[LastSignInDate], [u].[RequirePasswordChange],
                [u].[CreatorId], [u].[RoleId], [u].[UserAreaCode], [u].[PasswordHashVersion],
                [u].[IsSystemAccount], [u].[EmailDomainId], [u].[UniqueEmail],
                [u].[UniqueUsername], [u].[SecurityStamp], [u].[AccountVerifiedDate],
                [u].[DeletedDate], [u].[DeactivatedDate], [u].[DisplayName]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @UserId;
            """;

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
    public static List<dynamic> ValidateUserAccountVerificationByEmailQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT TOP (1) [u].[Email]
            FROM [{{schema}}].[User] AS [u]
            WHERE [u].[UserId] = @UserId;
            """;

        return connection.Query<dynamic>(sql, new { UserId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every output file uses the input namespace Cofoundry.Domain.Data, as required by the namespace-of-the-input rule.",
    "Each input query handler with direct DbContext access is represented by one CSharpQuery file whose static class keeps the handler class name and whose method keeps the source domain query type name; generic GetPatchableCommandQuery handlers use the method name GetPatchableCommandQuery.",
    "Where a handler issues more than one direct database query, the root/primary EF query of the handler was translated; navigation Includes are represented by the root table rows because the output permits only column-based entity classes or dynamic projections.",
    "Projection queries return List<dynamic> with column aliases corresponding to the source projection properties where those names are known.",
    "Parameters are taken from the source query properties used by the translated database query; values that the source obtains from executionContext or from another query (for example current UserId) are exposed as additional method parameters.",
    "Username and email normalization performed by application services outside the data-access code is approximated with LTRIM/RTRIM and the database's case-insensitive collation.",
    "WorkFlowStatus.Draft and WorkFlowStatus.Published are assumed to have numeric values 1 and 2, and WorkFlowStatus.Draft is used for latest-version ordering.",
    "Paging in GetPageVersionSummariesByPageIdQuery is assumed to use a 1-based PageNumber and PageSize.",
    "The external entity definition constants used by the micro-summary projections are represented as 'PAGE'/'Page' and 'PAGDIR'/'Page Directory'.",
    "Entity properties follow the actual database column names where EF property names differed, notably ImageCropAnchorLocationId and ParentPageGroupId, so Dapper default mapping can map selected columns.",
    "Nullable database columns are represented with nullable CLR types, including User.IsSystemAccount, PageDirectory.AccessRuleViolationActionId and UserArea.Name.",
    "Every table reference in SQL text uses the literal schema placeholder [{{schema}}]."
  ]
}
```