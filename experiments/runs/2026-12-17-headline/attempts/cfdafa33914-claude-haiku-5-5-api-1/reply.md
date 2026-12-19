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
            SELECT c.* FROM {{schema}}.CLIENT AS c
            WHERE c.ID = @id AND c.REALM_ID = @realm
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
            SELECT c.ID FROM {{schema}}.CLIENT AS c
            WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = @realm
            ORDER BY c.CLIENT_ID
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
            SELECT c.ID FROM {{schema}}.CLIENT AS c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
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
            SELECT c.* FROM {{schema}}.CLIENT AS c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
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
            SELECT m.SCOPE_ID FROM {{schema}}.CLIENT_SCOPE_CLIENT AS m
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
            SELECT s.ID FROM {{schema}}.CLIENT_SCOPE AS s
            WHERE s.REALM_ID = @realm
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
            SELECT s.* FROM {{schema}}.CLIENT_SCOPE AS s
            WHERE s.REALM_ID = @realm AND s.PROTOCOL = @protocol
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
            SELECT cred.* FROM {{schema}}.CREDENTIAL AS cred
            WHERE EXISTS (
                SELECT 1 FROM {{schema}}.USER_ENTITY AS u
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
            SELECT link.* FROM {{schema}}.FEDERATED_IDENTITY AS link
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
            SELECT link.* FROM {{schema}}.FEDERATED_IDENTITY AS link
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
            WHERE EXISTS (
                SELECT 1 FROM {{schema}}.FEDERATED_IDENTITY AS link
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
            SELECT attr.* FROM {{schema}}.GROUP_ATTRIBUTE AS attr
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
            SELECT u.ID FROM {{schema}}.KEYCLOAK_GROUP AS u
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
            SELECT g.ID FROM {{schema}}.KEYCLOAK_GROUP AS g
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
            SELECT m.* FROM {{schema}}.GROUP_ROLE_MAPPING AS m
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
            SELECT m.* FROM {{schema}}.GROUP_ROLE_MAPPING AS m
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
            SELECT m.ROLE_ID FROM {{schema}}.GROUP_ROLE_MAPPING AS m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
            INNER JOIN {{schema}}.USER_ATTRIBUTE AS attr ON attr.USER_ID = u.ID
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
            SELECT u.* FROM {{schema}}.USER_ENTITY AS u
            INNER JOIN {{schema}}.USER_ATTRIBUTE AS attr ON attr.USER_ID = u.ID
            WHERE u.REALM_ID = @realmId AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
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
            SELECT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT = @client
            ORDER BY r.NAME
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
            SELECT r.ID FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT = @client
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
            SELECT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.NAME = @name AND r.CLIENT = @client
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
            SELECT r.ID FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.NAME = @name AND r.CLIENT = @client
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
            SELECT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT = @client
              AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
            ORDER BY r.NAME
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
            SELECT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
            ORDER BY r.NAME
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
            SELECT r.ID FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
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
            SELECT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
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
            SELECT r.ID FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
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
            SELECT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
              AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
            ORDER BY r.NAME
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
            SELECT r.ID FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.REALM_ID = @realm AND r.ID IN @ids
            ORDER BY r.NAME ASC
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
            SELECT r.ID FROM {{schema}}.KEYCLOAK_ROLE AS r
            WHERE r.REALM_ID = @realm
              AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', @search, '%'))
              AND r.ID IN @ids
            ORDER BY r.NAME ASC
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
            SELECT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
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
            SELECT DISTINCT r.* FROM {{schema}}.KEYCLOAK_ROLE AS r
            INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
            WHERE c.COMPOSITE IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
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
            SELECT c.* FROM {{schema}}.USER_CONSENT AS c
            WHERE c.USER_ID = @userId AND c.CLIENT_ID = @clientId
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
            SELECT c.* FROM {{schema}}.USER_CONSENT AS c
            WHERE c.USER_ID = @userId
              AND c.CLIENT_STORAGE_PROVIDER = @clientStorageProvider
              AND c.EXTERNAL_CLIENT_ID = @externalClientId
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
            SELECT c.* FROM {{schema}}.USER_CONSENT AS c
            WHERE c.USER_ID = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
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
            SELECT m.* FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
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
            SELECT m.* FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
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
            SELECT COUNT(m.USER_ID) FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
            INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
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
            SELECT m.* FROM {{schema}}.USER_ROLE_MAPPING AS m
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
            SELECT m.* FROM {{schema}}.USER_ROLE_MAPPING AS m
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
            SELECT m.ROLE_ID FROM {{schema}}.USER_ROLE_MAPPING AS m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not confirmed in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named exactly after the table columns (for example CLIENT_ID, NAME, VALUE), so Dapper maps SELECT alias.* rows by name without column aliasing; the Java property names are not kept on the entities because the entity rule asks for column names.",
    "Entity classes live in the namespace org.keycloak.models.jpa.entities, the Java package of the input; query files use the same namespace.",
    "Every table is written as {{schema}}.TABLE in the SQL text, as the task requires.",
    "Java associations (for example ClientAttributeEntity.client, CredentialEntity.user) are represented by the foreign-key column they stand on, typed as string? because the referenced ids are strings.",
    "Element collections, one-to-many collections, Map-typed element collections, the static constants, the nested Key classes (IdClass helpers), the computed Optional, enum and hashing members of the entities are not translated: they have no column and Dapper needs none of them. Composite keys are not modelled.",
    "Java boolean primitives map to C# bool and are read from BIT columns; the translation assumes these columns are NOT NULL, as the primitive types imply. Java Long maps to long?, Java int to int, byte[] to byte[]?, other String to string?.",
    "Queries not translated: the bulk delete, bulk update and bulk insert statements that the input itself marks as left out, and getAllRedirectUrisOfEnabledClients, which the input says is left out.",
    "Queries that the input rewrote are translated in their rewritten form, since that is the text the project runs; the original JPQL is only described in the input's notes.",
    "JPQL boolean literals are translated to BIT comparisons: true becomes 1 and false becomes 0.",
    "JPQL in :list parameters are translated to SQL IN @list; Dapper expands IEnumerable<string> parameters into a value list.",
    "JPQL LIKE patterns are passed unchanged: the caller supplies the % wildcards for like :search, as the JPQL does; the concat form adds them in SQL where the JPQL does.",
    "Case handling follows the JPQL: lower(...) becomes LOWER(...) and relies on the database collation for comparisons; no collation is forced.",
    "Implicit joins through associations are translated to explicit INNER JOINs (for example m.user.realmId in userCountInGroups, u.attributes in the attribute queries, and the composite-role joins); where a path only reads a foreign-key id (consent.user.id, link.user), the foreign-key column is compared directly, which gives the same rows because of the foreign key.",
    "Queries returning an entity select alias.* from the table, so the Dapper result has every column the entity declares; queries returning a projection or count return List<dynamic> with the selected column name as key (ID, SCOPE_ID, ROLE_ID, or the count expression).",
    "The DISTINCT query getChildRolesFromParentIds uses SELECT DISTINCT over the role columns, which assumes no column of KEYCLOAK_ROLE is of a type that SQL Server cannot compare (text, ntext, image).",
    "Method names keep the query names as written in the input (camelCase), and each query file holds a class named <queryName>Query, because a member cannot carry the same name as its enclosing class.",
    "Query file names are the query names with the extension .cs; entity file names are the Java class names with .cs.",
    "Method parameters keep the parameter names of the source query and take the C# types: string for text, bool for the boolean parameter defaultScope, byte[] for longValueHash, IEnumerable<string> for the IN lists.",
    "Dapper's anonymous parameter objects list exactly the parameters of their method, so every @name in the SQL has a value.",
    "The unique-constraint and @Version declarations of the entities are not translated; the CREDENTIAL VERSION column is mapped as a plain int property, and no optimistic-locking logic is written.",
    "Hibernate's @Nationalized is ignored: the column types are the database's own types, and no conversion is written.",
    "No connection, transaction or configuration is created; each method uses the connection it is given, and no timeout or transaction is set."
  ]
}
```