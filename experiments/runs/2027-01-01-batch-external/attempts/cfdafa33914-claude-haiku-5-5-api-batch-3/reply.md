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
    public int NotBefore { get; set; }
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
    public int NodeReregTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public string ScopeId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string ScopeId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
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
    public string? Description { get; set; }
    public string? RealmId { get; set; }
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
    public int Priority { get; set; }
    public byte[]? Salt { get; set; }
    public int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public string UserId { get; set; } = string.Empty;
    public string? RealmId { get; set; }
    public string IdentityProvider { get; set; } = string.Empty;
    public string? FederatedUserId { get; set; }
    public string? FederatedUsername { get; set; }
    public string? Token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public string Id { get; set; } = string.Empty;
    public string? GroupId { get; set; }
    public string? Name { get; set; }
    public string? Value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? ParentGroup { get; set; }
    public string? RealmId { get; set; }
    public int Type { get; set; }
    public long? CreatedTimestamp { get; set; }
    public long? LastModifiedTimestamp { get; set; }
    public string? OrgId { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public string GroupId { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Protocol { get; set; }
    public string? ProtocolMapperName { get; set; }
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
    public string? RoleId { get; set; }
    public string? Name { get; set; }
    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? RealmId { get; set; }
    public bool ClientRole { get; set; }
    public string? Client { get; set; }
    public string? ClientRealmConstraint { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public string Id { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string? Name { get; set; }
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
    public string? UserId { get; set; }
    public string? ClientId { get; set; }
    public string? ClientStorageProvider { get; set; }
    public string? ExternalClientId { get; set; }
    public long? CreatedDate { get; set; }
    public long? LastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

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
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public string UserId { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string? MembershipType { get; set; }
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
    public string UserId { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
}
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, CLIENT_ID AS ClientId, ENABLED AS Enabled, ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole, SECRET AS Secret, REGISTRATION_TOKEN AS RegistrationToken, CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType, NOT_BEFORE AS NotBefore, PUBLIC_CLIENT AS PublicClient, PROTOCOL AS Protocol, FRONTCHANNEL_LOGOUT AS FrontchannelLogout, FULL_SCOPE_ALLOWED AS FullScopeAllowed, REALM_ID AS RealmId, CREATED_TIMESTAMP AS CreatedTimestamp, LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired, ROOT_URL AS RootUrl, BASE_URL AS BaseUrl, MANAGEMENT_URL AS ManagementUrl, BEARER_ONLY AS BearerOnly, CONSENT_REQUIRED AS ConsentRequired, STANDARD_FLOW_ENABLED AS StandardFlowEnabled, IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled, NODE_REREG_TIMEOUT AS NodeReregTimeout
            FROM {{schema}}.CLIENT
            WHERE ID = @id AND REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.CLIENT
            WHERE ALWAYS_DISPLAY_IN_CONSOLE = 1 AND REALM_ID = @realm
            ORDER BY CLIENT_ID
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.CLIENT
            WHERE CLIENT_ID = @clientId AND REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, CLIENT_ID AS ClientId, ENABLED AS Enabled, ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole, SECRET AS Secret, REGISTRATION_TOKEN AS RegistrationToken, CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType, NOT_BEFORE AS NotBefore, PUBLIC_CLIENT AS PublicClient, PROTOCOL AS Protocol, FRONTCHANNEL_LOGOUT AS FrontchannelLogout, FULL_SCOPE_ALLOWED AS FullScopeAllowed, REALM_ID AS RealmId, CREATED_TIMESTAMP AS CreatedTimestamp, LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired, ROOT_URL AS RootUrl, BASE_URL AS BaseUrl, MANAGEMENT_URL AS ManagementUrl, BEARER_ONLY AS BearerOnly, CONSENT_REQUIRED AS ConsentRequired, STANDARD_FLOW_ENABLED AS StandardFlowEnabled, IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled, NODE_REREG_TIMEOUT AS NodeReregTimeout
            FROM {{schema}}.CLIENT
            WHERE CLIENT_ID = @clientId AND REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = """
            SELECT SCOPE_ID AS ScopeId
            FROM {{schema}}.CLIENT_SCOPE_CLIENT
            WHERE CLIENT_ID = @clientId AND DEFAULT_SCOPE = @defaultScope
            """;
        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.CLIENT_SCOPE
            WHERE REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, REALM_ID AS RealmId, PROTOCOL AS Protocol
            FROM {{schema}}.CLIENT_SCOPE
            WHERE REALM_ID = @realm AND PROTOCOL = @protocol
            """;
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT cred.ID AS Id, cred.TYPE AS Type, cred.USER_LABEL AS UserLabel, cred.CREATED_DATE AS CreatedDate, cred.USER_ID AS UserId, cred.SECRET_DATA AS SecretData, cred.CREDENTIAL_DATA AS CredentialData, cred.PRIORITY AS Priority, cred.SALT AS Salt, cred.VERSION AS Version
            FROM {{schema}}.CREDENTIAL cred
            WHERE EXISTS (SELECT 1 FROM {{schema}}.USER_ENTITY u WHERE cred.USER_ID = u.ID AND u.ID = @userId)
            ORDER BY cred.PRIORITY
            """;
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT USER_ID AS UserId, REALM_ID AS RealmId, IDENTITY_PROVIDER AS IdentityProvider, FEDERATED_USER_ID AS FederatedUserId, FEDERATED_USERNAME AS FederatedUsername, TOKEN AS Token
            FROM {{schema}}.FEDERATED_IDENTITY
            WHERE USER_ID = @userId
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = """
            SELECT USER_ID AS UserId, REALM_ID AS RealmId, IDENTITY_PROVIDER AS IdentityProvider, FEDERATED_USER_ID AS FederatedUserId, FEDERATED_USERNAME AS FederatedUsername, TOKEN AS Token
            FROM {{schema}}.FEDERATED_IDENTITY
            WHERE USER_ID = @userId AND IDENTITY_PROVIDER = @identityProvider
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = """
            SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email, u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint, u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY u
            WHERE EXISTS (
                SELECT 1 FROM {{schema}}.FEDERATED_IDENTITY link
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = """
            SELECT ID AS Id, GROUP_ID AS GroupId, NAME AS Name, VALUE AS Value
            FROM {{schema}}.GROUP_ATTRIBUTE
            WHERE NAME = @name AND VALUE = @value
            """;
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_GROUP
            WHERE REALM_ID = @realm AND TYPE = 0 AND PARENT_GROUP = @parent
            ORDER BY NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_GROUP
            WHERE REALM_ID = @realm AND TYPE = 0 AND PARENT_GROUP IN @parentIds
            """;
        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = """
            SELECT GROUP_ID AS GroupId, ROLE_ID AS RoleId
            FROM {{schema}}.GROUP_ROLE_MAPPING
            WHERE GROUP_ID = @groupId AND ROLE_ID = @roleId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT GROUP_ID AS GroupId, ROLE_ID AS RoleId
            FROM {{schema}}.GROUP_ROLE_MAPPING
            WHERE GROUP_ID = @groupId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT ROLE_ID AS RoleId
            FROM {{schema}}.GROUP_ROLE_MAPPING
            WHERE GROUP_ID = @groupId
            """;
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, REALM_ID AS RealmId, CLIENT_ROLE AS ClientRole, CLIENT AS Client, CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT = @client
            ORDER BY NAME
            """;
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT = @client
            """;
        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, REALM_ID AS RealmId, CLIENT_ROLE AS ClientRole, CLIENT AS Client, CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE NAME = @name AND CLIENT = @client
            """;
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE NAME = @name AND CLIENT = @client
            """;
        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, REALM_ID AS RealmId, CLIENT_ROLE AS ClientRole, CLIENT AS Client, CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT = @client
              AND (LOWER(NAME) LIKE @search OR LOWER(DESCRIPTION) LIKE @search)
            ORDER BY NAME
            """;
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, REALM_ID AS RealmId, CLIENT_ROLE AS ClientRole, CLIENT AS Client, CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT_ROLE = 0 AND REALM_ID = @realm
            ORDER BY NAME
            """;
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT_ROLE = 0 AND REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, REALM_ID AS RealmId, CLIENT_ROLE AS ClientRole, CLIENT AS Client, CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT_ROLE = 0 AND NAME = @name AND REALM_ID = @realm
            """;
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT_ROLE = 0 AND NAME = @name AND REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { name, realm }).ToList();
    }
}
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = """
            SELECT ID AS Id, NAME AS Name, DESCRIPTION AS Description, REALM_ID AS RealmId, CLIENT_ROLE AS ClientRole, CLIENT AS Client, CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE CLIENT_ROLE = 0 AND REALM_ID = @realm
              AND (LOWER(NAME) LIKE @search OR LOWER(DESCRIPTION) LIKE @search)
            ORDER BY NAME
            """;
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE REALM_ID = @realm AND ID IN @ids
            ORDER BY NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT ID AS Id
            FROM {{schema}}.KEYCLOAK_ROLE
            WHERE REALM_ID = @realm
              AND LOWER(NAME) LIKE LOWER(CONCAT('%', @search, '%'))
              AND ID IN @ids
            ORDER BY NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = """
            SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId, r.CLIENT_ROLE AS ClientRole, r.CLIENT AS Client, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE r
            INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
            WHERE c.COMPOSITE = @parentRoleId
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = """
            SELECT DISTINCT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId, r.CLIENT_ROLE AS ClientRole, r.CLIENT AS Client, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
            FROM {{schema}}.KEYCLOAK_ROLE r
            INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
            WHERE c.COMPOSITE IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = """
            SELECT ID AS Id, USER_ID AS UserId, CLIENT_ID AS ClientId, CLIENT_STORAGE_PROVIDER AS ClientStorageProvider, EXTERNAL_CLIENT_ID AS ExternalClientId, CREATED_DATE AS CreatedDate, LAST_UPDATED_DATE AS LastUpdatedDate
            FROM {{schema}}.USER_CONSENT
            WHERE USER_ID = @userId AND CLIENT_ID = @clientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = """
            SELECT ID AS Id, USER_ID AS UserId, CLIENT_ID AS ClientId, CLIENT_STORAGE_PROVIDER AS ClientStorageProvider, EXTERNAL_CLIENT_ID AS ExternalClientId, CREATED_DATE AS CreatedDate, LAST_UPDATED_DATE AS LastUpdatedDate
            FROM {{schema}}.USER_CONSENT
            WHERE USER_ID = @userId AND CLIENT_STORAGE_PROVIDER = @clientStorageProvider AND EXTERNAL_CLIENT_ID = @externalClientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT ID AS Id, USER_ID AS UserId, CLIENT_ID AS ClientId, CLIENT_STORAGE_PROVIDER AS ClientStorageProvider, EXTERNAL_CLIENT_ID AS ExternalClientId, CREATED_DATE AS CreatedDate, LAST_UPDATED_DATE AS LastUpdatedDate
            FROM {{schema}}.USER_CONSENT
            WHERE USER_ID = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = """
            SELECT ID AS Id, USERNAME AS Username, FIRST_NAME AS FirstName, CREATED_TIMESTAMP AS CreatedTimestamp, LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, LAST_NAME AS LastName, EMAIL AS Email, ENABLED AS Enabled, EMAIL_VERIFIED AS EmailVerified, EMAIL_CONSTRAINT AS EmailConstraint, REALM_ID AS RealmId, FEDERATION_LINK AS FederationLink, SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY
            WHERE USERNAME = @username AND REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = """
            SELECT ID AS Id, USERNAME AS Username, FIRST_NAME AS FirstName, CREATED_TIMESTAMP AS CreatedTimestamp, LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, LAST_NAME AS LastName, EMAIL AS Email, ENABLED AS Enabled, EMAIL_VERIFIED AS EmailVerified, EMAIL_CONSTRAINT AS EmailConstraint, REALM_ID AS RealmId, FEDERATION_LINK AS FederationLink, SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY
            WHERE EMAIL = @email AND REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = """
            SELECT ID AS Id, USERNAME AS Username, FIRST_NAME AS FirstName, CREATED_TIMESTAMP AS CreatedTimestamp, LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, LAST_NAME AS LastName, EMAIL AS Email, ENABLED AS Enabled, EMAIL_VERIFIED AS EmailVerified, EMAIL_CONSTRAINT AS EmailConstraint, REALM_ID AS RealmId, FEDERATION_LINK AS FederationLink, SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY
            WHERE LAST_NAME = @lastName AND REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = """
            SELECT ID AS Id, USERNAME AS Username, FIRST_NAME AS FirstName, CREATED_TIMESTAMP AS CreatedTimestamp, LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, LAST_NAME AS LastName, EMAIL AS Email, ENABLED AS Enabled, EMAIL_VERIFIED AS EmailVerified, EMAIL_CONSTRAINT AS EmailConstraint, REALM_ID AS RealmId, FEDERATION_LINK AS FederationLink, SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY
            WHERE FIRST_NAME = @first AND LAST_NAME = @last AND REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = """
            SELECT ID AS Id, USERNAME AS Username, FIRST_NAME AS FirstName, CREATED_TIMESTAMP AS CreatedTimestamp, LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, LAST_NAME AS LastName, EMAIL AS Email, ENABLED AS Enabled, EMAIL_VERIFIED AS EmailVerified, EMAIL_CONSTRAINT AS EmailConstraint, REALM_ID AS RealmId, FEDERATION_LINK AS FederationLink, SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY
            WHERE SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = """
            SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email, u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint, u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY u
            INNER JOIN {{schema}}.USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.VALUE = @value
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = """
            SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp, u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email, u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint, u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
            FROM {{schema}}.USER_ENTITY u
            INNER JOIN {{schema}}.USER_ATTRIBUTE attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = """
            SELECT USER_ID AS UserId, GROUP_ID AS GroupId, MEMBERSHIP_TYPE AS MembershipType
            FROM {{schema}}.USER_GROUP_MEMBERSHIP
            WHERE USER_ID = @userId AND GROUP_ID = @groupId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT USER_ID AS UserId, GROUP_ID AS GroupId, MEMBERSHIP_TYPE AS MembershipType
            FROM {{schema}}.USER_GROUP_MEMBERSHIP
            WHERE USER_ID = @userId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT(m.USER_ID) AS UserCount
            FROM {{schema}}.USER_GROUP_MEMBERSHIP m
            INNER JOIN {{schema}}.USER_ENTITY u ON u.ID = m.USER_ID
            WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds
            """;
        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = """
            SELECT USER_ID AS UserId, ROLE_ID AS RoleId
            FROM {{schema}}.USER_ROLE_MAPPING
            WHERE USER_ID = @userId AND ROLE_ID = @roleId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT USER_ID AS UserId, ROLE_ID AS RoleId
            FROM {{schema}}.USER_ROLE_MAPPING
            WHERE USER_ID = @userId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT ROLE_ID AS RoleId
            FROM {{schema}}.USER_ROLE_MAPPING
            WHERE USER_ID = @userId
            """;
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace is the Java package org.keycloak.models.jpa.entities, used as a dotted C# file-scoped namespace in all files.",
    "Entity properties are named after the mapped columns in PascalCase (CLIENT_ID -> ClientId, NODE_REREG_TIMEOUT -> NodeReregTimeout). Dapper does not match underscores, so every SQL text aliases each column to its property name.",
    "Entity classes carry no table attribute and no Hibernate relations; the schema placeholder appears only in the SQL texts, where every table is written as {{schema}}.<TABLE>.",
    "Association columns (ManyToOne join columns) are mapped as string key properties; element collections (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING as collection) and the nested Key classes are not mapped, since Dapper needs no composite-key class.",
    "Primitive Java fields (boolean, int) map to non-null bool/int, assuming the Hibernate-generated columns are NOT NULL; other columns are string?, long?, byte[]? and primary-key columns are non-null string.",
    "Column types are assumed: Long fields as BIGINT, boolean as BIT, int as INT, byte[] as VARBINARY.",
    "The HQL paths USER_ID (FederatedIdentityEntity, UserGroupMembershipEntity, UserRoleMappingEntity) and GROUP_ID (GroupRoleMappingEntity) name no attribute of those entities as written; they are translated to the mapped columns USER_ID and GROUP_ID. Hibernate would reject these paths at startup as written, so this reading is my decision.",
    "HQL implicit joins are translated as inner joins: m.user.realmId in userCountInGroups joins USER_ENTITY; the join through u.attributes in the two user attribute queries joins USER_ATTRIBUTE without DISTINCT, preserving the duplicate user rows a plain join produces.",
    "The EXISTS subqueries and the joins in getChildRoles/getChildRolesFromParentIds use the foreign-key columns directly (c.childRole.id is CHILD_ROLE, c.parentRole.id is COMPOSITE). DISTINCT is kept only in getChildRolesFromParentIds, as written.",
    "HQL 'clientRole = false' is translated as CLIENT_ROLE = 0; 'alwaysDisplayInConsole = true' as ALWAYS_DISPLAY_IN_CONSOLE = 1.",
    "Queries without order by in HQL keep no ORDER BY; those with order by keep it unchanged.",
    "Projection queries return List<dynamic> from Query<dynamic>, with the selected column aliased to the property name (Id, ScopeId, GroupId, RoleId) and the count aliased to UserCount.",
    "IN lists are passed as IEnumerable<string> and expanded by Dapper; an empty list gives an IN (NULL) clause that matches no row, as the HQL empty list does.",
    "Method names keep the query names exactly; each query is in its own class named <QueryName with first letter capitalised>Query, in a file named <class>.cs.",
    "Parameter names and order follow the source query; types are string for text parameters, bool for the defaultScope and byte[] for longValueHash parameters.",
    "String comparison, LIKE and LOWER rely on the database collation SQL_Latin1_General_CP1_CI_AS exactly as the HQL did.",
    "The @Access(AccessType.PROPERTY) annotations and the Java-side defaults (generated email constraint, timestamps, Key equality) have no counterpart in the translation and are not reproduced."
  ]
}
```