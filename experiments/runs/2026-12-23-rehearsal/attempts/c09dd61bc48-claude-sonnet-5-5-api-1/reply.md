FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(Name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? Client { get; set; }

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
    public string? Value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT", Schema = "{{schema}}")]
public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? ClientId { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool AlwaysDisplayInConsole { get; set; }

    [Column("SECRET", TypeName = "varchar(255)")]
    public string? Secret { get; set; }

    [Column("REGISTRATION_TOKEN", TypeName = "varchar(255)")]
    public string? RegistrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE", TypeName = "varchar(255)")]
    public string? ClientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int? NotBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool PublicClient { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? Protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool FrontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool FullScopeAllowed { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? RealmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    public ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool SurrogateAuthRequired { get; set; }

    [Column("ROOT_URL", TypeName = "varchar(255)")]
    public string? RootUrl { get; set; }

    [Column("BASE_URL", TypeName = "varchar(255)")]
    public string? BaseUrl { get; set; }

    [Column("MANAGEMENT_URL", TypeName = "varchar(255)")]
    public string? ManagementUrl { get; set; }

    [Column("BEARER_ONLY")]
    public bool BearerOnly { get; set; }

    [Column("CONSENT_REQUIRED")]
    public bool ConsentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED")]
    public bool StandardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED")]
    public bool ImplicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED")]
    public bool DirectAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED")]
    public bool ServiceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT")]
    public int? NodeReRegistrationTimeout { get; set; }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(Name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity? ClientScope { get; set; }

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(2048)")]
    public string? Value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(ClientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(255)")]
    public string ClientScopeId { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string ClientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool DefaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
public class ClientScopeEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? RealmId { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? Protocol { get; set; }

    public ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity? ClientScope { get; set; }

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity? Role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(COMPOSITE), nameof(CHILD_ROLE))]
public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        ParentRole = parentRole;
        ChildRole = childRole;
    }

    [Column("COMPOSITE", TypeName = "varchar(36)")]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity? ParentRole { get; set; }

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey(nameof(CHILD_ROLE))]
    public RoleEntity? ChildRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("CREDENTIAL", Schema = "{{schema}}")]
public class CredentialEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("TYPE", TypeName = "varchar(255)")]
    public string? Type { get; set; }

    [Column("USER_LABEL", TypeName = "varchar(255)")]
    public string? UserLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("SECRET_DATA", TypeName = "varchar(max)")]
    public string? SecretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")]
    public string? CredentialData { get; set; }

    [Column("PRIORITY")]
    public int? Priority { get; set; }

    [Column("SALT", TypeName = "varbinary(16)")]
    public byte[]? Salt { get; set; }

    [Column("VERSION")]
    public int? Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(IdentityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? User { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? RealmId { get; set; }

    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")]
    public string IdentityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")]
    public string? UserId { get; set; }

    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")]
    public string? UserName { get; set; }

    [Column("TOKEN", TypeName = "varchar(max)")]
    public string? Token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ATTRIBUTE", Schema = "{{schema}}")]
public class GroupAttributeEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity? Group { get; set; }

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
public class GroupEntity
{
    /// <summary>
    /// ID set in the PARENT column to mark the group as top level.
    /// </summary>
    public static string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("PARENT_GROUP", TypeName = "varchar(36)")]
    public string ParentId { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? Realm { get; set; }

    [Column("TYPE")]
    public int Type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("ORG_ID", TypeName = "varchar(255)")]
    public string? OrganizationId { get; set; }

    public ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GROUP_ID), nameof(RoleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity? Group { get; set; }

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("PROTOCOL_MAPPER", Schema = "{{schema}}")]
public class ProtocolMapperEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string Protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME", TypeName = "varchar(255)")]
    public string ProtocolMapper { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string? ClientId { get; set; }

    [ForeignKey(nameof(ClientId))]
    public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")]
    public string? ClientScopeId { get; set; }

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity? ClientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("ROLE_ATTRIBUTE", Schema = "{{schema}}")]
public class RoleAttributeEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity? Role { get; set; }

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
public class RoleEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? Name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? Description { get; set; }

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? RealmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool ClientRole { get; set; }

    [Column("CLIENT", TypeName = "varchar(36)")]
    public string? ClientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT", TypeName = "varchar(255)")]
    public string? ClientRealmConstraint { get; set; }

    public List<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ATTRIBUTE", Schema = "{{schema}}")]
public class UserAttributeEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("NAME", TypeName = "varchar(255)")]
    public string Name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? Value { get; set; }

    [Column("LONG_VALUE_HASH", TypeName = "binary(64)")]
    public byte[]? LongValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE", TypeName = "binary(64)")]
    public byte[]? LongValueHashLowerCase { get; set; }

    [Column("LONG_VALUE", TypeName = "nvarchar(max)")]
    public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(ScopeId), nameof(Parameter))]
public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    public UserConsentEntity? UserConsent { get; set; }

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string ScopeId { get; set; } = null!;

    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string Parameter { get; set; } = NOT_AVAILABLE_PARAM;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT", Schema = "{{schema}}")]
public class UserConsentEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity? User { get; set; }

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? ClientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER", TypeName = "varchar(36)")]
    public string? ClientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID", TypeName = "varchar(255)")]
    public string? ExternalClientId { get; set; }

    public ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")]
    public long? CreatedDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? LastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ENTITY", Schema = "{{schema}}")]
public class UserEntity
{
    [Key]
    [Column("ID", TypeName = "varchar(36)")]
    public string Id { get; set; } = null!;

    [Column("USERNAME", TypeName = "nvarchar(255)")]
    public string? Username { get; set; }

    [Column("FIRST_NAME", TypeName = "nvarchar(255)")]
    public string? FirstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? CreatedTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? LastModifiedTimestamp { get; set; }

    [Column("LAST_NAME", TypeName = "nvarchar(255)")]
    public string? LastName { get; set; }

    [Column("EMAIL", TypeName = "varchar(255)")]
    public string? Email { get; set; }

    [Column("ENABLED")]
    public bool Enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool EmailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT", TypeName = "varchar(255)")]
    public string? EmailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? RealmId { get; set; }

    public ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    public ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    public ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK", TypeName = "varchar(255)")]
    public string? FederationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName = "varchar(255)")]
    public string? ServiceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int NotBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(GroupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? User { get; set; }

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string MembershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(Action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? User { get; set; }

    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(RoleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? User { get; set; }

    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string RoleId { get; set; } = null!;
}
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.Id == id && client.RealmId == realm);
    }
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.AlwaysDisplayInConsole == true && client.RealmId == realm)
            .OrderBy(client => client.ClientId)
            .Select(client => client.Id);
    }
}
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQueryable findClientIdByClientId(DbContext ctx, string clientId, string realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm)
            .Select(client => client.Id);
    }
}
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => client.ClientId == clientId && client.RealmId == realm);
    }
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
    {
        return ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.ClientId == clientId && m.DefaultScope == defaultScope)
            .Select(m => m.ClientScopeId);
    }
}
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQueryable getClientScopeIds(DbContext ctx, string realm)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.RealmId == realm)
            .Select(scope => scope.Id);
    }
}
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(s => s.RealmId == realm && s.Protocol == protocol);
    }
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        return ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>().Any(u => cred.UserId == u.Id && u.Id == userId))
            .OrderBy(cred => cred.Priority);
    }
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId);
    }
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.USER_ID == userId && link.IdentityProvider == identityProvider);
    }
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.USER_ID == u.Id
                && link.RealmId == realmId
                && link.IdentityProvider == identityProvider
                && link.UserId == userId));
    }
}
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
    {
        return ctx.Set<GroupAttributeEntity>()
            .Where(attr => attr.Name == name && attr.Value == value);
    }
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQueryable getGroupIdsByParent(DbContext ctx, string realm, string parent)
    {
        return ctx.Set<GroupEntity>()
            .Where(u => u.Realm == realm && u.Type == 0 && u.ParentId == parent)
            .OrderBy(u => u.Name)
            .Select(u => u.Id);
    }
}
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
    {
        return ctx.Set<GroupEntity>()
            .Where(g => g.Realm == realm && g.Type == 0 && parentIds.Contains(g.ParentId))
            .Select(g => g.Id);
    }
}
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId && m.RoleId == roleId);
    }
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId);
    }
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQueryable groupRoleMappingIds(DbContext ctx, string groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.RoleId);
    }
}
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .OrderBy(role => role.Name);
    }
}
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQueryable getClientRoleIds(DbContext ctx, string client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client)
            .Select(role => role.Id);
    }
}
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client);
    }
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQueryable getClientRoleIdByName(DbContext ctx, string name, string client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.Name == name && role.ClientId == client)
            .Select(role => role.Id);
    }
}
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientId == client
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
    }
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.RealmId == realm)
            .OrderBy(role => role.Name);
    }
}
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQueryable getRealmRoleIds(DbContext ctx, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.RealmId == realm)
            .Select(role => role.Id);
    }
}
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.Name == name && role.RealmId == realm);
    }
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string name, string realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.Name == name && role.RealmId == realm)
            .Select(role => role.Id);
    }
}
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.ClientRole == false && role.RealmId == realm
                && (EF.Functions.Like(role.Name!.ToLower(), search)
                    || EF.Functions.Like(role.Description!.ToLower(), search)))
            .OrderBy(role => role.Name);
    }
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => role.RealmId == realm
                && EF.Functions.Like(role.Name!.ToLower(), ("%" + search + "%").ToLower())
                && ids.Contains(role.Id))
            .OrderBy(role => role.Name)
            .Select(role => role.Id);
    }
}
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
    {
        return from r in ctx.Set<RoleEntity>()
               join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.CHILD_ROLE
               where c.COMPOSITE == parentRoleId
               select r;
    }
}
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
    {
        return (from r in ctx.Set<RoleEntity>()
                join c in ctx.Set<CompositeRoleEntity>() on r.Id equals c.CHILD_ROLE
                where parentRoleIds.Contains(c.COMPOSITE)
                select r).Distinct();
    }
}
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId && consent.ClientId == clientId);
    }
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId
                && consent.ClientStorageProvider == clientStorageProvider
                && consent.ExternalClientId == externalClientId);
    }
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId);
    }
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.Username == username && u.RealmId == realmId);
    }
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.Email == email && u.RealmId == realmId);
    }
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.LastName == lastName && u.RealmId == realmId);
    }
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
    }
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
    {
        return from u in ctx.Set<UserEntity>()
               join attr in ctx.Set<UserAttributeEntity>() on u.Id equals attr.UserId
               where u.RealmId == realmId && attr.Name == name && attr.Value == value
               select u;
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
    {
        return from u in ctx.Set<UserEntity>()
               join attr in ctx.Set<UserAttributeEntity>() on u.Id equals attr.UserId
               where u.RealmId == realmId && attr.Name == name && attr.LongValueHash == longValueHash
               select u;
    }
}
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.USER_ID == userId && m.GroupId == groupId);
    }
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => m.USER_ID == userId);
    }
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQueryable userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
    {
        const string sql =
            "SELECT COUNT_BIG(m.[USER_ID]) AS [Value] " +
            "FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m " +
            "INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID] " +
            "WHERE u.[REALM_ID] = @realmId " +
            "AND m.[GROUP_ID] IN (SELECT g.[value] FROM OPENJSON(@groupIds) AS g)";

        var pRealm = new SqlParameter("@realmId", SqlDbType.NVarChar, 4000)
        {
            Value = (object?)realmId ?? DBNull.Value
        };
        var pGroups = new SqlParameter("@groupIds", SqlDbType.NVarChar, -1)
        {
            Value = JsonSerializer.Serialize(groupIds ?? Array.Empty<string>())
        };

        return ctx.Database.SqlQueryRaw<long>(sql, pRealm, pGroups);
    }
}
```

FILE: UserCountInGroupsQuery.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @realmId
AND m.[GROUP_ID] IN (SELECT g.[value] FROM OPENJSON(@groupIds) AS g)
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId && m.RoleId == roleId);
    }
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId);
    }
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQueryable userRoleMappingIds(DbContext ctx, string userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId)
            .Select(m => m.RoleId);
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is the Java package, org.keycloak.models.jpa.entities, in every file. Query methods keep the Java named-query names (lower camel case) and their parameter names. Query classes are named <QueryName>Query.",
    "Java camelCase fields became PascalCase C# properties (realmId -> RealmId). The foreign-key columns of entities with a composite key are scalar properties named like the column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID), because the HQL refers to them that way (link.USER_ID, m.GROUP_ID). Foreign keys outside the key are UserId, GroupId, RoleId, ClientId, ClientScopeId.",
    "I read HQL such as link.USER_ID, m.USER_ID and m.GROUP_ID as the foreign-key column of the @Id @ManyToOne association. I read consent.user.id, c.childRole.id and c.parentRole.id as the foreign-key columns USER_ID, CHILD_ROLE and COMPOSITE.",
    "Every column has an explicit store type (varchar vs nvarchar, lengths, binary(64), varbinary(16), max types) taken from the DDL, so string parameters and comparisons match the columns. Nullability follows the DDL, not the Java primitives: nullable int columns (CREDENTIAL.PRIORITY, CREDENTIAL.VERSION, CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT) are int?, so rows with NULL still materialize.",
    "The @ElementCollection mappings (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, and CLIENT_SCOPE_ROLE_MAPPING as a string set of ClientScopeEntity) are not mapped as properties. No query uses them, and an ISet<string> property would become a JSON column on the owner table, which does not exist. The tables WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING therefore have no entity class. CLIENT_SCOPE_ROLE_MAPPING is mapped through ClientScopeRoleMappingEntity.",
    "The entity logic of the Java classes is not translated: equals/hashCode, @PrePersist/@PreUpdate timestamps, the setters that also set clientRealmConstraint or emailConstraint, UserAttributeEntity value/longValue hashing, the Optional parameter accessor, and the MembershipType enum conversion (MembershipType is a plain string property). The @Version on CREDENTIAL.VERSION is a plain column. Only the default emailConstraint (a random UUID string) is kept. None of this affects reads.",
    "Row ordering is only guaranteed where the HQL has an order by. Inner joins in HQL (join u.attributes, join CompositeRoleEntity c, m.user.realmId) are written as explicit LINQ joins, so duplicates behave as in the HQL. No Distinct is added except in getChildRolesFromParentIds, which has it.",
    "Projection queries (select x.id ...) return the non-generic IQueryable, as the task asks. List parameters ('in :ids') are IEnumerable<string>.",
    "The HQL count query userCountInGroups returns one scalar row, which a LINQ IQueryable cannot do for an empty match. I wrote it as SqlQueryRaw<long> with COUNT_BIG (bigint, like Hibernate's Long count). The statement is in the SQL file and repeated in the C# method. The list parameter is passed as a JSON array and read with OPENJSON, which is available at database compatibility level 160.",
    "Lowercase LIKE searches use EF.Functions.Like(col.ToLower(), pattern). lower(concat('%',:search,'%')) is built as ('%' + search + '%').ToLower(), which EF evaluates in the client as one parameter; with a null search it gives '%%', as SQL CONCAT does.",
    "A null parameter value is not specially treated. With EF C# null semantics (relational null semantics off), a null parameter would match NULL columns, whereas the HQL = comparison would match nothing. I assume callers pass non-null values.",
    "Relationship discovery relies on conventions plus [ForeignKey] on navigations. Inverse collections (UserEntity.Attributes etc.) pair with the single navigation of their type, so no [InverseProperty] is needed. Cascade and fetch settings of the Java mappings (lazy, orphanRemoval, BatchSize) have no effect on these read queries and are not translated.",
    "The SQL for the one SqlQueryRaw uses the placeholder {{schema}} in both the C# string and the .sql file, on the assumption that the replacement is applied to every file."
  ]
}
```