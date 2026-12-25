FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table CLIENT_ATTRIBUTES.</summary>
public class ClientAttributeEntity
{
    public string ClientId { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table CLIENT.</summary>
public class ClientEntity
{
    public string Id { get; set; } = "";
    public bool Enabled { get; set; }
    public bool FullScopeAllowed { get; set; }
    public string? ClientId { get; set; }
    public int? NotBefore { get; set; }
    public bool PublicClient { get; set; }
    public string? Secret { get; set; }
    public string? BaseUrl { get; set; }
    public bool BearerOnly { get; set; }
    public string? ManagementUrl { get; set; }
    public bool SurrogateAuthRequired { get; set; }
    public string? RealmId { get; set; }
    public string? Protocol { get; set; }
    public int? NodeReregTimeout { get; set; }
    public bool FrontchannelLogout { get; set; }
    public bool ConsentRequired { get; set; }
    public string? Name { get; set; }
    public bool ServiceAccountsEnabled { get; set; }
    public string? ClientAuthenticatorType { get; set; }
    public string? RootUrl { get; set; }
    public string? Description { get; set; }
    public string? RegistrationToken { get; set; }
    public bool StandardFlowEnabled { get; set; }
    public bool ImplicitFlowEnabled { get; set; }
    public bool DirectAccessGrantsEnabled { get; set; }
    public bool AlwaysDisplayInConsole { get; set; }
    public long? CreatedTimestamp { get; set; }
    public long? LastModifiedTimestamp { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table CLIENT_SCOPE_ATTRIBUTES.</summary>
public class ClientScopeAttributeEntity
{
    public string ScopeId { get; set; } = "";
    public string? Value { get; set; }
    public string Name { get; set; } = "";
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table CLIENT_SCOPE_CLIENT.</summary>
public class ClientScopeClientMappingEntity
{
    public string ClientId { get; set; } = "";
    public string ScopeId { get; set; } = "";
    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table CLIENT_SCOPE.</summary>
public class ClientScopeEntity
{
    public string Id { get; set; } = "";
    public string? Name { get; set; }
    public string? RealmId { get; set; }
    public string? Description { get; set; }
    public string? Protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table CLIENT_SCOPE_ROLE_MAPPING.</summary>
public class ClientScopeRoleMappingEntity
{
    public string ScopeId { get; set; } = "";
    public string RoleId { get; set; } = "";
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table COMPOSITE_ROLE.</summary>
public class CompositeRoleEntity
{
    /// <summary>Id of the parent role.</summary>
    public string Composite { get; set; } = "";

    /// <summary>Id of the child role.</summary>
    public string ChildRole { get; set; } = "";
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table CREDENTIAL.</summary>
public class CredentialEntity
{
    public string Id { get; set; } = "";

    /// <summary>Needed just for backwards compatibility when migrating old credentials.</summary>
    public byte[]? Salt { get; set; }

    public string? Type { get; set; }
    public string? UserId { get; set; }
    public long? CreatedDate { get; set; }
    public string? UserLabel { get; set; }
    public string? SecretData { get; set; }
    public string? CredentialData { get; set; }
    public int? Priority { get; set; }
    public int? Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table FEDERATED_IDENTITY.</summary>
public class FederatedIdentityEntity
{
    public string IdentityProvider { get; set; } = "";
    public string? RealmId { get; set; }

    /// <summary>Column FEDERATED_USER_ID (the property userId of the source).</summary>
    public string? FederatedUserId { get; set; }

    /// <summary>Column FEDERATED_USERNAME (the property userName of the source).</summary>
    public string? FederatedUsername { get; set; }

    public string? Token { get; set; }

    /// <summary>Column USER_ID (the join column of the association user of the source).</summary>
    public string UserId { get; set; } = "";
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table GROUP_ATTRIBUTE.</summary>
public class GroupAttributeEntity
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Value { get; set; }
    public string GroupId { get; set; } = "";
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table KEYCLOAK_GROUP.</summary>
public class GroupEntity
{
    /// <summary>ID set in the PARENT_GROUP column to mark the group as top level.</summary>
    public const string TOP_PARENT_ID = " ";

    public string Id { get; set; } = "";
    public string? Name { get; set; }
    public string ParentGroup { get; set; } = "";
    public string? RealmId { get; set; }
    public int Type { get; set; }
    public string? Description { get; set; }
    public string? OrgId { get; set; }
    public long? CreatedTimestamp { get; set; }
    public long? LastModifiedTimestamp { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table GROUP_ROLE_MAPPING.</summary>
public class GroupRoleMappingEntity
{
    public string RoleId { get; set; } = "";
    public string GroupId { get; set; } = "";
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table PROTOCOL_MAPPER.</summary>
public class ProtocolMapperEntity
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Protocol { get; set; } = "";
    public string ProtocolMapperName { get; set; } = "";
    public string? ClientId { get; set; }
    public string? ClientScopeId { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table ROLE_ATTRIBUTE.</summary>
public class RoleAttributeEntity
{
    public string Id { get; set; } = "";
    public string RoleId { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table KEYCLOAK_ROLE.</summary>
public class RoleEntity
{
    public string Id { get; set; } = "";
    public string? ClientRealmConstraint { get; set; }
    public bool ClientRole { get; set; }
    public string? Description { get; set; }
    public string? Name { get; set; }
    public string? RealmId { get; set; }

    /// <summary>Column CLIENT (the property clientId of the source).</summary>
    public string? Client { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table USER_ATTRIBUTE.</summary>
public class UserAttributeEntity
{
    public string Name { get; set; } = "";
    public string? Value { get; set; }
    public string UserId { get; set; } = "";
    public string Id { get; set; } = "";
    public byte[]? LongValueHash { get; set; }
    public byte[]? LongValueHashLowerCase { get; set; }
    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table USER_CONSENT_CLIENT_SCOPE.</summary>
public class UserConsentClientScopeEntity
{
    /// <summary>Value of the column PARAMETER that stands for "no parameter".</summary>
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    public string UserConsentId { get; set; } = "";
    public string ScopeId { get; set; } = "";
    public string Parameter { get; set; } = NOT_AVAILABLE_PARAM;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table USER_CONSENT.</summary>
public class UserConsentEntity
{
    public string Id { get; set; } = "";
    public string? ClientId { get; set; }
    public string UserId { get; set; } = "";
    public long? CreatedDate { get; set; }
    public long? LastUpdatedDate { get; set; }
    public string? ClientStorageProvider { get; set; }
    public string? ExternalClientId { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table USER_ENTITY.</summary>
public class UserEntity
{
    public string Id { get; set; } = "";
    public string? Email { get; set; }
    public string? EmailConstraint { get; set; }
    public bool EmailVerified { get; set; }
    public bool Enabled { get; set; }
    public string? FederationLink { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? RealmId { get; set; }
    public string? Username { get; set; }
    public long? CreatedTimestamp { get; set; }
    public string? ServiceAccountClientLink { get; set; }
    public int NotBefore { get; set; }
    public long? LastModifiedTimestamp { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table USER_GROUP_MEMBERSHIP.</summary>
public class UserGroupMembershipEntity
{
    public string GroupId { get; set; } = "";
    public string UserId { get; set; } = "";
    public string MembershipType { get; set; } = "";
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table USER_REQUIRED_ACTION.</summary>
public class UserRequiredActionEntity
{
    public string UserId { get; set; } = "";
    public string RequiredAction { get; set; } = "";
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of the table USER_ROLE_MAPPING.</summary>
public class UserRoleMappingEntity
{
    public string RoleId { get; set; } = "";
    public string UserId { get; set; } = "";
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [Id],
                   c.[ENABLED] AS [Enabled],
                   c.[FULL_SCOPE_ALLOWED] AS [FullScopeAllowed],
                   c.[CLIENT_ID] AS [ClientId],
                   c.[NOT_BEFORE] AS [NotBefore],
                   c.[PUBLIC_CLIENT] AS [PublicClient],
                   c.[SECRET] AS [Secret],
                   c.[BASE_URL] AS [BaseUrl],
                   c.[BEARER_ONLY] AS [BearerOnly],
                   c.[MANAGEMENT_URL] AS [ManagementUrl],
                   c.[SURROGATE_AUTH_REQUIRED] AS [SurrogateAuthRequired],
                   c.[REALM_ID] AS [RealmId],
                   c.[PROTOCOL] AS [Protocol],
                   c.[NODE_REREG_TIMEOUT] AS [NodeReregTimeout],
                   c.[FRONTCHANNEL_LOGOUT] AS [FrontchannelLogout],
                   c.[CONSENT_REQUIRED] AS [ConsentRequired],
                   c.[NAME] AS [Name],
                   c.[SERVICE_ACCOUNTS_ENABLED] AS [ServiceAccountsEnabled],
                   c.[CLIENT_AUTHENTICATOR_TYPE] AS [ClientAuthenticatorType],
                   c.[ROOT_URL] AS [RootUrl],
                   c.[DESCRIPTION] AS [Description],
                   c.[REGISTRATION_TOKEN] AS [RegistrationToken],
                   c.[STANDARD_FLOW_ENABLED] AS [StandardFlowEnabled],
                   c.[IMPLICIT_FLOW_ENABLED] AS [ImplicitFlowEnabled],
                   c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [DirectAccessGrantsEnabled],
                   c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [AlwaysDisplayInConsole],
                   c.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   c.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[CLIENT] AS c
            WHERE c.[ID] = @id
              AND c.[REALM_ID] = @realm
            """;

        return connection.Query<ClientEntity>(sql, new { id, realm }).AsList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [Id]
            FROM [{{schema}}].[CLIENT] AS c
            WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1
              AND c.[REALM_ID] = @realm
            ORDER BY c.[CLIENT_ID]
            """;

        return connection.Query<dynamic>(sql, new { realm }).AsList();
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [Id]
            FROM [{{schema}}].[CLIENT] AS c
            WHERE c.[CLIENT_ID] = @clientId
              AND c.[REALM_ID] = @realm
            """;

        return connection.Query<dynamic>(sql, new { clientId, realm }).AsList();
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [Id],
                   c.[ENABLED] AS [Enabled],
                   c.[FULL_SCOPE_ALLOWED] AS [FullScopeAllowed],
                   c.[CLIENT_ID] AS [ClientId],
                   c.[NOT_BEFORE] AS [NotBefore],
                   c.[PUBLIC_CLIENT] AS [PublicClient],
                   c.[SECRET] AS [Secret],
                   c.[BASE_URL] AS [BaseUrl],
                   c.[BEARER_ONLY] AS [BearerOnly],
                   c.[MANAGEMENT_URL] AS [ManagementUrl],
                   c.[SURROGATE_AUTH_REQUIRED] AS [SurrogateAuthRequired],
                   c.[REALM_ID] AS [RealmId],
                   c.[PROTOCOL] AS [Protocol],
                   c.[NODE_REREG_TIMEOUT] AS [NodeReregTimeout],
                   c.[FRONTCHANNEL_LOGOUT] AS [FrontchannelLogout],
                   c.[CONSENT_REQUIRED] AS [ConsentRequired],
                   c.[NAME] AS [Name],
                   c.[SERVICE_ACCOUNTS_ENABLED] AS [ServiceAccountsEnabled],
                   c.[CLIENT_AUTHENTICATOR_TYPE] AS [ClientAuthenticatorType],
                   c.[ROOT_URL] AS [RootUrl],
                   c.[DESCRIPTION] AS [Description],
                   c.[REGISTRATION_TOKEN] AS [RegistrationToken],
                   c.[STANDARD_FLOW_ENABLED] AS [StandardFlowEnabled],
                   c.[IMPLICIT_FLOW_ENABLED] AS [ImplicitFlowEnabled],
                   c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [DirectAccessGrantsEnabled],
                   c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [AlwaysDisplayInConsole],
                   c.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   c.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[CLIENT] AS c
            WHERE c.[CLIENT_ID] = @clientId
              AND c.[REALM_ID] = @realm
            """;

        return connection.Query<ClientEntity>(sql, new { clientId, realm }).AsList();
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = """
            SELECT m.[SCOPE_ID] AS [ScopeId]
            FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] AS m
            WHERE m.[CLIENT_ID] = @clientId
              AND m.[DEFAULT_SCOPE] = @defaultScope
            """;

        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).AsList();
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT s.[ID] AS [Id]
            FROM [{{schema}}].[CLIENT_SCOPE] AS s
            WHERE s.[REALM_ID] = @realm
            """;

        return connection.Query<dynamic>(sql, new { realm }).AsList();
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = """
            SELECT s.[ID] AS [Id],
                   s.[NAME] AS [Name],
                   s.[REALM_ID] AS [RealmId],
                   s.[DESCRIPTION] AS [Description],
                   s.[PROTOCOL] AS [Protocol]
            FROM [{{schema}}].[CLIENT_SCOPE] AS s
            WHERE s.[REALM_ID] = @realm
              AND s.[PROTOCOL] = @protocol
            """;

        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).AsList();
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT cred.[ID] AS [Id],
                   cred.[SALT] AS [Salt],
                   cred.[TYPE] AS [Type],
                   cred.[USER_ID] AS [UserId],
                   cred.[CREATED_DATE] AS [CreatedDate],
                   cred.[USER_LABEL] AS [UserLabel],
                   cred.[SECRET_DATA] AS [SecretData],
                   cred.[CREDENTIAL_DATA] AS [CredentialData],
                   cred.[PRIORITY] AS [Priority],
                   cred.[VERSION] AS [Version]
            FROM [{{schema}}].[CREDENTIAL] AS cred
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[USER_ENTITY] AS u
                WHERE cred.[USER_ID] = u.[ID]
                  AND u.[ID] = @userId
            )
            ORDER BY cred.[PRIORITY]
            """;

        return connection.Query<CredentialEntity>(sql, new { userId }).AsList();
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT link.[IDENTITY_PROVIDER] AS [IdentityProvider],
                   link.[REALM_ID] AS [RealmId],
                   link.[FEDERATED_USER_ID] AS [FederatedUserId],
                   link.[FEDERATED_USERNAME] AS [FederatedUsername],
                   link.[TOKEN] AS [Token],
                   link.[USER_ID] AS [UserId]
            FROM [{{schema}}].[FEDERATED_IDENTITY] AS link
            WHERE link.[USER_ID] = @userId
            """;

        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).AsList();
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = """
            SELECT link.[IDENTITY_PROVIDER] AS [IdentityProvider],
                   link.[REALM_ID] AS [RealmId],
                   link.[FEDERATED_USER_ID] AS [FederatedUserId],
                   link.[FEDERATED_USERNAME] AS [FederatedUsername],
                   link.[TOKEN] AS [Token],
                   link.[USER_ID] AS [UserId]
            FROM [{{schema}}].[FEDERATED_IDENTITY] AS link
            WHERE link.[USER_ID] = @userId
              AND link.[IDENTITY_PROVIDER] = @identityProvider
            """;

        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).AsList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[FEDERATED_IDENTITY] AS link
                WHERE link.[USER_ID] = u.[ID]
                  AND link.[REALM_ID] = @realmId
                  AND link.[IDENTITY_PROVIDER] = @identityProvider
                  AND link.[FEDERATED_USER_ID] = @userId
            )
            """;

        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).AsList();
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = """
            SELECT attr.[ID] AS [Id],
                   attr.[NAME] AS [Name],
                   attr.[VALUE] AS [Value],
                   attr.[GROUP_ID] AS [GroupId]
            FROM [{{schema}}].[GROUP_ATTRIBUTE] AS attr
            WHERE attr.[NAME] = @name
              AND attr.[VALUE] = @value
            """;

        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).AsList();
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = """
            SELECT g.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_GROUP] AS g
            WHERE g.[REALM_ID] = @realm
              AND g.[TYPE] = 0
              AND g.[PARENT_GROUP] = @parent
            ORDER BY g.[NAME] ASC
            """;

        return connection.Query<dynamic>(sql, new { realm, parent }).AsList();
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = """
            SELECT g.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_GROUP] AS g
            WHERE g.[REALM_ID] = @realm
              AND g.[TYPE] = 0
              AND g.[PARENT_GROUP] IN @parentIds
            """;

        return connection.Query<dynamic>(sql, new { realm, parentIds }).AsList();
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [RoleId],
                   m.[GROUP_ID] AS [GroupId]
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
            WHERE m.[GROUP_ID] = @groupId
              AND m.[ROLE_ID] = @roleId
            """;

        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).AsList();
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [RoleId],
                   m.[GROUP_ID] AS [GroupId]
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
            WHERE m.[GROUP_ID] = @groupId
            """;

        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).AsList();
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [RoleId]
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
            WHERE m.[GROUP_ID] = @groupId
            """;

        return connection.Query<dynamic>(sql, new { groupId }).AsList();
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT] = @client
            ORDER BY r.[NAME]
            """;

        return connection.Query<RoleEntity>(sql, new { client }).AsList();
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT] = @client
            """;

        return connection.Query<dynamic>(sql, new { client }).AsList();
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[NAME] = @name
              AND r.[CLIENT] = @client
            """;

        return connection.Query<RoleEntity>(sql, new { name, client }).AsList();
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[NAME] = @name
              AND r.[CLIENT] = @client
            """;

        return connection.Query<dynamic>(sql, new { name, client }).AsList();
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = """
            SELECT r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT] = @client
              AND (LOWER(r.[NAME]) LIKE @search OR LOWER(r.[DESCRIPTION]) LIKE @search)
            ORDER BY r.[NAME]
            """;

        return connection.Query<RoleEntity>(sql, new { client, search }).AsList();
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT_ROLE] = 0
              AND r.[REALM_ID] = @realm
            ORDER BY r.[NAME]
            """;

        return connection.Query<RoleEntity>(sql, new { realm }).AsList();
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT_ROLE] = 0
              AND r.[REALM_ID] = @realm
            """;

        return connection.Query<dynamic>(sql, new { realm }).AsList();
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT_ROLE] = 0
              AND r.[NAME] = @name
              AND r.[REALM_ID] = @realm
            """;

        return connection.Query<RoleEntity>(sql, new { name, realm }).AsList();
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT_ROLE] = 0
              AND r.[NAME] = @name
              AND r.[REALM_ID] = @realm
            """;

        return connection.Query<dynamic>(sql, new { name, realm }).AsList();
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = """
            SELECT r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[CLIENT_ROLE] = 0
              AND r.[REALM_ID] = @realm
              AND (LOWER(r.[NAME]) LIKE @search OR LOWER(r.[DESCRIPTION]) LIKE @search)
            ORDER BY r.[NAME]
            """;

        return connection.Query<RoleEntity>(sql, new { realm, search }).AsList();
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[REALM_ID] = @realm
              AND r.[ID] IN @ids
            ORDER BY r.[NAME] ASC
            """;

        return connection.Query<dynamic>(sql, new { realm, ids }).AsList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        // The pattern is built with + and not with CONCAT, so that a null search yields no row.
        const string sql = """
            SELECT r.[ID] AS [Id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            WHERE r.[REALM_ID] = @realm
              AND LOWER(r.[NAME]) LIKE LOWER('%' + @search + '%')
              AND r.[ID] IN @ids
            ORDER BY r.[NAME] ASC
            """;

        return connection.Query<dynamic>(sql, new { realm, search, ids }).AsList();
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = """
            SELECT r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            INNER JOIN [{{schema}}].[COMPOSITE_ROLE] AS c ON r.[ID] = c.[CHILD_ROLE]
            WHERE c.[COMPOSITE] = @parentRoleId
            """;

        return connection.Query<RoleEntity>(sql, new { parentRoleId }).AsList();
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = """
            SELECT DISTINCT
                   r.[ID] AS [Id],
                   r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint],
                   r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION] AS [Description],
                   r.[NAME] AS [Name],
                   r.[REALM_ID] AS [RealmId],
                   r.[CLIENT] AS [Client]
            FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            INNER JOIN [{{schema}}].[COMPOSITE_ROLE] AS c ON r.[ID] = c.[CHILD_ROLE]
            WHERE c.[COMPOSITE] IN @parentRoleIds
            """;

        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).AsList();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = """
            SELECT consent.[ID] AS [Id],
                   consent.[CLIENT_ID] AS [ClientId],
                   consent.[USER_ID] AS [UserId],
                   consent.[CREATED_DATE] AS [CreatedDate],
                   consent.[LAST_UPDATED_DATE] AS [LastUpdatedDate],
                   consent.[CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider],
                   consent.[EXTERNAL_CLIENT_ID] AS [ExternalClientId]
            FROM [{{schema}}].[USER_CONSENT] AS consent
            WHERE consent.[USER_ID] = @userId
              AND consent.[CLIENT_ID] = @clientId
            """;

        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).AsList();
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = """
            SELECT consent.[ID] AS [Id],
                   consent.[CLIENT_ID] AS [ClientId],
                   consent.[USER_ID] AS [UserId],
                   consent.[CREATED_DATE] AS [CreatedDate],
                   consent.[LAST_UPDATED_DATE] AS [LastUpdatedDate],
                   consent.[CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider],
                   consent.[EXTERNAL_CLIENT_ID] AS [ExternalClientId]
            FROM [{{schema}}].[USER_CONSENT] AS consent
            WHERE consent.[USER_ID] = @userId
              AND consent.[CLIENT_STORAGE_PROVIDER] = @clientStorageProvider
              AND consent.[EXTERNAL_CLIENT_ID] = @externalClientId
            """;

        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).AsList();
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT consent.[ID] AS [Id],
                   consent.[CLIENT_ID] AS [ClientId],
                   consent.[USER_ID] AS [UserId],
                   consent.[CREATED_DATE] AS [CreatedDate],
                   consent.[LAST_UPDATED_DATE] AS [LastUpdatedDate],
                   consent.[CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider],
                   consent.[EXTERNAL_CLIENT_ID] AS [ExternalClientId]
            FROM [{{schema}}].[USER_CONSENT] AS consent
            WHERE consent.[USER_ID] = @userId
            """;

        return connection.Query<UserConsentEntity>(sql, new { userId }).AsList();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.[USERNAME] = @username
              AND u.[REALM_ID] = @realmId
            """;

        return connection.Query<UserEntity>(sql, new { username, realmId }).AsList();
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.[EMAIL] = @email
              AND u.[REALM_ID] = @realmId
            """;

        return connection.Query<UserEntity>(sql, new { email, realmId }).AsList();
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.[LAST_NAME] = @lastName
              AND u.[REALM_ID] = @realmId
            """;

        return connection.Query<UserEntity>(sql, new { lastName, realmId }).AsList();
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.[FIRST_NAME] = @first
              AND u.[LAST_NAME] = @last
              AND u.[REALM_ID] = @realmId
            """;

        return connection.Query<UserEntity>(sql, new { first, last, realmId }).AsList();
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = @clientInternalId
              AND u.[REALM_ID] = @realmId
            """;

        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).AsList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        // EXISTS instead of a join: Hibernate returns a user once, even if several attributes match.
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.[REALM_ID] = @realmId
              AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[USER_ATTRIBUTE] AS attr
                WHERE attr.[USER_ID] = u.[ID]
                  AND attr.[NAME] = @name
                  AND attr.[VALUE] = @value
              )
            """;

        return connection.Query<UserEntity>(sql, new { realmId, name, value }).AsList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        // EXISTS instead of a join: Hibernate returns a user once, even if several attributes match.
        const string sql = """
            SELECT u.[ID] AS [Id],
                   u.[EMAIL] AS [Email],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint],
                   u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[ENABLED] AS [Enabled],
                   u.[FEDERATION_LINK] AS [FederationLink],
                   u.[FIRST_NAME] AS [FirstName],
                   u.[LAST_NAME] AS [LastName],
                   u.[REALM_ID] AS [RealmId],
                   u.[USERNAME] AS [Username],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore],
                   u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
            FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.[REALM_ID] = @realmId
              AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[USER_ATTRIBUTE] AS attr
                WHERE attr.[USER_ID] = u.[ID]
                  AND attr.[NAME] = @name
                  AND attr.[LONG_VALUE_HASH] = @longValueHash
              )
            """;

        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).AsList();
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = """
            SELECT m.[GROUP_ID] AS [GroupId],
                   m.[USER_ID] AS [UserId],
                   m.[MEMBERSHIP_TYPE] AS [MembershipType]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            WHERE m.[USER_ID] = @userId
              AND m.[GROUP_ID] = @groupId
            """;

        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).AsList();
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.[GROUP_ID] AS [GroupId],
                   m.[USER_ID] AS [UserId],
                   m.[MEMBERSHIP_TYPE] AS [MembershipType]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            WHERE m.[USER_ID] = @userId
            """;

        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).AsList();
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT_BIG(m.[USER_ID]) AS [UserCount]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
            WHERE u.[REALM_ID] = @realmId
              AND m.[GROUP_ID] IN @groupIds
            """;

        return connection.Query<dynamic>(sql, new { realmId, groupIds }).AsList();
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [RoleId],
                   m.[USER_ID] AS [UserId]
            FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
            WHERE m.[USER_ID] = @userId
              AND m.[ROLE_ID] = @roleId
            """;

        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).AsList();
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [RoleId],
                   m.[USER_ID] AS [UserId]
            FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
            WHERE m.[USER_ID] = @userId
            """;

        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).AsList();
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [RoleId]
            FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
            WHERE m.[USER_ID] = @userId
            """;

        return connection.Query<dynamic>(sql, new { userId }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address in a system reminder; it was ignored.",
    "The interface supplied an environment description (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (agent identity, a rule about time estimates, file-handling precautions); they did not influence the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and from prior knowledge only.",
    "The namespace of the input, org.keycloak.models.jpa.entities, is kept literally as the C# namespace.",
    "Entity properties are named after the columns they read, in PascalCase, and every SQL text aliases the columns to these names because MatchNamesWithUnderscores is false. For most properties this equals the source name. Where the two differ, the column name was preferred: GroupEntity.ParentGroup/RealmId/OrgId (parentId/realm/organizationId), RoleEntity.Client (clientId), ClientEntity.NodeReregTimeout (nodeReRegistrationTimeout), ProtocolMapperEntity.ProtocolMapperName (protocolMapper), ClientScopeClientMappingEntity.ScopeId (clientScopeId), UserRequiredActionEntity.RequiredAction (action), FederatedIdentityEntity.FederatedUserId/FederatedUsername (userId/userName).",
    "In FederatedIdentityEntity the property UserId reads the column USER_ID (the association user of the source), not FEDERATED_USER_ID.",
    "Many-to-one associations are represented by the value of their join column, for example UserId, GroupId, RoleId, Composite and ChildRole.",
    "Collections (one-to-many associations and the element collections on WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING and CLIENT_SCOPE_ROLE_MAPPING) are left out of the entity classes: they are lazy in the source, no query reads them, and the entity classes are to hold only columns. WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING have no entity class in the input and therefore none in the translation.",
    "The nested Key classes, equals/hashCode, lifecycle callbacks and the logic in getters and setters are not translated, because the entity classes are to be plain classes with properties. UserAttributeEntity exposes VALUE and LONG_VALUE separately, UserConsentClientScopeEntity.Parameter holds the raw column value, and UserGroupMembershipEntity.MembershipType is the stored string.",
    "Property types follow the nullability of the columns: CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY and CREDENTIAL.VERSION are int? although the source uses the primitive int.",
    "Query methods keep the exact names of the named queries, including the lower-case first letter. The enclosing class is the name in PascalCase with the suffix Query, since a C# member cannot have the name of its class.",
    "Method parameters follow the connection in the order of their first appearance in the source query. Collection parameters are IEnumerable<string>, longValueHash is byte[], defaultScope is bool, and all others are string.",
    "Paths such as m.USER_ID, link.USER_ID and m.GROUP_ID, which are not declared attributes, are read as the join columns of the associations user and group.",
    "Queries that select a single column or an aggregate count as projections and return List<dynamic>, with one named column per row.",
    "Hibernate ORM 6 and later is assumed to remove duplicate entity references from the result of a query that selects an entity and joins a collection. getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue therefore use EXISTS, so a user with several matching attributes is returned once.",
    "getChildRoles uses a plain join, because the primary key of COMPOSITE_ROLE already excludes duplicates for one parent role.",
    "HQL concat in getRoleIdsByNameContainingFromIdList is written with the + operator, on the assumption that Hibernate renders it so for SQL Server: a null search then yields no row, whereas CONCAT would treat null as an empty string.",
    "LIKE patterns are passed unchanged and without an ESCAPE clause, so square brackets in the search text act as T-SQL wildcards; Hibernate is assumed to do the same.",
    "count is written as COUNT_BIG, so the value is a long as in the source.",
    "String parameters are sent as nvarchar, the default of Dapper, which matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode = true).",
    "Collection parameters use the list expansion of Dapper; an empty collection yields no matching row, and the SQL Server limit of 2100 parameters applies.",
    "Where the source has no ORDER BY, or its ORDER BY leaves ties, the order of the rows is undefined and none was added."
  ]
}
```