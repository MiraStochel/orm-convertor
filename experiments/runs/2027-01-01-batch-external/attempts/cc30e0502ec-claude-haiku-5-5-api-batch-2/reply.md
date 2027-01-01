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
    public string? VALUE { get; set; }
    public string NAME { get; set; } = string.Empty;
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string CLIENT_ID { get; set; } = string.Empty;
    public string SCOPE_ID { get; set; } = string.Empty;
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
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public string IDENTITY_PROVIDER { get; set; } = string.Empty;
    public string? REALM_ID { get; set; }
    public string? FEDERATED_USER_ID { get; set; }
    public string? FEDERATED_USERNAME { get; set; }
    public string? TOKEN { get; set; }
    public string USER_ID { get; set; } = string.Empty;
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
    public string PARENT_GROUP { get; set; } = string.Empty;
    public string? REALM_ID { get; set; }
    public int TYPE { get; set; }
    public string? DESCRIPTION { get; set; }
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
    public string ROLE_ID { get; set; } = string.Empty;
    public string GROUP_ID { get; set; } = string.Empty;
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
    public string NAME { get; set; } = string.Empty;
    public string? VALUE { get; set; }
    public string USER_ID { get; set; } = string.Empty;
    public string ID { get; set; } = string.Empty;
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
    public string? CLIENT_ID { get; set; }
    public string USER_ID { get; set; } = string.Empty;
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
    public string? EMAIL { get; set; }
    public string? EMAIL_CONSTRAINT { get; set; }
    public bool EMAIL_VERIFIED { get; set; }
    public bool ENABLED { get; set; }
    public string? FEDERATION_LINK { get; set; }
    public string? FIRST_NAME { get; set; }
    public string? LAST_NAME { get; set; }
    public string? REALM_ID { get; set; }
    public string? USERNAME { get; set; }
    public long? CREATED_TIMESTAMP { get; set; }
    public string? SERVICE_ACCOUNT_CLIENT_LINK { get; set; }
    public int NOT_BEFORE { get; set; }
    public long? LAST_MODIFIED_TIMESTAMP { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public string GROUP_ID { get; set; } = string.Empty;
    public string USER_ID { get; set; } = string.Empty;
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
    public string ROLE_ID { get; set; } = string.Empty;
    public string USER_ID { get; set; } = string.Empty;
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
        const string sql = "SELECT * FROM [{{schema}}].[CLIENT] WHERE ID = @id AND REALM_ID = @realm";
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
        const string sql = "SELECT ID FROM [{{schema}}].[CLIENT] WHERE ALWAYS_DISPLAY_IN_CONSOLE = 1 AND REALM_ID = @realm ORDER BY CLIENT_ID";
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
        const string sql = "SELECT ID FROM [{{schema}}].[CLIENT] WHERE CLIENT_ID = @clientId AND REALM_ID = @realm";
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
        const string sql = "SELECT * FROM [{{schema}}].[CLIENT] WHERE CLIENT_ID = @clientId AND REALM_ID = @realm";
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
        const string sql = "SELECT SCOPE_ID FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] WHERE CLIENT_ID = @clientId AND DEFAULT_SCOPE = @defaultScope";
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
        const string sql = "SELECT ID FROM [{{schema}}].[CLIENT_SCOPE] WHERE REALM_ID = @realm";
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
        const string sql = "SELECT * FROM [{{schema}}].[CLIENT_SCOPE] WHERE REALM_ID = @realm AND PROTOCOL = @protocol";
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
        const string sql = "SELECT c.* FROM [{{schema}}].[CREDENTIAL] c WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u WHERE c.USER_ID = u.ID AND u.ID = @userId) ORDER BY c.PRIORITY";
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
        const string sql = "SELECT * FROM [{{schema}}].[FEDERATED_IDENTITY] WHERE USER_ID = @userId";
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
        const string sql = "SELECT * FROM [{{schema}}].[FEDERATED_IDENTITY] WHERE USER_ID = @userId AND IDENTITY_PROVIDER = @identityProvider";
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
        const string sql = "SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] link WHERE link.USER_ID = u.ID AND link.REALM_ID = @realmId AND link.IDENTITY_PROVIDER = @identityProvider AND link.FEDERATED_USER_ID = @userId)";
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
        const string sql = "SELECT * FROM [{{schema}}].[GROUP_ATTRIBUTE] WHERE NAME = @name AND VALUE = @value";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_GROUP] WHERE REALM_ID = @realm AND TYPE = 0 AND PARENT_GROUP = @parent ORDER BY NAME ASC";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_GROUP] WHERE REALM_ID = @realm AND TYPE = 0 AND PARENT_GROUP IN @parentIds";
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
        const string sql = "SELECT * FROM [{{schema}}].[GROUP_ROLE_MAPPING] WHERE GROUP_ID = @groupId AND ROLE_ID = @roleId";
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
        const string sql = "SELECT * FROM [{{schema}}].[GROUP_ROLE_MAPPING] WHERE GROUP_ID = @groupId";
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
        const string sql = "SELECT ROLE_ID FROM [{{schema}}].[GROUP_ROLE_MAPPING] WHERE GROUP_ID = @groupId";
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
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT = @client ORDER BY NAME";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT = @client";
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
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE NAME = @name AND CLIENT = @client";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE NAME = @name AND CLIENT = @client";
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
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT = @client AND (LOWER(NAME) LIKE @search OR LOWER(DESCRIPTION) LIKE @search) ORDER BY NAME";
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
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT_ROLE = 0 AND REALM_ID = @realm ORDER BY NAME";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT_ROLE = 0 AND REALM_ID = @realm";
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
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT_ROLE = 0 AND NAME = @name AND REALM_ID = @realm";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT_ROLE = 0 AND NAME = @name AND REALM_ID = @realm";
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
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE CLIENT_ROLE = 0 AND REALM_ID = @realm AND (LOWER(NAME) LIKE @search OR LOWER(DESCRIPTION) LIKE @search) ORDER BY NAME";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE REALM_ID = @realm AND ID IN @ids ORDER BY NAME ASC";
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
        const string sql = "SELECT ID FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE REALM_ID = @realm AND LOWER(NAME) LIKE LOWER(CONCAT('%', @search, '%')) AND ID IN @ids ORDER BY NAME ASC";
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
        const string sql = "SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE WHERE c.COMPOSITE = @parentRoleId";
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
        const string sql = "SELECT DISTINCT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE WHERE c.COMPOSITE IN @parentRoleIds";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_CONSENT] WHERE USER_ID = @userId AND CLIENT_ID = @clientId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_CONSENT] WHERE USER_ID = @userId AND CLIENT_STORAGE_PROVIDER = @clientStorageProvider AND EXTERNAL_CLIENT_ID = @externalClientId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_CONSENT] WHERE USER_ID = @userId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE USERNAME = @username AND REALM_ID = @realmId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE EMAIL = @email AND REALM_ID = @realmId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE LAST_NAME = @lastName AND REALM_ID = @realmId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE FIRST_NAME = @first AND LAST_NAME = @last AND REALM_ID = @realmId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND REALM_ID = @realmId";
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
        const string sql = "SELECT u.* FROM [{{schema}}].[USER_ENTITY] u JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.VALUE = @value";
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
        const string sql = "SELECT u.* FROM [{{schema}}].[USER_ENTITY] u JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] WHERE USER_ID = @userId AND GROUP_ID = @groupId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] WHERE USER_ID = @userId";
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
        const string sql = "SELECT COUNT(m.USER_ID) AS userCount FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m JOIN [{{schema}}].[USER_ENTITY] u ON u.ID = m.USER_ID WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_ROLE_MAPPING] WHERE USER_ID = @userId AND ROLE_ID = @roleId";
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
        const string sql = "SELECT * FROM [{{schema}}].[USER_ROLE_MAPPING] WHERE USER_ID = @userId";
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
        const string sql = "SELECT ROLE_ID FROM [{{schema}}].[USER_ROLE_MAPPING] WHERE USER_ID = @userId";
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact name and version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.keycloak.models.jpa.entities is used as the file-scoped C# namespace for all entity and query files.",
    "Entity classes are named after the Java entity classes, one file per Java file (22 files). Their properties are named exactly after the columns they read and typed from the DDL: bit NOT NULL is bool, int NOT NULL is int, other int and bigint columns are int? and long?, varbinary and binary are byte[]?, strings are string (NOT NULL) or string? (NULL). Dapper then maps columns without aliases.",
    "Foreign-key relations (ManyToOne, Id-on-relation) are represented by the scalar FK column (for example USER_ID, CLIENT_ID, GROUP_ID), since Dapper has no object graph.",
    "Nested Key classes of the IdClass declarations and the Java helper methods (equals, hashCode, getValue/setValue logic, setEmail, timestamp hooks, Optional parameter accessors) are not translated: they have no database meaning and Dapper needs none of them.",
    "Input HQL paths m.USER_ID (UserGroupMembershipEntity, UserRoleMappingEntity), link.USER_ID (FederatedIdentityEntity) and m.GROUP_ID (GroupRoleMappingEntity) name no property of their Java entities; they are interpreted as the database columns USER_ID and GROUP_ID of the same table.",
    "Every named query becomes one query file with one public static class (name: query name in PascalCase plus the suffix Query) and one public static method named as the query in the input. Methods take IDbConnection connection first, then the HQL parameters in order of first appearance, under their HQL names.",
    "Entity-returning queries return List<Entity> with SELECT * (or alias.* for joins); projections (a single selected column or count) return List<dynamic>. The count projection gets the alias userCount.",
    "HQL 'in :list' is translated to 'IN @list' with IEnumerable<string> parameters, relying on Dapper list expansion; an empty list yields no rows.",
    "HQL boolean literals true and false are translated to 1 and 0 on bit columns (ALWAYS_DISPLAY_IN_CONSOLE = 1, CLIENT_ROLE = 0); the parameter defaultScope is passed as bool.",
    "Inner joins and EXISTS are translated literally; the HQL 'select distinct' is kept as DISTINCT only for getChildRolesFromParentIds. The join queries getRealmUsersByAttributeNameAndValue and ...AndLongValue are translated without DISTINCT, matching Hibernate's non-fetch join, so a user may appear once per matching attribute row.",
    "Order by clauses are kept as written (ORDER BY NAME ASC etc.). Collation SQL_Latin1_General_CP1_CI_AS makes LOWER and LIKE behave as in the HQL.",
    "The search parameters of searchFor... queries and getRoleIdsByNameContainingFromIdList are used as given; the wildcard '%' is supplied by the caller for the searchFor... queries, and is added in SQL (CONCAT) for getRoleIdsByNameContainingFromIdList, as in the HQL concat.",
    "Parameters are typed string, bool, byte[] (longValueHash) and IEnumerable<string> (lists); nullable reference types are respected only in entity properties.",
    "The Hibernate @Version on CredentialEntity, the @PrePersist/@PreUpdate timestamp hooks and the KeycloakModelUtils default for EMAIL_CONSTRAINT are not reproduced: Dapper runs only the SQL given, and the translation writes nothing.",
    "Column types in the entities follow the DDL and not the Java annotations (for example CLIENT_ROLE VARCHAR length 255 in the DDL for KEYCLOAK_ROLE.REALM_ID, clientRealmConstraint length 255).",
    "{{schema}} is written in every table reference of the SQL texts as [{{schema}}].[TABLE].",
    "Nothing is written to the database; the translation issues only SELECT statements."
  ]
}
```