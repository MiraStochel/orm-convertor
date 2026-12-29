FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.CLIENT_ATTRIBUTES, key (CLIENT_ID, NAME).</summary>
public class ClientAttributeEntity
{
    /// <summary>CLIENT_ID, the key of the association "client".</summary>
    public string ClientId { get; set; } = null!;

    /// <summary>NAME</summary>
    public string Name { get; set; } = null!;

    /// <summary>VALUE</summary>
    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.CLIENT, key ID.</summary>
public class ClientEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>DESCRIPTION</summary>
    public string? Description { get; set; }

    /// <summary>CLIENT_ID</summary>
    public string? ClientId { get; set; }

    /// <summary>ENABLED</summary>
    public bool Enabled { get; set; }

    /// <summary>ALWAYS_DISPLAY_IN_CONSOLE</summary>
    public bool AlwaysDisplayInConsole { get; set; }

    /// <summary>SECRET</summary>
    public string? Secret { get; set; }

    /// <summary>REGISTRATION_TOKEN</summary>
    public string? RegistrationToken { get; set; }

    /// <summary>CLIENT_AUTHENTICATOR_TYPE</summary>
    public string? ClientAuthenticatorType { get; set; }

    /// <summary>NOT_BEFORE</summary>
    public int NotBefore { get; set; }

    /// <summary>PUBLIC_CLIENT</summary>
    public bool PublicClient { get; set; }

    /// <summary>PROTOCOL</summary>
    public string? Protocol { get; set; }

    /// <summary>FRONTCHANNEL_LOGOUT</summary>
    public bool FrontchannelLogout { get; set; }

    /// <summary>FULL_SCOPE_ALLOWED</summary>
    public bool FullScopeAllowed { get; set; }

    /// <summary>REALM_ID</summary>
    public string? RealmId { get; set; }

    /// <summary>CREATED_TIMESTAMP</summary>
    public long? CreatedTimestamp { get; set; }

    /// <summary>LAST_MODIFIED_TIMESTAMP</summary>
    public long? LastModifiedTimestamp { get; set; }

    /// <summary>SURROGATE_AUTH_REQUIRED</summary>
    public bool SurrogateAuthRequired { get; set; }

    /// <summary>ROOT_URL</summary>
    public string? RootUrl { get; set; }

    /// <summary>BASE_URL</summary>
    public string? BaseUrl { get; set; }

    /// <summary>MANAGEMENT_URL</summary>
    public string? ManagementUrl { get; set; }

    /// <summary>BEARER_ONLY</summary>
    public bool BearerOnly { get; set; }

    /// <summary>CONSENT_REQUIRED</summary>
    public bool ConsentRequired { get; set; }

    /// <summary>STANDARD_FLOW_ENABLED</summary>
    public bool StandardFlowEnabled { get; set; }

    /// <summary>IMPLICIT_FLOW_ENABLED</summary>
    public bool ImplicitFlowEnabled { get; set; }

    /// <summary>DIRECT_ACCESS_GRANTS_ENABLED</summary>
    public bool DirectAccessGrantsEnabled { get; set; }

    /// <summary>SERVICE_ACCOUNTS_ENABLED</summary>
    public bool ServiceAccountsEnabled { get; set; }

    /// <summary>NODE_REREG_TIMEOUT</summary>
    public int NodeReRegistrationTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.CLIENT_SCOPE_ATTRIBUTES, key (SCOPE_ID, NAME).</summary>
public class ClientScopeAttributeEntity
{
    /// <summary>SCOPE_ID, the key of the association "clientScope".</summary>
    public string ClientScopeId { get; set; } = null!;

    /// <summary>NAME</summary>
    public string Name { get; set; } = null!;

    /// <summary>VALUE</summary>
    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.CLIENT_SCOPE_CLIENT, key (SCOPE_ID, CLIENT_ID).</summary>
public class ClientScopeClientMappingEntity
{
    /// <summary>SCOPE_ID</summary>
    public string ClientScopeId { get; set; } = null!;

    /// <summary>CLIENT_ID</summary>
    public string ClientId { get; set; } = null!;

    /// <summary>DEFAULT_SCOPE</summary>
    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.CLIENT_SCOPE, key ID.</summary>
public class ClientScopeEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>DESCRIPTION</summary>
    public string? Description { get; set; }

    /// <summary>REALM_ID</summary>
    public string? RealmId { get; set; }

    /// <summary>PROTOCOL</summary>
    public string? Protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.CLIENT_SCOPE_ROLE_MAPPING, key (SCOPE_ID, ROLE_ID).</summary>
public class ClientScopeRoleMappingEntity
{
    /// <summary>SCOPE_ID, the key of the association "clientScope".</summary>
    public string ClientScopeId { get; set; } = null!;

    /// <summary>ROLE_ID, the key of the association "role".</summary>
    public string RoleId { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.COMPOSITE_ROLE, key (COMPOSITE, CHILD_ROLE).</summary>
public class CompositeRoleEntity
{
    /// <summary>COMPOSITE, the key of the association "parentRole".</summary>
    public string ParentRoleId { get; set; } = null!;

    /// <summary>CHILD_ROLE, the key of the association "childRole".</summary>
    public string ChildRoleId { get; set; } = null!;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.CREDENTIAL, key ID.</summary>
public class CredentialEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>TYPE</summary>
    public string? Type { get; set; }

    /// <summary>USER_LABEL</summary>
    public string? UserLabel { get; set; }

    /// <summary>CREATED_DATE</summary>
    public long? CreatedDate { get; set; }

    /// <summary>USER_ID, the key of the association "user".</summary>
    public string? UserId { get; set; }

    /// <summary>SECRET_DATA</summary>
    public string? SecretData { get; set; }

    /// <summary>CREDENTIAL_DATA</summary>
    public string? CredentialData { get; set; }

    /// <summary>PRIORITY</summary>
    public int Priority { get; set; }

    /// <summary>SALT, needed just for backwards compatibility when migrating old credentials.</summary>
    public byte[]? Salt { get; set; }

    /// <summary>VERSION, the optimistic locking version of the source.</summary>
    public int Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.FEDERATED_IDENTITY, key (USER_ID, IDENTITY_PROVIDER).</summary>
public class FederatedIdentityEntity
{
    /// <summary>
    /// USER_ID, the key of the association "user". Not named UserId, because the source
    /// uses that name for the column FEDERATED_USER_ID.
    /// </summary>
    public string UserEntityId { get; set; } = null!;

    /// <summary>REALM_ID</summary>
    public string? RealmId { get; set; }

    /// <summary>IDENTITY_PROVIDER</summary>
    public string IdentityProvider { get; set; } = null!;

    /// <summary>FEDERATED_USER_ID</summary>
    public string? UserId { get; set; }

    /// <summary>FEDERATED_USERNAME</summary>
    public string? UserName { get; set; }

    /// <summary>TOKEN</summary>
    public string? Token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.GROUP_ATTRIBUTE, key ID.</summary>
public class GroupAttributeEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>GROUP_ID, the key of the association "group".</summary>
    public string? GroupId { get; set; }

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>VALUE</summary>
    public string? Value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.KEYCLOAK_GROUP, key ID.</summary>
public class GroupEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>DESCRIPTION</summary>
    public string? Description { get; set; }

    /// <summary>PARENT_GROUP; a single space marks a top level group.</summary>
    public string? ParentId { get; set; }

    /// <summary>REALM_ID</summary>
    public string? Realm { get; set; }

    /// <summary>TYPE</summary>
    public int Type { get; set; }

    /// <summary>CREATED_TIMESTAMP</summary>
    public long? CreatedTimestamp { get; set; }

    /// <summary>LAST_MODIFIED_TIMESTAMP</summary>
    public long? LastModifiedTimestamp { get; set; }

    /// <summary>ORG_ID, the organization that owns this group.</summary>
    public string? OrganizationId { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.GROUP_ROLE_MAPPING, key (GROUP_ID, ROLE_ID).</summary>
public class GroupRoleMappingEntity
{
    /// <summary>GROUP_ID, the key of the association "group".</summary>
    public string GroupId { get; set; } = null!;

    /// <summary>ROLE_ID</summary>
    public string RoleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.PROTOCOL_MAPPER, key ID.</summary>
public class ProtocolMapperEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>PROTOCOL</summary>
    public string? Protocol { get; set; }

    /// <summary>PROTOCOL_MAPPER_NAME</summary>
    public string? ProtocolMapper { get; set; }

    /// <summary>CLIENT_ID, the key of the association "client".</summary>
    public string? ClientId { get; set; }

    /// <summary>CLIENT_SCOPE_ID, the key of the association "clientScope".</summary>
    public string? ClientScopeId { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.ROLE_ATTRIBUTE, key ID.</summary>
public class RoleAttributeEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>ROLE_ID, the key of the association "role".</summary>
    public string? RoleId { get; set; }

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>VALUE</summary>
    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.KEYCLOAK_ROLE, key ID.</summary>
public class RoleEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>DESCRIPTION</summary>
    public string? Description { get; set; }

    /// <summary>REALM_ID</summary>
    public string? RealmId { get; set; }

    /// <summary>CLIENT_ROLE</summary>
    public bool ClientRole { get; set; }

    /// <summary>CLIENT</summary>
    public string? ClientId { get; set; }

    /// <summary>CLIENT_REALM_CONSTRAINT</summary>
    public string? ClientRealmConstraint { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.USER_ATTRIBUTE, key ID.</summary>
public class UserAttributeEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>USER_ID, the key of the association "user".</summary>
    public string? UserId { get; set; }

    /// <summary>NAME</summary>
    public string? Name { get; set; }

    /// <summary>VALUE, the raw column; values longer than 255 characters are in LongValue.</summary>
    public string? Value { get; set; }

    /// <summary>LONG_VALUE_HASH</summary>
    public byte[]? LongValueHash { get; set; }

    /// <summary>LONG_VALUE_HASH_LOWER_CASE</summary>
    public byte[]? LongValueHashLowerCase { get; set; }

    /// <summary>LONG_VALUE</summary>
    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.USER_CONSENT_CLIENT_SCOPE, key (USER_CONSENT_ID, SCOPE_ID, PARAMETER).</summary>
public class UserConsentClientScopeEntity
{
    /// <summary>USER_CONSENT_ID, the key of the association "userConsent".</summary>
    public string UserConsentId { get; set; } = null!;

    /// <summary>SCOPE_ID</summary>
    public string ScopeId { get; set; } = null!;

    /// <summary>PARAMETER, the raw column; "#N A#" stands for "no parameter".</summary>
    public string Parameter { get; set; } = null!;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.USER_CONSENT, key ID.</summary>
public class UserConsentEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>USER_ID, the key of the association "user".</summary>
    public string? UserId { get; set; }

    /// <summary>CLIENT_ID</summary>
    public string? ClientId { get; set; }

    /// <summary>CLIENT_STORAGE_PROVIDER</summary>
    public string? ClientStorageProvider { get; set; }

    /// <summary>EXTERNAL_CLIENT_ID</summary>
    public string? ExternalClientId { get; set; }

    /// <summary>CREATED_DATE</summary>
    public long? CreatedDate { get; set; }

    /// <summary>LAST_UPDATED_DATE</summary>
    public long? LastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.USER_ENTITY, key ID.</summary>
public class UserEntity
{
    /// <summary>ID</summary>
    public string Id { get; set; } = null!;

    /// <summary>USERNAME</summary>
    public string? Username { get; set; }

    /// <summary>FIRST_NAME</summary>
    public string? FirstName { get; set; }

    /// <summary>CREATED_TIMESTAMP</summary>
    public long? CreatedTimestamp { get; set; }

    /// <summary>LAST_MODIFIED_TIMESTAMP</summary>
    public long? LastModifiedTimestamp { get; set; }

    /// <summary>LAST_NAME</summary>
    public string? LastName { get; set; }

    /// <summary>EMAIL</summary>
    public string? Email { get; set; }

    /// <summary>ENABLED</summary>
    public bool Enabled { get; set; }

    /// <summary>EMAIL_VERIFIED</summary>
    public bool EmailVerified { get; set; }

    /// <summary>EMAIL_CONSTRAINT</summary>
    public string? EmailConstraint { get; set; }

    /// <summary>REALM_ID</summary>
    public string? RealmId { get; set; }

    /// <summary>FEDERATION_LINK</summary>
    public string? FederationLink { get; set; }

    /// <summary>SERVICE_ACCOUNT_CLIENT_LINK</summary>
    public string? ServiceAccountClientLink { get; set; }

    /// <summary>NOT_BEFORE</summary>
    public int NotBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.USER_GROUP_MEMBERSHIP, key (USER_ID, GROUP_ID).</summary>
public class UserGroupMembershipEntity
{
    /// <summary>USER_ID, the key of the association "user".</summary>
    public string UserId { get; set; } = null!;

    /// <summary>GROUP_ID</summary>
    public string GroupId { get; set; } = null!;

    /// <summary>MEMBERSHIP_TYPE, the name of the membership type as stored.</summary>
    public string? MembershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.USER_REQUIRED_ACTION, key (USER_ID, REQUIRED_ACTION).</summary>
public class UserRequiredActionEntity
{
    /// <summary>USER_ID, the key of the association "user".</summary>
    public string UserId { get; set; } = null!;

    /// <summary>REQUIRED_ACTION</summary>
    public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

/// <summary>Row of {{schema}}.USER_ROLE_MAPPING, key (USER_ID, ROLE_ID).</summary>
public class UserRoleMappingEntity
{
    /// <summary>USER_ID, the key of the association "user".</summary>
    public string UserId { get; set; } = null!;

    /// <summary>ROLE_ID</summary>
    public string RoleId { get; set; } = null!;
}
```

FILE: GetClientById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    private const string Sql = """
        SELECT c.ID AS Id,
               c.NAME AS Name,
               c.DESCRIPTION AS Description,
               c.CLIENT_ID AS ClientId,
               c.ENABLED AS Enabled,
               c.ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole,
               c.SECRET AS Secret,
               c.REGISTRATION_TOKEN AS RegistrationToken,
               c.CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType,
               c.NOT_BEFORE AS NotBefore,
               c.PUBLIC_CLIENT AS PublicClient,
               c.PROTOCOL AS Protocol,
               c.FRONTCHANNEL_LOGOUT AS FrontchannelLogout,
               c.FULL_SCOPE_ALLOWED AS FullScopeAllowed,
               c.REALM_ID AS RealmId,
               c.CREATED_TIMESTAMP AS CreatedTimestamp,
               c.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               c.SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired,
               c.ROOT_URL AS RootUrl,
               c.BASE_URL AS BaseUrl,
               c.MANAGEMENT_URL AS ManagementUrl,
               c.BEARER_ONLY AS BearerOnly,
               c.CONSENT_REQUIRED AS ConsentRequired,
               c.STANDARD_FLOW_ENABLED AS StandardFlowEnabled,
               c.IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled,
               c.DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled,
               c.SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled,
               c.NODE_REREG_TIMEOUT AS NodeReRegistrationTimeout
        FROM {{schema}}.CLIENT AS c
        WHERE c.ID = @id
          AND c.REALM_ID = @realm
        """;

    public static List<ClientEntity> GetClientById(IDbConnection connection, string id, string realm)
    {
        return connection.Query<ClientEntity>(Sql, new { id, realm }).ToList();
    }
}
```

FILE: GetAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    private const string Sql = """
        SELECT c.ID AS Id
        FROM {{schema}}.CLIENT AS c
        WHERE c.ALWAYS_DISPLAY_IN_CONSOLE = 1
          AND c.REALM_ID = @realm
        ORDER BY c.CLIENT_ID
        """;

    public static List<dynamic> GetAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        return connection.Query<dynamic>(Sql, new { realm }).ToList();
    }
}
```

FILE: FindClientIdByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    private const string Sql = """
        SELECT c.ID AS Id
        FROM {{schema}}.CLIENT AS c
        WHERE c.CLIENT_ID = @clientId
          AND c.REALM_ID = @realm
        """;

    public static List<dynamic> FindClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        return connection.Query<dynamic>(Sql, new { clientId, realm }).ToList();
    }
}
```

FILE: FindClientByClientId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    private const string Sql = """
        SELECT c.ID AS Id,
               c.NAME AS Name,
               c.DESCRIPTION AS Description,
               c.CLIENT_ID AS ClientId,
               c.ENABLED AS Enabled,
               c.ALWAYS_DISPLAY_IN_CONSOLE AS AlwaysDisplayInConsole,
               c.SECRET AS Secret,
               c.REGISTRATION_TOKEN AS RegistrationToken,
               c.CLIENT_AUTHENTICATOR_TYPE AS ClientAuthenticatorType,
               c.NOT_BEFORE AS NotBefore,
               c.PUBLIC_CLIENT AS PublicClient,
               c.PROTOCOL AS Protocol,
               c.FRONTCHANNEL_LOGOUT AS FrontchannelLogout,
               c.FULL_SCOPE_ALLOWED AS FullScopeAllowed,
               c.REALM_ID AS RealmId,
               c.CREATED_TIMESTAMP AS CreatedTimestamp,
               c.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               c.SURROGATE_AUTH_REQUIRED AS SurrogateAuthRequired,
               c.ROOT_URL AS RootUrl,
               c.BASE_URL AS BaseUrl,
               c.MANAGEMENT_URL AS ManagementUrl,
               c.BEARER_ONLY AS BearerOnly,
               c.CONSENT_REQUIRED AS ConsentRequired,
               c.STANDARD_FLOW_ENABLED AS StandardFlowEnabled,
               c.IMPLICIT_FLOW_ENABLED AS ImplicitFlowEnabled,
               c.DIRECT_ACCESS_GRANTS_ENABLED AS DirectAccessGrantsEnabled,
               c.SERVICE_ACCOUNTS_ENABLED AS ServiceAccountsEnabled,
               c.NODE_REREG_TIMEOUT AS NodeReRegistrationTimeout
        FROM {{schema}}.CLIENT AS c
        WHERE c.CLIENT_ID = @clientId
          AND c.REALM_ID = @realm
        """;

    public static List<ClientEntity> FindClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        return connection.Query<ClientEntity>(Sql, new { clientId, realm }).ToList();
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    private const string Sql = """
        SELECT m.SCOPE_ID AS ClientScopeId
        FROM {{schema}}.CLIENT_SCOPE_CLIENT AS m
        WHERE m.CLIENT_ID = @clientId
          AND m.DEFAULT_SCOPE = @defaultScope
        """;

    public static List<dynamic> ClientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        return connection.Query<dynamic>(Sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: GetClientScopeIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    private const string Sql = """
        SELECT s.ID AS Id
        FROM {{schema}}.CLIENT_SCOPE AS s
        WHERE s.REALM_ID = @realm
        """;

    public static List<dynamic> GetClientScopeIds(IDbConnection connection, string realm)
    {
        return connection.Query<dynamic>(Sql, new { realm }).ToList();
    }
}
```

FILE: GetClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    private const string Sql = """
        SELECT s.ID AS Id,
               s.NAME AS Name,
               s.DESCRIPTION AS Description,
               s.REALM_ID AS RealmId,
               s.PROTOCOL AS Protocol
        FROM {{schema}}.CLIENT_SCOPE AS s
        WHERE s.REALM_ID = @realm
          AND s.PROTOCOL = @protocol
        """;

    public static List<ClientScopeEntity> GetClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        return connection.Query<ClientScopeEntity>(Sql, new { realm, protocol }).ToList();
    }
}
```

FILE: CredentialByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    private const string Sql = """
        SELECT cred.ID AS Id,
               cred.TYPE AS Type,
               cred.USER_LABEL AS UserLabel,
               cred.CREATED_DATE AS CreatedDate,
               cred.USER_ID AS UserId,
               cred.SECRET_DATA AS SecretData,
               cred.CREDENTIAL_DATA AS CredentialData,
               cred.PRIORITY AS Priority,
               cred.SALT AS Salt,
               cred.VERSION AS Version
        FROM {{schema}}.CREDENTIAL AS cred
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.USER_ENTITY AS u
            WHERE cred.USER_ID = u.ID
              AND u.ID = @userId
        )
        ORDER BY cred.PRIORITY
        """;

    public static List<CredentialEntity> CredentialByUser(IDbConnection connection, string userId)
    {
        return connection.Query<CredentialEntity>(Sql, new { userId }).ToList();
    }
}
```

FILE: FindFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    private const string Sql = """
        SELECT l.USER_ID AS UserEntityId,
               l.REALM_ID AS RealmId,
               l.IDENTITY_PROVIDER AS IdentityProvider,
               l.FEDERATED_USER_ID AS UserId,
               l.FEDERATED_USERNAME AS UserName,
               l.TOKEN AS Token
        FROM {{schema}}.FEDERATED_IDENTITY AS l
        WHERE l.USER_ID = @userId
        """;

    public static List<FederatedIdentityEntity> FindFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        return connection.Query<FederatedIdentityEntity>(Sql, new { userId }).ToList();
    }
}
```

FILE: FindFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    private const string Sql = """
        SELECT l.USER_ID AS UserEntityId,
               l.REALM_ID AS RealmId,
               l.IDENTITY_PROVIDER AS IdentityProvider,
               l.FEDERATED_USER_ID AS UserId,
               l.FEDERATED_USERNAME AS UserName,
               l.TOKEN AS Token
        FROM {{schema}}.FEDERATED_IDENTITY AS l
        WHERE l.USER_ID = @userId
          AND l.IDENTITY_PROVIDER = @identityProvider
        """;

    public static List<FederatedIdentityEntity> FindFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        return connection.Query<FederatedIdentityEntity>(Sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: FindUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.FEDERATED_IDENTITY AS l
            WHERE l.USER_ID = u.ID
              AND l.REALM_ID = @realmId
              AND l.IDENTITY_PROVIDER = @identityProvider
              AND l.FEDERATED_USER_ID = @userId
        )
        """;

    public static List<UserEntity> FindUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        return connection.Query<UserEntity>(Sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: GetGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    private const string Sql = """
        SELECT attr.ID AS Id,
               attr.GROUP_ID AS GroupId,
               attr.NAME AS Name,
               attr.VALUE AS Value
        FROM {{schema}}.GROUP_ATTRIBUTE AS attr
        WHERE attr.NAME = @name
          AND attr.VALUE = @value
        """;

    public static List<GroupAttributeEntity> GetGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        return connection.Query<GroupAttributeEntity>(Sql, new { name, value }).ToList();
    }
}
```

FILE: GetGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    private const string Sql = """
        SELECT g.ID AS Id
        FROM {{schema}}.KEYCLOAK_GROUP AS g
        WHERE g.REALM_ID = @realm
          AND g.TYPE = 0
          AND g.PARENT_GROUP = @parent
        ORDER BY g.NAME ASC
        """;

    public static List<dynamic> GetGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        return connection.Query<dynamic>(Sql, new { realm, parent }).ToList();
    }
}
```

FILE: GetChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    private const string Sql = """
        SELECT g.ID AS Id
        FROM {{schema}}.KEYCLOAK_GROUP AS g
        WHERE g.REALM_ID = @realm
          AND g.TYPE = 0
          AND g.PARENT_GROUP IN @parentIds
        """;

    public static List<dynamic> GetChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        return connection.Query<dynamic>(Sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: GroupHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    private const string Sql = """
        SELECT m.GROUP_ID AS GroupId,
               m.ROLE_ID AS RoleId
        FROM {{schema}}.GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = @groupId
          AND m.ROLE_ID = @roleId
        """;

    public static List<GroupRoleMappingEntity> GroupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        return connection.Query<GroupRoleMappingEntity>(Sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: GroupRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    private const string Sql = """
        SELECT m.GROUP_ID AS GroupId,
               m.ROLE_ID AS RoleId
        FROM {{schema}}.GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = @groupId
        """;

    public static List<GroupRoleMappingEntity> GroupRoleMappings(IDbConnection connection, string groupId)
    {
        return connection.Query<GroupRoleMappingEntity>(Sql, new { groupId }).ToList();
    }
}
```

FILE: GroupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    private const string Sql = """
        SELECT m.ROLE_ID AS RoleId
        FROM {{schema}}.GROUP_ROLE_MAPPING AS m
        WHERE m.GROUP_ID = @groupId
        """;

    public static List<dynamic> GroupRoleMappingIds(IDbConnection connection, string groupId)
    {
        return connection.Query<dynamic>(Sql, new { groupId }).ToList();
    }
}
```

FILE: GetClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    private const string Sql = """
        SELECT r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT = @client
        ORDER BY r.NAME
        """;

    public static List<RoleEntity> GetClientRoles(IDbConnection connection, string client)
    {
        return connection.Query<RoleEntity>(Sql, new { client }).ToList();
    }
}
```

FILE: GetClientRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    private const string Sql = """
        SELECT r.ID AS Id
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT = @client
        """;

    public static List<dynamic> GetClientRoleIds(IDbConnection connection, string client)
    {
        return connection.Query<dynamic>(Sql, new { client }).ToList();
    }
}
```

FILE: GetClientRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    private const string Sql = """
        SELECT r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.NAME = @name
          AND r.CLIENT = @client
        """;

    public static List<RoleEntity> GetClientRoleByName(IDbConnection connection, string name, string client)
    {
        return connection.Query<RoleEntity>(Sql, new { name, client }).ToList();
    }
}
```

FILE: GetClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    private const string Sql = """
        SELECT r.ID AS Id
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.NAME = @name
          AND r.CLIENT = @client
        """;

    public static List<dynamic> GetClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        return connection.Query<dynamic>(Sql, new { name, client }).ToList();
    }
}
```

FILE: SearchForClientRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    private const string Sql = """
        SELECT r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT = @client
          AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
        ORDER BY r.NAME
        """;

    public static List<RoleEntity> SearchForClientRoles(IDbConnection connection, string client, string search)
    {
        return connection.Query<RoleEntity>(Sql, new { client, search }).ToList();
    }
}
```

FILE: GetRealmRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    private const string Sql = """
        SELECT r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT_ROLE = 0
          AND r.REALM_ID = @realm
        ORDER BY r.NAME
        """;

    public static List<RoleEntity> GetRealmRoles(IDbConnection connection, string realm)
    {
        return connection.Query<RoleEntity>(Sql, new { realm }).ToList();
    }
}
```

FILE: GetRealmRoleIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    private const string Sql = """
        SELECT r.ID AS Id
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT_ROLE = 0
          AND r.REALM_ID = @realm
        """;

    public static List<dynamic> GetRealmRoleIds(IDbConnection connection, string realm)
    {
        return connection.Query<dynamic>(Sql, new { realm }).ToList();
    }
}
```

FILE: GetRealmRoleByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    private const string Sql = """
        SELECT r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT_ROLE = 0
          AND r.NAME = @name
          AND r.REALM_ID = @realm
        """;

    public static List<RoleEntity> GetRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        return connection.Query<RoleEntity>(Sql, new { name, realm }).ToList();
    }
}
```

FILE: GetRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    private const string Sql = """
        SELECT r.ID AS Id
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT_ROLE = 0
          AND r.NAME = @name
          AND r.REALM_ID = @realm
        """;

    public static List<dynamic> GetRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        return connection.Query<dynamic>(Sql, new { name, realm }).ToList();
    }
}
```

FILE: SearchForRealmRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    private const string Sql = """
        SELECT r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.CLIENT_ROLE = 0
          AND r.REALM_ID = @realm
          AND (LOWER(r.NAME) LIKE @search OR LOWER(r.DESCRIPTION) LIKE @search)
        ORDER BY r.NAME
        """;

    public static List<RoleEntity> SearchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        return connection.Query<RoleEntity>(Sql, new { realm, search }).ToList();
    }
}
```

FILE: GetRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    private const string Sql = """
        SELECT r.ID AS Id
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.REALM_ID = @realm
          AND r.ID IN @ids
        ORDER BY r.NAME ASC
        """;

    public static List<dynamic> GetRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        return connection.Query<dynamic>(Sql, new { realm, ids }).ToList();
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    private const string Sql = """
        SELECT r.ID AS Id
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        WHERE r.REALM_ID = @realm
          AND LOWER(r.NAME) LIKE LOWER('%' + @search + '%')
          AND r.ID IN @ids
        ORDER BY r.NAME ASC
        """;

    public static List<dynamic> GetRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        return connection.Query<dynamic>(Sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: GetChildRoles.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    private const string Sql = """
        SELECT r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE = @parentRoleId
        """;

    public static List<RoleEntity> GetChildRoles(IDbConnection connection, string parentRoleId)
    {
        return connection.Query<RoleEntity>(Sql, new { parentRoleId }).ToList();
    }
}
```

FILE: GetChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    private const string Sql = """
        SELECT DISTINCT
               r.ID AS Id,
               r.NAME AS Name,
               r.DESCRIPTION AS Description,
               r.REALM_ID AS RealmId,
               r.CLIENT_ROLE AS ClientRole,
               r.CLIENT AS ClientId,
               r.CLIENT_REALM_CONSTRAINT AS ClientRealmConstraint
        FROM {{schema}}.KEYCLOAK_ROLE AS r
        INNER JOIN {{schema}}.COMPOSITE_ROLE AS c ON r.ID = c.CHILD_ROLE
        WHERE c.COMPOSITE IN @parentRoleIds
        """;

    public static List<RoleEntity> GetChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        return connection.Query<RoleEntity>(Sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: UserConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    private const string Sql = """
        SELECT consent.ID AS Id,
               consent.USER_ID AS UserId,
               consent.CLIENT_ID AS ClientId,
               consent.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
               consent.EXTERNAL_CLIENT_ID AS ExternalClientId,
               consent.CREATED_DATE AS CreatedDate,
               consent.LAST_UPDATED_DATE AS LastUpdatedDate
        FROM {{schema}}.USER_CONSENT AS consent
        WHERE consent.USER_ID = @userId
          AND consent.CLIENT_ID = @clientId
        """;

    public static List<UserConsentEntity> UserConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        return connection.Query<UserConsentEntity>(Sql, new { userId, clientId }).ToList();
    }
}
```

FILE: UserConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    private const string Sql = """
        SELECT consent.ID AS Id,
               consent.USER_ID AS UserId,
               consent.CLIENT_ID AS ClientId,
               consent.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
               consent.EXTERNAL_CLIENT_ID AS ExternalClientId,
               consent.CREATED_DATE AS CreatedDate,
               consent.LAST_UPDATED_DATE AS LastUpdatedDate
        FROM {{schema}}.USER_CONSENT AS consent
        WHERE consent.USER_ID = @userId
          AND consent.CLIENT_STORAGE_PROVIDER = @clientStorageProvider
          AND consent.EXTERNAL_CLIENT_ID = @externalClientId
        """;

    public static List<UserConsentEntity> UserConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        return connection.Query<UserConsentEntity>(Sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: UserConsentsByUser.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    private const string Sql = """
        SELECT consent.ID AS Id,
               consent.USER_ID AS UserId,
               consent.CLIENT_ID AS ClientId,
               consent.CLIENT_STORAGE_PROVIDER AS ClientStorageProvider,
               consent.EXTERNAL_CLIENT_ID AS ExternalClientId,
               consent.CREATED_DATE AS CreatedDate,
               consent.LAST_UPDATED_DATE AS LastUpdatedDate
        FROM {{schema}}.USER_CONSENT AS consent
        WHERE consent.USER_ID = @userId
        """;

    public static List<UserConsentEntity> UserConsentsByUser(IDbConnection connection, string userId)
    {
        return connection.Query<UserConsentEntity>(Sql, new { userId }).ToList();
    }
}
```

FILE: GetRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE u.USERNAME = @username
          AND u.REALM_ID = @realmId
        """;

    public static List<UserEntity> GetRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        return connection.Query<UserEntity>(Sql, new { username, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE u.EMAIL = @email
          AND u.REALM_ID = @realmId
        """;

    public static List<UserEntity> GetRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        return connection.Query<UserEntity>(Sql, new { email, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE u.LAST_NAME = @lastName
          AND u.REALM_ID = @realmId
        """;

    public static List<UserEntity> GetRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        return connection.Query<UserEntity>(Sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE u.FIRST_NAME = @first
          AND u.LAST_NAME = @last
          AND u.REALM_ID = @realmId
        """;

    public static List<UserEntity> GetRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        return connection.Query<UserEntity>(Sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: GetRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE u.SERVICE_ACCOUNT_CLIENT_LINK = @clientInternalId
          AND u.REALM_ID = @realmId
        """;

    public static List<UserEntity> GetRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        return connection.Query<UserEntity>(Sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    // EXISTS instead of the join of the source: Hibernate returns each user once,
    // even where several attributes of the user match.
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE u.REALM_ID = @realmId
          AND EXISTS (
            SELECT 1
            FROM {{schema}}.USER_ATTRIBUTE AS attr
            WHERE attr.USER_ID = u.ID
              AND attr.NAME = @name
              AND attr.VALUE = @value
        )
        """;

    public static List<UserEntity> GetRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        return connection.Query<UserEntity>(Sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    // EXISTS instead of the join of the source: Hibernate returns each user once,
    // even where several attributes of the user match.
    private const string Sql = """
        SELECT u.ID AS Id,
               u.USERNAME AS Username,
               u.FIRST_NAME AS FirstName,
               u.CREATED_TIMESTAMP AS CreatedTimestamp,
               u.LAST_MODIFIED_TIMESTAMP AS LastModifiedTimestamp,
               u.LAST_NAME AS LastName,
               u.EMAIL AS Email,
               u.ENABLED AS Enabled,
               u.EMAIL_VERIFIED AS EmailVerified,
               u.EMAIL_CONSTRAINT AS EmailConstraint,
               u.REALM_ID AS RealmId,
               u.FEDERATION_LINK AS FederationLink,
               u.SERVICE_ACCOUNT_CLIENT_LINK AS ServiceAccountClientLink,
               u.NOT_BEFORE AS NotBefore
        FROM {{schema}}.USER_ENTITY AS u
        WHERE u.REALM_ID = @realmId
          AND EXISTS (
            SELECT 1
            FROM {{schema}}.USER_ATTRIBUTE AS attr
            WHERE attr.USER_ID = u.ID
              AND attr.NAME = @name
              AND attr.LONG_VALUE_HASH = @longValueHash
        )
        """;

    public static List<UserEntity> GetRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        return connection.Query<UserEntity>(Sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: UserMemberOf.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    private const string Sql = """
        SELECT m.USER_ID AS UserId,
               m.GROUP_ID AS GroupId,
               m.MEMBERSHIP_TYPE AS MembershipType
        FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
        WHERE m.USER_ID = @userId
          AND m.GROUP_ID = @groupId
        """;

    public static List<UserGroupMembershipEntity> UserMemberOf(IDbConnection connection, string userId, string groupId)
    {
        return connection.Query<UserGroupMembershipEntity>(Sql, new { userId, groupId }).ToList();
    }
}
```

FILE: UserGroupMembership.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    private const string Sql = """
        SELECT m.USER_ID AS UserId,
               m.GROUP_ID AS GroupId,
               m.MEMBERSHIP_TYPE AS MembershipType
        FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
        WHERE m.USER_ID = @userId
        """;

    public static List<UserGroupMembershipEntity> UserGroupMembership(IDbConnection connection, string userId)
    {
        return connection.Query<UserGroupMembershipEntity>(Sql, new { userId }).ToList();
    }
}
```

FILE: UserCountInGroups.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    private const string Sql = """
        SELECT COUNT_BIG(m.USER_ID) AS UserCount
        FROM {{schema}}.USER_GROUP_MEMBERSHIP AS m
        INNER JOIN {{schema}}.USER_ENTITY AS u ON u.ID = m.USER_ID
        WHERE u.REALM_ID = @realmId
          AND m.GROUP_ID IN @groupIds
        """;

    public static List<dynamic> UserCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        return connection.Query<dynamic>(Sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: UserHasRole.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    private const string Sql = """
        SELECT m.USER_ID AS UserId,
               m.ROLE_ID AS RoleId
        FROM {{schema}}.USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = @userId
          AND m.ROLE_ID = @roleId
        """;

    public static List<UserRoleMappingEntity> UserHasRole(IDbConnection connection, string userId, string roleId)
    {
        return connection.Query<UserRoleMappingEntity>(Sql, new { userId, roleId }).ToList();
    }
}
```

FILE: UserRoleMappings.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    private const string Sql = """
        SELECT m.USER_ID AS UserId,
               m.ROLE_ID AS RoleId
        FROM {{schema}}.USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = @userId
        """;

    public static List<UserRoleMappingEntity> UserRoleMappings(IDbConnection connection, string userId)
    {
        return connection.Query<UserRoleMappingEntity>(Sql, new { userId }).ToList();
    }
}
```

FILE: UserRoleMappingIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    private const string Sql = """
        SELECT m.ROLE_ID AS RoleId
        FROM {{schema}}.USER_ROLE_MAPPING AS m
        WHERE m.USER_ID = @userId
        """;

    public static List<dynamic> UserRoleMappingIds(IDbConnection connection, string userId)
    {
        return connection.Query<dynamic>(Sql, new { userId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (agent identity, working environment such as directory, operating system and date, and general behaviour instructions); not used for the translation.",
    "The interface supplied the user's e-mail address as an automatic context note; not used for the translation."
  ],
  "assumptions": [
    "The translation was neither compiled nor run; it is written from knowledge of Hibernate, Dapper and T-SQL only.",
    "Properties and query methods keep the names of the source in the PascalCase spelling of C# (clientId -> ClientId, getClientById -> GetClientById); every column is aliased to its property name because Dapper does not match names with underscores by default. Method parameters keep the exact names of the source.",
    "The query class carries the suffix Query, because a C# method cannot have the name of its enclosing class. The namespace is the package name of the source, unchanged.",
    "A lazy many-to-one association is translated to a scalar property holding its foreign key, named after the association plus Id (user -> UserId, clientScope -> ClientScopeId, parentRole -> ParentRoleId). In FederatedIdentityEntity the foreign key USER_ID is UserEntityId, because the source already uses userId for FEDERATED_USER_ID.",
    "Collections (one-to-many and element collections) are lazy in the source, are read by no query and are left out of the entity classes. The element collection tables WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING have no entity class in the source and therefore none here; CLIENT_SCOPE_ROLE_MAPPING is covered by ClientScopeRoleMappingEntity.",
    "Key classes, equals/hashCode, lifecycle callbacks, constants and accessor logic are left out, because plain property classes are asked for. Properties hold the raw column values: UserAttributeEntity.Value does not fall back to LongValue, UserConsentClientScopeEntity.Parameter keeps the marker '#N A#', and UserGroupMembershipEntity.MembershipType is the stored string.",
    "In the HQL, the paths link.USER_ID, m.USER_ID and m.GROUP_ID name no mapped attribute; they are read as the physical columns USER_ID and GROUP_ID of the entity's table.",
    "Column types are inferred from the Java types: String -> string, boolean -> bool (bit), int -> int, Long -> long?, byte[] -> byte[]?. Key columns are non-nullable strings, other strings are nullable. A NULL in a column of a primitive Java type leaves the default value in Dapper, where Hibernate would fail.",
    "Hibernate 6 and later removes duplicate entity references from the result list of a query that selects an entity over a join. getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue therefore use EXISTS and return each user once. getChildRoles keeps its join, because the key of COMPOSITE_ROLE excludes duplicates.",
    "count is translated to COUNT_BIG, because the source returns a Long. Queries that select a single column or a count return List<dynamic> with one named member per row: Id, RoleId, ClientScopeId or UserCount.",
    "concat('%', :search, '%') is translated with the + operator, so that a null search value gives no row, as assumed for the SQL that Hibernate renders on SQL Server. LIKE patterns get no ESCAPE clause and the caller's wildcards stay active, as in the source.",
    "Collection parameters are IEnumerable<string> and use the list expansion of Dapper; an empty list matches nothing. String parameters are sent as nvarchar, the default of both Dapper and the Microsoft JDBC driver.",
    "Where the source has no ORDER BY, the order of the rows is unspecified in the translation as well."
  ]
}
```