FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
public class ClientAttributeEntity
{
    public string CLIENT_ID { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string? VALUE { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
    public string ID { get; set; } = string.Empty;
    public bool ENABLED { get; set; }
    public bool FULL_SCOPE_ALLOWED { get; set; }
    public string? CLIENT_ID { get; set; }
    public int? NOT_BEFORE { get; set; }
    public bool PUBLIC_CLIENT { get; set; }
    public string? SECRET { get; set; }
    public string? BASE_URL { get; set; }
    public bool BEARER_ONLY { get; set; }
    public string? MANAGEMENT_URL { get; set; }
    public bool SURROGATE_AUTH_REQUIRED { get; set; }
    public string? REALM_ID { get; set; }
    public string? PROTOCOL { get; set; }
    public int? NODE_REREG_TIMEOUT { get; set; }
    public bool FRONTCHANNEL_LOGOUT { get; set; }
    public bool CONSENT_REQUIRED { get; set; }
    public string? NAME { get; set; }
    public bool SERVICE_ACCOUNTS_ENABLED { get; set; }
    public string? CLIENT_AUTHENTICATOR_TYPE { get; set; }
    public string? ROOT_URL { get; set; }
    public string? DESCRIPTION { get; set; }
    public string? REGISTRATION_TOKEN { get; set; }
    public bool STANDARD_FLOW_ENABLED { get; set; }
    public bool IMPLICIT_FLOW_ENABLED { get; set; }
    public bool DIRECT_ACCESS_GRANTS_ENABLED { get; set; }
    public bool ALWAYS_DISPLAY_IN_CONSOLE { get; set; }
    public long? CREATED_TIMESTAMP { get; set; }
    public long? LAST_MODIFIED_TIMESTAMP { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
public class ClientScopeAttributeEntity
{
    public string SCOPE_ID { get; set; } = string.Empty;
    public string? VALUE { get; set; }
    public string NAME { get; set; } = string.Empty;
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
public class ClientScopeClientMappingEntity
{
    public string CLIENT_ID { get; set; } = string.Empty;
    public string SCOPE_ID { get; set; } = string.Empty;
    public bool DEFAULT_SCOPE { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
public class ClientScopeRoleMappingEntity
{
    public string SCOPE_ID { get; set; } = string.Empty;
    public string ROLE_ID { get; set; } = string.Empty;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
public class CompositeRoleEntity
{
    public string COMPOSITE { get; set; } = string.Empty;
    public string CHILD_ROLE { get; set; } = string.Empty;
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CREDENTIAL", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ATTRIBUTE", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
public class GroupRoleMappingEntity
{
    public string ROLE_ID { get; set; } = string.Empty;
    public string GROUP_ID { get; set; } = string.Empty;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("PROTOCOL_MAPPER", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("ROLE_ATTRIBUTE", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ATTRIBUTE", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
public class UserConsentClientScopeEntity
{
    public string USER_CONSENT_ID { get; set; } = string.Empty;
    public string SCOPE_ID { get; set; } = string.Empty;
    public string PARAMETER { get; set; } = string.Empty;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ENTITY", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
public class UserGroupMembershipEntity
{
    public string USER_ID { get; set; } = string.Empty;
    public string GROUP_ID { get; set; } = string.Empty;
    public string MEMBERSHIP_TYPE { get; set; } = string.Empty;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
public class UserRequiredActionEntity
{
    public string USER_ID { get; set; } = string.Empty;
    public string REQUIRED_ACTION { get; set; } = string.Empty;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
public class UserRoleMappingEntity
{
    public string ROLE_ID { get; set; } = string.Empty;
    public string USER_ID { get; set; } = string.Empty;
}
```

FILE: ClientEntity.findClientByClientId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static List<ClientEntity> findClientByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = "SELECT * FROM [{{schema}}].[CLIENT] WHERE [CLIENT_ID] = @clientId AND [REALM_ID] = @realm";
        return connection.Query<ClientEntity>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: ClientEntity.findClientIdByClientId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static List<dynamic> findClientIdByClientId(IDbConnection connection, string clientId, string realm)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[CLIENT] WHERE [CLIENT_ID] = @clientId AND [REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { clientId, realm }).ToList();
    }
}
```

FILE: ClientEntity.getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static List<dynamic> getAlwaysDisplayInConsoleClients(IDbConnection connection, string realm)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[CLIENT] WHERE [ALWAYS_DISPLAY_IN_CONSOLE] = 1 AND [REALM_ID] = @realm ORDER BY [CLIENT_ID]";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: ClientEntity.getClientById.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static List<ClientEntity> getClientById(IDbConnection connection, string id, string realm)
    {
        const string sql = "SELECT * FROM [{{schema}}].[CLIENT] WHERE [ID] = @id AND [REALM_ID] = @realm";
        return connection.Query<ClientEntity>(sql, new { id, realm }).ToList();
    }
}
```

FILE: ClientScopeClientMappingEntity.clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static List<dynamic> clientScopeClientMappingIdsByClient(IDbConnection connection, string clientId, bool defaultScope)
    {
        const string sql = "SELECT [SCOPE_ID] FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] WHERE [CLIENT_ID] = @clientId AND [DEFAULT_SCOPE] = @defaultScope";
        return connection.Query<dynamic>(sql, new { clientId, defaultScope }).ToList();
    }
}
```

FILE: ClientScopeEntity.getClientScopeIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static List<dynamic> getClientScopeIds(IDbConnection connection, string realm)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[CLIENT_SCOPE] WHERE [REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: ClientScopeEntity.getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static List<ClientScopeEntity> getClientScopesByProtocol(IDbConnection connection, string realm, string protocol)
    {
        const string sql = "SELECT * FROM [{{schema}}].[CLIENT_SCOPE] WHERE [REALM_ID] = @realm AND [PROTOCOL] = @protocol";
        return connection.Query<ClientScopeEntity>(sql, new { realm, protocol }).ToList();
    }
}
```

FILE: CredentialEntity.credentialByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static List<CredentialEntity> credentialByUser(IDbConnection connection, string userId)
    {
        const string sql = "SELECT c.* FROM [{{schema}}].[CREDENTIAL] c WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u WHERE c.[USER_ID] = u.[ID] AND u.[ID] = @userId) ORDER BY c.[PRIORITY]";
        return connection.Query<CredentialEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUser(IDbConnection connection, string userId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[FEDERATED_IDENTITY] WHERE [USER_ID] = @userId";
        return connection.Query<FederatedIdentityEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: FederatedIdentityEntity.findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(IDbConnection connection, string userId, string identityProvider)
    {
        const string sql = "SELECT * FROM [{{schema}}].[FEDERATED_IDENTITY] WHERE [USER_ID] = @userId AND [IDENTITY_PROVIDER] = @identityProvider";
        return connection.Query<FederatedIdentityEntity>(sql, new { userId, identityProvider }).ToList();
    }
}
```

FILE: FederatedIdentityEntity.findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static List<UserEntity> findUserByFederatedIdentityAndRealm(IDbConnection connection, string realmId, string identityProvider, string userId)
    {
        const string sql = "SELECT u.* FROM [{{schema}}].[USER_ENTITY] u WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] fi WHERE fi.[USER_ID] = u.[ID] AND fi.[REALM_ID] = @realmId AND fi.[IDENTITY_PROVIDER] = @identityProvider AND fi.[FEDERATED_USER_ID] = @userId)";
        return connection.Query<UserEntity>(sql, new { realmId, identityProvider, userId }).ToList();
    }
}
```

FILE: GroupAttributeEntity.getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static List<GroupAttributeEntity> getGroupAttributesByNameAndValue(IDbConnection connection, string name, string value)
    {
        const string sql = "SELECT * FROM [{{schema}}].[GROUP_ATTRIBUTE] WHERE [NAME] = @name AND [VALUE] = @value";
        return connection.Query<GroupAttributeEntity>(sql, new { name, value }).ToList();
    }
}
```

FILE: GroupEntity.getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static List<dynamic> getChildGroupIdsByParentIds(IDbConnection connection, string realm, IEnumerable<string> parentIds)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_GROUP] WHERE [REALM_ID] = @realm AND [TYPE] = 0 AND [PARENT_GROUP] IN @parentIds";
        return connection.Query<dynamic>(sql, new { realm, parentIds }).ToList();
    }
}
```

FILE: GroupEntity.getGroupIdsByParent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static List<dynamic> getGroupIdsByParent(IDbConnection connection, string realm, string parent)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_GROUP] WHERE [REALM_ID] = @realm AND [TYPE] = 0 AND [PARENT_GROUP] = @parent ORDER BY [NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, parent }).ToList();
    }
}
```

FILE: GroupRoleMappingEntity.groupHasRole.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static List<GroupRoleMappingEntity> groupHasRole(IDbConnection connection, string groupId, string roleId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[GROUP_ROLE_MAPPING] WHERE [GROUP_ID] = @groupId AND [ROLE_ID] = @roleId";
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId, roleId }).ToList();
    }
}
```

FILE: GroupRoleMappingEntity.groupRoleMappingIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static List<dynamic> groupRoleMappingIds(IDbConnection connection, string groupId)
    {
        const string sql = "SELECT [ROLE_ID] FROM [{{schema}}].[GROUP_ROLE_MAPPING] WHERE [GROUP_ID] = @groupId";
        return connection.Query<dynamic>(sql, new { groupId }).ToList();
    }
}
```

FILE: GroupRoleMappingEntity.groupRoleMappings.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static List<GroupRoleMappingEntity> groupRoleMappings(IDbConnection connection, string groupId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[GROUP_ROLE_MAPPING] WHERE [GROUP_ID] = @groupId";
        return connection.Query<GroupRoleMappingEntity>(sql, new { groupId }).ToList();
    }
}
```

FILE: RoleEntity.getChildRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static List<RoleEntity> getChildRoles(IDbConnection connection, string parentRoleId)
    {
        const string sql = "SELECT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON c.[CHILD_ROLE] = r.[ID] WHERE c.[COMPOSITE] = @parentRoleId";
        return connection.Query<RoleEntity>(sql, new { parentRoleId }).ToList();
    }
}
```

FILE: RoleEntity.getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static List<RoleEntity> getChildRolesFromParentIds(IDbConnection connection, IEnumerable<string> parentRoleIds)
    {
        const string sql = "SELECT DISTINCT r.* FROM [{{schema}}].[KEYCLOAK_ROLE] r INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON c.[CHILD_ROLE] = r.[ID] WHERE c.[COMPOSITE] IN @parentRoleIds";
        return connection.Query<RoleEntity>(sql, new { parentRoleIds }).ToList();
    }
}
```

FILE: RoleEntity.getClientRoleByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static List<RoleEntity> getClientRoleByName(IDbConnection connection, string name, string client)
    {
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [NAME] = @name AND [CLIENT] = @client";
        return connection.Query<RoleEntity>(sql, new { name, client }).ToList();
    }
}
```

FILE: RoleEntity.getClientRoleIdByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static List<dynamic> getClientRoleIdByName(IDbConnection connection, string name, string client)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [NAME] = @name AND [CLIENT] = @client";
        return connection.Query<dynamic>(sql, new { name, client }).ToList();
    }
}
```

FILE: RoleEntity.getClientRoleIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static List<dynamic> getClientRoleIds(IDbConnection connection, string client)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT] = @client";
        return connection.Query<dynamic>(sql, new { client }).ToList();
    }
}
```

FILE: RoleEntity.getClientRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static List<RoleEntity> getClientRoles(IDbConnection connection, string client)
    {
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT] = @client ORDER BY [NAME]";
        return connection.Query<RoleEntity>(sql, new { client }).ToList();
    }
}
```

FILE: RoleEntity.getRealmRoleByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static List<RoleEntity> getRealmRoleByName(IDbConnection connection, string realm, string name)
    {
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT_ROLE] = 0 AND [NAME] = @name AND [REALM_ID] = @realm";
        return connection.Query<RoleEntity>(sql, new { realm, name }).ToList();
    }
}
```

FILE: RoleEntity.getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static List<dynamic> getRealmRoleIdByName(IDbConnection connection, string realm, string name)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT_ROLE] = 0 AND [NAME] = @name AND [REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { realm, name }).ToList();
    }
}
```

FILE: RoleEntity.getRealmRoleIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static List<dynamic> getRealmRoleIds(IDbConnection connection, string realm)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT_ROLE] = 0 AND [REALM_ID] = @realm";
        return connection.Query<dynamic>(sql, new { realm }).ToList();
    }
}
```

FILE: RoleEntity.getRealmRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static List<RoleEntity> getRealmRoles(IDbConnection connection, string realm)
    {
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT_ROLE] = 0 AND [REALM_ID] = @realm ORDER BY [NAME]";
        return connection.Query<RoleEntity>(sql, new { realm }).ToList();
    }
}
```

FILE: RoleEntity.getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static List<dynamic> getRoleIdsByNameContainingFromIdList(IDbConnection connection, string realm, string search, IEnumerable<string> ids)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [REALM_ID] = @realm AND LOWER([NAME]) LIKE LOWER(CONCAT('%', @search, '%')) AND [ID] IN @ids ORDER BY [NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, search, ids }).ToList();
    }
}
```

FILE: RoleEntity.getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static List<dynamic> getRoleIdsFromIdList(IDbConnection connection, string realm, IEnumerable<string> ids)
    {
        const string sql = "SELECT [ID] FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [REALM_ID] = @realm AND [ID] IN @ids ORDER BY [NAME] ASC";
        return connection.Query<dynamic>(sql, new { realm, ids }).ToList();
    }
}
```

FILE: RoleEntity.searchForClientRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static List<RoleEntity> searchForClientRoles(IDbConnection connection, string client, string search)
    {
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT] = @client AND (LOWER([NAME]) LIKE @search OR LOWER([DESCRIPTION]) LIKE @search) ORDER BY [NAME]";
        return connection.Query<RoleEntity>(sql, new { client, search }).ToList();
    }
}
```

FILE: RoleEntity.searchForRealmRoles.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static List<RoleEntity> searchForRealmRoles(IDbConnection connection, string realm, string search)
    {
        const string sql = "SELECT * FROM [{{schema}}].[KEYCLOAK_ROLE] WHERE [CLIENT_ROLE] = 0 AND [REALM_ID] = @realm AND (LOWER([NAME]) LIKE @search OR LOWER([DESCRIPTION]) LIKE @search) ORDER BY [NAME]";
        return connection.Query<RoleEntity>(sql, new { realm, search }).ToList();
    }
}
```

FILE: UserEntity.getRealmUserByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static List<UserEntity> getRealmUserByEmail(IDbConnection connection, string email, string realmId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE [EMAIL] = @email AND [REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { email, realmId }).ToList();
    }
}
```

FILE: UserEntity.getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static List<UserEntity> getRealmUserByFirstLastName(IDbConnection connection, string first, string last, string realmId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE [FIRST_NAME] = @first AND [LAST_NAME] = @last AND [REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { first, last, realmId }).ToList();
    }
}
```

FILE: UserEntity.getRealmUserByLastName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static List<UserEntity> getRealmUserByLastName(IDbConnection connection, string lastName, string realmId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE [LAST_NAME] = @lastName AND [REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { lastName, realmId }).ToList();
    }
}
```

FILE: UserEntity.getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static List<UserEntity> getRealmUserByServiceAccount(IDbConnection connection, string clientInternalId, string realmId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE [SERVICE_ACCOUNT_CLIENT_LINK] = @clientInternalId AND [REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { clientInternalId, realmId }).ToList();
    }
}
```

FILE: UserEntity.getRealmUserByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static List<UserEntity> getRealmUserByUsername(IDbConnection connection, string username, string realmId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_ENTITY] WHERE [USERNAME] = @username AND [REALM_ID] = @realmId";
        return connection.Query<UserEntity>(sql, new { username, realmId }).ToList();
    }
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndLongValue(IDbConnection connection, string realmId, string name, byte[] longValueHash)
    {
        const string sql = "SELECT u.* FROM [{{schema}}].[USER_ENTITY] u INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID] WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[LONG_VALUE_HASH] = @longValueHash";
        return connection.Query<UserEntity>(sql, new { realmId, name, longValueHash }).ToList();
    }
}
```

FILE: UserEntity.getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static List<UserEntity> getRealmUsersByAttributeNameAndValue(IDbConnection connection, string realmId, string name, string value)
    {
        const string sql = "SELECT u.* FROM [{{schema}}].[USER_ENTITY] u INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID] WHERE u.[REALM_ID] = @realmId AND attr.[NAME] = @name AND attr.[VALUE] = @value";
        return connection.Query<UserEntity>(sql, new { realmId, name, value }).ToList();
    }
}
```

FILE: UserConsentEntity.userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndClient(IDbConnection connection, string userId, string clientId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_CONSENT] WHERE [USER_ID] = @userId AND [CLIENT_ID] = @clientId";
        return connection.Query<UserConsentEntity>(sql, new { userId, clientId }).ToList();
    }
}
```

FILE: UserConsentEntity.userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static List<UserConsentEntity> userConsentByUserAndExternalClient(IDbConnection connection, string userId, string clientStorageProvider, string externalClientId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_CONSENT] WHERE [USER_ID] = @userId AND [CLIENT_STORAGE_PROVIDER] = @clientStorageProvider AND [EXTERNAL_CLIENT_ID] = @externalClientId";
        return connection.Query<UserConsentEntity>(sql, new { userId, clientStorageProvider, externalClientId }).ToList();
    }
}
```

FILE: UserConsentEntity.userConsentsByUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static List<UserConsentEntity> userConsentsByUser(IDbConnection connection, string userId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_CONSENT] WHERE [USER_ID] = @userId";
        return connection.Query<UserConsentEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: UserGroupMembershipEntity.userCountInGroups.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static List<dynamic> userCountInGroups(IDbConnection connection, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = "SELECT COUNT(m.[USER_ID]) FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID] WHERE u.[REALM_ID] = @realmId AND m.[GROUP_ID] IN @groupIds";
        return connection.Query<dynamic>(sql, new { realmId, groupIds }).ToList();
    }
}
```

FILE: UserGroupMembershipEntity.userGroupMembership.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static List<UserGroupMembershipEntity> userGroupMembership(IDbConnection connection, string userId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] WHERE [USER_ID] = @userId";
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId }).ToList();
    }
}
```

FILE: UserGroupMembershipEntity.userMemberOf.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static List<UserGroupMembershipEntity> userMemberOf(IDbConnection connection, string userId, string groupId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] WHERE [USER_ID] = @userId AND [GROUP_ID] = @groupId";
        return connection.Query<UserGroupMembershipEntity>(sql, new { userId, groupId }).ToList();
    }
}
```

FILE: UserRoleMappingEntity.userHasRole.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static List<UserRoleMappingEntity> userHasRole(IDbConnection connection, string userId, string roleId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_ROLE_MAPPING] WHERE [USER_ID] = @userId AND [ROLE_ID] = @roleId";
        return connection.Query<UserRoleMappingEntity>(sql, new { userId, roleId }).ToList();
    }
}
```

FILE: UserRoleMappingEntity.userRoleMappingIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static List<dynamic> userRoleMappingIds(IDbConnection connection, string userId)
    {
        const string sql = "SELECT [ROLE_ID] FROM [{{schema}}].[USER_ROLE_MAPPING] WHERE [USER_ID] = @userId";
        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: UserRoleMappingEntity.userRoleMappings.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static List<UserRoleMappingEntity> userRoleMappings(IDbConnection connection, string userId)
    {
        const string sql = "SELECT * FROM [{{schema}}].[USER_ROLE_MAPPING] WHERE [USER_ID] = @userId";
        return connection.Query<UserRoleMappingEntity>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is the Java package org.keycloak.models.jpa.entities, since the input has one.",
    "Entity properties are named exactly after the columns they read and typed after the SQL types; Dapper matches them case-insensitively, so no column aliases are needed and queries use SELECT * or explicit column lists only where a join requires r.* / u.*.",
    "Nullability follows the table: NOT NULL columns are non-nullable (bit -> bool, int -> int, varchar -> string), NULL-able columns are nullable (string?, int?, long?, byte[]?). Non-nullable strings are initialised to string.Empty.",
    "Each entity class carries a [Table] attribute with Schema = \"{{schema}}\".",
    "Relationship properties (ManyToOne) are replaced by the foreign-key column they stand on; collections, element collections, equals/hashCode, Key classes and the @Access annotations are not translated.",
    "Columns not mapped by the Java entity (e.g. KEYCLOAK_ROLE.REALM) are not declared; SELECT * ignores them in Dapper.",
    "Only read-only named queries are translated, as the excerpt's notes state; bulk delete, update and insert queries and the element-collection-based query getAllRedirectUrisOfEnabledClients are not present.",
    "Each query method is named as the source query and lives in a class named <query>Query, because a member may not carry the name of its enclosing type.",
    "Queries returning a projection return List<dynamic>; the dynamic rows carry the column name as key (for example ID).",
    "Queries returning a whole entity return List<EntityClass>.",
    "Query parameters keep the source names; Dapper anonymous objects bind them with the same names as the SQL parameters.",
    "Boolean HQL literals true/false become 1/0 in T-SQL bit comparisons.",
    "Hibernate's join without distinct keeps duplicate rows (Hibernate 6 semantics), so getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue do not use DISTINCT.",
    "The implicit join for m.user.realmId in userCountInGroups is an inner join to USER_ENTITY; consent.user.id and similar id-only paths are read from the foreign-key column without a join, which is equivalent under the foreign key constraints.",
    "The rewritten queries of the excerpt are translated as they are written in the rewritten text, including the link.USER_ID-style paths, which are read as the column names.",
    "IN lists are passed as IEnumerable<string> and expanded by Dapper; an empty list is not specially handled.",
    "The like pattern is supplied by the caller for the search parameter, as in the source; getRoleIdsByNameContainingFromIdList builds the pattern in SQL, as the source does.",
    "The default collation of SQL Server governs LIKE and LOWER, as it governs the Hibernate queries on the same database.",
    "The namespace-level file names are <Entity>.cs for entities and <Entity>.<query>.cs for queries.",
    "The Java file headers and excerpt notes are not reproduced in the translation."
  ]
}
```