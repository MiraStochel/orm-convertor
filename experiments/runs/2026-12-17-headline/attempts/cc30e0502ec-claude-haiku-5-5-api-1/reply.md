FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public string ClientId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? ClientId { get; set; }
    public bool Enabled { get; set; }
    public bool AlwaysDisplayInConsole { get; set; }
    public string? Secret { get; set; }
    public string? RegistrationToken { get; set; }
    public string? ClientAuthenticatorType { get; set; }
    public int? NotBefore { get; set; }
    public bool PublicClient { get; set; }
    public string? Protocol { get; set; }
    public bool FrontchannelLogout { get; set; }
    public bool FullScopeAllowed { get; set; }
    public string? RealmId { get; set; }
    public long? CreatedTimestamp { get; set; }
    public long? LastModifiedTimestamp { get; set; }
    public bool SurrogateAuthRequired { get; set; }
    public string? RootUrl { get; set; }
    public string? BaseUrl { get; set; }
    public string? ManagementUrl { get; set; }
    public bool BearerOnly { get; set; }
    public bool ConsentRequired { get; set; }
    public bool StandardFlowEnabled { get; set; }
    public bool ImplicitFlowEnabled { get; set; }
    public bool DirectAccessGrantsEnabled { get; set; }
    public bool ServiceAccountsEnabled { get; set; }
    public int? NodeReregTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public string ScopeId { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string ClientId { get; set; } = string.Empty;
    public string ScopeId { get; set; } = string.Empty;
    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? RealmId { get; set; }
    public string? Description { get; set; }
    public string? Protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public string ScopeId { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public string Composite { get; set; } = string.Empty;
    public string ChildRole { get; set; } = string.Empty;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Type { get; set; }
    public string? UserLabel { get; set; }
    public long? CreatedDate { get; set; }
    public string? UserId { get; set; }
    public string? SecretData { get; set; }
    public string? CredentialData { get; set; }
    public int? Priority { get; set; }
    public byte[]? Salt { get; set; }
    public int? Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public string RoleId { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public string UserConsentId { get; set; } = string.Empty;
    public string ScopeId { get; set; } = string.Empty;
    public string Parameter { get; set; } = string.Empty;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public string Id { get; set; } = string.Empty;
    public string? ClientId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public long? CreatedDate { get; set; }
    public long? LastUpdatedDate { get; set; }
    public string? ClientStorageProvider { get; set; }
    public string? ExternalClientId { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public string Id { get; set; } = string.Empty;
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

public class UserGroupMembershipEntity
{
    public string GroupId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string MembershipType { get; set; } = string.Empty;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public string UserId { get; set; } = string.Empty;
    public string RequiredAction { get; set; } = string.Empty;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public string RoleId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = """
            SELECT c.ID AS Id, c.NAME AS Name, c.DESCRIPTION AS Description, c.CLIENT_ID AS ClientId,
                   c.ENABLED AS Enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole,
                   c.SECRET AS Secret, c.REGISTRATION_TOKEN AS RegistrationToken,
                   c.CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType, c.NOT_BEFORE AS NotBefore,
                   c.PUBLIC_CLIENT AS PublicClient, c.PROTOCOL AS Protocol,
                   c.FRONTCHANNEL_LOGOUT AS FrontchannelLogout, c.FULL_SCOPE_ALLOWED AS FullScopeAllowed,
                   c.REALM_ID AS RealmId, c.CREATED_TIMESTAMP AS CreatedTimestamp,
                   c.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
                   c.SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired, c.ROOT_URL AS RootUrl,
                   c.BASE_URL AS BaseUrl, c.MANAGEMENT_URL AS ManagementUrl, c.BEARER_ONLY AS BearerOnly,
                   c.CONSENT_REQUIRED AS ConsentRequired, c.STANDARD_FLOW_ENABLED AS StandardFlowEnabled,
                   c.IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled,
                   c.DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled,
                   c.SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled,
                   c.NODE_REREG_TIMEOUT AS NodeReregTimeout
            FROM [{{schema}}].[CLIENT] c
            WHERE c.ID = @id AND c.REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT c.ID AS Id
            FROM [{{schema}}].[CLIENT] c
            WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = @realm
            ORDER BY c.CLIENT_ID
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT c.ID AS Id
            FROM [{{schema}}].[CLIENT] c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT c.ID AS Id, c.NAME AS Name, c.DESCRIPTION AS Description, c.CLIENT_ID AS ClientId,
                   c.ENABLED AS Enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole,
                   c.SECRET AS Secret, c.REGISTRATION_TOKEN AS RegistrationToken,
                   c.CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType, c.NOT_BEFORE AS NotBefore,
                   c.PUBLIC_CLIENT AS PublicClient, c.PROTOCOL AS Protocol,
                   c.FRONTCHANNEL_LOGOUT AS FrontchannelLogout, c.FULL_SCOPE_ALLOWED AS FullScopeAllowed,
                   c.REALM_ID AS RealmId, c.CREATED_TIMESTAMP AS CreatedTimestamp,
                   c.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
                   c.SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired, c.ROOT_URL AS RootUrl,
                   c.BASE_URL AS BaseUrl, c.MANAGEMENT_URL AS ManagementUrl, c.BEARER_ONLY AS BearerOnly,
                   c.CONSENT_REQUIRED AS ConsentRequired, c.STANDARD_FLOW_ENABLED AS StandardFlowEnabled,
                   c.IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled,
                   c.DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled,
                   c.SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled,
                   c.NODE_REREG_TIMEOUT AS NodeReregTimeout
            FROM [{{schema}}].[CLIENT] c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = """
            SELECT m.SCOPE_ID AS ClientScopeId
            FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
            WHERE m.CLIENT_ID = @clientId AND m.DEFAULT_SCOPE = @defaultScope
            """;
        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT s.ID AS Id
            FROM [{{schema}}].[CLIENT_SCOPE] s
            WHERE s.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = """
            SELECT s.ID AS Id, s.NAME AS Name, s.REALM_ID AS RealmId,
                   s.DESCRIPTION AS Description, s.PROTOCOL AS Protocol
            FROM [{{schema}}].[CLIENT_SCOPE] s
            WHERE s.REALM_ID = @realm AND s.PROTOCOL = @protocol
            """;
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT cred.ID AS Id, cred.TYPE AS Type, cred.USER_LABEL AS UserLabel,
                   cred.CREATED_DATE AS CreatedDate, cred.USER_ID AS UserId,
                   cred.SECRET_DATA AS SecretData, cred.CREDENTIAL_DATA AS CredentialData,
                   cred.PRIORITY AS Priority, cred.SALT AS Salt, cred.VERSION AS Version
            FROM [{{schema}}].[CREDENTIAL] cred
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[USER_ENTITY] u
                WHERE cred.USER_ID = u.ID AND u.ID = @userId)
            ORDER BY cred.PRIORITY
            """;
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT link.IDENTITY_PROVIDER AS IdentityProvider, link.REALM_ID AS RealmId,
                   link.FEDERATED_USER_ID AS FederatedUserId, link.FEDERATED_USERNAME AS FederatedUsername,
                   link.TOKEN AS Token, link.USER_ID AS UserId
            FROM [{{schema}}].[FEDERATED_IDENTITY] link
            WHERE link.USER_ID = @userId
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = """
            SELECT link.IDENTITY_PROVIDER AS IdentityProvider, link.REALM_ID AS RealmId,
                   link.FEDERATED_USER_ID AS FederatedUserId, link.FEDERATED_USERNAME AS FederatedUsername,
                   link.TOKEN AS Token, link.USER_ID AS UserId
            FROM [{{schema}}].[FEDERATED_IDENTITY] link
            WHERE link.USER_ID = @userId AND link.IDENTITY_PROVIDER = @identityProvider
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] link
                WHERE link.USER_ID = u.ID
                  AND link.REALM_ID = @realmId
                  AND link.IDENTITY_PROVIDER = @identityProvider
                  AND link.FEDERATED_USER_ID = @userId)
            """;
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = """
            SELECT attr.ID AS Id, attr.NAME AS Name, attr.VALUE AS Value, attr.GROUP_ID AS GroupId
            FROM [{{schema}}].[GROUP_ATTRIBUTE] attr
            WHERE attr.NAME = @name AND attr.VALUE = @value
            """;
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = """
            SELECT u.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_GROUP] u
            WHERE u.REALM_ID = @realm AND u.TYPE = 0 AND u.PARENT_GROUP = @parent
            ORDER BY u.NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = """
            SELECT g.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_GROUP] g
            WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP IN @parentIds
            """;
        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS RoleId, m.GROUP_ID AS GroupId
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.GROUP_ID = @groupId AND m.ROLE_ID = @roleId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS RoleId, m.GROUP_ID AS GroupId
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS RoleId
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT = @client
            ORDER BY r.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT r.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT = @client
            """;
        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.NAME = @name AND r.CLIENT = @client
            """;
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT r.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.NAME = @name AND r.CLIENT = @client
            """;
        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = """
            SELECT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT = @client
              AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
            ORDER BY r.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
            ORDER BY r.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
            """;
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT r.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { name, realm }).ToList();
    }
}
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = """
            SELECT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
              AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
            ORDER BY r.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.REALM_ID = @realm AND r.ID IN @ids
            ORDER BY r.NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.ID AS Id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.REALM_ID = @realm
              AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', @search, '%'))
              AND r.ID IN @ids
            ORDER BY r.NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = """
            SELECT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            JOIN [{{schema}}].[COMPOSITE_ROLE] cr ON r.ID = cr.CHILD_ROLE
            WHERE cr.COMPOSITE = @parentRoleId
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = """
            SELECT DISTINCT r.ID AS Id, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint,
                   r.CLIENT_ROLE AS ClientRole, r.DESCRIPTION AS Description, r.NAME AS Name,
                   r.REALM_ID AS RealmId, r.CLIENT AS Client
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            JOIN [{{schema}}].[COMPOSITE_ROLE] cr ON r.ID = cr.CHILD_ROLE
            WHERE cr.COMPOSITE IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = """
            SELECT uc.ID AS Id, uc.CLIENT_ID AS ClientId, uc.USER_ID AS UserId,
                   uc.CREATED_DATE AS CreatedDate, uc.LAST_UPDATED_DATE AS LastUpdatedDate,
                   uc.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
                   uc.EXTERNAL_CLIENT_ID AS ExternalClientId
            FROM [{{schema}}].[USER_CONSENT] uc
            WHERE uc.USER_ID = @userId AND uc.CLIENT_ID = @clientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = """
            SELECT uc.ID AS Id, uc.CLIENT_ID AS ClientId, uc.USER_ID AS UserId,
                   uc.CREATED_DATE AS CreatedDate, uc.LAST_UPDATED_DATE AS LastUpdatedDate,
                   uc.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
                   uc.EXTERNAL_CLIENT_ID AS ExternalClientId
            FROM [{{schema}}].[USER_CONSENT] uc
            WHERE uc.USER_ID = @userId
              AND uc.CLIENT_STORAGE_PROVIDER = @clientStorageProvider
              AND uc.EXTERNAL_CLIENT_ID = @externalClientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT uc.ID AS Id, uc.CLIENT_ID AS ClientId, uc.USER_ID AS UserId,
                   uc.CREATED_DATE AS CreatedDate, uc.LAST_UPDATED_DATE AS LastUpdatedDate,
                   uc.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
                   uc.EXTERNAL_CLIENT_ID AS ExternalClientId
            FROM [{{schema}}].[USER_CONSENT] uc
            WHERE uc.USER_ID = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.USERNAME = @username AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.EMAIL = @email AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.LAST_NAME = @lastName AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.FIRST_NAME = @first AND u.LAST_NAME = @last AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.VALUE = @value
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = """
            SELECT u.ID AS Id, u.EMAIL AS Email, u.EMAIL_CONSTRAINT AS EmailConstraint,
                   u.EMAIL_VERIFIED AS EmailVerified, u.ENABLED AS Enabled,
                   u.FEDERATION_LINK AS FederationLink, u.FIRST_NAME AS FirstName,
                   u.LAST_NAME AS LastName, u.REALM_ID AS RealmId, u.USERNAME AS Username,
                   u.CREATED_TIMESTAMP AS CreatedTimestamp,
                   u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
                   u.NOT_BEFORE AS NotBefore, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp
            FROM [{{schema}}].[USER_ENTITY] u
            INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = """
            SELECT m.GROUP_ID AS GroupId, m.USER_ID AS UserId, m.MEMBERSHIP_TYPE AS MembershipType
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            WHERE m.USER_ID = @userId AND m.GROUP_ID = @groupId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.GROUP_ID AS GroupId, m.USER_ID AS UserId, m.MEMBERSHIP_TYPE AS MembershipType
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT(m.USER_ID) AS UserCount
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.ID = m.USER_ID
            WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds
            """;
        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS RoleId, m.USER_ID AS UserId
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.USER_ID = @userId AND m.ROLE_ID = @roleId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS RoleId, m.USER_ID AS UserId
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS RoleId
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.keycloak.models.jpa.entities is kept as the C# file-scoped namespace, spelled as in the input, in entity and query files.",
    "Entity classes: one class per Java entity, named as the Java class. Properties are the columns the Java entity maps, named in PascalCase from the column name with underscores removed (CLIENT_ID to ClientId, LONG_VALUE_HASH_LOWER_CASE to LongValueHashLowerCase), typed from the SQL Server type and nullability of the column. Nullable columns are nullable C# types, including columns whose Java type is primitive but whose DDL column is nullable.",
    "Associations (ManyToOne, key classes) are translated to the foreign key column they stand on, typed as the string id of the referenced row. Java-only members (Key classes, equals, hashCode, lifecycle callbacks, Optional and enum accessors, generated defaults) are not translated; the stored value is the column value (for example UserConsentClientScopeEntity.Parameter keeps the stored '#N A#' marker, and MembershipType stays a string).",
    "Element collections and map collections (CLIENT_AUTH_FLOW_BINDINGS, CLIENT_NODE_REGISTRATIONS, PROTOCOL_MAPPER_CONFIG, and the collection tables WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING) are not properties of their owning entity; they are not translated as columns of those entities, and no query reads them.",
    "RoleEntity maps the columns Java maps; the REALM column of KEYCLOAK_ROLE, which the Java entity does not map, is not a property. GroupEntity maps ORG_ID as OrgId, since the OrganizationEntity association is outside the excerpt.",
    "Query files: one file per named query, named after the query with the suffix Query (for example GetClientByIdQuery.cs). The method keeps the query name as its method name, and its parameters keep the names of the HQL parameters; the anonymous parameter object uses the same names as the SQL parameters.",
    "Return types: a query that selects its entity alias returns List of the entity class; a query that selects a projection or an aggregate returns List of dynamic. Projection and count columns are aliased to C# names (Id, RoleId, ClientScopeId, UserCount) and the alias Count is avoided because Dapper dynamic rows expose a Count member.",
    "Column matching: Dapper matches names without underscore stripping and the library setting for that is not used, so every selected column is aliased to the property name in the SQL text, and the SELECT lists of entity queries name every mapped column.",
    "Translation of HQL to T-SQL: table aliases are short letters; the schema is written as [{{schema}}] on every table; HQL boolean literals are written as the bit values 1 and 0; HQL implicit joins through association paths (m.user.realmId, c.parentRole.id, u.attributes) are written as INNER JOIN on the foreign key columns; HQL join u.attributes becomes a join to USER_ATTRIBUTE on USER_ID; select distinct and order by are kept.",
    "The rewritten queries of the input are translated as rewritten: credentialByUser, findFederatedIdentityByUser, findFederatedIdentityByUserAndProvider, findUserByFederatedIdentityAndRealm, groupHasRole, groupRoleMappings, groupRoleMappingIds, userGroupMembership, userMemberOf, userCountInGroups (counts USER_ID), userHasRole, userRoleMappings, userRoleMappingIds. The path form link.USER_ID used in the input is read as the column USER_ID of the table.",
    "Bulk delete, bulk update and bulk insert statements, and the query getAllRedirectUrisOfEnabledClients left out by the excerpt, are not translated, as the input notes say.",
    "LIKE patterns are passed in by the caller in the search parameter, as the HQL passes them; getRoleIdsByNameContainingFromIdList wraps the search value in percent signs with CONCAT, as the HQL does.",
    "Collection parameters (ids, parentIds, parentRoleIds, groupIds) are IEnumerable of string and are expanded by Dapper into the IN list; the caller must not pass an empty collection, because an empty IN list is not valid T-SQL.",
    "The parameter defaultScope of clientScopeClientMappingIdsByClient is bool and the parameter longValueHash of getRealmUsersByAttributeNameAndLongValue is byte array, matching the BIT and BINARY columns they are compared with.",
    "The caller supplies the open connection; the methods do not open, commit or close it, and they do not replace the schema placeholder, which the build step replaces before compilation.",
    "ClientScopeClientMappingIdsByClient, GetClientScopeIds and the other projections select the single column aliased as in the HQL projection; no SELECT of the entity is added to them.",
    "No database was contacted, no tool was used, and the translation was not compiled or run; the correctness of the SQL text was checked by reading only."
  ]
}
```