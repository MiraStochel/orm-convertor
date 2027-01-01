FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public string CLIENT_ID { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string? VALUE { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public string ID { get; set; } = string.Empty;
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? CLIENT_ID { get; set; }
    public bool ENABLED { get; set; }
    public bool ALWAYS_DISPLAY_IN_CONSOLE { get; set; }
    public string? SECRET { get; set; }
    public string? REGISTRATION_TOKEN { get; set; }
    public string? CLIENT_AUTHENTICATOR_TYPE { get; set; }
    public int? NOT_BEFORE { get; set; }
    public bool PUBLIC_CLIENT { get; set; }
    public string? PROTOCOL { get; set; }
    public bool FRONTCHANNEL_LOGOUT { get; set; }
    public bool FULL_SCOPE_ALLOWED { get; set; }
    public string? REALM_ID { get; set; }
    public long? CREATED_TIMESTAMP { get; set; }
    public long? LAST_MODIFIED_TIMESTAMP { get; set; }
    public bool SURROGATE_AUTH_REQUIRED { get; set; }
    public string? ROOT_URL { get; set; }
    public string? BASE_URL { get; set; }
    public string? MANAGEMENT_URL { get; set; }
    public bool BEARER_ONLY { get; set; }
    public bool CONSENT_REQUIRED { get; set; }
    public bool STANDARD_FLOW_ENABLED { get; set; }
    public bool IMPLICIT_FLOW_ENABLED { get; set; }
    public bool DIRECT_ACCESS_GRANTS_ENABLED { get; set; }
    public bool SERVICE_ACCOUNTS_ENABLED { get; set; }
    public int? NODE_REREG_TIMEOUT { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public string SCOPE_ID { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string? VALUE { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string SCOPE_ID { get; set; } = string.Empty;
    public string CLIENT_ID { get; set; } = string.Empty;
    public bool DEFAULT_SCOPE { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public string ID { get; set; } = string.Empty;
    public string? NAME { get; set; }
    public string? REALM_ID { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? PROTOCOL { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public string SCOPE_ID { get; set; } = string.Empty;
    public string ROLE_ID { get; set; } = string.Empty;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public string COMPOSITE { get; set; } = string.Empty;
    public string CHILD_ROLE { get; set; } = string.Empty;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public string ID { get; set; } = string.Empty;
    public string? TYPE { get; set; }
    public string? USER_LABEL { get; set; }
    public long? CREATED_DATE { get; set; }
    public string? USER_ID { get; set; }
    public string? SECRET_DATA { get; set; }
    public string? CREDENTIAL_DATA { get; set; }
    public int? PRIORITY { get; set; }
    public byte[]? SALT { get; set; }
    public int? VERSION { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public string USER_ID { get; set; } = string.Empty;
    public string? REALM_ID { get; set; }
    public string IDENTITY_PROVIDER { get; set; } = string.Empty;
    public string? FEDERATED_USER_ID { get; set; }
    public string? FEDERATED_USERNAME { get; set; }
    public string? TOKEN { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public string ID { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string? VALUE { get; set; }
    public string GROUP_ID { get; set; } = string.Empty;
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public string ID { get; set; } = string.Empty;
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string PARENT_GROUP { get; set; } = string.Empty;
    public string? REALM_ID { get; set; }
    public int TYPE { get; set; }
    public string? ORG_ID { get; set; }
    public long? CREATED_TIMESTAMP { get; set; }
    public long? LAST_MODIFIED_TIMESTAMP { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public string GROUP_ID { get; set; } = string.Empty;
    public string ROLE_ID { get; set; } = string.Empty;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public string ID { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string PROTOCOL { get; set; } = string.Empty;
    public string PROTOCOL_MAPPER_NAME { get; set; } = string.Empty;
    public string? CLIENT_ID { get; set; }
    public string? CLIENT_SCOPE_ID { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public string ID { get; set; } = string.Empty;
    public string ROLE_ID { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string? VALUE { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public string ID { get; set; } = string.Empty;
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? REALM_ID { get; set; }
    public bool CLIENT_ROLE { get; set; }
    public string? CLIENT { get; set; }
    public string? CLIENT_REALM_CONSTRAINT { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public string ID { get; set; } = string.Empty;
    public string USER_ID { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string? VALUE { get; set; }
    public byte[]? LONG_VALUE_HASH { get; set; }
    public byte[]? LONG_VALUE_HASH_LOWER_CASE { get; set; }
    public string? LONG_VALUE { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public string USER_CONSENT_ID { get; set; } = string.Empty;
    public string SCOPE_ID { get; set; } = string.Empty;
    public string PARAMETER { get; set; } = string.Empty;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public string ID { get; set; } = string.Empty;
    public string USER_ID { get; set; } = string.Empty;
    public string? CLIENT_ID { get; set; }
    public long? CREATED_DATE { get; set; }
    public long? LAST_UPDATED_DATE { get; set; }
    public string? CLIENT_STORAGE_PROVIDER { get; set; }
    public string? EXTERNAL_CLIENT_ID { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public string ID { get; set; } = string.Empty;
    public string? USERNAME { get; set; }
    public string? FIRST_NAME { get; set; }
    public long? CREATED_TIMESTAMP { get; set; }
    public long? LAST_MODIFIED_TIMESTAMP { get; set; }
    public string? LAST_NAME { get; set; }
    public string? EMAIL { get; set; }
    public bool ENABLED { get; set; }
    public bool EMAIL_VERIFIED { get; set; }
    public string? EMAIL_CONSTRAINT { get; set; }
    public string? REALM_ID { get; set; }
    public string? FEDERATION_LINK { get; set; }
    public string? SERVICE_ACCOUNT_CLIENT_LINK { get; set; }
    public int NOT_BEFORE { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public string USER_ID { get; set; } = string.Empty;
    public string GROUP_ID { get; set; } = string.Empty;
    public string MEMBERSHIP_TYPE { get; set; } = string.Empty;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public string USER_ID { get; set; } = string.Empty;
    public string REQUIRED_ACTION { get; set; } = string.Empty;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public string USER_ID { get; set; } = string.Empty;
    public string ROLE_ID { get; set; } = string.Empty;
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
            SELECT c.ID, c.NAME, c.DESCRIPTION, c.CLIENT_ID, c.ENABLED, c.ALWAYS_DISPLAY_IN_CONSOLE,
                   c.SECRET, c.REGISTRATION_TOKEN, c.CLIENT_AUTHENTICATOR_TYPE, c.NOT_BEFORE, c.PUBLIC_CLIENT,
                   c.PROTOCOL, c.FRONTCHANNEL_LOGOUT, c.FULL_SCOPE_ALLOWED, c.REALM_ID, c.CREATED_TIMESTAMP,
                   c.LAST_MODIFIED_TIMESTAMP, c.SURROGATE_AUTH_REQUIRED, c.ROOT_URL, c.BASE_URL, c.MANAGEMENT_URL,
                   c.BEARER_ONLY, c.CONSENT_REQUIRED, c.STANDARD_FLOW_ENABLED, c.IMPLICIT_FLOW_ENABLED,
                   c.DIRECT_ACCESS_GRANTS_ENABLED, c.SERVICE_ACCOUNTS_ENABLED, c.NODE_REREG_TIMEOUT
            FROM [{{schema}}].[CLIENT] c
            WHERE c.ID = @id AND c.REALM_ID = @realm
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
            SELECT c.ID AS id
            FROM [{{schema}}].[CLIENT] c
            WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = @realm
            ORDER BY c.CLIENT_ID
            """;
        return connection.Query(sql, new { realm }).ToList();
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
            SELECT c.ID AS id
            FROM [{{schema}}].[CLIENT] c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
            """;
        return connection.Query(sql, new { clientId, realm }).ToList();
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
            SELECT c.ID, c.NAME, c.DESCRIPTION, c.CLIENT_ID, c.ENABLED, c.ALWAYS_DISPLAY_IN_CONSOLE,
                   c.SECRET, c.REGISTRATION_TOKEN, c.CLIENT_AUTHENTICATOR_TYPE, c.NOT_BEFORE, c.PUBLIC_CLIENT,
                   c.PROTOCOL, c.FRONTCHANNEL_LOGOUT, c.FULL_SCOPE_ALLOWED, c.REALM_ID, c.CREATED_TIMESTAMP,
                   c.LAST_MODIFIED_TIMESTAMP, c.SURROGATE_AUTH_REQUIRED, c.ROOT_URL, c.BASE_URL, c.MANAGEMENT_URL,
                   c.BEARER_ONLY, c.CONSENT_REQUIRED, c.STANDARD_FLOW_ENABLED, c.IMPLICIT_FLOW_ENABLED,
                   c.DIRECT_ACCESS_GRANTS_ENABLED, c.SERVICE_ACCOUNTS_ENABLED, c.NODE_REREG_TIMEOUT
            FROM [{{schema}}].[CLIENT] c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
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
            SELECT s.ID AS id
            FROM [{{schema}}].[CLIENT_SCOPE] s
            WHERE s.REALM_ID = @realm
            """;
        return connection.Query(sql, new { realm }).ToList();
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
            SELECT s.ID, s.NAME, s.REALM_ID, s.DESCRIPTION, s.PROTOCOL
            FROM [{{schema}}].[CLIENT_SCOPE] s
            WHERE s.REALM_ID = @realm AND s.PROTOCOL = @protocol
            """;
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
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
            SELECT m.SCOPE_ID AS clientScopeId
            FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
            WHERE m.CLIENT_ID = @clientId AND m.DEFAULT_SCOPE = @defaultScope
            """;
        return connection.Query(sql, new { clientId, defaultScope }).ToList();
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
            SELECT cred.ID, cred.TYPE, cred.USER_LABEL, cred.CREATED_DATE, cred.USER_ID,
                   cred.SECRET_DATA, cred.CREDENTIAL_DATA, cred.PRIORITY, cred.SALT, cred.VERSION
            FROM [{{schema}}].[CREDENTIAL] cred
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[USER_ENTITY] u
                WHERE cred.USER_ID = u.ID AND u.ID = @userId
            )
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
            SELECT link.USER_ID, link.REALM_ID, link.IDENTITY_PROVIDER, link.FEDERATED_USER_ID,
                   link.FEDERATED_USERNAME, link.TOKEN
            FROM [{{schema}}].[FEDERATED_IDENTITY] link
            WHERE link.USER_ID = @userId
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
            SELECT link.USER_ID, link.REALM_ID, link.IDENTITY_PROVIDER, link.FEDERATED_USER_ID,
                   link.FEDERATED_USERNAME, link.TOKEN
            FROM [{{schema}}].[FEDERATED_IDENTITY] link
            WHERE link.USER_ID = @userId AND link.IDENTITY_PROVIDER = @identityProvider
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
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[FEDERATED_IDENTITY] link
                WHERE link.USER_ID = u.ID
                  AND link.REALM_ID = @realmId
                  AND link.IDENTITY_PROVIDER = @identityProvider
                  AND link.FEDERATED_USER_ID = @userId
            )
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
            SELECT attr.ID, attr.NAME, attr.VALUE, attr.GROUP_ID
            FROM [{{schema}}].[GROUP_ATTRIBUTE] attr
            WHERE attr.NAME = @name AND attr.VALUE = @value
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
            SELECT u.ID AS id
            FROM [{{schema}}].[KEYCLOAK_GROUP] u
            WHERE u.REALM_ID = @realm AND u.TYPE = 0 AND u.PARENT_GROUP = @parent
            ORDER BY u.NAME ASC
            """;
        return connection.Query(sql, new { realm, parent }).ToList();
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
            SELECT g.ID AS id
            FROM [{{schema}}].[KEYCLOAK_GROUP] g
            WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP IN @parentIds
            """;
        return connection.Query(sql, new { realm, parentIds }).ToList();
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
            SELECT m.GROUP_ID, m.ROLE_ID
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.GROUP_ID = @groupId AND m.ROLE_ID = @roleId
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
            SELECT m.GROUP_ID, m.ROLE_ID
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.GROUP_ID = @groupId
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
            SELECT m.ROLE_ID AS roleId
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query(sql, new { groupId }).ToList();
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
            SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT r.ID AS id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT = @client
            """;
        return connection.Query(sql, new { client }).ToList();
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
            SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.NAME = @name AND r.CLIENT = @client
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
            SELECT r.ID AS id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.NAME = @name AND r.CLIENT = @client
            """;
        return connection.Query(sql, new { name, client }).ToList();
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
            SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.ID AS id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
            """;
        return connection.Query(sql, new { realm }).ToList();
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
            SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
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
            SELECT r.ID AS id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
            """;
        return connection.Query(sql, new { name, realm }).ToList();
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
            SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.ID AS id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.REALM_ID = @realm AND r.ID IN @ids
            ORDER BY r.NAME ASC
            """;
        return connection.Query(sql, new { realm, ids }).ToList();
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
            SELECT r.ID AS id
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.REALM_ID = @realm
              AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', @search, '%'))
              AND r.ID IN @ids
            ORDER BY r.NAME ASC
            """;
        return connection.Query(sql, new { realm, search, ids }).ToList();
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
            SELECT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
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
            SELECT DISTINCT r.ID, r.NAME, r.DESCRIPTION, r.REALM_ID, r.CLIENT_ROLE, r.CLIENT, r.CLIENT_REALM_CONSTRAINT
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
            WHERE c.COMPOSITE IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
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
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.USERNAME = @username AND u.REALM_ID = @realmId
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
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.EMAIL = @email AND u.REALM_ID = @realmId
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
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.LAST_NAME = @lastName AND u.REALM_ID = @realmId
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
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.FIRST_NAME = @first AND u.LAST_NAME = @last AND u.REALM_ID = @realmId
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
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND u.REALM_ID = @realmId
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
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = """
            SELECT u.ID, u.USERNAME, u.FIRST_NAME, u.CREATED_TIMESTAMP, u.LAST_MODIFIED_TIMESTAMP,
                   u.LAST_NAME, u.EMAIL, u.ENABLED, u.EMAIL_VERIFIED, u.EMAIL_CONSTRAINT, u.REALM_ID,
                   u.FEDERATION_LINK, u.SERVICE_ACCOUNT_CLIENT_LINK, u.NOT_BEFORE
            FROM [{{schema}}].[USER_ENTITY] u
            INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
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
            SELECT c.ID, c.USER_ID, c.CLIENT_ID, c.CREATED_DATE, c.LAST_UPDATED_DATE,
                   c.CLIENT_STORAGE_PROVIDER, c.EXTERNAL_CLIENT_ID
            FROM [{{schema}}].[USER_CONSENT] c
            WHERE c.USER_ID = @userId AND c.CLIENT_ID = @clientId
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
            SELECT c.ID, c.USER_ID, c.CLIENT_ID, c.CREATED_DATE, c.LAST_UPDATED_DATE,
                   c.CLIENT_STORAGE_PROVIDER, c.EXTERNAL_CLIENT_ID
            FROM [{{schema}}].[USER_CONSENT] c
            WHERE c.USER_ID = @userId
              AND c.CLIENT_STORAGE_PROVIDER = @clientStorageProvider
              AND c.EXTERNAL_CLIENT_ID = @externalClientId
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
            SELECT c.ID, c.USER_ID, c.CLIENT_ID, c.CREATED_DATE, c.LAST_UPDATED_DATE,
                   c.CLIENT_STORAGE_PROVIDER, c.EXTERNAL_CLIENT_ID
            FROM [{{schema}}].[USER_CONSENT] c
            WHERE c.USER_ID = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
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
            SELECT m.USER_ID, m.GROUP_ID, m.MEMBERSHIP_TYPE
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            WHERE m.USER_ID = @userId AND m.GROUP_ID = @groupId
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
            SELECT m.USER_ID, m.GROUP_ID, m.MEMBERSHIP_TYPE
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            WHERE m.USER_ID = @userId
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
            SELECT COUNT(m.USER_ID) AS [count]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.ID = m.USER_ID
            WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds
            """;
        return connection.Query(sql, new { realmId, groupIds }).ToList();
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
            SELECT m.ROLE_ID, m.USER_ID
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.USER_ID = @userId AND m.ROLE_ID = @roleId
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
            SELECT m.ROLE_ID, m.USER_ID
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.USER_ID = @userId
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
            SELECT m.ROLE_ID AS roleId
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace of entity and query files is org.keycloak.models.jpa.entities, the Java package of the input.",
    "Entity property names are the column names verbatim, so that Dapper's default case-insensitive matching maps columns without aliases; property types follow the DDL, and nullable columns get nullable C# types, including where the Java field is a primitive (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION).",
    "Entity classes carry only the columns the Java entity maps; a ManyToOne association is represented by its foreign key column. Collections, IdClass Key classes, equals/hashCode, derived accessors, default values, enum conversion and the Optional accessor are not translated.",
    "Each entity query selects the mapped columns of its root entity in an explicit list, as Hibernate does; unmapped table columns (for example KEYCLOAK_ROLE.REALM) are not selected.",
    "HQL boolean literals and boolean parameters map to bit: true becomes 1 and false becomes 0.",
    "Some HQL paths do not resolve as written in Hibernate 6: USER_ID in the queries of UserGroupMembershipEntity, UserRoleMappingEntity and FederatedIdentityEntity, and GROUP_ID in the queries of GroupRoleMappingEntity. They are translated to the column of that name, which is the only reading that fits the source; Hibernate would reject them at startup.",
    "userCountInGroups: the implicit join m.user.realmId becomes an inner join to USER_ENTITY; COUNT over USER_ID, which is NOT NULL, equals the number of membership rows.",
    "Non-fetch collection joins (getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue) are not de-duplicated: no DISTINCT is added, so one row per matching attribute is returned, as Hibernate 6 returns for entity results without fetch.",
    "getChildRolesFromParentIds keeps DISTINCT over the selected mapped columns; ID is unique, so this equals the entity-level distinct of Hibernate.",
    "HQL concat('%', :search, '%') is rendered as T-SQL CONCAT, which treats a NULL search as an empty string; if Hibernate rendered it with the plus operator, a NULL search would match nothing instead. The caller is assumed to pass a non-null search.",
    "LIKE patterns are passed by the caller with their % wildcards, as in the source; no escaping is added.",
    "Projections return List<dynamic> whose column aliases are the HQL select path names (id, clientScopeId, roleId) and the count alias is [count].",
    "Query class names are the PascalCase query name followed by Query, because a class cannot have the same name as its method; method names and parameter names are kept from the source.",
    "IEnumerable<string> parameters are expanded by Dapper into a parameter list for IN; an empty list yields no rows, as with Hibernate. The byte[] parameter longValueHash is bound as a single binary value, since Dapper does not expand byte arrays.",
    "Query results keep the ORDER BY clauses of the source; rows with equal sort keys are ordered arbitrarily in both versions.",
    "Hibernate's string binding (nvarchar versus varchar) and the database collation SQL_Latin1_General_CP1_CI_AS are assumed to produce the same matches.",
    "Hibernate annotations without effect on query rows (@Version, @Access, @Nationalized, @BatchSize, @Fetch, @OneToMany and @ElementCollection) are not translated.",
    "SQL text uses C# raw string literals, which are not interpolated, so the {{schema}} placeholder stays literal in every table reference."
  ]
}
```