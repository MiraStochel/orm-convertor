FILE: ClientAttributeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[CLIENT_ATTRIBUTES]
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public string ClientId { get; set; }

    public string Name { get; set; }

    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[CLIENT]
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public string Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? ClientId { get; set; }

    public bool Enabled { get; set; }

    public bool AlwaysDisplayInConsole { get; set; }

    public string? Secret { get; set; }

    public string? RegistrationToken { get; set; }

    public string? ClientAuthenticatorType { get; set; }

    public int? NotBefore { get; set; }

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

    public int? NodeReRegistrationTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[CLIENT_SCOPE_ATTRIBUTES]
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public string ScopeId { get; set; }

    public string Name { get; set; }

    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[CLIENT_SCOPE_CLIENT]
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public string ClientScopeId { get; set; }

    public string ClientId { get; set; }

    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[CLIENT_SCOPE]
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public string Id { get; set; }

    public string? Name { get; set; }

    public string? RealmId { get; set; }

    public string? Description { get; set; }

    public string? Protocol { get; set; }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[CLIENT_SCOPE_ROLE_MAPPING]
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public string ScopeId { get; set; }

    public string RoleId { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[COMPOSITE_ROLE]
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public string Composite { get; set; }

    public string ChildRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[CREDENTIAL]
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public string Id { get; set; }

    public string? Type { get; set; }

    public string? UserLabel { get; set; }

    public long? CreatedDate { get; set; }

    public string? UserId { get; set; }

    public string? SecretData { get; set; }

    public string? CredentialData { get; set; }

    public int? Priority { get; set; }

    public byte[]? Salt { get; set; }

    public int? Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[FEDERATED_IDENTITY]
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public string IdentityProvider { get; set; }

    public string? RealmId { get; set; }

    public string? FederatedUserId { get; set; }

    public string? FederatedUsername { get; set; }

    public string? Token { get; set; }

    public string UserId { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[GROUP_ATTRIBUTE]
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public string Id { get; set; }

    public string Name { get; set; }

    public string? Value { get; set; }

    public string GroupId { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[KEYCLOAK_GROUP]
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public string Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string ParentId { get; set; }

    public string? RealmId { get; set; }

    public int Type { get; set; }

    public long? CreatedTimestamp { get; set; }

    public long? LastModifiedTimestamp { get; set; }

    public string? OrganizationId { get; set; }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[GROUP_ROLE_MAPPING]
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public string RoleId { get; set; }

    public string GroupId { get; set; }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[PROTOCOL_MAPPER]
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public string Id { get; set; }

    public string Name { get; set; }

    public string Protocol { get; set; }

    public string ProtocolMapperName { get; set; }

    public string? ClientId { get; set; }

    public string? ClientScopeId { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[ROLE_ATTRIBUTE]
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public string Id { get; set; }

    public string RoleId { get; set; }

    public string Name { get; set; }

    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[KEYCLOAK_ROLE]
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public string Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? RealmId { get; set; }

    public bool ClientRole { get; set; }

    public string? ClientId { get; set; }

    public string? ClientRealmConstraint { get; set; }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[USER_ATTRIBUTE]
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public string Id { get; set; }

    public string Name { get; set; }

    public string? Value { get; set; }

    public string UserId { get; set; }

    public byte[]? LongValueHash { get; set; }

    public byte[]? LongValueHashLowerCase { get; set; }

    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[USER_CONSENT_CLIENT_SCOPE]
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public string UserConsentId { get; set; }

    public string ScopeId { get; set; }

    public string Parameter { get; set; }
}
```

FILE: UserConsentEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[USER_CONSENT]
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public string Id { get; set; }

    public string UserId { get; set; }

    public string? ClientId { get; set; }

    public string? ClientStorageProvider { get; set; }

    public string? ExternalClientId { get; set; }

    public long? CreatedDate { get; set; }

    public long? LastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[USER_ENTITY]
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public string Id { get; set; }

    public string? Username { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public bool Enabled { get; set; }

    public bool EmailVerified { get; set; }

    public string? EmailConstraint { get; set; }

    public string? RealmId { get; set; }

    public string? FederationLink { get; set; }

    public string? ServiceAccountClientLink { get; set; }

    public long? CreatedTimestamp { get; set; }

    public long? LastModifiedTimestamp { get; set; }

    public int NotBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[USER_GROUP_MEMBERSHIP]
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public string UserId { get; set; }

    public string GroupId { get; set; }

    public string MembershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[USER_REQUIRED_ACTION]
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public string UserId { get; set; }

    public string RequiredAction { get; set; }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity

```csharp
// Maps {{schema}}.[USER_ROLE_MAPPING]
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public string UserId { get; set; }

    public string RoleId { get; set; }
}
```

FILE: getClientById.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientById
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [CLIENT_ID] AS [ClientId], [ENABLED] AS [Enabled], [ALWAYS_DISPLAY_IN_CONSOLE] AS [AlwaysDisplayInConsole], [SECRET] AS [Secret], [REGISTRATION_TOKEN] AS [RegistrationToken], [CLIENT_AUTHENTICATOR_TYPE] AS [ClientAuthenticatorType], [NOT_BEFORE] AS [NotBefore], [PUBLIC_CLIENT] AS [PublicClient], [PROTOCOL] AS [Protocol], [FRONTCHANNEL_LOGOUT] AS [FrontchannelLogout], [FULL_SCOPE_ALLOWED] AS [FullScopeAllowed], [REALM_ID] AS [RealmId], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [SURROGATE_AUTH_REQUIRED] AS [SurrogateAuthRequired], [ROOT_URL] AS [RootUrl], [BASE_URL] AS [BaseUrl], [MANAGEMENT_URL] AS [ManagementUrl], [BEARER_ONLY] AS [BearerOnly], [CONSENT_REQUIRED] AS [ConsentRequired], [STANDARD_FLOW_ENABLED] AS [StandardFlowEnabled], [IMPLICIT_FLOW_ENABLED] AS [ImplicitFlowEnabled], [DIRECT_ACCESS_GRANTS_ENABLED] AS [DirectAccessGrantsEnabled], [SERVICE_ACCOUNTS_ENABLED] AS [ServiceAccountsEnabled], [NODE_REREG_TIMEOUT] AS [NodeReRegistrationTimeout]";

    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = Columns + @" FROM {{schema}}.[CLIENT] AS [client] WHERE [client].[ID] = @id AND [client].[REALM_ID] = @realm";
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClients
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = @"SELECT [client].[ID] AS [id] FROM {{schema}}.[CLIENT] AS [client] WHERE [client].[ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND [client].[REALM_ID] = @realm ORDER BY [client].[CLIENT_ID]";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientId
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = @"SELECT [client].[ID] AS [id] FROM {{schema}}.[CLIENT] AS [client] WHERE [client].[CLIENT_ID] = @clientId AND [client].[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientId
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [CLIENT_ID] AS [ClientId], [ENABLED] AS [Enabled], [ALWAYS_DISPLAY_IN_CONSOLE] AS [AlwaysDisplayInConsole], [SECRET] AS [Secret], [REGISTRATION_TOKEN] AS [RegistrationToken], [CLIENT_AUTHENTICATOR_TYPE] AS [ClientAuthenticatorType], [NOT_BEFORE] AS [NotBefore], [PUBLIC_CLIENT] AS [PublicClient], [PROTOCOL] AS [Protocol], [FRONTCHANNEL_LOGOUT] AS [FrontchannelLogout], [FULL_SCOPE_ALLOWED] AS [FullScopeAllowed], [REALM_ID] AS [RealmId], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [SURROGATE_AUTH_REQUIRED] AS [SurrogateAuthRequired], [ROOT_URL] AS [RootUrl], [BASE_URL] AS [BaseUrl], [MANAGEMENT_URL] AS [ManagementUrl], [BEARER_ONLY] AS [BearerOnly], [CONSENT_REQUIRED] AS [ConsentRequired], [STANDARD_FLOW_ENABLED] AS [StandardFlowEnabled], [IMPLICIT_FLOW_ENABLED] AS [ImplicitFlowEnabled], [DIRECT_ACCESS_GRANTS_ENABLED] AS [DirectAccessGrantsEnabled], [SERVICE_ACCOUNTS_ENABLED] AS [ServiceAccountsEnabled], [NODE_REREG_TIMEOUT] AS [NodeReRegistrationTimeout]";

    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = Columns + @" FROM {{schema}}.[CLIENT] AS [client] WHERE [client].[CLIENT_ID] = @clientId AND [client].[REALM_ID] = @realm";
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClient
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = @"SELECT [m].[SCOPE_ID] AS [clientScopeId] FROM {{schema}}.[CLIENT_SCOPE_CLIENT] AS [m] WHERE [m].[CLIENT_ID] = @clientId AND [m].[DEFAULT_SCOPE] = @defaultScope";
        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIds
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = @"SELECT [scope].[ID] AS [id] FROM {{schema}}.[CLIENT_SCOPE] AS [scope] WHERE [scope].[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocol
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [REALM_ID] AS [RealmId], [DESCRIPTION] AS [Description], [PROTOCOL] AS [Protocol]";

    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = Columns + @" FROM {{schema}}.[CLIENT_SCOPE] AS [S] WHERE [S].[REALM_ID] = @realm AND [S].[PROTOCOL] = @protocol";
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: credentialByUser.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUser
{
    private const string Columns = "[ID] AS [Id], [TYPE] AS [Type], [USER_LABEL] AS [UserLabel], [CREATED_DATE] AS [CreatedDate], [USER_ID] AS [UserId], [SECRET_DATA] AS [SecretData], [CREDENTIAL_DATA] AS [CredentialData], [PRIORITY] AS [Priority], [SALT] AS [Salt], [VERSION] AS [Version]";

    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = Columns + @" FROM {{schema}}.[CREDENTIAL] AS [cred] WHERE EXISTS (SELECT [u].[ID] FROM {{schema}}.[USER_ENTITY] AS [u] WHERE [cred].[USER_ID] = [u].[ID] AND [u].[ID] = @userId) ORDER BY [cred].[PRIORITY]";
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUser
{
    private const string Columns = "[IDENTITY_PROVIDER] AS [IdentityProvider], [REALM_ID] AS [RealmId], [FEDERATED_USER_ID] AS [FederatedUserId], [FEDERATED_USERNAME] AS [FederatedUsername], [TOKEN] AS [Token], [USER_ID] AS [UserId]";

    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = Columns + @" FROM {{schema}}.[FEDERATED_IDENTITY] AS [link] WHERE [link].[USER_ID] = @userId";
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProvider
{
    private const string Columns = "[IDENTITY_PROVIDER] AS [IdentityProvider], [REALM_ID] AS [RealmId], [FEDERATED_USER_ID] AS [FederatedUserId], [FEDERATED_USERNAME] AS [FederatedUsername], [TOKEN] AS [Token], [USER_ID] AS [UserId]";

    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = Columns + @" FROM {{schema}}.[FEDERATED_IDENTITY] AS [link] WHERE [link].[USER_ID] = @userId AND [link].[IDENTITY_PROVIDER] = @identityProvider";
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealm
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] WHERE EXISTS (SELECT [link].[USER_ID] FROM {{schema}}.[FEDERATED_IDENTITY] AS [link] WHERE [link].[USER_ID] = [u].[ID] AND [link].[REALM_ID] = @realmId AND [link].[IDENTITY_PROVIDER] = @identityProvider AND [link].[FEDERATED_USER_ID] = @userId)";
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValue
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [VALUE] AS [Value], [GROUP_ID] AS [GroupId]";

    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = Columns + @" FROM {{schema}}.[GROUP_ATTRIBUTE] AS [attr] WHERE [attr].[NAME] = @name AND [attr].[VALUE] = @value";
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParent
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = @"SELECT [u].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_GROUP] AS [u] WHERE [u].[REALM_ID] = @realm AND [u].[TYPE] = 0 AND [u].[PARENT_GROUP] = @parent ORDER BY [u].[NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIds
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = @"SELECT [g].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_GROUP] AS [g] WHERE [g].[REALM_ID] = @realm AND [g].[TYPE] = 0 AND [g].[PARENT_GROUP] IN @parentIds";
        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: groupHasRole.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRole
{
    private const string Columns = "[ROLE_ID] AS [RoleId], [GROUP_ID] AS [GroupId]";

    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = Columns + @" FROM {{schema}}.[GROUP_ROLE_MAPPING] AS [m] WHERE [m].[GROUP_ID] = @groupId AND [m].[ROLE_ID] = @roleId";
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappings
{
    private const string Columns = "[ROLE_ID] AS [RoleId], [GROUP_ID] AS [GroupId]";

    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = Columns + @" FROM {{schema}}.[GROUP_ROLE_MAPPING] AS [m] WHERE [m].[GROUP_ID] = @groupId";
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIds
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = @"SELECT [m].[ROLE_ID] AS [roleId] FROM {{schema}}.[GROUP_ROLE_MAPPING] AS [m] WHERE [m].[GROUP_ID] = @groupId";
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: getClientRoles.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoles
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT] = @client ORDER BY [role].[NAME]";
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIds
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = @"SELECT [role].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT] = @client";
        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByName
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[NAME] = @name AND [role].[CLIENT] = @client";
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByName
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = @"SELECT [role].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[NAME] = @name AND [role].[CLIENT] = @client";
        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRoles
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT] = @client AND (LOWER([role].[NAME]) LIKE @search OR LOWER([role].[DESCRIPTION]) LIKE @search) ORDER BY [role].[NAME]";
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoles
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT_ROLE] = 0 AND [role].[REALM_ID] = @realm ORDER BY [role].[NAME]";
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIds
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = @"SELECT [role].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT_ROLE] = 0 AND [role].[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByName
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string name, string realm)
    {
        const string sql = Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT_ROLE] = 0 AND [role].[NAME] = @name AND [role].[REALM_ID] = @realm";
        return connection.Query<RoleEntity>(sql, new { name, realm }).ToList();
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByName
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string name, string realm)
    {
        const string sql = @"SELECT [role].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT_ROLE] = 0 AND [role].[NAME] = @name AND [role].[REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { name, realm }).ToList();
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRoles
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[CLIENT_ROLE] = 0 AND [role].[REALM_ID] = @realm AND (LOWER([role].[NAME]) LIKE @search OR LOWER([role].[DESCRIPTION]) LIKE @search) ORDER BY [role].[NAME]";
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdList
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = @"SELECT [role].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[REALM_ID] = @realm AND [role].[ID] IN @ids ORDER BY [role].[NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdList
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = @"SELECT [role].[ID] AS [id] FROM {{schema}}.[KEYCLOAK_ROLE] AS [role] WHERE [role].[REALM_ID] = @realm AND LOWER([role].[NAME]) LIKE LOWER(CONCAT('%', @search, '%')) AND [role].[ID] IN @ids ORDER BY [role].[NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: getChildRoles.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildRoles
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [r] INNER JOIN {{schema}}.[COMPOSITE_ROLE] AS [c] ON [r].[ID] = [c].[CHILD_ROLE] WHERE [c].[COMPOSITE] = @parentRoleId";
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIds
{
    private const string Columns = "[ID] AS [Id], [NAME] AS [Name], [DESCRIPTION] AS [Description], [REALM_ID] AS [RealmId], [CLIENT_ROLE] AS [ClientRole], [CLIENT] AS [ClientId], [CLIENT_REALM_CONSTRAINT] AS [ClientRealmConstraint]";

    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = "SELECT DISTINCT " + Columns + @" FROM {{schema}}.[KEYCLOAK_ROLE] AS [r] INNER JOIN {{schema}}.[COMPOSITE_ROLE] AS [c] ON [r].[ID] = [c].[CHILD_ROLE] WHERE [c].[COMPOSITE] IN @parentRoleIds";
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClient
{
    private const string Columns = "[ID] AS [Id], [USER_ID] AS [UserId], [CLIENT_ID] AS [ClientId], [CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider], [EXTERNAL_CLIENT_ID] AS [ExternalClientId], [CREATED_DATE] AS [CreatedDate], [LAST_UPDATED_DATE] AS [LastUpdatedDate]";

    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_CONSENT] AS [consent] WHERE [consent].[USER_ID] = @userId AND [consent].[CLIENT_ID] = @clientId";
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClient
{
    private const string Columns = "[ID] AS [Id], [USER_ID] AS [UserId], [CLIENT_ID] AS [ClientId], [CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider], [EXTERNAL_CLIENT_ID] AS [ExternalClientId], [CREATED_DATE] AS [CreatedDate], [LAST_UPDATED_DATE] AS [LastUpdatedDate]";

    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_CONSENT] AS [consent] WHERE [consent].[USER_ID] = @userId AND [consent].[CLIENT_STORAGE_PROVIDER] = @clientStorageProvider AND [consent].[EXTERNAL_CLIENT_ID] = @externalClientId";
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUser
{
    private const string Columns = "[ID] AS [Id], [USER_ID] AS [UserId], [CLIENT_ID] AS [ClientId], [CLIENT_STORAGE_PROVIDER] AS [ClientStorageProvider], [EXTERNAL_CLIENT_ID] AS [ExternalClientId], [CREATED_DATE] AS [CreatedDate], [LAST_UPDATED_DATE] AS [LastUpdatedDate]";

    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_CONSENT] AS [consent] WHERE [consent].[USER_ID] = @userId";
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsername
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] WHERE [u].[USERNAME] = @username AND [u].[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmail
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] WHERE [u].[EMAIL] = @email AND [u].[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastName
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] WHERE [u].[LAST_NAME] = @lastName AND [u].[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastName
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] WHERE [u].[FIRST_NAME] = @first AND [u].[LAST_NAME] = @last AND [u].[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccount
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] WHERE [u].[SERVICE_ACCOUNT_CLIENT_LINK] = @clientInternalId AND [u].[REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValue
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] INNER JOIN {{schema}}.[USER_ATTRIBUTE] AS [attr] ON [attr].[USER_ID] = [u].[ID] WHERE [u].[REALM_ID] = @realmId AND [attr].[NAME] = @name AND [attr].[VALUE] = @value";
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValue
{
    private const string Columns = "[ID] AS [Id], [USERNAME] AS [Username], [FIRST_NAME] AS [FirstName], [LAST_NAME] AS [LastName], [EMAIL] AS [Email], [ENABLED] AS [Enabled], [EMAIL_VERIFIED] AS [EmailVerified], [EMAIL_CONSTRAINT] AS [EmailConstraint], [REALM_ID] AS [RealmId], [FEDERATION_LINK] AS [FederationLink], [SERVICE_ACCOUNT_CLIENT_LINK] AS [ServiceAccountClientLink], [CREATED_TIMESTAMP] AS [CreatedTimestamp], [LAST_MODIFIED_TIMESTAMP] AS [LastModifiedTimestamp], [NOT_BEFORE] AS [NotBefore]";

    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ENTITY] AS [u] INNER JOIN {{schema}}.[USER_ATTRIBUTE] AS [attr] ON [attr].[USER_ID] = [u].[ID] WHERE [u].[REALM_ID] = @realmId AND [attr].[NAME] = @name AND [attr].[LONG_VALUE_HASH] = @longValueHash";
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: userMemberOf.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOf
{
    private const string Columns = "[USER_ID] AS [UserId], [GROUP_ID] AS [GroupId], [MEMBERSHIP_TYPE] AS [MembershipType]";

    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_GROUP_MEMBERSHIP] AS [m] WHERE [m].[USER_ID] = @userId AND [m].[GROUP_ID] = @groupId";
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembership
{
    private const string Columns = "[USER_ID] AS [UserId], [GROUP_ID] AS [GroupId], [MEMBERSHIP_TYPE] AS [MembershipType]";

    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_GROUP_MEMBERSHIP] AS [m] WHERE [m].[USER_ID] = @userId";
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroups
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = @"SELECT COUNT([m].[USER_ID]) AS [count] FROM {{schema}}.[USER_GROUP_MEMBERSHIP] AS [m] INNER JOIN {{schema}}.[USER_ENTITY] AS [u] ON [m].[USER_ID] = [u].[ID] WHERE [u].[REALM_ID] = @realmId AND [m].[GROUP_ID] IN @groupIds";
        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: userHasRole.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userHasRole
{
    private const string Columns = "[USER_ID] AS [UserId], [ROLE_ID] AS [RoleId]";

    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ROLE_MAPPING] AS [m] WHERE [m].[USER_ID] = @userId AND [m].[ROLE_ID] = @roleId";
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappings
{
    private const string Columns = "[USER_ID] AS [UserId], [ROLE_ID] AS [RoleId]";

    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = Columns + @" FROM {{schema}}.[USER_ROLE_MAPPING] AS [m] WHERE [m].[USER_ID] = @userId";
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIds
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = @"SELECT [m].[ROLE_ID] AS [roleId] FROM {{schema}}.[USER_ROLE_MAPPING] AS [m] WHERE [m].[USER_ID] = @userId";
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this interface; identified by the model name reported by the runtime, not verified independently)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input files all declare the Java package org.keycloak.models.jpa.entities, so every C# file uses the file-scoped namespace 'org.keycloak.models.jpa.entities' (legal C# identifiers, kept verbatim from the input).",
    "Entity properties are named after the column they read, in PascalCase, per the entity-shape rule. Where the Java field name differs from the column name the column-derived name wins: GroupEntity.realm -> RealmId (REALM_ID), ProtocolMapperEntity.protocolMapper -> ProtocolMapperName (PROTOCOL_MAPPER_NAME), CompositeRoleEntity.parentRole -> Composite (COMPOSITE), UserRequiredActionEntity.action -> RequiredAction (REQUIRED_ACTION), ClientScopeRoleMappingEntity.clientScope/role -> ScopeId/RoleId, ClientScopeAttributeEntity.clientScope -> ScopeId, ClientAttributeEntity.client -> ClientId.",
    "ManyToOne/OneBidirectional association fields are flattened to their foreign-key column, because Dapper maps flat result columns. FederatedIdentityEntity needed a rename to avoid a collision: the 'user' association (USER_ID) became 'UserId', the Java field 'userId' (FEDERATED_USER_ID) became 'FederatedUserId' and 'userName' (FEDERATED_USERNAME) became 'FederatedUsername'.",
    "Collection-valued JPA properties (@OneToMany: attributes, protocolMappers, requiredActions, credentials, federatedIdentities, grantedClientScopes, scopeMappingIds, and @ElementCollection: webOrigins, redirectUris) are not columns of their own table, so they are not properties of the Dapper entities. They are covered by the entities/queries of the corresponding tables (e.g. ClientAttributeEntity, ProtocolMapperEntity, UserAttributeEntity, UserConsentClientScopeEntity) or by dedicated queries.",
    "Nullable columns are typed as nullable: 'string?' for nullable character columns, 'int?'/''long?' for nullable numeric columns (e.g. CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION), 'bool' for 'bit NOT NULL'. With nullable reference types enabled the compiler may emit CS8618 warnings for non-nullable properties without an initializer; no initializer was added because Dapper populates properties reflectively and the build settings did not state that warnings are errors.",
    "Queries that return an entity select every column mapped for that entity, each aliased to the exact C# property name (Dapper's default settings do not ignore underscores, so CLIENT_ID must be aliased to ClientId).",
    "Queries that return a projection (a scalar column, an id, or the count in userCountInGroups) return List<dynamic> as the required shape prescribes; each projected column is aliased (id, clientScopeId, roleId, count) so the dynamic row carries a readable field name.",
    "Collection parameters (:ids, :parentIds, :groupIds, :parentRoleIds) are typed IEnumerable<string> and are passed to Dapper as 'IN @name', which Dapper expands.",
    "The :longValueHash parameter (a Java byte[] compared against BINARY(64)) is a C# byte[] parameter passed straight through as a single varbinary parameter; no hashing helper exists in the target project, so the caller supplies the bytes.",
    "Boolean comparisons from HQL become T-SQL bit comparisons ('= 1' for true, '= 0' for false); 'lower(concat(...))' became LOWER(CONCAT('%', @search, '%')), which in T-SQL treats a NULL @search as an empty string, whereas HQL concat would yield NULL - an edge case only reachable with a NULL search term.",
    "The EXISTS/JOIN rewrites of the HQL subqueries (cred.user = u, consent.user.id, m.user.realmId, u.attributes) are inner joins or correlated EXISTS on the foreign key; USER_ID is NOT NULL and a foreign key, so the inner join does not drop or duplicate rows.",
    "No tools, no web or repository access, no files read or written, and no context beyond this message were used."
  ]
}
```