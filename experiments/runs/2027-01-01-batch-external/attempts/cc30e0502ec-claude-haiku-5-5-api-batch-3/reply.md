FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientAttributeEntity
{
    public string CLIENT_ID { get; set; } = null!;
    public string NAME { get; set; } = null!;
    public string? VALUE { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientEntity
{
    public string ID { get; set; } = null!;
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
namespace Shop;

public class ClientScopeAttributeEntity
{
    public string SCOPE_ID { get; set; } = null!;
    public string? VALUE { get; set; }
    public string NAME { get; set; } = null!;
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeClientMappingEntity
{
    public string SCOPE_ID { get; set; } = null!;
    public string CLIENT_ID { get; set; } = null!;
    public bool DEFAULT_SCOPE { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeEntity
{
    public string ID { get; set; } = null!;
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? REALM_ID { get; set; }
    public string? PROTOCOL { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeRoleMappingEntity
{
    public string SCOPE_ID { get; set; } = null!;
    public string ROLE_ID { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CompositeRoleEntity
{
    public string COMPOSITE { get; set; } = null!;
    public string CHILD_ROLE { get; set; } = null!;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CredentialEntity
{
    public string ID { get; set; } = null!;
    public byte[]? SALT { get; set; }
    public string? TYPE { get; set; }
    public string? USER_ID { get; set; }
    public long? CREATED_DATE { get; set; }
    public string? USER_LABEL { get; set; }
    public string? SECRET_DATA { get; set; }
    public string? CREDENTIAL_DATA { get; set; }
    public int? PRIORITY { get; set; }
    public int? VERSION { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class FederatedIdentityEntity
{
    public string USER_ID { get; set; } = null!;
    public string? REALM_ID { get; set; }
    public string IDENTITY_PROVIDER { get; set; } = null!;
    public string? FEDERATED_USER_ID { get; set; }
    public string? FEDERATED_USERNAME { get; set; }
    public string? TOKEN { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupAttributeEntity
{
    public string ID { get; set; } = null!;
    public string GROUP_ID { get; set; } = null!;
    public string NAME { get; set; } = null!;
    public string? VALUE { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupEntity
{
    public string ID { get; set; } = null!;
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string PARENT_GROUP { get; set; } = null!;
    public string? REALM_ID { get; set; }
    public int TYPE { get; set; }
    public string? ORG_ID { get; set; }
    public long? CREATED_TIMESTAMP { get; set; }
    public long? LAST_MODIFIED_TIMESTAMP { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class GroupRoleMappingEntity
{
    public string GROUP_ID { get; set; } = null!;
    public string ROLE_ID { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ProtocolMapperEntity
{
    public string ID { get; set; } = null!;
    public string NAME { get; set; } = null!;
    public string PROTOCOL { get; set; } = null!;
    public string PROTOCOL_MAPPER_NAME { get; set; } = null!;
    public string? CLIENT_ID { get; set; }
    public string? CLIENT_SCOPE_ID { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleAttributeEntity
{
    public string ID { get; set; } = null!;
    public string ROLE_ID { get; set; } = null!;
    public string NAME { get; set; } = null!;
    public string? VALUE { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class RoleEntity
{
    public string ID { get; set; } = null!;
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
namespace Shop;

public class UserAttributeEntity
{
    public string ID { get; set; } = null!;
    public string USER_ID { get; set; } = null!;
    public string NAME { get; set; } = null!;
    public string? VALUE { get; set; }
    public byte[]? LONG_VALUE_HASH { get; set; }
    public byte[]? LONG_VALUE_HASH_LOWER_CASE { get; set; }
    public string? LONG_VALUE { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentClientScopeEntity
{
    public string USER_CONSENT_ID { get; set; } = null!;
    public string SCOPE_ID { get; set; } = null!;
    public string PARAMETER { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentEntity
{
    public string ID { get; set; } = null!;
    public string USER_ID { get; set; } = null!;
    public string? CLIENT_ID { get; set; }
    public long? CREATED_DATE { get; set; }
    public long? LAST_UPDATED_DATE { get; set; }
    public string? CLIENT_STORAGE_PROVIDER { get; set; }
    public string? EXTERNAL_CLIENT_ID { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserEntity
{
    public string ID { get; set; } = null!;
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
namespace Shop;

public class UserGroupMembershipEntity
{
    public string USER_ID { get; set; } = null!;
    public string GROUP_ID { get; set; } = null!;
    public string MEMBERSHIP_TYPE { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRequiredActionEntity
{
    public string USER_ID { get; set; } = null!;
    public string REQUIRED_ACTION { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRoleMappingEntity
{
    public string USER_ID { get; set; } = null!;
    public string ROLE_ID { get; set; } = null!;
}
```

FILE: clientByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = @"SELECT c.* FROM [{{schema}}].[CLIENT] c WHERE c.[ID] = @id AND c.[REALM_ID] = @realm";
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getClientByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = @"SELECT c.* FROM [{{schema}}].[CLIENT] c WHERE c.[ID] = @id AND c.[REALM_ID] = @realm";
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = @"SELECT c.[ID] FROM [{{schema}}].[CLIENT] c WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND c.[REALM_ID] = @realm ORDER BY c.[CLIENT_ID]";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: findClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class findClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = @"SELECT c.[ID] FROM [{{schema}}].[CLIENT] c WHERE c.[CLIENT_ID] = @clientId AND c.[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: findClientByClientIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class findClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = @"SELECT c.* FROM [{{schema}}].[CLIENT] c WHERE c.[CLIENT_ID] = @clientId AND c.[REALM_ID] = @realm";
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: getClientScopeIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = @"SELECT s.[ID] FROM [{{schema}}].[CLIENT_SCOPE] s WHERE s.[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = @"SELECT s.* FROM [{{schema}}].[CLIENT_SCOPE] s WHERE s.[REALM_ID] = @realm AND s.[PROTOCOL] = @protocol";
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: clientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = @"SELECT m.[SCOPE_ID] FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m WHERE m.[CLIENT_ID] = @clientId AND m.[DEFAULT_SCOPE] = @defaultScope";
        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: credentialByUserQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class credentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = @"SELECT cred.* FROM [{{schema}}].[CREDENTIAL] cred WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u WHERE cred.[USER_ID] = u.[ID] AND u.[ID] = @userId) ORDER BY cred.[PRIORITY]";
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class findFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = @"SELECT f.* FROM [{{schema}}].[FEDERATED_IDENTITY] f WHERE f.[USER_ID] = @userId";
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = @"SELECT f.* FROM [{{schema}}].[FEDERATED_IDENTITY] f WHERE f.[USER_ID] = @userId AND f.[IDENTITY_PROVIDER] = @identityProvider";
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] f WHERE f.[USER_ID] = u.[ID] AND f.[REALM_ID] = @realmId AND f.[IDENTITY_PROVIDER] = @identityProvider AND f.[FEDERATED_USER_ID] = @userId)";
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: getGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = @"SELECT a.* FROM [{{schema}}].[GROUP_ATTRIBUTE] a WHERE a.[NAME] = @name AND a.[VALUE] = @value";
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: getGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = @"SELECT g.[ID] FROM [{{schema}}].[KEYCLOAK_GROUP] g WHERE g.[REALM_ID] = @realm AND g.[TYPE] = 0 AND g.[PARENT_GROUP] = @parent ORDER BY g.[NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: getChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = @"SELECT g.[ID] FROM [{{schema}}].[KEYCLOAK_GROUP] g WHERE g.[REALM_ID] = @realm AND g.[TYPE] = 0 AND g.[PARENT_GROUP] IN @parentIds";
        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: groupHasRoleQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class groupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = @"SELECT m.* FROM [{{schema}}].[GROUP_ROLE_MAPPING] m WHERE m.[GROUP_ID] = @groupId AND m.[ROLE_ID] = @roleId";
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: groupRoleMappingsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class groupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = @"SELECT m.* FROM [{{schema}}].[GROUP_ROLE_MAPPING] m WHERE m.[GROUP_ID] = @groupId";
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: groupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class groupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = @"SELECT m.[ROLE_ID] FROM [{{schema}}].[GROUP_ROLE_MAPPING] m WHERE m.[GROUP_ID] = @groupId";
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: getClientRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = @"SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT] = @client ORDER BY r.[NAME]";
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = @"SELECT r.[ID] FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT] = @client";
        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = @"SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[NAME] = @name AND r.[CLIENT] = @client";
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: getClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = @"SELECT r.[ID] FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[NAME] = @name AND r.[CLIENT] = @client";
        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: searchForClientRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class searchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = @"SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT] = @client AND (LOWER(r.[NAME]) LIKE @search OR LOWER(r.[DESCRIPTION]) LIKE @search) ORDER BY r.[NAME]";
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: getRealmRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = @"SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = @realm ORDER BY r.[NAME]";
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = @"SELECT r.[ID] FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = @"SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = @name AND r.[REALM_ID] = @realm";
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: getRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = @"SELECT r.[ID] FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = @name AND r.[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { name, realm }).ToList();
    }
}
```

FILE: searchForRealmRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class searchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = @"SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = @realm AND (LOWER(r.[NAME]) LIKE @search OR LOWER(r.[DESCRIPTION]) LIKE @search) ORDER BY r.[NAME]";
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: getRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = @"SELECT r.[ID] FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[REALM_ID] = @realm AND r.[ID] IN @ids ORDER BY r.[NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = @"SELECT r.[ID] FROM [{{schema}}].[KEYCLOAK_ROLE] r WHERE r.[REALM_ID] = @realm AND LOWER(r.[NAME]) LIKE LOWER(CONCAT('%', @search, '%')) AND r.[ID] IN @ids ORDER BY r.[NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: getChildRolesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = @"SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE] WHERE c.[COMPOSITE] = @parentRoleId";
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: getChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = @"SELECT DISTINCT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE] WHERE c.[COMPOSITE] IN @parentRoleIds";
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: getRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE u.[USERNAME] = @username AND u.[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: getRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE u.[EMAIL] = @email AND u.[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: getRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE u.[LAST_NAME] = @lastName AND u.[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: getRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE u.[FIRST_NAME] = @first AND u.[LAST_NAME] = @last AND u.[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: getRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = @clientInternalId AND u.[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID] WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[VALUE] = @value";
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = @"SELECT u.* FROM [{{schema}}].[USER_ENTITY] u INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID] WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[LONG_VALUE_HASH] = @longValueHash";
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: userConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = @"SELECT c.* FROM [{{schema}}].[USER_CONSENT] c WHERE c.[USER_ID] = @userId AND c.[CLIENT_ID] = @clientId";
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: userConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = @"SELECT c.* FROM [{{schema}}].[USER_CONSENT] c WHERE c.[USER_ID] = @userId AND c.[CLIENT_STORAGE_PROVIDER] = @clientStorageProvider AND c.[EXTERNAL_CLIENT_ID] = @externalClientId";
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: userConsentsByUserQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = @"SELECT c.* FROM [{{schema}}].[USER_CONSENT] c WHERE c.[USER_ID] = @userId";
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userMemberOfQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = @"SELECT m.* FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m WHERE m.[USER_ID] = @userId AND m.[GROUP_ID] = @groupId";
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: userGroupMembershipQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = @"SELECT m.* FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m WHERE m.[USER_ID] = @userId";
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userCountInGroupsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = @"SELECT COUNT(m.[USER_ID]) AS [USER_COUNT] FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m INNER JOIN [{{schema}}].[USER_ENTITY] u ON m.[USER_ID] = u.[ID] WHERE u.[REALM_ID] = @realmId AND m.[GROUP_ID] IN @groupIds";
        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: userHasRoleQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = @"SELECT m.* FROM [{{schema}}].[USER_ROLE_MAPPING] m WHERE m.[USER_ID] = @userId AND m.[ROLE_ID] = @roleId";
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: userRoleMappingsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = @"SELECT m.* FROM [{{schema}}].[USER_ROLE_MAPPING] m WHERE m.[USER_ID] = @userId";
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class userRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = @"SELECT m.[ROLE_ID] FROM [{{schema}}].[USER_ROLE_MAPPING] m WHERE m.[USER_ID] = @userId";
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[TABLE] in the SQL texts; the translation has no table annotations.",
    "Entity properties are named after the columns they read (as the CSharpEntity role asks), not after the Java attribute names; Dapper maps columns to them by exact name because MatchNamesWithUnderscores is false.",
    "Property types follow the SQL nullability: NOT NULL columns give non-nullable C# types (bool, int, string), NULL columns give nullable types (int?, long?, string?); binary and varbinary give byte[]. Every non-nullable string property is initialised with null! to satisfy nullable analysis.",
    "Many-to-one references and id-class references are replaced by their foreign-key columns as scalar properties (USER_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, GROUP_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID). One-to-many and element collections are not properties, because they are other tables.",
    "Nested Key classes, static constants (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM), equals/hashCode, toString, Optional and enum accessors of the Java entities are not translated. Dapper does not need them; the composite key is the entity's own key properties.",
    "The Java entity lifecycle and mapping features (@Version on CredentialEntity, @PrePersist/@PreUpdate, cascades, orphan removal, @Access(PROPERTY), @BatchSize, @Fetch, @Nationalized, lazy loading) have no counterpart; the queries only read rows.",
    "HQL paths link.USER_ID (FederatedIdentityEntity), m.USER_ID (UserGroupMembershipEntity, UserRoleMappingEntity) and m.GROUP_ID (GroupRoleMappingEntity) name no attribute of the Java classes, which have user and group instead. Hibernate would reject these named queries when it validates them; the translation maps them to the FK columns of the same name, which is the evident intent.",
    "In getRealmUsersByAttributeNameAndValue, attr.value refers to the field value, i.e. the VALUE column only, not to getValue(), which falls back to LONG_VALUE. The translation compares the VALUE column only.",
    "HQL boolean literals true and false are translated to 1 and 0 on the bit columns.",
    "Entity-returning queries select alias.* from their table. Dapper ignores result columns that have no matching property; the KEYCLOAK_ROLE column REALM is not mapped by RoleEntity and is therefore ignored.",
    "Joins keep duplicates as Hibernate does (no DISTINCT) for getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue; only getChildRolesFromParentIds uses DISTINCT, as the HQL does. Queries without ORDER BY have no guaranteed order, as in HQL.",
    "Projection queries return List<dynamic> (as the spec asks); the single column keeps its column name, and the count in userCountInGroups is aliased USER_COUNT. Hibernate returns count as Long, while SQL Server COUNT returns int; the value is the same.",
    "HQL 'in :param' lists are written as SQL 'IN @param' and rely on Dapper's list expansion of IEnumerable<string> parameters.",
    "HQL functions map as follows: lower() to LOWER(), concat() to CONCAT(), like unchanged. The collation SQL_Latin1_General_CP1_CI_AS makes comparisons the same as in the database for Hibernate.",
    "Parameter names in the anonymous objects equal the SQL parameter names and the method parameter names, which equal the HQL parameter names. Method names equal the query names. Each query class is named <queryName>Query and its file <queryName>Query.cs, because a member may not have the name of its enclosing type.",
    "Hibernate's default entity binding of bit columns to boolean and of bigint to Long is kept: bit to bool, bigint to long?.",
    "The MEMBERSHIP_TYPE column is kept as string, because the MembershipType enum lies outside the input."
  ]
}
```