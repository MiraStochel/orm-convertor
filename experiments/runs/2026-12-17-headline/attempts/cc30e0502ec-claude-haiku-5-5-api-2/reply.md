FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientAttributeEntity
{
    public string ClientId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientEntity
{
    public string Id { get; set; } = string.Empty;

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
namespace Shop;

public class ClientScopeAttributeEntity
{
    public string ScopeId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeClientMappingEntity
{
    public string ScopeId { get; set; } = string.Empty;

    public string ClientId { get; set; } = string.Empty;

    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeEntity
{
    public string Id { get; set; } = string.Empty;

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? RealmId { get; set; }

    public string? Protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeRoleMappingEntity
{
    public string ScopeId { get; set; } = string.Empty;

    public string RoleId { get; set; } = string.Empty;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CompositeRoleEntity
{
    public string Composite { get; set; } = string.Empty;

    public string ChildRole { get; set; } = string.Empty;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CredentialEntity
{
    public string Id { get; set; } = string.Empty;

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
namespace Shop;

public class FederatedIdentityEntity
{
    public string IdentityProvider { get; set; } = string.Empty;

    public string? RealmId { get; set; }

    public string? FederatedUserId { get; set; }

    public string? FederatedUsername { get; set; }

    public string? Token { get; set; }

    public string UserId { get; set; } = string.Empty;
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupAttributeEntity
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }

    public string GroupId { get; set; } = string.Empty;
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupEntity
{
    public string Id { get; set; } = string.Empty;

    public string? Name { get; set; }

    public string ParentGroup { get; set; } = string.Empty;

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
namespace Shop;

public class GroupRoleMappingEntity
{
    public string RoleId { get; set; } = string.Empty;

    public string GroupId { get; set; } = string.Empty;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ProtocolMapperEntity
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Protocol { get; set; } = string.Empty;

    public string ProtocolMapperName { get; set; } = string.Empty;

    public string? ClientId { get; set; }

    public string? ClientScopeId { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleAttributeEntity
{
    public string Id { get; set; } = string.Empty;

    public string RoleId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleEntity
{
    public string Id { get; set; } = string.Empty;

    public string? ClientRealmConstraint { get; set; }

    public bool ClientRole { get; set; }

    public string? Description { get; set; }

    public string? Name { get; set; }

    public string? RealmId { get; set; }

    public string? Client { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserAttributeEntity
{
    public string Id { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Value { get; set; }

    public byte[]? LongValueHash { get; set; }

    public byte[]? LongValueHashLowerCase { get; set; }

    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentClientScopeEntity
{
    public string UserConsentId { get; set; } = string.Empty;

    public string ScopeId { get; set; } = string.Empty;

    public string Parameter { get; set; } = string.Empty;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentEntity
{
    public string Id { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string? ClientId { get; set; }

    public string? ClientStorageProvider { get; set; }

    public string? ExternalClientId { get; set; }

    public long? CreatedDate { get; set; }

    public long? LastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserEntity
{
    public string Id { get; set; } = string.Empty;

    public string? Username { get; set; }

    public string? FirstName { get; set; }

    public long? CreatedTimestamp { get; set; }

    public long? LastModifiedTimestamp { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public bool Enabled { get; set; }

    public bool EmailVerified { get; set; }

    public string? EmailConstraint { get; set; }

    public string? RealmId { get; set; }

    public string? FederationLink { get; set; }

    public string? ServiceAccountClientLink { get; set; }

    public int NotBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserGroupMembershipEntity
{
    public string UserId { get; set; } = string.Empty;

    public string GroupId { get; set; } = string.Empty;

    public string MembershipType { get; set; } = string.Empty;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRequiredActionEntity
{
    public string UserId { get; set; } = string.Empty;

    public string RequiredAction { get; set; } = string.Empty;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRoleMappingEntity
{
    public string RoleId { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = """
            SELECT [ID], [ENABLED], [FULL_SCOPE_ALLOWED] AS [FullScopeAllowed], [CLIENT_ID] AS [ClientId],
                   [NOT_BEFORE] AS [NotBefore], [PUBLIC_CLIENT] AS [PublicClient], [SECRET], [BASE_URL] AS [BaseUrl],
                   [BEARER_ONLY] AS [BearerOnly], [MANAGEMENT_URL] AS [ManagementUrl],
                   [SURROGATE_AUTH_REQUIRED] AS [SurrogateAuthRequired], [REALM_ID] AS [RealmId], [PROTOCOL],
                   [NODE_REREG_TIMEOUT] AS [NodeReregTimeout], [FRONTCHANNEL_LOGOUT] AS [FrontchannelLogout],
                   [CONSENT_REQUIRED] AS [ConsentRequired], [NAME], [SERVICE_ACCOUNTS_ENABLED] AS [ServiceAccountsEnabled],
                   [CLIENT_AUTHENTICATOR_TYPE] AS [ClientAuthenticatorType], [ROOT_URL] AS [RootUrl], [DESCRIPTION],
                   [REGISTRATION_TOKEN] AS [RegistrationToken], [STANDARD_FLOW_ENABLED] AS [StandardFlowEnabled],
                   [IMPLICIT_FLOW_ENABLED] AS [ImplicitFlowEnabled],
                   [DIRECT_ACCESS_GRANTS_ENABLED] AS [DirectAccessGrantsEnabled],
                   [ALWAYS_DISPLAY_IN_CONSOLE] AS [AlwaysDisplayInConsole], [CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
              FROM [{{schema}}].[CLIENT]
             WHERE [ID] = @id AND [REALM_ID] = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[CLIENT]
             WHERE [ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND [REALM_ID] = @realm
             ORDER BY [CLIENT_ID]
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[CLIENT]
             WHERE [CLIENT_ID] = @clientId AND [REALM_ID] = @realm
            """;
        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT [ID], [ENABLED], [FULL_SCOPE_ALLOWED] AS [FullScopeAllowed], [CLIENT_ID] AS [ClientId],
                   [NOT_BEFORE] AS [NotBefore], [PUBLIC_CLIENT] AS [PublicClient], [SECRET], [BASE_URL] AS [BaseUrl],
                   [BEARER_ONLY] AS [BearerOnly], [MANAGEMENT_URL] AS [ManagementUrl],
                   [SURROGATE_AUTH_REQUIRED] AS [SurrogateAuthRequired], [REALM_ID] AS [RealmId], [PROTOCOL],
                   [NODE_REREG_TIMEOUT] AS [NodeReregTimeout], [FRONTCHANNEL_LOGOUT] AS [FrontchannelLogout],
                   [CONSENT_REQUIRED] AS [ConsentRequired], [NAME], [SERVICE_ACCOUNTS_ENABLED] AS [ServiceAccountsEnabled],
                   [CLIENT_AUTHENTICATOR_TYPE] AS [ClientAuthenticatorType], [ROOT_URL] AS [RootUrl], [DESCRIPTION],
                   [REGISTRATION_TOKEN] AS [RegistrationToken], [STANDARD_FLOW_ENABLED] AS [StandardFlowEnabled],
                   [IMPLICIT_FLOW_ENABLED] AS [ImplicitFlowEnabled],
                   [DIRECT_ACCESS_GRANTS_ENABLED] AS [DirectAccessGrantsEnabled],
                   [ALWAYS_DISPLAY_IN_CONSOLE] AS [AlwaysDisplayInConsole], [CREATED_TIMESTAMP] AS [CreatedTimestamp],
                   [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp]
              FROM [{{schema}}].[CLIENT]
             WHERE [CLIENT_ID] = @clientId AND [REALM_ID] = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = """
            SELECT [SCOPE_ID] AS [ClientScopeId]
              FROM [{{schema}}].[CLIENT_SCOPE_CLIENT]
             WHERE [CLIENT_ID] = @clientId AND [DEFAULT_SCOPE] = @defaultScope
            """;
        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[CLIENT_SCOPE]
             WHERE [REALM_ID] = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = """
            SELECT [ID], [NAME], [DESCRIPTION], [REALM_ID] AS [RealmId], [PROTOCOL]
              FROM [{{schema}}].[CLIENT_SCOPE]
             WHERE [REALM_ID] = @realm AND [PROTOCOL] = @protocol
            """;
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class CredentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT c.[ID], c.[SALT], c.[TYPE], c.[USER_ID] AS [UserId], c.[CREATED_DATE] AS [CreatedDate],
                   c.[USER_LABEL] AS [UserLabel], c.[SECRET_DATA] AS [SecretData],
                   c.[CREDENTIAL_DATA] AS [CredentialData], c.[PRIORITY], c.[VERSION]
              FROM [{{schema}}].[CREDENTIAL] c
             WHERE EXISTS (SELECT 1
                             FROM [{{schema}}].[USER_ENTITY] u
                            WHERE c.[USER_ID] = u.[ID] AND u.[ID] = @userId)
             ORDER BY c.[PRIORITY]
            """;
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT [IDENTITY_PROVIDER] AS [IdentityProvider], [REALM_ID] AS [RealmId],
                   [FEDERATED_USER_ID] AS [FederatedUserId], [FEDERATED_USERNAME] AS [FederatedUsername],
                   [TOKEN], [USER_ID] AS [UserId]
              FROM [{{schema}}].[FEDERATED_IDENTITY]
             WHERE [USER_ID] = @userId
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = """
            SELECT [IDENTITY_PROVIDER] AS [IdentityProvider], [REALM_ID] AS [RealmId],
                   [FEDERATED_USER_ID] AS [FederatedUserId], [FEDERATED_USERNAME] AS [FederatedUsername],
                   [TOKEN], [USER_ID] AS [UserId]
              FROM [{{schema}}].[FEDERATED_IDENTITY]
             WHERE [USER_ID] = @userId AND [IDENTITY_PROVIDER] = @identityProvider
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = """
            SELECT u.[ID], u.[USERNAME], u.[FIRST_NAME] AS [FirstName],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   u.[LAST_NAME] AS [LastName], u.[EMAIL], u.[ENABLED], u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint], u.[REALM_ID] AS [RealmId],
                   u.[FEDERATION_LINK] AS [FederationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY] u
             WHERE EXISTS (SELECT 1
                             FROM [{{schema}}].[FEDERATED_IDENTITY] link
                            WHERE link.[USER_ID] = u.[ID]
                              AND link.[REALM_ID] = @realmId
                              AND link.[IDENTITY_PROVIDER] = @identityProvider
                              AND link.[FEDERATED_USER_ID] = @userId)
            """;
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = """
            SELECT [ID], [NAME], [VALUE], [GROUP_ID] AS [GroupId]
              FROM [{{schema}}].[GROUP_ATTRIBUTE]
             WHERE [NAME] = @name AND [VALUE] = @value
            """;
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_GROUP]
             WHERE [REALM_ID] = @realm AND [TYPE] = 0 AND [PARENT_GROUP] = @parent
             ORDER BY [NAME] ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_GROUP]
             WHERE [REALM_ID] = @realm AND [TYPE] = 0 AND [PARENT_GROUP] IN @parentIds
            """;
        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GroupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = """
            SELECT [GROUP_ID] AS [GroupId], [ROLE_ID] AS [RoleId]
              FROM [{{schema}}].[GROUP_ROLE_MAPPING]
             WHERE [GROUP_ID] = @groupId AND [ROLE_ID] = @roleId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GroupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT [GROUP_ID] AS [GroupId], [ROLE_ID] AS [RoleId]
              FROM [{{schema}}].[GROUP_ROLE_MAPPING]
             WHERE [GROUP_ID] = @groupId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GroupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT [ROLE_ID] AS [RoleId]
              FROM [{{schema}}].[GROUP_ROLE_MAPPING]
             WHERE [GROUP_ID] = @groupId
            """;
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT [ID], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], [CLIENT_ROLE] AS [ClientRole],
                   [DESCRIPTION], [NAME], [REALM_ID] AS [RealmId], [CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT] = @client
             ORDER BY [NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT] = @client
            """;
        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT [ID], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], [CLIENT_ROLE] AS [ClientRole],
                   [DESCRIPTION], [NAME], [REALM_ID] AS [RealmId], [CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [NAME] = @name AND [CLIENT] = @client
            """;
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [NAME] = @name AND [CLIENT] = @client
            """;
        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class SearchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = """
            SELECT [ID], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], [CLIENT_ROLE] AS [ClientRole],
                   [DESCRIPTION], [NAME], [REALM_ID] AS [RealmId], [CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT] = @client
               AND (LOWER([NAME]) LIKE @search OR LOWER([DESCRIPTION]) LIKE @search)
             ORDER BY [NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT [ID], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], [CLIENT_ROLE] AS [ClientRole],
                   [DESCRIPTION], [NAME], [REALM_ID] AS [RealmId], [CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT_ROLE] = 0 AND [REALM_ID] = @realm
             ORDER BY [NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT_ROLE] = 0 AND [REALM_ID] = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT [ID], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], [CLIENT_ROLE] AS [ClientRole],
                   [DESCRIPTION], [NAME], [REALM_ID] AS [RealmId], [CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT_ROLE] = 0 AND [NAME] = @name AND [REALM_ID] = @realm
            """;
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT_ROLE] = 0 AND [NAME] = @name AND [REALM_ID] = @realm
            """;
        return connection.Query<dynamic>(sql, new { name, realm }).ToList();
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class SearchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = """
            SELECT [ID], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], [CLIENT_ROLE] AS [ClientRole],
                   [DESCRIPTION], [NAME], [REALM_ID] AS [RealmId], [CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [CLIENT_ROLE] = 0 AND [REALM_ID] = @realm
               AND (LOWER([NAME]) LIKE @search OR LOWER([DESCRIPTION]) LIKE @search)
             ORDER BY [NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [REALM_ID] = @realm AND [ID] IN @ids
             ORDER BY [NAME] ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT [ID]
              FROM [{{schema}}].[KEYCLOAK_ROLE]
             WHERE [REALM_ID] = @realm
               AND LOWER([NAME]) LIKE LOWER(CONCAT('%', @search, '%'))
               AND [ID] IN @ids
             ORDER BY [NAME] ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = """
            SELECT r.[ID], r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION], r.[NAME], r.[REALM_ID] AS [RealmId], r.[CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE] r
              INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
             WHERE c.[COMPOSITE] = @parentRoleId
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = """
            SELECT DISTINCT r.[ID], r.[CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint], r.[CLIENT_ROLE] AS [ClientRole],
                   r.[DESCRIPTION], r.[NAME], r.[REALM_ID] AS [RealmId], r.[CLIENT]
              FROM [{{schema}}].[KEYCLOAK_ROLE] r
              INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
             WHERE c.[COMPOSITE] IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = """
            SELECT [ID], [USER_ID] AS [UserId], [CLIENT_ID] AS [ClientId],
                   [CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider], [EXTERNAL_CLIENT_ID] AS [ExternalClientId],
                   [CREATED_DATE] AS [CreatedDate], [LAST_UPDATED_DATE] AS [LastUpdatedDate]
              FROM [{{schema}}].[USER_CONSENT]
             WHERE [USER_ID] = @userId AND [CLIENT_ID] = @clientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = """
            SELECT [ID], [USER_ID] AS [UserId], [CLIENT_ID] AS [ClientId],
                   [CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider], [EXTERNAL_CLIENT_ID] AS [ExternalClientId],
                   [CREATED_DATE] AS [CreatedDate], [LAST_UPDATED_DATE] AS [LastUpdatedDate]
              FROM [{{schema}}].[USER_CONSENT]
             WHERE [USER_ID] = @userId
               AND [CLIENT_STORAGE_PROVIDER] = @clientStorageProvider
               AND [EXTERNAL_CLIENT_ID] = @externalClientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT [ID], [USER_ID] AS [UserId], [CLIENT_ID] AS [ClientId],
                   [CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider], [EXTERNAL_CLIENT_ID] AS [ExternalClientId],
                   [CREATED_DATE] AS [CreatedDate], [LAST_UPDATED_DATE] AS [LastUpdatedDate]
              FROM [{{schema}}].[USER_CONSENT]
             WHERE [USER_ID] = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = """
            SELECT [ID], [USERNAME], [FIRST_NAME] AS [FirstName],
                   [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   [LAST_NAME] AS [LastName], [EMAIL], [ENABLED], [EMAIL_VERIFIED] AS [EmailVerified],
                   [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId],
                   [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   [NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY]
             WHERE [USERNAME] = @username AND [REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = """
            SELECT [ID], [USERNAME], [FIRST_NAME] AS [FirstName],
                   [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   [LAST_NAME] AS [LastName], [EMAIL], [ENABLED], [EMAIL_VERIFIED] AS [EmailVerified],
                   [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId],
                   [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   [NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY]
             WHERE [EMAIL] = @email AND [REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = """
            SELECT [ID], [USERNAME], [FIRST_NAME] AS [FirstName],
                   [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   [LAST_NAME] AS [LastName], [EMAIL], [ENABLED], [EMAIL_VERIFIED] AS [EmailVerified],
                   [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId],
                   [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   [NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY]
             WHERE [LAST_NAME] = @lastName AND [REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = """
            SELECT [ID], [USERNAME], [FIRST_NAME] AS [FirstName],
                   [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   [LAST_NAME] AS [LastName], [EMAIL], [ENABLED], [EMAIL_VERIFIED] AS [EmailVerified],
                   [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId],
                   [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   [NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY]
             WHERE [FIRST_NAME] = @first AND [LAST_NAME] = @last AND [REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = """
            SELECT [ID], [USERNAME], [FIRST_NAME] AS [FirstName],
                   [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   [LAST_NAME] AS [LastName], [EMAIL], [ENABLED], [EMAIL_VERIFIED] AS [EmailVerified],
                   [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId],
                   [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   [NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY]
             WHERE [SERVICE_ACCOUNT_CLIENT_LINK] = @clientInternalId AND [REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = """
            SELECT u.[ID], u.[USERNAME], u.[FIRST_NAME] AS [FirstName],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   u.[LAST_NAME] AS [LastName], u.[EMAIL], u.[ENABLED], u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint], u.[REALM_ID] AS [RealmId],
                   u.[FEDERATION_LINK] AS [FederationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY] u
              INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
             WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[VALUE] = @value
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = """
            SELECT u.[ID], u.[USERNAME], u.[FIRST_NAME] AS [FirstName],
                   u.[CREATED_TIMESTAMP] AS [CreatedTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp],
                   u.[LAST_NAME] AS [LastName], u.[EMAIL], u.[ENABLED], u.[EMAIL_VERIFIED] AS [EmailVerified],
                   u.[EMAIL_CONSTRAINT] AS [EmailConstraint], u.[REALM_ID] AS [RealmId],
                   u.[FEDERATION_LINK] AS [FederationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink],
                   u.[NOT_BEFORE] AS [NotBefore]
              FROM [{{schema}}].[USER_ENTITY] u
              INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
             WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[LONG_VALUE_HASH] = @longValueHash
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = """
            SELECT [USER_ID] AS [UserId], [GROUP_ID] AS [GroupId], [MEMBERSHIP_TYPE] AS [MembershipType]
              FROM [{{schema}}].[USER_GROUP_MEMBERSHIP]
             WHERE [USER_ID] = @userId AND [GROUP_ID] = @groupId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT [USER_ID] AS [UserId], [GROUP_ID] AS [GroupId], [MEMBERSHIP_TYPE] AS [MembershipType]
              FROM [{{schema}}].[USER_GROUP_MEMBERSHIP]
             WHERE [USER_ID] = @userId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT(m.[USER_ID]) AS [Count]
              FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
              INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID]
             WHERE u.[REALM_ID] = @realmId AND m.[GROUP_ID] IN @groupIds
            """;
        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = """
            SELECT [ROLE_ID] AS [RoleId], [USER_ID] AS [UserId]
              FROM [{{schema}}].[USER_ROLE_MAPPING]
             WHERE [USER_ID] = @userId AND [ROLE_ID] = @roleId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT [ROLE_ID] AS [RoleId], [USER_ID] AS [UserId]
              FROM [{{schema}}].[USER_ROLE_MAPPING]
             WHERE [USER_ID] = @userId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class UserRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT [ROLE_ID] AS [RoleId]
              FROM [{{schema}}].[USER_ROLE_MAPPING]
             WHERE [USER_ID] = @userId
            """;
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry the columns the mapped Java class maps (scalar and foreign-key columns); element collections, association objects, Key classes, equals/hashCode and accessor logic are not translated. Foreign-key columns become scalar string properties (for example UserId).",
    "Property names are the PascalCase form of the column names (CLIENT_ID -> ClientId). Dapper does not match underscore names by default, so every underscore column is aliased in the SQL to its property name; single-word columns match their property case-insensitively.",
    "Property types follow the database column: NULL columns are nullable (string?, long?, int?, bit as bool, byte[]? for binary); NOT NULL strings are initialised to string.Empty. CLIENT.NOT_BEFORE and NODE_REREG_TIMEOUT are int? because the columns are nullable, although the Java fields are int.",
    "Columns of a table that no mapped Java class maps (for example KEYCLOAK_ROLE.REALM) are not in any entity and not selected.",
    "Entity classes are produced for all 22 input entities, including the seven whose only named queries write and the three with no named query; those have no query file.",
    "Method names and parameter names are the named queries' names and the JPQL parameter names, kept as written (camelCase). Each query file's public static class is named after the method with the first letter capitalised and the suffix Query; each file is named after its method.",
    "Single-row or single-column projections return List<dynamic>; the entity-returning queries return List of the mapped entity. Queries returning a count (userCountInGroups) return List<dynamic> with the column alias Count.",
    "Only the read-only named queries are translated, as the excerpt's notes state. Queries that the excerpt rewrote are translated from the rewritten text (credentialByUser, the three FederatedIdentityEntity queries, the three GroupRoleMappingEntity queries, the three UserGroupMembershipEntity queries, the three UserRoleMappingEntity queries), with the key column used in place of the association.",
    "The association path m.user.realmId in userCountInGroups is an implicit inner join to USER_ENTITY; consent.user.id and similar paths to the id are compared with the foreign-key column, which the foreign keys make equivalent.",
    "The join query getChildRoles uses an inner join of KEYCLOAK_ROLE to COMPOSITE_ROLE on the child role; getChildRolesFromParentIds keeps DISTINCT, as the source does.",
    "The join in getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue is an inner join without DISTINCT, so a user with several matching attribute rows appears several times, as the JPQL join returns.",
    "Boolean literals in JPQL (true, false) become 1 and 0 for bit columns; boolean parameters are passed as bool, which Dapper sends as bit.",
    "ORDER BY clauses are kept as in the source; queries without an ORDER BY have no defined order, as in the source.",
    "Collection parameters (parentIds, parentRoleIds, ids, groupIds) are IEnumerable<string> and are expanded by Dapper with IN @name. An empty collection yields no rows, which matches the JPQL behaviour for an empty list.",
    "The search parameters are passed as the caller's pattern, as in the source; getRoleIdsByNameContainingFromIdList adds the % wildcards in SQL, as its JPQL does.",
    "Case-insensitive matching (LOWER, LIKE) and string equality follow the collation of the SQL Server database, as the JPQL does on the same database.",
    "Hibernate-only annotations (@Version, @Access, @Nationalized, @Fetch, @BatchSize) have no effect on the read queries and are not translated.",
    "The schema placeholder {{schema}} is written in every table reference, both in the annotations of the input (none are used here) and in the SQL text.",
    "Dapper's default type map is used; no custom type handlers or column-name mapping are set by these files, so the aliases are what make the underscore columns map.",
    "The translation was not executed or checked against a database; the compile and the result are untested."
  ]
}
```