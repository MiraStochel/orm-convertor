FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public string? CLIENT_ID { get; set; }
    public string? NAME { get; set; }
    public string? VALUE { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public string? ID { get; set; }
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? CLIENT_ID { get; set; }
    public bool ENABLED { get; set; }
    public bool ALWAYS_DISPLAY_IN_CONSOLE { get; set; }
    public string? SECRET { get; set; }
    public string? REGISTRATION_TOKEN { get; set; }
    public string? CLIENT_AUTHENTICATOR_TYPE { get; set; }
    public int NOT_BEFORE { get; set; }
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
    public int NODE_REREG_TIMEOUT { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public string? SCOPE_ID { get; set; }
    public string? NAME { get; set; }
    public string? VALUE { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string? SCOPE_ID { get; set; }
    public string? CLIENT_ID { get; set; }
    public bool DEFAULT_SCOPE { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public string? ID { get; set; }
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? REALM_ID { get; set; }
    public string? PROTOCOL { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public string? SCOPE_ID { get; set; }
    public string? ROLE_ID { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public string? COMPOSITE { get; set; }
    public string? CHILD_ROLE { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public string? ID { get; set; }
    public string? TYPE { get; set; }
    public string? USER_LABEL { get; set; }
    public long? CREATED_DATE { get; set; }
    public string? USER_ID { get; set; }
    public string? SECRET_DATA { get; set; }
    public string? CREDENTIAL_DATA { get; set; }
    public int PRIORITY { get; set; }
    public byte[]? SALT { get; set; }
    public int VERSION { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public string? USER_ID { get; set; }
    public string? REALM_ID { get; set; }
    public string? IDENTITY_PROVIDER { get; set; }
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
    public string? ID { get; set; }
    public string? GROUP_ID { get; set; }
    public string? NAME { get; set; }
    public string? VALUE { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    public string? ID { get; set; }
    public string? NAME { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? PARENT_GROUP { get; set; }
    public string? REALM_ID { get; set; }
    public int TYPE { get; set; }
    public long? CREATED_TIMESTAMP { get; set; }
    public long? LAST_MODIFIED_TIMESTAMP { get; set; }
    public string? ORG_ID { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public string? GROUP_ID { get; set; }
    public string? ROLE_ID { get; set; }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public string? ID { get; set; }
    public string? NAME { get; set; }
    public string? PROTOCOL { get; set; }
    public string? PROTOCOL_MAPPER_NAME { get; set; }
    public string? CLIENT_ID { get; set; }
    public string? CLIENT_SCOPE_ID { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public string? ID { get; set; }
    public string? ROLE_ID { get; set; }
    public string? NAME { get; set; }
    public string? VALUE { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public string? ID { get; set; }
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
    public string? ID { get; set; }
    public string? USER_ID { get; set; }
    public string? NAME { get; set; }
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
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public string? USER_CONSENT_ID { get; set; }
    public string? SCOPE_ID { get; set; }
    public string? PARAMETER { get; set; }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public string? ID { get; set; }
    public string? USER_ID { get; set; }
    public string? CLIENT_ID { get; set; }
    public string? CLIENT_STORAGE_PROVIDER { get; set; }
    public string? EXTERNAL_CLIENT_ID { get; set; }
    public long? CREATED_DATE { get; set; }
    public long? LAST_UPDATED_DATE { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public string? ID { get; set; }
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
    public string? USER_ID { get; set; }
    public string? GROUP_ID { get; set; }
    public string? MEMBERSHIP_TYPE { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public string? USER_ID { get; set; }
    public string? REQUIRED_ACTION { get; set; }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public string? USER_ID { get; set; }
    public string? ROLE_ID { get; set; }
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = """
            SELECT client.* FROM [{{schema}}].[CLIENT] AS client
            WHERE client.ID = @id AND client.REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT client.ID FROM [{{schema}}].[CLIENT] AS client
            WHERE client.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND client.REALM_ID = @realm
            ORDER BY client.CLIENT_ID
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT client.ID FROM [{{schema}}].[CLIENT] AS client
            WHERE client.CLIENT_ID = @clientId AND client.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT client.* FROM [{{schema}}].[CLIENT] AS client
            WHERE client.CLIENT_ID = @clientId AND client.REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = """
            SELECT m.SCOPE_ID FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] AS m
            WHERE m.CLIENT_ID = @clientId AND m.DEFAULT_SCOPE = @defaultScope
            """;
        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT scope.ID FROM [{{schema}}].[CLIENT_SCOPE] AS scope
            WHERE scope.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = """
            SELECT S.* FROM [{{schema}}].[CLIENT_SCOPE] AS S
            WHERE S.REALM_ID = @realm AND S.PROTOCOL = @protocol
            """;
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT cred.* FROM [{{schema}}].[CREDENTIAL] AS cred
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[USER_ENTITY] AS u
                WHERE cred.USER_ID = u.ID AND u.ID = @userId)
            ORDER BY cred.PRIORITY
            """;
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT link.* FROM [{{schema}}].[FEDERATED_IDENTITY] AS link
            WHERE link.USER_ID = @userId
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = """
            SELECT link.* FROM [{{schema}}].[FEDERATED_IDENTITY] AS link
            WHERE link.USER_ID = @userId AND link.IDENTITY_PROVIDER = @identityProvider
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE EXISTS (
                SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] AS link
                WHERE link.USER_ID = u.ID
                  AND link.REALM_ID = @realmId
                  AND link.IDENTITY_PROVIDER = @identityProvider
                  AND link.FEDERATED_USER_ID = @userId)
            """;
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = """
            SELECT attr.* FROM [{{schema}}].[GROUP_ATTRIBUTE] AS attr
            WHERE attr.NAME = @name AND attr.VALUE = @value
            """;
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = """
            SELECT u.ID FROM [{{schema}}].[KEYCLOAK_GROUP] AS u
            WHERE u.REALM_ID = @realm AND u.TYPE = 0 AND u.PARENT_GROUP = @parent
            ORDER BY u.NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = """
            SELECT g.ID FROM [{{schema}}].[KEYCLOAK_GROUP] AS g
            WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP IN @parentIds
            """;
        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = """
            SELECT m.* FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
            WHERE m.GROUP_ID = @groupId AND m.ROLE_ID = @roleId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.* FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.ROLE_ID FROM [{{schema}}].[GROUP_ROLE_MAPPING] AS m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT role.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT = @client
            ORDER BY role.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT role.ID FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT = @client
            """;
        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT role.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.NAME = @name AND role.CLIENT = @client
            """;
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT role.ID FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.NAME = @name AND role.CLIENT = @client
            """;
        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = """
            SELECT role.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT = @client
              AND (LOWER(role.NAME) LIKE @search OR LOWER(role.DESCRIPTION) LIKE @search)
            ORDER BY role.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT role.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm
            ORDER BY role.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT role.ID FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT role.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT_ROLE = 0 AND role.NAME = @name AND role.REALM_ID = @realm
            """;
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT role.ID FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT_ROLE = 0 AND role.NAME = @name AND role.REALM_ID = @realm
            """;
        return connection.Query<dynamic>(sql, new { name, realm }).ToList();
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = """
            SELECT role.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.CLIENT_ROLE = 0 AND role.REALM_ID = @realm
              AND (LOWER(role.NAME) LIKE @search OR LOWER(role.DESCRIPTION) LIKE @search)
            ORDER BY role.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT role.ID FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.REALM_ID = @realm AND role.ID IN @ids
            ORDER BY role.NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT role.ID FROM [{{schema}}].[KEYCLOAK_ROLE] AS role
            WHERE role.REALM_ID = @realm
              AND LOWER(role.NAME) LIKE LOWER(CONCAT('%', @search, '%'))
              AND role.ID IN @ids
            ORDER BY role.NAME ASC
            """;
        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = """
            SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            JOIN [{{schema}}].[COMPOSITE_ROLE] AS c ON r.ID = c.CHILD_ROLE
            WHERE c.COMPOSITE = @parentRoleId
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = """
            SELECT DISTINCT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] AS r
            JOIN [{{schema}}].[COMPOSITE_ROLE] AS c ON r.ID = c.CHILD_ROLE
            WHERE c.COMPOSITE IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.USERNAME = @username AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.EMAIL = @email AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.LAST_NAME = @lastName AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.FIRST_NAME = @first AND u.LAST_NAME = @last AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            JOIN [{{schema}}].[USER_ATTRIBUTE] AS attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.VALUE = @value
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = """
            SELECT u.* FROM [{{schema}}].[USER_ENTITY] AS u
            JOIN [{{schema}}].[USER_ATTRIBUTE] AS attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = """
            SELECT m.* FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            WHERE m.USER_ID = @userId AND m.GROUP_ID = @groupId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.* FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT(m.USER_ID) AS USER_COUNT
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
            JOIN [{{schema}}].[USER_ENTITY] AS u ON u.ID = m.USER_ID
            WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds
            """;
        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = """
            SELECT m.* FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
            WHERE m.USER_ID = @userId AND m.ROLE_ID = @roleId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.* FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.ROLE_ID FROM [{{schema}}].[USER_ROLE_MAPPING] AS m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = """
            SELECT consent.* FROM [{{schema}}].[USER_CONSENT] AS consent
            WHERE consent.USER_ID = @userId AND consent.CLIENT_ID = @clientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = """
            SELECT consent.* FROM [{{schema}}].[USER_CONSENT] AS consent
            WHERE consent.USER_ID = @userId
              AND consent.CLIENT_STORAGE_PROVIDER = @clientStorageProvider
              AND consent.EXTERNAL_CLIENT_ID = @externalClientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT consent.* FROM [{{schema}}].[USER_CONSENT] AS consent
            WHERE consent.USER_ID = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named after the column names (for example CLIENT_ID, REALM_ID), because Dapper matches column names to property names case-insensitively and does not match underscores; the Java property names are therefore not kept.",
    "Each @ManyToOne association is represented by its foreign-key column as a scalar string property (for example ClientAttributeEntity.CLIENT_ID); the related entity objects are not modelled.",
    "Element collections (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING, attributes, required actions, credentials, federated identities, grants, protocol mappers), the nested Key classes, equals/hashCode, default-value generators and computed accessors (UserAttributeEntity.getValue, UserConsentClientScopeEntity.getParameter, setters with logic) have no Dapper counterpart and are omitted; raw column values are read.",
    "Several named queries use HQL properties that do not exist on their entities: USER_ID in FederatedIdentityEntity, UserGroupMembershipEntity, UserRoleMappingEntity, GROUP_ID in GroupRoleMappingEntity. They are read as the foreign-key columns USER_ID and GROUP_ID. Hibernate 7 would reject these named queries at startup, so the source as written may not run; the translation follows the evident intent.",
    "HQL property names are mapped to their columns as declared: link.userId to FEDERATED_USER_ID, RoleEntity.clientId to CLIENT, GroupEntity.realm to REALM_ID, GroupEntity.parentId to PARENT_GROUP, UserAttributeEntity.longValueHash to LONG_VALUE_HASH.",
    "The column types are not in the input. Java primitives (boolean, int) become non-null bool and int; boxed Long becomes long?; String becomes string?; byte[] becomes byte[]?. Dapper fails on NULL in a column mapped to a non-nullable property, so this assumes primitive columns are NOT NULL.",
    "Query method names are the named-query names as written; each query file has one static class named <query name>Query. Parameter names are the HQL parameter names (:x becomes @x and the anonymous object member x).",
    "The namespace is the input package, written as the C# namespace org.keycloak.models.jpa.entities in every file.",
    "Queries whose result is a single column or an aggregate return List<dynamic>, keyed by the column name (COUNT is aliased USER_COUNT). Queries returning entities use SELECT alias.* so that Dapper maps by column name.",
    "HQL boolean literals true and false on bit columns are written as 1 and 0. HQL lower, like, concat are written as LOWER, LIKE, CONCAT; ORDER BY and DISTINCT are kept as in the source.",
    "Join queries keep their HQL row semantics: getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue are not de-duplicated because the source has no DISTINCT; getChildRolesFromParentIds keeps its DISTINCT.",
    "Collection parameters (in :ids, in :parentIds, in :parentRoleIds, in :groupIds) are passed as IEnumerable<string>; Dapper expands them into a list. An empty list yields IN (NULL), which returns no rows, as an empty HQL IN list would.",
    "The schema placeholder is written as [{{schema}}] in each SQL text, with the table alias kept as in the HQL. No table or key attributes are written, because the entity classes are plain and the SQL text carries the table names.",
    "getRealmUsersByAttributeNameAndValue filters on attr.VALUE, which holds only values up to 255 characters; long values are stored in LONG_VALUE, as in the source's HQL.",
    "Dapper sends string parameters as nvarchar by default; comparisons follow the database collation SQL_Latin1_General_CP1_CI_AS, as HQL comparisons would.",
    "userCountInGroups: the implicit join m.user.realmId is read as an inner join to USER_ENTITY on USER_ID."
  ]
}
```