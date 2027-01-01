FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientId), nameof(Name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string ClientId { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;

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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;
    [Column("NAME", TypeName = "nvarchar(255)")] public string? Name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? Description { get; set; }
    [Column("CLIENT_ID", TypeName = "varchar(255)")] public string? ClientId { get; set; }
    [Column("ENABLED")] public bool Enabled { get; set; }
    [Column("ALWAYS_DISPLAY_IN_CONSOLE")] public bool AlwaysDisplayInConsole { get; set; }
    [Column("SECRET", TypeName = "varchar(255)")] public string? Secret { get; set; }
    [Column("REGISTRATION_TOKEN", TypeName = "varchar(255)")] public string? RegistrationToken { get; set; }
    [Column("CLIENT_AUTHENTICATOR_TYPE", TypeName = "varchar(255)")] public string? ClientAuthenticatorType { get; set; }
    [Column("NOT_BEFORE")] public int? NotBefore { get; set; }
    [Column("PUBLIC_CLIENT")] public bool PublicClient { get; set; }
    [Column("PROTOCOL", TypeName = "varchar(255)")] public string? Protocol { get; set; }
    [Column("FRONTCHANNEL_LOGOUT")] public bool FrontchannelLogout { get; set; }
    [Column("FULL_SCOPE_ALLOWED")] public bool FullScopeAllowed { get; set; }
    [Column("REALM_ID", TypeName = "varchar(36)")] public string? RealmId { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? CreatedTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? LastModifiedTimestamp { get; set; }
    [Column("SURROGATE_AUTH_REQUIRED")] public bool SurrogateAuthRequired { get; set; }
    [Column("ROOT_URL", TypeName = "varchar(255)")] public string? RootUrl { get; set; }
    [Column("BASE_URL", TypeName = "varchar(255)")] public string? BaseUrl { get; set; }
    [Column("MANAGEMENT_URL", TypeName = "varchar(255)")] public string? ManagementUrl { get; set; }
    [Column("BEARER_ONLY")] public bool BearerOnly { get; set; }
    [Column("CONSENT_REQUIRED")] public bool ConsentRequired { get; set; }
    [Column("STANDARD_FLOW_ENABLED")] public bool StandardFlowEnabled { get; set; }
    [Column("IMPLICIT_FLOW_ENABLED")] public bool ImplicitFlowEnabled { get; set; }
    [Column("DIRECT_ACCESS_GRANTS_ENABLED")] public bool DirectAccessGrantsEnabled { get; set; }
    [Column("SERVICE_ACCOUNTS_ENABLED")] public bool ServiceAccountsEnabled { get; set; }
    [Column("NODE_REREG_TIMEOUT")] public int? NodeReRegistrationTimeout { get; set; }

    [InverseProperty(nameof(ClientAttributeEntity.Client))]
    public ICollection<ClientAttributeEntity> Attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.Client))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(Name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string ClientScopeId { get; set; } = null!;

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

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
    [Column("SCOPE_ID", TypeName = "varchar(255)")] public string ClientScopeId { get; set; } = null!;
    [Column("CLIENT_ID", TypeName = "varchar(255)")] public string ClientId { get; set; } = null!;
    [Column("DEFAULT_SCOPE")] public bool DefaultScope { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string? Name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? Description { get; set; }
    [Column("REALM_ID", TypeName = "varchar(36)")] public string? RealmId { get; set; }
    [Column("PROTOCOL", TypeName = "varchar(255)")] public string? Protocol { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.ClientScope))]
    public ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [InverseProperty(nameof(ClientScopeAttributeEntity.ClientScope))]
    public ICollection<ClientScopeAttributeEntity> Attributes { get; set; } = new List<ClientScopeAttributeEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(ClientScopeId), nameof(RoleId))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string ClientScopeId { get; set; } = null!;

    [ForeignKey(nameof(ClientScopeId))]
    public ClientScopeEntity ClientScope { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity Role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(ParentRoleId), nameof(ChildRoleId))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE", TypeName = "varchar(36)")]
    public string ParentRoleId { get; set; } = null!;

    [ForeignKey(nameof(ParentRoleId))]
    public RoleEntity ParentRole { get; set; } = null!;

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
    public string ChildRoleId { get; set; } = null!;

    [ForeignKey(nameof(ChildRoleId))]
    public RoleEntity ChildRole { get; set; } = null!;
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;
    [Column("TYPE", TypeName = "varchar(255)")] public string? Type { get; set; }
    [Column("USER_LABEL", TypeName = "varchar(255)")] public string? UserLabel { get; set; }
    [Column("CREATED_DATE")] public long? CreatedDate { get; set; }
    [Column("USER_ID", TypeName = "varchar(36)")] public string? UserId { get; set; }
    [ForeignKey(nameof(UserId))] public UserEntity? User { get; set; }
    [Column("SECRET_DATA", TypeName = "varchar(max)")] public string? SecretData { get; set; }
    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")] public string? CredentialData { get; set; }
    [Column("PRIORITY")] public int? Priority { get; set; }
    [Column("SALT", TypeName = "varbinary(16)")] public byte[]? Salt { get; set; }
    [ConcurrencyCheck, Column("VERSION")] public int? Version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserEntityId), nameof(IdentityProvider))]
public class FederatedIdentityEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserEntityId { get; set; } = null!;

    [ForeignKey(nameof(UserEntityId))]
    public UserEntity User { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")] public string? RealmId { get; set; }
    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")] public string IdentityProvider { get; set; } = null!;
    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")] public string? UserId { get; set; }
    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")] public string? UserName { get; set; }
    [Column("TOKEN", TypeName = "varchar(max)")] public string? Token { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity Group { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")] public string Name { get; set; } = null!;
    [Column("VALUE", TypeName = "nvarchar(255)")] public string? Value { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;
    [Column("NAME", TypeName = "nvarchar(255)")] public string? Name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? Description { get; set; }
    [Column("PARENT_GROUP", TypeName = "varchar(36)")] public string ParentId { get; set; } = null!;
    [Column("REALM_ID", TypeName = "varchar(36)")] public string? Realm { get; set; }
    [Column("TYPE")] public int Type { get; set; }
    [Column("ORG_ID", TypeName = "varchar(255)")] public string? OrganizationId { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? CreatedTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? LastModifiedTimestamp { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.Group))]
    public ICollection<GroupAttributeEntity> Attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(RoleId))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GroupId { get; set; } = null!;

    [ForeignKey(nameof(GroupId))]
    public GroupEntity Group { get; set; } = null!;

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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;
    [Column("NAME", TypeName = "varchar(255)")] public string Name { get; set; } = null!;
    [Column("PROTOCOL", TypeName = "varchar(255)")] public string Protocol { get; set; } = null!;
    [Column("PROTOCOL_MAPPER_NAME", TypeName = "varchar(255)")] public string ProtocolMapper { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(36)")] public string? ClientId { get; set; }
    [ForeignKey(nameof(ClientId))] public ClientEntity? Client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")] public string? ClientScopeId { get; set; }
    [ForeignKey(nameof(ClientScopeId))] public ClientScopeEntity? ClientScope { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string RoleId { get; set; } = null!;

    [ForeignKey(nameof(RoleId))]
    public RoleEntity Role { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")] public string Name { get; set; } = null!;
    [Column("VALUE", TypeName = "nvarchar(255)")] public string? Value { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;
    [Column("NAME", TypeName = "nvarchar(255)")] public string? Name { get; set; }
    [Column("DESCRIPTION", TypeName = "nvarchar(255)")] public string? Description { get; set; }
    [Column("REALM_ID", TypeName = "varchar(255)")] public string? RealmId { get; set; }
    [Column("CLIENT_ROLE")] public bool ClientRole { get; set; }
    [Column("CLIENT", TypeName = "varchar(36)")] public string? ClientId { get; set; }
    [Column("CLIENT_REALM_CONSTRAINT", TypeName = "varchar(255)")] public string? ClientRealmConstraint { get; set; }

    [InverseProperty(nameof(RoleAttributeEntity.Role))]
    public ICollection<RoleAttributeEntity> Attributes { get; set; } = new List<RoleAttributeEntity>();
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")] public string Name { get; set; } = null!;
    [Column("VALUE", TypeName = "nvarchar(255)")] public string? Value { get; set; }
    [Column("LONG_VALUE_HASH", TypeName = "binary(64)")] public byte[]? LongValueHash { get; set; }
    [Column("LONG_VALUE_HASH_LOWER_CASE", TypeName = "binary(64)")] public byte[]? LongValueHashLowerCase { get; set; }
    [Column("LONG_VALUE", TypeName = "nvarchar(max)")] public string? LongValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserConsentId), nameof(ScopeId), nameof(Parameter))]
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string UserConsentId { get; set; } = null!;

    [ForeignKey(nameof(UserConsentId))]
    public UserConsentEntity UserConsent { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(36)")] public string ScopeId { get; set; } = null!;
    [Column("PARAMETER", TypeName = "varchar(255)")] public string Parameter { get; set; } = null!;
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")] public string? ClientId { get; set; }
    [Column("CLIENT_STORAGE_PROVIDER", TypeName = "varchar(36)")] public string? ClientStorageProvider { get; set; }
    [Column("EXTERNAL_CLIENT_ID", TypeName = "varchar(255)")] public string? ExternalClientId { get; set; }
    [Column("CREATED_DATE")] public long? CreatedDate { get; set; }
    [Column("LAST_UPDATED_DATE")] public long? LastUpdatedDate { get; set; }

    [InverseProperty(nameof(UserConsentClientScopeEntity.UserConsent))]
    public ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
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
    [Key, Column("ID", TypeName = "varchar(36)")] public string Id { get; set; } = null!;
    [Column("USERNAME", TypeName = "nvarchar(255)")] public string? Username { get; set; }
    [Column("FIRST_NAME", TypeName = "nvarchar(255)")] public string? FirstName { get; set; }
    [Column("CREATED_TIMESTAMP")] public long? CreatedTimestamp { get; set; }
    [Column("LAST_MODIFIED_TIMESTAMP")] public long? LastModifiedTimestamp { get; set; }
    [Column("LAST_NAME", TypeName = "nvarchar(255)")] public string? LastName { get; set; }
    [Column("EMAIL", TypeName = "varchar(255)")] public string? Email { get; set; }
    [Column("ENABLED")] public bool Enabled { get; set; }
    [Column("EMAIL_VERIFIED")] public bool EmailVerified { get; set; }
    [Column("EMAIL_CONSTRAINT", TypeName = "varchar(255)")] public string? EmailConstraint { get; set; }
    [Column("REALM_ID", TypeName = "varchar(255)")] public string? RealmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.User))]
    public ICollection<UserAttributeEntity> Attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.User))]
    public ICollection<UserRequiredActionEntity> RequiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.User))]
    public ICollection<CredentialEntity> Credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.User))]
    public ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK", TypeName = "varchar(255)")] public string? FederationLink { get; set; }
    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName = "varchar(255)")] public string? ServiceAccountClientLink { get; set; }
    [Column("NOT_BEFORE")] public int NotBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(GroupId))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")] public string GroupId { get; set; } = null!;
    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")] public string MembershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(Action))]
public class UserRequiredActionEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")] public string Action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(UserId), nameof(RoleId))]
public class UserRoleMappingEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(255)")] public string RoleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(c => c.Id == id && c.RealmId == realm);
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQueryable<string> getAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
        => ctx.Set<ClientEntity>()
            .Where(c => c.AlwaysDisplayInConsole && c.RealmId == realm)
            .OrderBy(c => c.ClientId)
            .Select(c => c.Id);
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQueryable<string> findClientIdByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>()
            .Where(c => c.ClientId == clientId && c.RealmId == realm)
            .Select(c => c.Id);
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>().Where(c => c.ClientId == clientId && c.RealmId == realm);
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>().Where(s => s.RealmId == realm).Select(s => s.Id);
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>().Where(s => s.RealmId == realm && s.Protocol == protocol);
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQueryable<string> clientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
        => ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => m.ClientId == clientId && m.DefaultScope == defaultScope)
            .Select(m => m.ClientScopeId);
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
    {
        var users = ctx.Set<UserEntity>();
        return ctx.Set<CredentialEntity>()
            .Where(cred => users.Any(u => cred.UserId == u.Id && u.Id == userId))
            .OrderBy(cred => cred.Priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>().Where(link => link.UserEntityId == userId);
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
        => ctx.Set<FederatedIdentityEntity>()
            .Where(link => link.UserEntityId == userId && link.IdentityProvider == identityProvider);
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
    {
        var links = ctx.Set<FederatedIdentityEntity>();
        return ctx.Set<UserEntity>()
            .Where(u => links.Any(link => link.UserEntityId == u.Id
                && link.RealmId == realmId
                && link.IdentityProvider == identityProvider
                && link.UserId == userId));
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>().Where(attr => attr.Name == name && attr.Value == value);
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQueryable<string> getGroupIdsByParent(DbContext ctx, string realm, string parent)
        => ctx.Set<GroupEntity>()
            .Where(u => u.Realm == realm && u.Type == 0 && u.ParentId == parent)
            .OrderBy(u => u.Name)
            .Select(u => u.Id);
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQueryable<string> getChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
        => ctx.Set<GroupEntity>()
            .Where(g => g.Realm == realm && g.Type == 0 && parentIds.Contains(g.ParentId))
            .Select(g => g.Id);
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GroupId == groupId && m.RoleId == roleId);
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GroupId == groupId);
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GroupId == groupId).Select(m => m.RoleId);
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(r => r.ClientId == client)
            .OrderBy(r => r.Name);
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>().Where(r => r.ClientId == client).Select(r => r.Id);
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>().Where(r => r.Name == name && r.ClientId == client);
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQueryable<string> getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>().Where(r => r.Name == name && r.ClientId == client).Select(r => r.Id);
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string client, string search)
        => ctx.Set<RoleEntity>()
            .Where(r => r.ClientId == client
                && (EF.Functions.Like(r.Name!.ToLower(), search) || EF.Functions.Like(r.Description!.ToLower(), search)))
            .OrderBy(r => r.Name);
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.ClientRole && r.RealmId == realm)
            .OrderBy(r => r.Name);
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>().Where(r => !r.ClientRole && r.RealmId == realm).Select(r => r.Id);
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>().Where(r => !r.ClientRole && r.Name == name && r.RealmId == realm);
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQueryable<string> getRealmRoleIdByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.ClientRole && r.Name == name && r.RealmId == realm)
            .Select(r => r.Id);
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string realm, string search)
        => ctx.Set<RoleEntity>()
            .Where(r => !r.ClientRole && r.RealmId == realm
                && (EF.Functions.Like(r.Name!.ToLower(), search) || EF.Functions.Like(r.Description!.ToLower(), search)))
            .OrderBy(r => r.Name);
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQueryable<string> getRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(r => r.RealmId == realm && ids.Contains(r.Id))
            .OrderBy(r => r.Name)
            .Select(r => r.Id);
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
    {
        var pattern = $"%{search}%".ToLower();
        return ctx.Set<RoleEntity>()
            .Where(r => r.RealmId == realm
                && EF.Functions.Like(r.Name!.ToLower(), pattern)
                && ids.Contains(r.Id))
            .OrderBy(r => r.Name)
            .Select(r => r.Id);
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
        => ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.Id, c => c.ChildRoleId, (r, c) => new { r, c })
            .Where(x => x.c.ParentRoleId == parentRoleId)
            .Select(x => x.r);
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => ctx.Set<RoleEntity>()
            .Join(ctx.Set<CompositeRoleEntity>(), r => r.Id, c => c.ChildRoleId, (r, c) => new { r, c })
            .Where(x => parentRoleIds.Contains(x.c.ParentRoleId))
            .Select(x => x.r)
            .Distinct();
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.Username == username && u.RealmId == realmId);
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.Email == email && u.RealmId == realmId);
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.LastName == lastName && u.RealmId == realmId);
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.FirstName == first && u.LastName == last && u.RealmId == realmId);
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.ServiceAccountClientLink == clientInternalId && u.RealmId == realmId);
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
        => ctx.Set<UserEntity>()
            .Join(ctx.Set<UserAttributeEntity>(), u => u.Id, attr => attr.UserId, (u, attr) => new { u, attr })
            .Where(x => x.u.RealmId == realmId && x.attr.Name == name && x.attr.Value == value)
            .Select(x => x.u);
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
        => ctx.Set<UserEntity>()
            .Join(ctx.Set<UserAttributeEntity>(), u => u.Id, attr => attr.UserId, (u, attr) => new { u, attr })
            .Where(x => x.u.RealmId == realmId && x.attr.Name == name && x.attr.LongValueHash == longValueHash)
            .Select(x => x.u);
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.UserId == userId && consent.ClientId == clientId);
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
        => ctx.Set<UserConsentEntity>()
            .Where(consent => consent.UserId == userId
                && consent.ClientStorageProvider == clientStorageProvider
                && consent.ExternalClientId == externalClientId);
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.UserId == userId);
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.UserId == userId && m.GroupId == groupId);
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.UserId == userId);
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQueryable<int> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
    {
        const string sql = "SELECT COUNT(m.[USER_ID]) FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID] WHERE u.[REALM_ID] = @realmId AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON(@groupIds) AS j)";
        return ctx.Database.SqlQueryRaw<int>(
            sql,
            new SqlParameter("realmId", realmId),
            new SqlParameter("groupIds", JsonSerializer.Serialize(groupIds)));
    }
}
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.UserId == userId && m.RoleId == roleId);
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.UserId == userId);
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQueryable<string> userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.UserId == userId).Select(m => m.RoleId);
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT(m.[USER_ID])
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @realmId
  AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON(@groupIds) AS j);
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as the input package: namespace org.keycloak.models.jpa.entities; in all entity and query files.",
    "{{schema}} is written literally as Schema in every Table attribute and in the SQL text.",
    "CLR types follow the database: columns that allow NULL are nullable (for example CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION, the bigint timestamps), so NULL rows load; NOT NULL columns keep non-nullable types.",
    "Column type names are set to the database types (varchar, nvarchar, varchar(max), nvarchar(max), binary(64), varbinary(16)) so that parameters and comparisons use the column's own type.",
    "Foreign-key scalar properties are named <navigation name>Id (ClientId, UserId, GroupId, RoleId, ClientScopeId, ParentRoleId, ChildRoleId, UserConsentId). In FederatedIdentityEntity the foreign key to the user is UserEntityId, because the Java field userId (FEDERATED_USER_ID) keeps the name UserId.",
    "Four named queries in the input refer to attributes that do not exist in their entities (USER_ID in FederatedIdentityEntity, GroupRoleMappingEntity, UserGroupMembershipEntity and UserRoleMappingEntity). They are translated to the intended foreign key: USER_ID to UserEntityId or UserId, GROUP_ID to GroupId.",
    "Composite keys use [PrimaryKey]; the nested Key classes of the input are not translated because EF Core does not need them.",
    "Element collections of strings (ClientEntity.webOrigins, redirectUris, ClientScopeEntity.scopeMappingIds) are not mapped: attributes alone cannot map scalar collections to their own tables. Therefore the tables WEB_ORIGINS, REDIRECT_URIS and SCOPE_MAPPING are not mapped. CLIENT_SCOPE_ROLE_MAPPING stays mapped by ClientScopeRoleMappingEntity.",
    "Not translated because attributes cannot express them: @PrePersist and @PreUpdate callbacks, the custom getters and setters (UserAttributeEntity.value and longValue logic, UserConsentClientScopeEntity Optional parameter, UserGroupMembershipEntity enum conversion), the initializer of emailConstraint, @Fetch and @BatchSize, and the unique constraints. The constant NOT_AVAILABLE_PARAM is kept as a const.",
    "@Version is mapped with [ConcurrencyCheck] on CREDENTIAL.VERSION.",
    "userCountInGroups returns IQueryable<int> through SqlQueryRaw<int> with the SQL in userCountInGroups.sql; the group id list is passed as a JSON array parsed by OPENJSON. The Java count type Long becomes int, which is what SQL Server COUNT returns.",
    "getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue join the attributes without Distinct, so duplicate user rows appear as they do in Hibernate.",
    "LIKE patterns keep lower() on both sides as in the input; the CI collation makes this equivalent.",
    "Relational null semantics are off as the caller fixes them: when a query parameter is null, EF Core matches rows whose column is NULL, while Hibernate's = :param matches nothing. The translations add no guard against this, so callers should not pass null for these parameters.",
    "Each query class is named <queryName>Query, the method keeps the query name, and each file is named <queryName>.cs.",
    "Queries use ctx.Set and the navigation or foreign-key properties; no lazy loading, no proxies and no Include are assumed.",
    "Navigations that have no foreign key in the database (for example CLIENT_SCOPE_ROLE_MAPPING.ROLE_ID and GROUP_ROLE_MAPPING.ROLE_ID) are mapped as in the input; EF Core does not need a database constraint for them."
  ]
}
```