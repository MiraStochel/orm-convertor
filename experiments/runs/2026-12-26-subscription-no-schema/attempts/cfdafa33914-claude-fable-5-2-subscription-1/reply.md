FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.CLIENT_ATTRIBUTES
public class ClientAttributeEntity
{
    // CLIENT_ID (foreign key to CLIENT.ID)
    public string? client { get; set; }

    // NAME
    public string? name { get; set; }

    // VALUE
    public string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.CLIENT
public class ClientEntity
{
    // ID
    public string? id { get; set; }

    // NAME
    public string? name { get; set; }

    // DESCRIPTION
    public string? description { get; set; }

    // CLIENT_ID
    public string? clientId { get; set; }

    // ENABLED
    public bool enabled { get; set; }

    // ALWAYS_DISPLAY_IN_CONSOLE
    public bool alwaysDisplayInConsole { get; set; }

    // SECRET
    public string? secret { get; set; }

    // REGISTRATION_TOKEN
    public string? registrationToken { get; set; }

    // CLIENT_AUTHENTICATOR_TYPE
    public string? clientAuthenticatorType { get; set; }

    // NOT_BEFORE
    public int notBefore { get; set; }

    // PUBLIC_CLIENT
    public bool publicClient { get; set; }

    // PROTOCOL
    public string? protocol { get; set; }

    // FRONTCHANNEL_LOGOUT
    public bool frontchannelLogout { get; set; }

    // FULL_SCOPE_ALLOWED
    public bool fullScopeAllowed { get; set; }

    // REALM_ID
    public string? realmId { get; set; }

    // CREATED_TIMESTAMP
    public long? createdTimestamp { get; set; }

    // LAST_MODIFIED_TIMESTAMP
    public long? lastModifiedTimestamp { get; set; }

    // SURROGATE_AUTH_REQUIRED
    public bool surrogateAuthRequired { get; set; }

    // ROOT_URL
    public string? rootUrl { get; set; }

    // BASE_URL
    public string? baseUrl { get; set; }

    // MANAGEMENT_URL
    public string? managementUrl { get; set; }

    // BEARER_ONLY
    public bool bearerOnly { get; set; }

    // CONSENT_REQUIRED
    public bool consentRequired { get; set; }

    // STANDARD_FLOW_ENABLED
    public bool standardFlowEnabled { get; set; }

    // IMPLICIT_FLOW_ENABLED
    public bool implicitFlowEnabled { get; set; }

    // DIRECT_ACCESS_GRANTS_ENABLED
    public bool directAccessGrantsEnabled { get; set; }

    // SERVICE_ACCOUNTS_ENABLED
    public bool serviceAccountsEnabled { get; set; }

    // NODE_REREG_TIMEOUT
    public int nodeReRegistrationTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.CLIENT_SCOPE_ATTRIBUTES
public class ClientScopeAttributeEntity
{
    // SCOPE_ID (foreign key to CLIENT_SCOPE.ID)
    public string? clientScope { get; set; }

    // NAME
    public string? name { get; set; }

    // VALUE
    public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.CLIENT_SCOPE_CLIENT
public class ClientScopeClientMappingEntity
{
    // SCOPE_ID
    public string? clientScopeId { get; set; }

    // CLIENT_ID
    public string? clientId { get; set; }

    // DEFAULT_SCOPE
    public bool defaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.CLIENT_SCOPE
public class ClientScopeEntity
{
    // ID
    public string? id { get; set; }

    // NAME
    public string? name { get; set; }

    // DESCRIPTION
    public string? description { get; set; }

    // REALM_ID
    public string? realmId { get; set; }

    // PROTOCOL
    public string? protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.CLIENT_SCOPE_ROLE_MAPPING
public class ClientScopeRoleMappingEntity
{
    // SCOPE_ID (foreign key to CLIENT_SCOPE.ID)
    public string? clientScope { get; set; }

    // ROLE_ID (foreign key to KEYCLOAK_ROLE.ID)
    public string? role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.COMPOSITE_ROLE
public class CompositeRoleEntity
{
    // COMPOSITE (foreign key to KEYCLOAK_ROLE.ID)
    public string? parentRole { get; set; }

    // CHILD_ROLE (foreign key to KEYCLOAK_ROLE.ID)
    public string? childRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.CREDENTIAL
public class CredentialEntity
{
    // ID
    public string? id { get; set; }

    // TYPE
    public string? type { get; set; }

    // USER_LABEL
    public string? userLabel { get; set; }

    // CREATED_DATE
    public long? createdDate { get; set; }

    // USER_ID (foreign key to USER_ENTITY.ID)
    public string? user { get; set; }

    // SECRET_DATA
    public string? secretData { get; set; }

    // CREDENTIAL_DATA
    public string? credentialData { get; set; }

    // PRIORITY
    public int priority { get; set; }

    // SALT
    public byte[]? salt { get; set; }

    // VERSION
    public int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.FEDERATED_IDENTITY
public class FederatedIdentityEntity
{
    // USER_ID (foreign key to USER_ENTITY.ID)
    public string? user { get; set; }

    // REALM_ID
    public string? realmId { get; set; }

    // IDENTITY_PROVIDER
    public string? identityProvider { get; set; }

    // FEDERATED_USER_ID
    public string? userId { get; set; }

    // FEDERATED_USERNAME
    public string? userName { get; set; }

    // TOKEN
    public string? token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.GROUP_ATTRIBUTE
public class GroupAttributeEntity
{
    // ID
    public string? id { get; set; }

    // GROUP_ID (foreign key to KEYCLOAK_GROUP.ID)
    public string? group { get; set; }

    // NAME
    public string? name { get; set; }

    // VALUE
    public string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.KEYCLOAK_GROUP
public class GroupEntity
{
    // ID
    public string? id { get; set; }

    // NAME
    public string? name { get; set; }

    // DESCRIPTION
    public string? description { get; set; }

    // PARENT_GROUP
    public string? parentId { get; set; }

    // REALM_ID
    public string? realm { get; set; }

    // TYPE
    public int type { get; set; }

    // CREATED_TIMESTAMP
    public long? createdTimestamp { get; set; }

    // LAST_MODIFIED_TIMESTAMP
    public long? lastModifiedTimestamp { get; set; }

    // ORG_ID
    public string? organizationId { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.GROUP_ROLE_MAPPING
public class GroupRoleMappingEntity
{
    // GROUP_ID (foreign key to KEYCLOAK_GROUP.ID)
    public string? group { get; set; }

    // ROLE_ID
    public string? roleId { get; set; }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.PROTOCOL_MAPPER
public class ProtocolMapperEntity
{
    // ID
    public string? id { get; set; }

    // NAME
    public string? name { get; set; }

    // PROTOCOL
    public string? protocol { get; set; }

    // PROTOCOL_MAPPER_NAME
    public string? protocolMapper { get; set; }

    // CLIENT_ID (foreign key to CLIENT.ID)
    public string? client { get; set; }

    // CLIENT_SCOPE_ID (foreign key to CLIENT_SCOPE.ID)
    public string? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.ROLE_ATTRIBUTE
public class RoleAttributeEntity
{
    // ID
    public string? id { get; set; }

    // ROLE_ID (foreign key to KEYCLOAK_ROLE.ID)
    public string? role { get; set; }

    // NAME
    public string? name { get; set; }

    // VALUE
    public string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.KEYCLOAK_ROLE
public class RoleEntity
{
    // ID
    public string? id { get; set; }

    // NAME
    public string? name { get; set; }

    // DESCRIPTION
    public string? description { get; set; }

    // REALM_ID
    public string? realmId { get; set; }

    // CLIENT_ROLE
    public bool clientRole { get; set; }

    // CLIENT
    public string? clientId { get; set; }

    // CLIENT_REALM_CONSTRAINT
    public string? clientRealmConstraint { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.USER_ATTRIBUTE
public class UserAttributeEntity
{
    // ID
    public string? id { get; set; }

    // USER_ID (foreign key to USER_ENTITY.ID)
    public string? user { get; set; }

    // NAME
    public string? name { get; set; }

    // VALUE
    public string? value { get; set; }

    // LONG_VALUE_HASH
    public byte[]? longValueHash { get; set; }

    // LONG_VALUE_HASH_LOWER_CASE
    public byte[]? longValueHashLowerCase { get; set; }

    // LONG_VALUE
    public string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.USER_CONSENT_CLIENT_SCOPE
public class UserConsentClientScopeEntity
{
    // USER_CONSENT_ID (foreign key to USER_CONSENT.ID)
    public string? userConsent { get; set; }

    // SCOPE_ID
    public string? scopeId { get; set; }

    // PARAMETER
    public string? parameter { get; set; }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.USER_CONSENT
public class UserConsentEntity
{
    // ID
    public string? id { get; set; }

    // USER_ID (foreign key to USER_ENTITY.ID)
    public string? user { get; set; }

    // CLIENT_ID
    public string? clientId { get; set; }

    // CLIENT_STORAGE_PROVIDER
    public string? clientStorageProvider { get; set; }

    // EXTERNAL_CLIENT_ID
    public string? externalClientId { get; set; }

    // CREATED_DATE
    public long? createdDate { get; set; }

    // LAST_UPDATED_DATE
    public long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.USER_ENTITY
public class UserEntity
{
    // ID
    public string? id { get; set; }

    // USERNAME
    public string? username { get; set; }

    // FIRST_NAME
    public string? firstName { get; set; }

    // CREATED_TIMESTAMP
    public long? createdTimestamp { get; set; }

    // LAST_MODIFIED_TIMESTAMP
    public long? lastModifiedTimestamp { get; set; }

    // LAST_NAME
    public string? lastName { get; set; }

    // EMAIL
    public string? email { get; set; }

    // ENABLED
    public bool enabled { get; set; }

    // EMAIL_VERIFIED
    public bool emailVerified { get; set; }

    // EMAIL_CONSTRAINT
    public string? emailConstraint { get; set; }

    // REALM_ID
    public string? realmId { get; set; }

    // FEDERATION_LINK
    public string? federationLink { get; set; }

    // SERVICE_ACCOUNT_CLIENT_LINK
    public string? serviceAccountClientLink { get; set; }

    // NOT_BEFORE
    public int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.USER_GROUP_MEMBERSHIP
public class UserGroupMembershipEntity
{
    // USER_ID (foreign key to USER_ENTITY.ID)
    public string? user { get; set; }

    // GROUP_ID
    public string? groupId { get; set; }

    // MEMBERSHIP_TYPE
    public string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.USER_REQUIRED_ACTION
public class UserRequiredActionEntity
{
    // USER_ID (foreign key to USER_ENTITY.ID)
    public string? user { get; set; }

    // REQUIRED_ACTION
    public string? action { get; set; }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

// Table {{schema}}.USER_ROLE_MAPPING
public class UserRoleMappingEntity
{
    // USER_ID (foreign key to USER_ENTITY.ID)
    public string? user { get; set; }

    // ROLE_ID
    public string? roleId { get; set; }
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientById
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string? id, string? realm)
    {
        const string sql = """
            SELECT c.ID AS [id], c.NAME AS [name], c.DESCRIPTION AS [description], c.CLIENT_ID AS [clientId],
                   c.ENABLED AS [enabled], c.ALWAYS_DISPLAY_IN_CONSOLE AS [alwaysDisplayInConsole], c.SECRET AS [secret],
                   c.REGISTRATION_TOKEN AS [registrationToken], c.CLIENT_AUTHENTICATOR_TYPE AS [clientAuthenticatorType],
                   c.NOT_BEFORE AS [notBefore], c.PUBLIC_CLIENT AS [publicClient], c.PROTOCOL AS [protocol],
                   c.FRONTCHANNEL_LOGOUT AS [frontchannelLogout], c.FULL_SCOPE_ALLOWED AS [fullScopeAllowed],
                   c.REALM_ID AS [realmId], c.CREATED_TIMESTAMP AS [createdTimestamp],
                   c.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], c.SURROGATE_AUTH_REQUIRED AS [surrogateAuthRequired],
                   c.ROOT_URL AS [rootUrl], c.BASE_URL AS [baseUrl], c.MANAGEMENT_URL AS [managementUrl],
                   c.BEARER_ONLY AS [bearerOnly], c.CONSENT_REQUIRED AS [consentRequired],
                   c.STANDARD_FLOW_ENABLED AS [standardFlowEnabled], c.IMPLICIT_FLOW_ENABLED AS [implicitFlowEnabled],
                   c.DIRECT_ACCESS_GRANTS_ENABLED AS [directAccessGrantsEnabled],
                   c.SERVICE_ACCOUNTS_ENABLED AS [serviceAccountsEnabled], c.NODE_REREG_TIMEOUT AS [nodeReRegistrationTimeout]
            FROM {{schema}}.CLIENT c
            WHERE c.ID = @id AND c.REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClients
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string? realm)
    {
        const string sql = """
            SELECT c.ID AS [id]
            FROM {{schema}}.CLIENT c
            WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = @realm
            ORDER BY c.CLIENT_ID
            """;
        return connection.Query(sql, new { realm }).ToList();
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientId
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string? clientId, string? realm)
    {
        const string sql = """
            SELECT c.ID AS [id]
            FROM {{schema}}.CLIENT c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
            """;
        return connection.Query(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientId
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string? clientId, string? realm)
    {
        const string sql = """
            SELECT c.ID AS [id], c.NAME AS [name], c.DESCRIPTION AS [description], c.CLIENT_ID AS [clientId],
                   c.ENABLED AS [enabled], c.ALWAYS_DISPLAY_IN_CONSOLE AS [alwaysDisplayInConsole], c.SECRET AS [secret],
                   c.REGISTRATION_TOKEN AS [registrationToken], c.CLIENT_AUTHENTICATOR_TYPE AS [clientAuthenticatorType],
                   c.NOT_BEFORE AS [notBefore], c.PUBLIC_CLIENT AS [publicClient], c.PROTOCOL AS [protocol],
                   c.FRONTCHANNEL_LOGOUT AS [frontchannelLogout], c.FULL_SCOPE_ALLOWED AS [fullScopeAllowed],
                   c.REALM_ID AS [realmId], c.CREATED_TIMESTAMP AS [createdTimestamp],
                   c.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp], c.SURROGATE_AUTH_REQUIRED AS [surrogateAuthRequired],
                   c.ROOT_URL AS [rootUrl], c.BASE_URL AS [baseUrl], c.MANAGEMENT_URL AS [managementUrl],
                   c.BEARER_ONLY AS [bearerOnly], c.CONSENT_REQUIRED AS [consentRequired],
                   c.STANDARD_FLOW_ENABLED AS [standardFlowEnabled], c.IMPLICIT_FLOW_ENABLED AS [implicitFlowEnabled],
                   c.DIRECT_ACCESS_GRANTS_ENABLED AS [directAccessGrantsEnabled],
                   c.SERVICE_ACCOUNTS_ENABLED AS [serviceAccountsEnabled], c.NODE_REREG_TIMEOUT AS [nodeReRegistrationTimeout]
            FROM {{schema}}.CLIENT c
            WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClient
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string? clientId, bool defaultScope)
    {
        const string sql = """
            SELECT m.SCOPE_ID AS [clientScopeId]
            FROM {{schema}}.CLIENT_SCOPE_CLIENT m
            WHERE m.CLIENT_ID = @clientId AND m.DEFAULT_SCOPE = @defaultScope
            """;
        return connection.Query(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIds
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string? realm)
    {
        const string sql = """
            SELECT s.ID AS [id]
            FROM {{schema}}.CLIENT_SCOPE s
            WHERE s.REALM_ID = @realm
            """;
        return connection.Query(sql, new { realm }).ToList();
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocol
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string? realm, string? protocol)
    {
        const string sql = """
            SELECT s.ID AS [id], s.NAME AS [name], s.DESCRIPTION AS [description], s.REALM_ID AS [realmId],
                   s.PROTOCOL AS [protocol]
            FROM {{schema}}.CLIENT_SCOPE s
            WHERE s.REALM_ID = @realm AND s.PROTOCOL = @protocol
            """;
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUser
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string? userId)
    {
        const string sql = """
            SELECT c.ID AS [id], c.TYPE AS [type], c.USER_LABEL AS [userLabel], c.CREATED_DATE AS [createdDate],
                   c.USER_ID AS [user], c.SECRET_DATA AS [secretData], c.CREDENTIAL_DATA AS [credentialData],
                   c.PRIORITY AS [priority], c.SALT AS [salt], c.VERSION AS [version]
            FROM {{schema}}.CREDENTIAL c
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.USER_ENTITY u
                WHERE c.USER_ID = u.ID AND u.ID = @userId
            )
            ORDER BY c.PRIORITY
            """;
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUser
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string? userId)
    {
        const string sql = """
            SELECT f.USER_ID AS [user], f.REALM_ID AS [realmId], f.IDENTITY_PROVIDER AS [identityProvider],
                   f.FEDERATED_USER_ID AS [userId], f.FEDERATED_USERNAME AS [userName], f.TOKEN AS [token]
            FROM {{schema}}.FEDERATED_IDENTITY f
            WHERE f.USER_ID = @userId
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProvider
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string? userId, string? identityProvider)
    {
        const string sql = """
            SELECT f.USER_ID AS [user], f.REALM_ID AS [realmId], f.IDENTITY_PROVIDER AS [identityProvider],
                   f.FEDERATED_USER_ID AS [userId], f.FEDERATED_USERNAME AS [userName], f.TOKEN AS [token]
            FROM {{schema}}.FEDERATED_IDENTITY f
            WHERE f.USER_ID = @userId AND f.IDENTITY_PROVIDER = @identityProvider
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealm
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string? realmId, string? identityProvider, string? userId)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.FEDERATED_IDENTITY f
                WHERE f.USER_ID = u.ID
                  AND f.REALM_ID = @realmId
                  AND f.IDENTITY_PROVIDER = @identityProvider
                  AND f.FEDERATED_USER_ID = @userId
            )
            """;
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValue
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string? name, string? value)
    {
        const string sql = """
            SELECT a.ID AS [id], a.GROUP_ID AS [group], a.NAME AS [name], a.VALUE AS [value]
            FROM {{schema}}.GROUP_ATTRIBUTE a
            WHERE a.NAME = @name AND a.VALUE = @value
            """;
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParent
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string? realm, string? parent)
    {
        const string sql = """
            SELECT g.ID AS [id]
            FROM {{schema}}.KEYCLOAK_GROUP g
            WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP = @parent
            ORDER BY g.NAME ASC
            """;
        return connection.Query(sql, new { realm, parent }).ToList();
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIds
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string? realm, IEnumerable<string> parentIds)
    {
        const string sql = """
            SELECT g.ID AS [id]
            FROM {{schema}}.KEYCLOAK_GROUP g
            WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP IN @parentIds
            """;
        return connection.Query(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRole
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string? groupId, string? roleId)
    {
        const string sql = """
            SELECT m.GROUP_ID AS [group], m.ROLE_ID AS [roleId]
            FROM {{schema}}.GROUP_ROLE_MAPPING m
            WHERE m.GROUP_ID = @groupId AND m.ROLE_ID = @roleId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappings
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string? groupId)
    {
        const string sql = """
            SELECT m.GROUP_ID AS [group], m.ROLE_ID AS [roleId]
            FROM {{schema}}.GROUP_ROLE_MAPPING m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIds
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string? groupId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS [roleId]
            FROM {{schema}}.GROUP_ROLE_MAPPING m
            WHERE m.GROUP_ID = @groupId
            """;
        return connection.Query(sql, new { groupId }).ToList();
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoles
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string? client)
    {
        const string sql = """
            SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.CLIENT = @client
            ORDER BY r.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIds
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string? client)
    {
        const string sql = """
            SELECT r.ID AS [id]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.CLIENT = @client
            """;
        return connection.Query(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByName
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string? name, string? client)
    {
        const string sql = """
            SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.NAME = @name AND r.CLIENT = @client
            """;
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByName
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string? name, string? client)
    {
        const string sql = """
            SELECT r.ID AS [id]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.NAME = @name AND r.CLIENT = @client
            """;
        return connection.Query(sql, new { name, client }).ToList();
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRoles
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string? client, string? search)
    {
        const string sql = """
            SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoles
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string? realm)
    {
        const string sql = """
            SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
            ORDER BY r.NAME
            """;
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIds
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string? realm)
    {
        const string sql = """
            SELECT r.ID AS [id]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
            """;
        return connection.Query(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByName
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string? name, string? realm)
    {
        const string sql = """
            SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
            """;
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByName
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string? name, string? realm)
    {
        const string sql = """
            SELECT r.ID AS [id]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm
            """;
        return connection.Query(sql, new { name, realm }).ToList();
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRoles
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string? realm, string? search)
    {
        const string sql = """
            SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdList
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string? realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.ID AS [id]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.REALM_ID = @realm AND r.ID IN @ids
            ORDER BY r.NAME ASC
            """;
        return connection.Query(sql, new { realm, ids }).ToList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdList
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string? realm, string? search, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.ID AS [id]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE r.REALM_ID = @realm
              AND LOWER(r.NAME) LIKE LOWER('%' + @search + '%')
              AND r.ID IN @ids
            ORDER BY r.NAME ASC
            """;
        return connection.Query(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRoles
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string? parentRoleId)
    {
        const string sql = """
            SELECT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
            WHERE EXISTS (
                SELECT 1
                FROM {{schema}}.COMPOSITE_ROLE c
                WHERE c.CHILD_ROLE = r.ID AND c.COMPOSITE = @parentRoleId
            )
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIds
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = """
            SELECT DISTINCT r.ID AS [id], r.NAME AS [name], r.DESCRIPTION AS [description], r.REALM_ID AS [realmId],
                   r.CLIENT_ROLE AS [clientRole], r.CLIENT AS [clientId], r.CLIENT_REALM_CONSTRAINT AS [clientRealmConstraint]
            FROM {{schema}}.KEYCLOAK_ROLE r
            JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
            WHERE c.COMPOSITE IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClient
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string? userId, string? clientId)
    {
        const string sql = """
            SELECT c.ID AS [id], c.USER_ID AS [user], c.CLIENT_ID AS [clientId],
                   c.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], c.EXTERNAL_CLIENT_ID AS [externalClientId],
                   c.CREATED_DATE AS [createdDate], c.LAST_UPDATED_DATE AS [lastUpdatedDate]
            FROM {{schema}}.USER_CONSENT c
            WHERE c.USER_ID = @userId AND c.CLIENT_ID = @clientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClient
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        const string sql = """
            SELECT c.ID AS [id], c.USER_ID AS [user], c.CLIENT_ID AS [clientId],
                   c.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], c.EXTERNAL_CLIENT_ID AS [externalClientId],
                   c.CREATED_DATE AS [createdDate], c.LAST_UPDATED_DATE AS [lastUpdatedDate]
            FROM {{schema}}.USER_CONSENT c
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
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUser
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string? userId)
    {
        const string sql = """
            SELECT c.ID AS [id], c.USER_ID AS [user], c.CLIENT_ID AS [clientId],
                   c.CLIENT_STORAGE_PROVIDER AS [clientStorageProvider], c.EXTERNAL_CLIENT_ID AS [externalClientId],
                   c.CREATED_DATE AS [createdDate], c.LAST_UPDATED_DATE AS [lastUpdatedDate]
            FROM {{schema}}.USER_CONSENT c
            WHERE c.USER_ID = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsername
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string? username, string? realmId)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE u.USERNAME = @username AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmail
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string? email, string? realmId)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE u.EMAIL = @email AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastName
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string? lastName, string? realmId)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE u.LAST_NAME = @lastName AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastName
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string? first, string? last, string? realmId)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE u.FIRST_NAME = @first AND u.LAST_NAME = @last AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccount
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string? clientInternalId, string? realmId)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND u.REALM_ID = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValue
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string? realmId, string? name, string? value)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE u.REALM_ID = @realmId
              AND EXISTS (
                SELECT 1
                FROM {{schema}}.USER_ATTRIBUTE attr
                WHERE attr.USER_ID = u.ID AND attr.NAME = @name AND attr.VALUE = @value
              )
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValue
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string? realmId, string? name, byte[]? longValueHash)
    {
        const string sql = """
            SELECT u.ID AS [id], u.USERNAME AS [username], u.FIRST_NAME AS [firstName],
                   u.CREATED_TIMESTAMP AS [createdTimestamp], u.LAST_MODIFIED_TIMESTAMP AS [lastModifiedTimestamp],
                   u.LAST_NAME AS [lastName], u.EMAIL AS [email], u.ENABLED AS [enabled],
                   u.EMAIL_VERIFIED AS [emailVerified], u.EMAIL_CONSTRAINT AS [emailConstraint], u.REALM_ID AS [realmId],
                   u.FEDERATION_LINK AS [federationLink], u.SERVICE_ACCOUNT_CLIENT_LINK AS [serviceAccountClientLink],
                   u.NOT_BEFORE AS [notBefore]
            FROM {{schema}}.USER_ENTITY u
            WHERE u.REALM_ID = @realmId
              AND EXISTS (
                SELECT 1
                FROM {{schema}}.USER_ATTRIBUTE attr
                WHERE attr.USER_ID = u.ID AND attr.NAME = @name AND attr.LONG_VALUE_HASH = @longValueHash
              )
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOf
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string? userId, string? groupId)
    {
        const string sql = """
            SELECT m.USER_ID AS [user], m.GROUP_ID AS [groupId], m.MEMBERSHIP_TYPE AS [membershipType]
            FROM {{schema}}.USER_GROUP_MEMBERSHIP m
            WHERE m.USER_ID = @userId AND m.GROUP_ID = @groupId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembership
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string? userId)
    {
        const string sql = """
            SELECT m.USER_ID AS [user], m.GROUP_ID AS [groupId], m.MEMBERSHIP_TYPE AS [membershipType]
            FROM {{schema}}.USER_GROUP_MEMBERSHIP m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroups
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string? realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT_BIG(m.USER_ID) AS [count]
            FROM {{schema}}.USER_GROUP_MEMBERSHIP m
            JOIN {{schema}}.USER_ENTITY u ON u.ID = m.USER_ID
            WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds
            """;
        return connection.Query(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRole
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string? userId, string? roleId)
    {
        const string sql = """
            SELECT m.USER_ID AS [user], m.ROLE_ID AS [roleId]
            FROM {{schema}}.USER_ROLE_MAPPING m
            WHERE m.USER_ID = @userId AND m.ROLE_ID = @roleId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappings
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string? userId)
    {
        const string sql = """
            SELECT m.USER_ID AS [user], m.ROLE_ID AS [roleId]
            FROM {{schema}}.USER_ROLE_MAPPING m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIds
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string? userId)
    {
        const string sql = """
            SELECT m.ROLE_ID AS [roleId]
            FROM {{schema}}.USER_ROLE_MAPPING m
            WHERE m.USER_ID = @userId
            """;
        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's email address; ignored and not reproduced.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID, knowledge cutoff, handling rules for downloaded files); ignored except for the model name used in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of Hibernate, Dapper and T-SQL only.",
    "The namespace of all files is the Java package of the input, org.keycloak.models.jpa.entities.",
    "Property names keep the Java spelling (camelCase), and every SQL column is aliased to the exact property name so Dapper's default mapping binds it.",
    "Each query file is named after the query; its static class is the query name with an upper-case first letter (a class and its method cannot share a name) and its method has the exact query name. Method parameters carry the source parameter names in order of first appearance in the query.",
    "Each entity has one property per column of its own table. A to-one association is a string property with the association's name holding the foreign-key column value (e.g. user = USER_ID, client = CLIENT_ID, group = GROUP_ID, parentRole = COMPOSITE). Collections and element-collection tables are not part of the entity classes.",
    "Column types are assumed from the Java types: String to varchar/nvarchar (string?), boolean to bit (bool), int to int, Long to bigint (long?), byte[] to varbinary/binary (byte[]?).",
    "The paths link.USER_ID, m.USER_ID and m.GROUP_ID in the modified queries are not mapped attributes; they are read as the foreign-key columns of the same name in the entity's table.",
    "Hibernate 6+/7 removes duplicate entity instances in memory when a query selects only its root entity and has a collection join or an entity join. getRealmUsersByAttributeNameAndValue, getRealmUsersByAttributeNameAndLongValue and getChildRoles are therefore written with EXISTS, returning each user or role once. If Hibernate returned duplicates there, the results would differ only where several joined rows match the same root row.",
    "getChildRolesFromParentIds keeps the join with SELECT DISTINCT, as the source does.",
    "consent.user.id, c.childRole.id and c.parentRole.id read the foreign-key column without a join; m.user.realmId in userCountInGroups is an inner join to USER_ENTITY.",
    "Projection queries return List<dynamic> with one member named after the selected property (id, roleId, clientScopeId). userCountInGroups returns one row with a member named count, computed with COUNT_BIG so the value is a 64-bit integer like Hibernate's Long.",
    "Collection parameters (parentIds, ids, parentRoleIds, groupIds) are IEnumerable<string> and use Dapper's IN-list expansion; an empty list yields no rows (count 0). defaultScope is bool and longValueHash is byte[].",
    "String parameters are sent by Dapper as nvarchar, which matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true), so comparisons follow the same collation rules.",
    "concat('%', :search, '%') is rendered with the + operator as Hibernate's SQL Server dialect does, so a NULL search value yields no rows.",
    "No tie-breaking columns were added to ORDER BY; the order among rows with equal sort keys is undefined, as in the source.",
    "{{schema}} is written unbracketed in front of every table, assuming the real schema name is a regular identifier."
  ]
}
```