FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.CLIENT_ATTRIBUTES.
// The JPA composite key (client, name) is read from the columns CLIENT_ID (join column of the
// "client" association) and NAME. Dapper materialises flat rows, so the association is exposed
// as its join column.
public class ClientAttributeEntity
{
    public string ClientId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.CLIENT.
// Only the scalar columns of the entity are exposed; the @ElementCollection collections
// (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING) and the @OneToMany collections (CLIENT_ATTRIBUTES,
// PROTOCOL_MAPPER) read no column of this table and cannot be materialised by Dapper.
public class ClientEntity
{
    public string Id { get; set; } = null!;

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

    public string RealmId { get; set; } = null!;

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

    public int NodeReRegistrationTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.CLIENT_SCOPE_ATTRIBUTES.
// The JPA composite key (clientScope, name) is read from the columns SCOPE_ID (join column of the
// "clientScope" association) and NAME.
public class ClientScopeAttributeEntity
{
    public string ScopeId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.CLIENT_SCOPE_CLIENT.
public class ClientScopeClientMappingEntity
{
    public string ClientScopeId { get; set; } = null!;

    public string ClientId { get; set; } = null!;

    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.CLIENT_SCOPE.
// The @ElementCollection CLIENT_SCOPE_ROLE_MAPPING (ROLE_ID) and the @OneToMany collections
// (PROTOCOL_MAPPER, CLIENT_SCOPE_ATTRIBUTES) read no column of this table.
public class ClientScopeEntity
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string RealmId { get; set; } = null!;

    public string? Protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.CLIENT_SCOPE_ROLE_MAPPING.
// The JPA composite key (clientScope, role) is read from the columns SCOPE_ID and ROLE_ID.
public class ClientScopeRoleMappingEntity
{
    public string ScopeId { get; set; } = null!;

    public string RoleId { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.COMPOSITE_ROLE.
// The JPA composite key (parentRole, childRole) is read from the columns COMPOSITE (parent role)
// and CHILD_ROLE (child role).
public class CompositeRoleEntity
{
    public string ParentRole { get; set; } = null!;

    public string ChildRole { get; set; } = null!;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.CREDENTIAL.
public class CredentialEntity
{
    public string Id { get; set; } = null!;

    public string? Type { get; set; }

    public string? UserLabel { get; set; }

    public long? CreatedDate { get; set; }

    // Join column of the "user" association (USER_ENTITY.ID).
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
namespace Shop;

// Maps {{schema}}.FEDERATED_IDENTITY.
// The JPA composite key (user, identityProvider) is read from USER_ID and IDENTITY_PROVIDER.
// The input has a scalar property "userId" on the column FEDERATED_USER_ID; once the "user"
// association is flattened to its join column USER_ID the name UserId would collide, so the
// federated identifier keeps the name of its column (FederatedUserId).
public class FederatedIdentityEntity
{
    // Join column of the "user" association (USER_ENTITY.ID).
    public string UserId { get; set; } = null!;

    public string? RealmId { get; set; }

    public string IdentityProvider { get; set; } = null!;

    public string FederatedUserId { get; set; } = null!;

    public string? UserName { get; set; }

    public string? Token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.GROUP_ATTRIBUTE.
public class GroupAttributeEntity
{
    public string Id { get; set; } = null!;

    // Join column of the "group" association (KEYCLOAK_GROUP.ID).
    public string GroupId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.KEYCLOAK_GROUP.
// The @OneToMany collection GROUP_ATTRIBUTE reads no column of this table.
public class GroupEntity
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? ParentId { get; set; }

    public string Realm { get; set; } = null!;

    public int Type { get; set; }

    public long? CreatedTimestamp { get; set; }

    public long? LastModifiedTimestamp { get; set; }

    public string? OrganizationId { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.GROUP_ROLE_MAPPING.
// The JPA composite key (group, roleId) is read from the columns GROUP_ID and ROLE_ID.
public class GroupRoleMappingEntity
{
    public string GroupId { get; set; } = null!;

    public string RoleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.PROTOCOL_MAPPER.
// The "client" and "clientScope" associations are exposed as their join columns CLIENT_ID and
// CLIENT_SCOPE_ID.
public class ProtocolMapperEntity
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Protocol { get; set; }

    public string? ProtocolMapper { get; set; }

    public string? ClientId { get; set; }

    public string? ClientScopeId { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.ROLE_ATTRIBUTE.
public class RoleAttributeEntity
{
    public string Id { get; set; } = null!;

    // Join column of the "role" association (KEYCLOAK_ROLE.ID).
    public string RoleId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.KEYCLOAK_ROLE.
// The @OneToMany collection ROLE_ATTRIBUTE reads no column of this table.
public class RoleEntity
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? RealmId { get; set; }

    public bool ClientRole { get; set; }

    // Column CLIENT: the client this role belongs to.
    public string? ClientId { get; set; }

    public string? ClientRealmConstraint { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.USER_ATTRIBUTE.
// The "user" association is exposed as its join column USER_ID. The hashing done by
// setValue() in the input is application logic, not a column mapping, so it is not translated.
public class UserAttributeEntity
{
    public string Id { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Value { get; set; }

    public byte[]? LongValueHash { get; set; }

    public byte[]? LongValueHashLowerCase { get; set; }

    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.USER_CONSENT_CLIENT_SCOPE.
// The JPA composite key (userConsent, scopeId, parameter) is read from USER_CONSENT_ID (join
// column of the "userConsent" association), SCOPE_ID and PARAMETER.
public class UserConsentClientScopeEntity
{
    public string UserConsentId { get; set; } = null!;

    public string ScopeId { get; set; } = null!;

    public string? Parameter { get; set; }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.USER_CONSENT.
// The @OneToMany collection USER_CONSENT_CLIENT_SCOPE reads no column of this table.
public class UserConsentEntity
{
    public string Id { get; set; } = null!;

    // Join column of the "user" association (USER_ENTITY.ID).
    public string UserId { get; set; } = null!;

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

// Maps {{schema}}.USER_ENTITY.
// The @OneToMany collections (USER_ATTRIBUTE, USER_REQUIRED_ACTION, CREDENTIAL,
// FEDERATED_IDENTITY) read no column of this table.
public class UserEntity
{
    public string Id { get; set; } = null!;

    public string? Username { get; set; }

    public string? FirstName { get; set; }

    public long? CreatedTimestamp { get; set; }

    public long? LastModifiedTimestamp { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public bool Enabled { get; set; }

    public bool EmailVerified { get; set; }

    public string EmailConstraint { get; set; } = null!;

    public string RealmId { get; set; } = null!;

    public string? FederationLink { get; set; }

    public string? ServiceAccountClientLink { get; set; }

    public int NotBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.USER_GROUP_MEMBERSHIP.
// The JPA composite key (user, groupId) is read from the columns USER_ID (join column of the
// "user" association) and GROUP_ID.
public class UserGroupMembershipEntity
{
    public string UserId { get; set; } = null!;

    public string GroupId { get; set; } = null!;

    public string? MembershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.USER_REQUIRED_ACTION.
// The JPA composite key (user, action) is read from the columns USER_ID (join column of the
// "user" association) and REQUIRED_ACTION.
public class UserRequiredActionEntity
{
    public string UserId { get; set; } = null!;

    public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

// Maps {{schema}}.USER_ROLE_MAPPING.
// The JPA composite key (user, roleId) is read from the columns USER_ID (join column of the
// "user" association) and ROLE_ID.
public class UserRoleMappingEntity
{
    public string UserId { get; set; } = null!;

    public string RoleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ClientEntityQueries
{
    // select client from ClientEntity client where client.id = :id and client.realmId = :realm
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = @"
SELECT c.ID AS Id, c.NAME AS Name, c.DESCRIPTION AS Description, c.CLIENT_ID AS ClientId,
       c.ENABLED AS Enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole, c.SECRET AS Secret,
       c.REGISTRATION_TOKEN AS RegistrationToken, c.CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType,
       c.NOT_BEFORE AS NotBefore, c.PUBLIC_CLIENT AS PublicClient, c.PROTOCOL AS Protocol,
       c.FRONTCHANNEL_LOGOUT AS FrontchannelLogout, c.FULL_SCOPE_ALLOWED AS FullScopeAllowed,
       c.REALM_ID AS RealmId, c.CREATED_TIMESTAMP AS CreatedTimestamp, c.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
       c.SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired, c.ROOT_URL AS RootUrl, c.BASE_URL AS BaseUrl,
       c.MANAGEMENT_URL AS ManagementUrl, c.BEARER_ONLY AS BearerOnly, c.CONSENT_REQUIRED AS ConsentRequired,
       c.STANDARD_FLOW_ENABLED AS StandardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled,
       c.DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled, c.SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled,
       c.NODE_REREG_TIMEOUT AS NodeReRegistrationTimeout
FROM {{schema}}.CLIENT c
WHERE c.ID = @id AND c.REALM_ID = @realm";

        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ClientEntityQueries
{
    // select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = @"
SELECT c.ID AS Id
FROM {{schema}}.CLIENT c
WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1 AND c.REALM_ID = @realm
ORDER BY c.CLIENT_ID ASC";

        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ClientEntityQueries
{
    // select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = @"
SELECT c.ID AS Id
FROM {{schema}}.CLIENT c
WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm";

        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ClientEntityQueries
{
    // select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = @"
SELECT c.ID AS Id, c.NAME AS Name, c.DESCRIPTION AS Description, c.CLIENT_ID AS ClientId,
       c.ENABLED AS Enabled, c.ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole, c.SECRET AS Secret,
       c.REGISTRATION_TOKEN AS RegistrationToken, c.CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType,
       c.NOT_BEFORE AS NotBefore, c.PUBLIC_CLIENT AS PublicClient, c.PROTOCOL AS Protocol,
       c.FRONTCHANNEL_LOGOUT AS FrontchannelLogout, c.FULL_SCOPE_ALLOWED AS FullScopeAllowed,
       c.REALM_ID AS RealmId, c.CREATED_TIMESTAMP AS CreatedTimestamp, c.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
       c.SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired, c.ROOT_URL AS RootUrl, c.BASE_URL AS BaseUrl,
       c.MANAGEMENT_URL AS ManagementUrl, c.BEARER_ONLY AS BearerOnly, c.CONSENT_REQUIRED AS ConsentRequired,
       c.STANDARD_FLOW_ENABLED AS StandardFlowEnabled, c.IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled,
       c.DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled, c.SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled,
       c.NODE_REREG_TIMEOUT AS NodeReRegistrationTimeout
FROM {{schema}}.CLIENT c
WHERE c.CLIENT_ID = @clientId AND c.REALM_ID = @realm";

        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ClientScopeClientMappingEntityQueries
{
    // select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = @"
SELECT m.SCOPE_ID AS ClientScopeId
FROM {{schema}}.CLIENT_SCOPE_CLIENT m
WHERE m.CLIENT_ID = @clientId AND m.DEFAULT_SCOPE = @defaultScope";

        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ClientScopeEntityQueries
{
    // select scope.id from ClientScopeEntity scope where scope.realmId = :realm
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = @"
SELECT s.ID AS Id
FROM {{schema}}.CLIENT_SCOPE s
WHERE s.REALM_ID = @realm";

        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ClientScopeEntityQueries
{
    // select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = @"
SELECT s.ID AS Id, s.NAME AS Name, s.DESCRIPTION AS Description, s.REALM_ID AS RealmId, s.PROTOCOL AS Protocol
FROM {{schema}}.CLIENT_SCOPE s
WHERE s.REALM_ID = @realm AND s.PROTOCOL = @protocol";

        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class CredentialEntityQueries
{
    // select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = @"
SELECT c.ID AS Id, c.TYPE AS Type, c.USER_LABEL AS UserLabel, c.CREATED_DATE AS CreatedDate, c.USER_ID AS UserId,
       c.SECRET_DATA AS SecretData, c.CREDENTIAL_DATA AS CredentialData, c.PRIORITY AS Priority,
       c.SALT AS Salt, c.VERSION AS Version
FROM {{schema}}.CREDENTIAL c
WHERE EXISTS (SELECT 1 FROM {{schema}}.USER_ENTITY u WHERE u.ID = c.USER_ID AND u.ID = @userId)
ORDER BY c.PRIORITY";

        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FederatedIdentityEntityQueries
{
    // select link from FederatedIdentityEntity link where link.USER_ID = :userId
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = @"
SELECT f.USER_ID AS UserId, f.REALM_ID AS RealmId, f.IDENTITY_PROVIDER AS IdentityProvider,
       f.FEDERATED_USER_ID AS FederatedUserId, f.FEDERATED_USERNAME AS UserName, f.TOKEN AS Token
FROM {{schema}}.FEDERATED_IDENTITY f
WHERE f.USER_ID = @userId";

        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FederatedIdentityEntityQueries
{
    // select link from FederatedIdentityEntity link where link.USER_ID = :userId and link.identityProvider = :identityProvider
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = @"
SELECT f.USER_ID AS UserId, f.REALM_ID AS RealmId, f.IDENTITY_PROVIDER AS IdentityProvider,
       f.FEDERATED_USER_ID AS FederatedUserId, f.FEDERATED_USERNAME AS UserName, f.TOKEN AS Token
FROM {{schema}}.FEDERATED_IDENTITY f
WHERE f.USER_ID = @userId AND f.IDENTITY_PROVIDER = @identityProvider";

        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FederatedIdentityEntityQueries
{
    // select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.USER_ID = u.id
    //   and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
WHERE EXISTS (SELECT 1 FROM {{schema}}.FEDERATED_IDENTITY f
              WHERE f.USER_ID = u.ID AND f.REALM_ID = @realmId
                AND f.IDENTITY_PROVIDER = @identityProvider AND f.FEDERATED_USER_ID = @userId)";

        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GroupAttributeEntityQueries
{
    // select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = @"
SELECT a.ID AS Id, a.GROUP_ID AS GroupId, a.NAME AS Name, a.VALUE AS Value
FROM {{schema}}.GROUP_ATTRIBUTE a
WHERE a.NAME = @name AND a.VALUE = @value";

        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GroupEntityQueries
{
    // select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = @"
SELECT g.ID AS Id
FROM {{schema}}.KEYCLOAK_GROUP g
WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP = @parent
ORDER BY g.NAME ASC";

        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GroupEntityQueries
{
    // select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = @"
SELECT g.ID AS Id
FROM {{schema}}.KEYCLOAK_GROUP g
WHERE g.REALM_ID = @realm AND g.TYPE = 0 AND g.PARENT_GROUP IN @parentIds";

        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GroupRoleMappingEntityQueries
{
    // select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId and m.roleId = :roleId
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = @"
SELECT m.GROUP_ID AS GroupId, m.ROLE_ID AS RoleId
FROM {{schema}}.GROUP_ROLE_MAPPING m
WHERE m.GROUP_ID = @groupId AND m.ROLE_ID = @roleId";

        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GroupRoleMappingEntityQueries
{
    // select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = @"
SELECT m.GROUP_ID AS GroupId, m.ROLE_ID AS RoleId
FROM {{schema}}.GROUP_ROLE_MAPPING m
WHERE m.GROUP_ID = @groupId";

        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GroupRoleMappingEntityQueries
{
    // select m.roleId from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = @"
SELECT m.ROLE_ID AS RoleId
FROM {{schema}}.GROUP_ROLE_MAPPING m
WHERE m.GROUP_ID = @groupId";

        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role from RoleEntity role where role.clientId = :client order by role.name
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = @"
SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT = @client
ORDER BY r.NAME";

        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role.id from RoleEntity role where role.clientId = :client
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = @"
SELECT r.ID AS Id
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT = @client";

        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role from RoleEntity role where role.name = :name and role.clientId = :client
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = @"
SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.NAME = @name AND r.CLIENT = @client";

        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role.id from RoleEntity role where role.name = :name and role.clientId = :client
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = @"
SELECT r.ID AS Id
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.NAME = @name AND r.CLIENT = @client";

        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role from RoleEntity role where role.clientId = :client
    //   and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = @"
SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT = @client
  AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
ORDER BY r.NAME";

        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = @"
SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
ORDER BY r.NAME";

        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = @"
SELECT r.ID AS Id
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm";

        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = @"
SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm";

        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = @"
SELECT r.ID AS Id
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT_ROLE = 0 AND r.NAME = @name AND r.REALM_ID = @realm";

        return connection.Query<dynamic>(sql, new { name, realm }).ToList();
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role from RoleEntity role where role.clientRole = false and role.realmId = :realm
    //   and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = @"
SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.CLIENT_ROLE = 0 AND r.REALM_ID = @realm
  AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
ORDER BY r.NAME";

        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = @"
SELECT r.ID AS Id
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.REALM_ID = @realm AND r.ID IN @ids
ORDER BY r.NAME ASC";

        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select role.id from RoleEntity role where role.realmId = :realm
    //   and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = @"
SELECT r.ID AS Id
FROM {{schema}}.KEYCLOAK_ROLE r
WHERE r.REALM_ID = @realm
  AND LOWER(r.NAME) LIKE LOWER(CONCAT('%', @search, '%'))
  AND r.ID IN @ids
ORDER BY r.NAME ASC";

        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = @"
SELECT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
WHERE c.COMPOSITE = @parentRoleId";

        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class RoleEntityQueries
{
    // select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = @"
SELECT DISTINCT r.ID AS Id, r.NAME AS Name, r.DESCRIPTION AS Description, r.REALM_ID AS RealmId,
       r.CLIENT_ROLE AS ClientRole, r.CLIENT AS ClientId, r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
FROM {{schema}}.KEYCLOAK_ROLE r
INNER JOIN {{schema}}.COMPOSITE_ROLE c ON r.ID = c.CHILD_ROLE
WHERE c.COMPOSITE IN @parentRoleIds";

        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserEntityQueries
{
    // select u from UserEntity u where u.username = :username and u.realmId = :realmId
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
WHERE u.USERNAME = @username AND u.REALM_ID = @realmId";

        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserEntityQueries
{
    // select u from UserEntity u where u.email = :email and u.realmId = :realmId
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
WHERE u.EMAIL = @email AND u.REALM_ID = @realmId";

        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserEntityQueries
{
    // select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
WHERE u.LAST_NAME = @lastName AND u.REALM_ID = @realmId";

        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserEntityQueries
{
    // select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
WHERE u.FIRST_NAME = @first AND u.LAST_NAME = @last AND u.REALM_ID = @realmId";

        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserEntityQueries
{
    // select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId AND u.REALM_ID = @realmId";

        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserEntityQueries
{
    // select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
INNER JOIN {{schema}}.USER_ATTRIBUTE a ON a.USER_ID = u.ID
WHERE u.REALM_ID = @realmId AND a.NAME = @name AND a.VALUE = @value";

        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserEntityQueries
{
    // select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = @"
SELECT u.ID AS Id, u.USERNAME AS Username, u.FIRST_NAME AS FirstName, u.CREATED_TIMESTAMP AS CreatedTimestamp,
       u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp, u.LAST_NAME AS LastName, u.EMAIL AS Email,
       u.ENABLED AS Enabled, u.EMAIL_VERIFIED AS EmailVerified, u.EMAIL_CONSTRAINT AS EmailConstraint,
       u.REALM_ID AS RealmId, u.FEDERATION_LINK AS FederationLink,
       u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink, u.NOT_BEFORE AS NotBefore
FROM {{schema}}.USER_ENTITY u
INNER JOIN {{schema}}.USER_ATTRIBUTE a ON a.USER_ID = u.ID
WHERE u.REALM_ID = @realmId AND a.NAME = @name AND a.LONG_VALUE_HASH = @longValueHash";

        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserConsentEntityQueries
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = @"
SELECT uc.ID AS Id, uc.USER_ID AS UserId, uc.CLIENT_ID AS ClientId, uc.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
       uc.EXTERNAL_CLIENT_ID AS ExternalClientId, uc.CREATED_DATE AS CreatedDate, uc.LAST_UPDATED_DATE AS LastUpdatedDate
FROM {{schema}}.USER_CONSENT uc
WHERE uc.USER_ID = @userId AND uc.CLIENT_ID = @clientId";

        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserConsentEntityQueries
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId
    //   and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = @"
SELECT uc.ID AS Id, uc.USER_ID AS UserId, uc.CLIENT_ID AS ClientId, uc.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
       uc.EXTERNAL_CLIENT_ID AS ExternalClientId, uc.CREATED_DATE AS CreatedDate, uc.LAST_UPDATED_DATE AS LastUpdatedDate
FROM {{schema}}.USER_CONSENT uc
WHERE uc.USER_ID = @userId AND uc.CLIENT_STORAGE_PROVIDER = @clientStorageProvider AND uc.EXTERNAL_CLIENT_ID = @externalClientId";

        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserConsentEntityQueries
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = @"
SELECT uc.ID AS Id, uc.USER_ID AS UserId, uc.CLIENT_ID AS ClientId, uc.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
       uc.EXTERNAL_CLIENT_ID AS ExternalClientId, uc.CREATED_DATE AS CreatedDate, uc.LAST_UPDATED_DATE AS LastUpdatedDate
FROM {{schema}}.USER_CONSENT uc
WHERE uc.USER_ID = @userId";

        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserGroupMembershipEntityQueries
{
    // select m from UserGroupMembershipEntity m where m.USER_ID = :userId and m.groupId = :groupId
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = @"
SELECT m.USER_ID AS UserId, m.GROUP_ID AS GroupId, m.MEMBERSHIP_TYPE AS MembershipType
FROM {{schema}}.USER_GROUP_MEMBERSHIP m
WHERE m.USER_ID = @userId AND m.GROUP_ID = @groupId";

        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserGroupMembershipEntityQueries
{
    // select m from UserGroupMembershipEntity m where m.USER_ID = :userId
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = @"
SELECT m.USER_ID AS UserId, m.GROUP_ID AS GroupId, m.MEMBERSHIP_TYPE AS MembershipType
FROM {{schema}}.USER_GROUP_MEMBERSHIP m
WHERE m.USER_ID = @userId";

        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserGroupMembershipEntityQueries
{
    // select count(m.USER_ID) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = @"
SELECT COUNT(m.USER_ID) AS Total
FROM {{schema}}.USER_GROUP_MEMBERSHIP m
INNER JOIN {{schema}}.USER_ENTITY u ON u.ID = m.USER_ID
WHERE u.REALM_ID = @realmId AND m.GROUP_ID IN @groupIds";

        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserRoleMappingEntityQueries
{
    // select m from UserRoleMappingEntity m where m.USER_ID = :userId and m.roleId = :roleId
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = @"
SELECT m.USER_ID AS UserId, m.ROLE_ID AS RoleId
FROM {{schema}}.USER_ROLE_MAPPING m
WHERE m.USER_ID = @userId AND m.ROLE_ID = @roleId";

        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserRoleMappingEntityQueries
{
    // select m from UserRoleMappingEntity m where m.USER_ID = :userId
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = @"
SELECT m.USER_ID AS UserId, m.ROLE_ID AS RoleId
FROM {{schema}}.USER_ROLE_MAPPING m
WHERE m.USER_ID = @userId";

        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class UserRoleMappingEntityQueries
{
    // select m.roleId from UserRoleMappingEntity m where m.USER_ID = :userId
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = @"
SELECT m.ROLE_ID AS RoleId
FROM {{schema}}.USER_ROLE_MAPPING m
WHERE m.USER_ID = @userId";

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (Sonnet 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: every file uses the file-scoped namespace `Shop;`, the namespace shown in the required answer form, although the input package is `org.keycloak.models.jpa.entities`; all files land in one assembly, so one shared namespace was chosen.",
    "Entity classes expose only the scalar columns of their table. @ManyToOne associations are flattened to their @JoinColumn column as a string property named after that column (ClientId, ClientScopeId, ScopeId, RoleId, GroupId, UserId, ParentRole, ChildRole, UserConsentId), because Dapper materialises flat rows and cannot fill an associated entity. The Java property names of the scalar columns are kept (ParentId, Realm, ClientId, ProtocolMapper, Action, FederatedUserId, ...).",
    "@ElementCollection collections (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING) and @OneToMany collections (CLIENT_ATTRIBUTES, PROTOCOL_MAPPER, CLIENT_SCOPE_ATTRIBUTES, ROLE_ATTRIBUTE, USER_ATTRIBUTE, USER_REQUIRED_ACTION, CREDENTIAL, FEDERATED_IDENTITY, GROUP_ATTRIBUTE, USER_CONSENT_CLIENT_SCOPE) are not translated: they read no column of their owning table and Dapper cannot populate nested collections. The tables that have their own input entity class keep their own entity file; WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING have no input entity class and therefore no entity file.",
    "Type mapping: String -> string (nullable `string?` unless the column is an identifier/primary key or REALM_ID, following the NOT NULL constraints of the Keycloak schema), Long -> long?, int -> int, boolean -> bool, byte[] -> byte[]?. The annotations only document the mapping; Dapper assigns values reflectively, so NULLs are assigned to `string?`/`long?`/`byte[]?` properties.",
    "Name collision in FederatedIdentityEntity: flattening the `user` association to its join column USER_ID would give the name UserId, which the existing scalar property `userId` (column FEDERATED_USER_ID) already uses. The join column keeps the name UserId and the federated identifier is renamed FederatedUserId, after its column; this is the only property name that deviates from the input.",
    "Each @NamedQuery becomes one query file with a public static method named exactly like the query (getClientById, getAlwaysDisplayInConsoleClients, ...) in a static class named <Entity>Queries; parameters keep the input names (id, realm, clientId, defaultScope, parentIds, parentRoleIds, ids, search, longValueHash, first, last, clientInternalId, ...) and are passed as an anonymous object to connection.Query<TRow>.",
    "Queries selecting whole entities alias every selected column to the C# property name (e.g. `c.NODE_REREG_TIMEOUT AS NodeReRegistrationTimeout`) because DefaultTypeMap.MatchNamesWithUnderscores is false, so underscore names such as CREATED_TIMESTAMP would not bind to CreatedTimestamp.",
    "Queries selecting a scalar (ids, a scope id, a count) return List<dynamic> as the required shape prescribes for projections.",
    "HQL `IN :collection` is translated to T-SQL `IN @param` with an IEnumerable<string> parameter, relying on Dapper's built-in list-parameter expansion; byte[] parameters (longValueHash) are passed as a single varbinary value.",
    "HQL boolean comparisons are translated to bit literals: alwaysDisplayInConsole = true -> = 1, clientRole = false -> = 0; DEFAULT_SCOPE = @defaultScope takes a bool parameter.",
    "HQL path expressions written as column names (link.USER_ID, m.GROUP_ID, m.USER_ID) are read as the association's column, and the implicit joins they imply (`m.user.realmId`, `cred.user = u`) are made explicit with INNER JOIN or EXISTS against {{schema}}.USER_ENTITY. `select distinct r` in getChildRolesFromParentIds is kept as SELECT DISTINCT.",
    "`{{schema}}` is written literally in front of every table name in every SQL text; the SQL text is T-SQL for SQL Server 2022 and nothing is created, altered or dropped.",
    "Behavioural Java code that is not column mapping is not translated: the @IdClass key classes, equals/hashCode, @PrePersist/@PreUpdate timestamp callbacks, the hashing in UserAttributeEntity.setValue, the '#N A#' handling in UserConsentClientScopeEntity.getParameter/setParameter, the constants (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM) and the @Version increment of CREDENTIAL.VERSION (mapped as a plain int property).",
    "No Dapper configuration, type handler, type map or connection handling is added; the methods take the open IDbConnection given by the caller and use the default SqlMapper settings."
  ]
}
```