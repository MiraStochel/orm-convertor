FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public string client { get; set; } = null!;
    public string name { get; set; } = null!;
    public string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public string id { get; set; } = null!;
    public string? name { get; set; }
    public string? description { get; set; }
    public string? clientId { get; set; }
    public bool enabled { get; set; }
    public bool alwaysDisplayInConsole { get; set; }
    public string? secret { get; set; }
    public string? registrationToken { get; set; }
    public string? clientAuthenticatorType { get; set; }
    public int? notBefore { get; set; }
    public bool publicClient { get; set; }
    public string? protocol { get; set; }
    public bool frontchannelLogout { get; set; }
    public bool fullScopeAllowed { get; set; }
    public string? realmId { get; set; }
    public long? createdTimestamp { get; set; }
    public long? lastModifiedTimestamp { get; set; }
    public bool surrogateAuthRequired { get; set; }
    public string? rootUrl { get; set; }
    public string? baseUrl { get; set; }
    public string? managementUrl { get; set; }
    public bool bearerOnly { get; set; }
    public bool consentRequired { get; set; }
    public bool standardFlowEnabled { get; set; }
    public bool implicitFlowEnabled { get; set; }
    public bool directAccessGrantsEnabled { get; set; }
    public bool serviceAccountsEnabled { get; set; }
    public int? nodeReRegistrationTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public string clientScope { get; set; } = null!;
    public string name { get; set; } = null!;
    public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string clientScopeId { get; set; } = null!;
    public string clientId { get; set; } = null!;
    public bool defaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public string id { get; set; } = null!;
    public string? name { get; set; }
    public string? description { get; set; }
    public string? realmId { get; set; }
    public string? protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public string clientScope { get; set; } = null!;
    public string role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public string parentRole { get; set; } = null!;
    public string childRole { get; set; } = null!;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public string id { get; set; } = null!;
    public string? type { get; set; }
    public string? userLabel { get; set; }
    public long? createdDate { get; set; }
    public string? user { get; set; }
    public string? secretData { get; set; }
    public string? credentialData { get; set; }
    public int? priority { get; set; }
    public byte[]? salt { get; set; }
    public int? version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public string user { get; set; } = null!;
    public string? realmId { get; set; }
    public string identityProvider { get; set; } = null!;
    public string? userId { get; set; }
    public string? userName { get; set; }
    public string? token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public string id { get; set; } = null!;
    public string group { get; set; } = null!;
    public string name { get; set; } = null!;
    public string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public string id { get; set; } = null!;
    public string? name { get; set; }
    public string? description { get; set; }
    public string parentId { get; set; } = null!;
    public string? realm { get; set; }
    public int type { get; set; }
    public long? createdTimestamp { get; set; }
    public long? lastModifiedTimestamp { get; set; }
    public string? organizationId { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public string group { get; set; } = null!;
    public string roleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public string id { get; set; } = null!;
    public string name { get; set; } = null!;
    public string protocol { get; set; } = null!;
    public string protocolMapper { get; set; } = null!;
    public string? client { get; set; }
    public string? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public string id { get; set; } = null!;
    public string role { get; set; } = null!;
    public string name { get; set; } = null!;
    public string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public string id { get; set; } = null!;
    public string? name { get; set; }
    public string? description { get; set; }
    public string? realmId { get; set; }
    public bool clientRole { get; set; }
    public string? clientId { get; set; }
    public string? clientRealmConstraint { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public string id { get; set; } = null!;
    public string user { get; set; } = null!;
    public string name { get; set; } = null!;
    public string? value { get; set; }
    public byte[]? longValueHash { get; set; }
    public byte[]? longValueHashLowerCase { get; set; }
    public string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public string userConsent { get; set; } = null!;
    public string scopeId { get; set; } = null!;
    public string parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public string id { get; set; } = null!;
    public string user { get; set; } = null!;
    public string? clientId { get; set; }
    public string? clientStorageProvider { get; set; }
    public string? externalClientId { get; set; }
    public long? createdDate { get; set; }
    public long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public string id { get; set; } = null!;
    public string? username { get; set; }
    public string? firstName { get; set; }
    public long? createdTimestamp { get; set; }
    public long? lastModifiedTimestamp { get; set; }
    public string? lastName { get; set; }
    public string? email { get; set; }
    public bool enabled { get; set; }
    public bool emailVerified { get; set; }
    public string? emailConstraint { get; set; }
    public string? realmId { get; set; }
    public string? federationLink { get; set; }
    public string? serviceAccountClientLink { get; set; }
    public int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public string user { get; set; } = null!;
    public string groupId { get; set; } = null!;
    public string membershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public string user { get; set; } = null!;
    public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public string user { get; set; } = null!;
    public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
                   c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
                   c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
                   c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
                   c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
                   c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp],
                   c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
                   c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl], c.[MANAGEMENT_URL] AS [managementUrl],
                   c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
                   c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
                   c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
                   c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled], c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
            FROM [{{schema}}].[CLIENT] c
            WHERE c.[ID] = @id AND c.[REALM_ID] = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [id]
            FROM [{{schema}}].[CLIENT] c
            WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND c.[REALM_ID] = @realm
            ORDER BY c.[CLIENT_ID]
            """;
        return connection.Query(sql, new { realm }).ToList();
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [id]
            FROM [{{schema}}].[CLIENT] c
            WHERE c.[CLIENT_ID] = @clientId AND c.[REALM_ID] = @realm
            """;
        return connection.Query(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = """
            SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
                   c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
                   c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
                   c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
                   c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
                   c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp],
                   c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
                   c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl], c.[MANAGEMENT_URL] AS [managementUrl],
                   c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
                   c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
                   c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
                   c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled], c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
            FROM [{{schema}}].[CLIENT] c
            WHERE c.[CLIENT_ID] = @clientId AND c.[REALM_ID] = @realm
            """;
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = """
            SELECT m.[SCOPE_ID] AS [clientScopeId]
            FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
            WHERE m.[CLIENT_ID] = @clientId AND m.[DEFAULT_SCOPE] = @defaultScope
            """;
        return connection.Query(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT s.[ID] AS [id]
            FROM [{{schema}}].[CLIENT_SCOPE] s
            WHERE s.[REALM_ID] = @realm
            """;
        return connection.Query(sql, new { realm }).ToList();
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = """
            SELECT s.[ID] AS [id], s.[NAME] AS [name], s.[DESCRIPTION] AS [description],
                   s.[REALM_ID] AS [realmId], s.[PROTOCOL] AS [protocol]
            FROM [{{schema}}].[CLIENT_SCOPE] s
            WHERE s.[REALM_ID] = @realm AND s.[PROTOCOL] = @protocol
            """;
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT c.[ID] AS [id], c.[TYPE] AS [type], c.[USER_LABEL] AS [userLabel], c.[CREATED_DATE] AS [createdDate],
                   c.[USER_ID] AS [user], c.[SECRET_DATA] AS [secretData], c.[CREDENTIAL_DATA] AS [credentialData],
                   c.[PRIORITY] AS [priority], c.[SALT] AS [salt], c.[VERSION] AS [version]
            FROM [{{schema}}].[CREDENTIAL] c
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[USER_ENTITY] u
                WHERE c.[USER_ID] = u.[ID] AND u.[ID] = @userId
            )
            ORDER BY c.[PRIORITY]
            """;
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT l.[USER_ID] AS [user], l.[REALM_ID] AS [realmId], l.[IDENTITY_PROVIDER] AS [identityProvider],
                   l.[FEDERATED_USER_ID] AS [userId], l.[FEDERATED_USERNAME] AS [userName], l.[TOKEN] AS [token]
            FROM [{{schema}}].[FEDERATED_IDENTITY] l
            WHERE l.[USER_ID] = @userId
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = """
            SELECT l.[USER_ID] AS [user], l.[REALM_ID] AS [realmId], l.[IDENTITY_PROVIDER] AS [identityProvider],
                   l.[FEDERATED_USER_ID] AS [userId], l.[FEDERATED_USERNAME] AS [userName], l.[TOKEN] AS [token]
            FROM [{{schema}}].[FEDERATED_IDENTITY] l
            WHERE l.[USER_ID] = @userId AND l.[IDENTITY_PROVIDER] = @identityProvider
            """;
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[FEDERATED_IDENTITY] l
                WHERE l.[USER_ID] = u.[ID]
                  AND l.[REALM_ID] = @realmId
                  AND l.[IDENTITY_PROVIDER] = @identityProvider
                  AND l.[FEDERATED_USER_ID] = @userId
            )
            """;
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = """
            SELECT a.[ID] AS [id], a.[GROUP_ID] AS [group], a.[NAME] AS [name], a.[VALUE] AS [value]
            FROM [{{schema}}].[GROUP_ATTRIBUTE] a
            WHERE a.[NAME] = @name AND a.[VALUE] = @value
            """;
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = """
            SELECT g.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_GROUP] g
            WHERE g.[REALM_ID] = @realm AND g.[TYPE] = 0 AND g.[PARENT_GROUP] = @parent
            ORDER BY g.[NAME] ASC
            """;
        return connection.Query(sql, new { realm, parent }).ToList();
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = """
            SELECT g.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_GROUP] g
            WHERE g.[REALM_ID] = @realm AND g.[TYPE] = 0 AND g.[PARENT_GROUP] IN @parentIds
            """;
        return connection.Query(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = """
            SELECT m.[GROUP_ID] AS [group], m.[ROLE_ID] AS [roleId]
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.[GROUP_ID] = @groupId AND m.[ROLE_ID] = @roleId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.[GROUP_ID] AS [group], m.[ROLE_ID] AS [roleId]
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.[GROUP_ID] = @groupId
            """;
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [roleId]
            FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
            WHERE m.[GROUP_ID] = @groupId
            """;
        return connection.Query(sql, new { groupId }).ToList();
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT] = @client
            ORDER BY r.[NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT] = @client
            """;
        return connection.Query(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[NAME] = @name AND r.[CLIENT] = @client
            """;
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = """
            SELECT r.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[NAME] = @name AND r.[CLIENT] = @client
            """;
        return connection.Query(sql, new { name, client }).ToList();
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = """
            SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT] = @client
              AND (LOWER(r.[NAME]) LIKE @search OR LOWER(r.[DESCRIPTION]) LIKE @search)
            ORDER BY r.[NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = @realm
            ORDER BY r.[NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = @realm
            """;
        return connection.Query(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = @name AND r.[REALM_ID] = @realm
            """;
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = """
            SELECT r.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT_ROLE] = 0 AND r.[NAME] = @name AND r.[REALM_ID] = @realm
            """;
        return connection.Query(sql, new { name, realm }).ToList();
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = """
            SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[CLIENT_ROLE] = 0 AND r.[REALM_ID] = @realm
              AND (LOWER(r.[NAME]) LIKE @search OR LOWER(r.[DESCRIPTION]) LIKE @search)
            ORDER BY r.[NAME]
            """;
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[REALM_ID] = @realm AND r.[ID] IN @ids
            ORDER BY r.[NAME] ASC
            """;
        return connection.Query(sql, new { realm, ids }).ToList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = """
            SELECT r.[ID] AS [id]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            WHERE r.[REALM_ID] = @realm
              AND LOWER(r.[NAME]) LIKE LOWER('%' + @search + '%')
              AND r.[ID] IN @ids
            ORDER BY r.[NAME] ASC
            """;
        return connection.Query(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = """
            SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
            WHERE c.[COMPOSITE] = @parentRoleId
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = """
            SELECT DISTINCT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
                   r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
            FROM [{{schema}}].[KEYCLOAK_ROLE] r
            JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
            WHERE c.[COMPOSITE] IN @parentRoleIds
            """;
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = """
            SELECT uc.[ID] AS [id], uc.[USER_ID] AS [user], uc.[CLIENT_ID] AS [clientId],
                   uc.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], uc.[EXTERNAL_CLIENT_ID] AS [externalClientId],
                   uc.[CREATED_DATE] AS [createdDate], uc.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
            FROM [{{schema}}].[USER_CONSENT] uc
            WHERE uc.[USER_ID] = @userId AND uc.[CLIENT_ID] = @clientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = """
            SELECT uc.[ID] AS [id], uc.[USER_ID] AS [user], uc.[CLIENT_ID] AS [clientId],
                   uc.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], uc.[EXTERNAL_CLIENT_ID] AS [externalClientId],
                   uc.[CREATED_DATE] AS [createdDate], uc.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
            FROM [{{schema}}].[USER_CONSENT] uc
            WHERE uc.[USER_ID] = @userId
              AND uc.[CLIENT_STORAGE_PROVIDER] = @clientStorageProvider
              AND uc.[EXTERNAL_CLIENT_ID] = @externalClientId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT uc.[ID] AS [id], uc.[USER_ID] AS [user], uc.[CLIENT_ID] AS [clientId],
                   uc.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], uc.[EXTERNAL_CLIENT_ID] AS [externalClientId],
                   uc.[CREATED_DATE] AS [createdDate], uc.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
            FROM [{{schema}}].[USER_CONSENT] uc
            WHERE uc.[USER_ID] = @userId
            """;
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.[USERNAME] = @username AND u.[REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.[EMAIL] = @email AND u.[REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.[LAST_NAME] = @lastName AND u.[REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.[FIRST_NAME] = @first AND u.[LAST_NAME] = @last AND u.[REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = @clientInternalId AND u.[REALM_ID] = @realmId
            """;
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON u.[ID] = attr.[USER_ID]
            WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[VALUE] = @value
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = """
            SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName],
                   u.[CREATED_TIMESTAMP] AS [createdTimestamp], u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
                   u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email], u.[ENABLED] AS [enabled],
                   u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint], u.[REALM_ID] AS [realmId],
                   u.[FEDERATION_LINK] AS [federationLink], u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
                   u.[NOT_BEFORE] AS [notBefore]
            FROM [{{schema}}].[USER_ENTITY] u
            JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON u.[ID] = attr.[USER_ID]
            WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[LONG_VALUE_HASH] = @longValueHash
            """;
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = """
            SELECT m.[USER_ID] AS [user], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            WHERE m.[USER_ID] = @userId AND m.[GROUP_ID] = @groupId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.[USER_ID] AS [user], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            WHERE m.[USER_ID] = @userId
            """;
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = """
            SELECT COUNT_BIG(m.[USER_ID]) AS [count]
            FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
            JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID]
            WHERE u.[REALM_ID] = @realmId AND m.[GROUP_ID] IN @groupIds
            """;
        return connection.Query(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = """
            SELECT m.[USER_ID] AS [user], m.[ROLE_ID] AS [roleId]
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.[USER_ID] = @userId AND m.[ROLE_ID] = @roleId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.[USER_ID] AS [user], m.[ROLE_ID] AS [roleId]
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.[USER_ID] = @userId
            """;
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = """
            SELECT m.[ROLE_ID] AS [roleId]
            FROM [{{schema}}].[USER_ROLE_MAPPING] m
            WHERE m.[USER_ID] = @userId
            """;
        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity and an environment block (working directory, platform, shell, OS version, current date, model name). Ignored for the translation; only the model name was taken from it, for this report.",
    "Automatically attached account context holding the user's e-mail address. Ignored and not used anywhere in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge only.",
    "The namespace of every file is the Java package of the input, written literally: org.keycloak.models.jpa.entities.",
    "Entity properties keep the Java field names in their exact spelling (id, clientId, realmId, ...). Every SQL text aliases each column to that name, so Dapper matches them without any type map.",
    "A @ManyToOne association is a flat string property that keeps the Java field name and holds the value of its join column (for example user = USER_ID, group = GROUP_ID, client = CLIENT_ID, clientScope = SCOPE_ID or CLIENT_SCOPE_ID, role = ROLE_ID, parentRole = COMPOSITE, childRole = CHILD_ROLE, userConsent = USER_CONSENT_ID). It is not named userId because FederatedIdentityEntity already has userId for FEDERATED_USER_ID.",
    "Collection fields (@OneToMany, @ElementCollection) are not columns of the entity's table and are left out of the classes. No extra class was added for the element-collection tables WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING, because the input has no file for them.",
    "Property types follow the columns: a nullable column gives a nullable property even where the Java field is a primitive (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION). Not-null string properties are initialised with null! only to avoid nullable warnings.",
    "Properties hold the raw column values; the logic of the Java getters is not reproduced (UserAttributeEntity.getValue falling back to LONG_VALUE, UserConsentClientScopeEntity.getParameter turning '#N A#' into empty, UserGroupMembershipEntity.getMembershipType converting to an enum). KEYCLOAK_ROLE.REALM is not mapped in the input and is not read.",
    "Each query is one file named <queryName>.cs with a static class <queryName>Query and a static method named exactly as the query; the class cannot carry the same name as its method. Method parameters carry the source parameter names, in order of first appearance in the HQL.",
    "The paths USER_ID and GROUP_ID in the modified HQL (link.USER_ID, m.USER_ID, m.GROUP_ID) are not mapped attributes and Hibernate may not resolve them; they are read as the join columns of the associations user and group.",
    "Projection queries return List<dynamic> of Dapper rows with one column, aliased to the Java property name (id, roleId, clientScopeId). userCountInGroups returns one row with the column count, computed with COUNT_BIG so that it is a bigint like Hibernate's Long.",
    "Collection parameters (ids, parentIds, parentRoleIds, groupIds) are IEnumerable<string> and use Dapper's IN expansion. An empty list returns no rows (count 0 for userCountInGroups). Lists beyond the SQL Server limit of 2100 parameters are not handled.",
    "String parameters are sent as nvarchar, Dapper's default, which is assumed to match Hibernate with the default mssql-jdbc setting sendStringParametersAsUnicode=true; no DbString with IsAnsi is used.",
    "HQL concat('%', :search, '%') is written with the + operator, as Hibernate's SQL Server dialect is assumed to render it; a null search value therefore returns no rows. LIKE has no ESCAPE clause. Boolean literals true/false are 1/0.",
    "Implicit joins follow Hibernate: consent.user.id and c.parentRole.id / c.childRole.id compare the foreign key column without a join; m.user.realmId is an inner join to USER_ENTITY. The join queries on user attributes return one user row per matching attribute, as Hibernate does without distinct.",
    "No tie-breaker was added to any ORDER BY and no ORDER BY was added to unordered queries, so the order of ties and of unordered results is left to the server, as in the source.",
    "The explicit usings System.Collections.Generic and System.Linq repeat the caller's implicit usings on purpose; this produces only a hidden diagnostic."
  ]
}
```