FILE: UserEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ENTITY", Schema = "{{schema}}")]
public class UserEntity
{
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USERNAME", TypeName = "nvarchar(255)")]
    public string? username { get; set; }

    [Column("FIRST_NAME", TypeName = "nvarchar(255)")]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME", TypeName = "nvarchar(255)")]
    public string? lastName { get; set; }

    [Column("EMAIL", TypeName = "varchar(255)")]
    public string? email { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool emailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT", TypeName = "varchar(255)")]
    public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? realmId { get; set; }

    [Column("FEDERATION_LINK", TypeName = "varchar(255)")]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName = "varchar(255)")]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }

    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey("USER_ID")]
    public UserEntity user { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH", TypeName = "binary(64)")]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE", TypeName = "binary(64)")]
    public byte[]? longValueHashLowerCase { get; set; }

    [Column("LONG_VALUE", TypeName = "nvarchar(max)")]
    public string? longValue { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("TYPE", TypeName = "varchar(255)")]
    public string? type { get; set; }

    [Column("USER_LABEL", TypeName = "varchar(255)")]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string? USER_ID { get; set; }

    [ForeignKey("USER_ID")]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA", TypeName = "varchar(max)")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName = "varchar(max)")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int? priority { get; set; }

    [Column("SALT", TypeName = "varbinary(16)")]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck, Column("VERSION")]
    public int? version { get; set; }
}
```
FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey("identityProvider", "USER_ID")]
public class FederatedIdentityEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey("USER_ID")]
    public UserEntity user { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER", TypeName = "varchar(255)")]
    public string identityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID", TypeName = "varchar(255)")]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME", TypeName = "varchar(255)")]
    public string? userName { get; set; }

    [Column("TOKEN", TypeName = "varchar(max)")]
    public string? token { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey("USER_ID")]
    public UserEntity user { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER", TypeName = "varchar(36)")]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID", TypeName = "varchar(255)")]
    public string? externalClientId { get; set; }

    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? lastUpdatedDate { get; set; }
}
```
FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey("USER_CONSENT_ID", "scopeId", "parameter")]
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID", TypeName = "varchar(36)")]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey("USER_CONSENT_ID")]
    public UserConsentEntity userConsent { get; set; } = null!;

    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER", TypeName = "varchar(255)")]
    public string parameter { get; set; } = null!;
}
```
FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey("action", "USER_ID")]
public class UserRequiredActionEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey("USER_ID")]
    public UserEntity user { get; set; } = null!;

    [Column("REQUIRED_ACTION", TypeName = "varchar(255)")]
    public string action { get; set; } = null!;
}
```
FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("roleId", "USER_ID")]
public class UserRoleMappingEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey("USER_ID")]
    public UserEntity user { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(255)")]
    public string roleId { get; set; } = null!;
}
```
FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey("USER_ID", "groupId")]
public class UserGroupMembershipEntity
{
    [Column("USER_ID", TypeName = "varchar(36)")]
    public string USER_ID { get; set; } = null!;

    [ForeignKey("USER_ID")]
    public UserEntity user { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE", TypeName = "varchar(255)")]
    public string membershipType { get; set; } = null!;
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("REALM_ID", TypeName = "varchar(255)")]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool clientRole { get; set; }

    [Column("CLIENT", TypeName = "varchar(36)")]
    public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT", TypeName = "varchar(255)")]
    public string? clientRealmConstraint { get; set; }

    public List<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey("ROLE_ID")]
    public RoleEntity role { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }
}
```
FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey("COMPOSITE", "CHILD_ROLE")]
public class CompositeRoleEntity
{
    [Column("COMPOSITE", TypeName = "varchar(36)")]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey("COMPOSITE")]
    public RoleEntity parentRole { get; set; } = null!;

    [Column("CHILD_ROLE", TypeName = "varchar(36)")]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey("CHILD_ROLE")]
    public RoleEntity childRole { get; set; } = null!;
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
    /// ID set in the PARENT column to mark the group as top level.
    public static string TOP_PARENT_ID = " ";

    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("PARENT_GROUP", TypeName = "varchar(36)")]
    public string parentId { get; set; } = null!;

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realm { get; set; }

    [Column("TYPE")]
    public int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    // The association to OrganizationEntity is outside the excerpt; it is read as the column it stands on.
    [Column("ORG_ID", TypeName = "varchar(255)")]
    public string? organizationId { get; set; }

    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey("GROUP_ID")]
    public GroupEntity group { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(255)")]
    public string? value { get; set; }
}
```
FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("GROUP_ID", "roleId")]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID", TypeName = "varchar(36)")]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey("GROUP_ID")]
    public GroupEntity group { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;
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

    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "nvarchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET", TypeName = "varchar(255)")]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN", TypeName = "varchar(255)")]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE", TypeName = "varchar(255)")]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int? notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool publicClient { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool fullScopeAllowed { get; set; }

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL", TypeName = "varchar(255)")]
    public string? rootUrl { get; set; }

    [Column("BASE_URL", TypeName = "varchar(255)")]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL", TypeName = "varchar(255)")]
    public string? managementUrl { get; set; }

    [Column("BEARER_ONLY")]
    public bool bearerOnly { get; set; }

    [Column("CONSENT_REQUIRED")]
    public bool consentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED")]
    public bool standardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED")]
    public bool implicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED")]
    public bool directAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED")]
    public bool serviceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT")]
    public int? nodeReRegistrationTimeout { get; set; }
}
```
FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("CLIENT_ID", "name")]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey("CLIENT_ID")]
    public ClientEntity client { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "nvarchar(max)")]
    public string? value { get; set; }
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName = "nvarchar(255)")]
    public string? description { get; set; }

    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID", TypeName = "varchar(36)")]
    public string? realmId { get; set; }

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string? protocol { get; set; }

    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
}
```
FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey("SCOPE_ID", "name")]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey("SCOPE_ID")]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(2048)")]
    public string? value { get; set; }
}
```
FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey("clientScopeId", "clientId")]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(255)")]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(255)")]
    public string clientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool defaultScope { get; set; }
}
```
FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("SCOPE_ID", "ROLE_ID")]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID", TypeName = "varchar(36)")]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey("SCOPE_ID")]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey("ROLE_ID")]
    public RoleEntity role { get; set; } = null!;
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
    [Key, Column("ID", TypeName = "varchar(36)")]
    public string id { get; set; } = null!;

    [Column("NAME", TypeName = "varchar(255)")]
    public string name { get; set; } = null!;

    [Column("PROTOCOL", TypeName = "varchar(255)")]
    public string protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME", TypeName = "varchar(255)")]
    public string protocolMapper { get; set; } = null!;

    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string? CLIENT_ID { get; set; }

    [ForeignKey("CLIENT_ID")]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID", TypeName = "varchar(36)")]
    public string? CLIENT_SCOPE_ID { get; set; }

    [ForeignKey("CLIENT_SCOPE_ID")]
    public ClientScopeEntity? clientScope { get; set; }
}
```
FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Table of the element collection "webOrigins" of ClientEntity.
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey("clientId", "value")]
public class WebOriginEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string clientId { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;
}
```
FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Table of the element collection "redirectUris" of ClientEntity.
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey("clientId", "value")]
public class RedirectUriEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string clientId { get; set; } = null!;

    [Column("VALUE", TypeName = "varchar(255)")]
    public string value { get; set; } = null!;
}
```
FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Table of the element collection "scopeMappingIds" of ClientEntity.
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey("clientId", "roleId")]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID", TypeName = "varchar(36)")]
    public string clientId { get; set; } = null!;

    [Column("ROLE_ID", TypeName = "varchar(36)")]
    public string roleId { get; set; } = null!;
}
```
FILE: getClientById.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string id, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.id == id && client.realmId == realm);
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
            .Where(client => client.alwaysDisplayInConsole == true && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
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
            .Where(client => client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
}
```
FILE: findClientByClientId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string clientId, string realm)
        => ctx.Set<ClientEntity>().Where(client => client.clientId == clientId && client.realmId == realm);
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
            .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
}
```
FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQueryable<string> getClientScopeIds(DbContext ctx, string realm)
        => ctx.Set<ClientScopeEntity>()
            .Where(scope => scope.realmId == realm)
            .Select(scope => scope.id);
}
```
FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string realm, string protocol)
        => ctx.Set<ClientScopeEntity>().Where(s => s.realmId == realm && s.protocol == protocol);
}
```
FILE: credentialByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: asks for the user through a correlated exists; the parameter is the user's id.
public static class credentialByUserQuery
{
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string userId)
        => ctx.Set<CredentialEntity>()
            .Where(cred => ctx.Set<UserEntity>().Any(u => cred.USER_ID == u.id && u.id == userId))
            .OrderBy(cred => cred.priority);
}
```
FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string userId)
        => ctx.Set<FederatedIdentityEntity>().Where(link => link.USER_ID == userId);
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
            .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
```
FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
        => ctx.Set<UserEntity>()
            .Where(u => ctx.Set<FederatedIdentityEntity>().Any(link =>
                link.USER_ID == u.id && link.realmId == realmId && link.identityProvider == identityProvider && link.userId == userId));
}
```
FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
        => ctx.Set<GroupAttributeEntity>().Where(attr => attr.name == name && attr.value == value);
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
            .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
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
            .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
}
```
FILE: groupHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class groupHasRoleQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string groupId, string roleId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
```
FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class groupRoleMappingsQuery
{
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>().Where(m => m.GROUP_ID == groupId);
}
```
FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class groupRoleMappingIdsQuery
{
    public static IQueryable<string> groupRoleMappingIds(DbContext ctx, string groupId)
        => ctx.Set<GroupRoleMappingEntity>()
            .Where(m => m.GROUP_ID == groupId)
            .Select(m => m.roleId);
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
            .Where(role => role.clientId == client)
            .OrderBy(role => role.name);
}
```
FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQueryable<string> getClientRoleIds(DbContext ctx, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientId == client)
            .Select(role => role.id);
}
```
FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>().Where(role => role.name == name && role.clientId == client);
}
```
FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQueryable<string> getClientRoleIdByName(DbContext ctx, string name, string client)
        => ctx.Set<RoleEntity>()
            .Where(role => role.name == name && role.clientId == client)
            .Select(role => role.id);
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
            .Where(role => role.clientId == client
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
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
            .Where(role => role.clientRole == false && role.realmId == realm)
            .OrderBy(role => role.name);
}
```
FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQueryable<string> getRealmRoleIds(DbContext ctx, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.realmId == realm)
            .Select(role => role.id);
}
```
FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string name, string realm)
        => ctx.Set<RoleEntity>()
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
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
            .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
            .Select(role => role.id);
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
            .Where(role => role.clientRole == false && role.realmId == realm
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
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
            .Where(role => role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```
FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQueryable<string> getRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
        => ctx.Set<RoleEntity>()
            .Where(role => role.realmId == realm
                && EF.Functions.Like(role.name!.ToLower(), ("%" + search + "%").ToLowerInvariant())
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
}
```
FILE: getChildRoles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string parentRoleId)
        => from r in ctx.Set<RoleEntity>()
           join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
           where c.parentRole.id == parentRoleId
           select r;
}
```
FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
        => (from r in ctx.Set<RoleEntity>()
            join c in ctx.Set<CompositeRoleEntity>() on r.id equals c.childRole.id
            where parentRoleIds.Contains(c.parentRole.id)
            select r).Distinct();
}
```
FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string userId, string clientId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.USER_ID == userId && consent.clientId == clientId);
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
            .Where(consent => consent.USER_ID == userId
                && consent.clientStorageProvider == clientStorageProvider
                && consent.externalClientId == externalClientId);
}
```
FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string userId)
        => ctx.Set<UserConsentEntity>().Where(consent => consent.USER_ID == userId);
}
```
FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string username, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.username == username && u.realmId == realmId);
}
```
FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string email, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.email == email && u.realmId == realmId);
}
```
FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string lastName, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.lastName == lastName && u.realmId == realmId);
}
```
FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
```
FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
        => ctx.Set<UserEntity>().Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
```
FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where u.realmId == realmId && attr.name == name && attr.value == value
           select u;
}
```
FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
        => from u in ctx.Set<UserEntity>()
           from attr in u.attributes
           where u.realmId == realmId && attr.name == name && attr.longValueHash == longValueHash
           select u;
}
```
FILE: userMemberOf.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class userMemberOfQuery
{
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string userId, string groupId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId && m.groupId == groupId);
}
```
FILE: userGroupMembership.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class userGroupMembershipQuery
{
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string userId)
        => ctx.Set<UserGroupMembershipEntity>().Where(m => m.USER_ID == userId);
}
```
FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Scalar count, returned as a one-row query over SQL; the group ids travel as a JSON array read by OPENJSON.
public static class userCountInGroupsQuery
{
    public static IQueryable<int> userCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
        => ctx.Database.SqlQueryRaw<int>(
            "SELECT COUNT(m.[USER_ID]) FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID] WHERE u.[REALM_ID] = {0} AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON({1}) AS j)",
            realmId,
            JsonSerializer.Serialize(groupIds));
}
```
FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT(m.[USER_ID])
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = {0}
  AND m.[GROUP_ID] IN (SELECT j.[value] FROM OPENJSON({1}) AS j)
```
FILE: userHasRole.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class userHasRoleQuery
{
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string userId, string roleId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId && m.roleId == roleId);
}
```
FILE: userRoleMappings.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class userRoleMappingsQuery
{
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>().Where(m => m.USER_ID == userId);
}
```
FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Rewritten in the excerpt: compares the key column and takes the key as the parameter.
public static class userRoleMappingIdsQuery
{
    public static IQueryable<string> userRoleMappingIds(DbContext ctx, string userId)
        => ctx.Set<UserRoleMappingEntity>()
            .Where(m => m.USER_ID == userId)
            .Select(m => m.roleId);
}
```
REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is org.keycloak.models.jpa.entities, the input's package, used as a file-scoped namespace in every file.",
    "Class names and Java field names are kept as property names (lowerCamel). Query methods keep the query names; each query sits in a public static holder class named <query>Query, because a member may not share its enclosing class's name.",
    "Scalar foreign-key properties named after the column (USER_ID, GROUP_ID, ROLE_ID, SCOPE_ID, CLIENT_ID, CLIENT_SCOPE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, ...) were added beside each navigation, because composite keys and the rewritten queries need them; navigations are bound with [ForeignKey].",
    "FEDERATED_USER_ID stays the property userId; the column USER_ID is the new property USER_ID, as the rewritten query text requires.",
    "Element collections of ClientEntity (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING) are mapped as three new keyed entity classes WebOriginEntity, RedirectUriEntity and ScopeMappingEntity, without navigations. Their Set<String> properties are dropped. These classes are registered entity types.",
    "The element collection scopeMappingIds of ClientScopeEntity over CLIENT_SCOPE_ROLE_MAPPING is dropped; the table is mapped by ClientScopeRoleMappingEntity.",
    "CLIENT_AUTH_FLOW_BINDINGS, CLIENT_NODE_REGISTRATIONS and PROTOCOL_MAPPER_CONFIG are not in the given DDL and are left out, as the input leaves them out.",
    "Queries the input leaves out (bulk statements and getAllRedirectUrisOfEnabledClients) are not translated.",
    "Rewritten queries are translated as the input rewrote them, with their parameters in the order of their appearance in the query text.",
    "userCountInGroups returns IQueryable<int> through SqlQueryRaw<int>: the group ids are passed as a JSON array read with OPENJSON, and the query returns one row, as the HQL scalar count does. The SQL is also given as a .sql file.",
    "Nullability follows the DDL: nullable columns map to nullable C# types, so CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY and CREDENTIAL.VERSION are int?, which differs from the Java primitives.",
    "Column types follow the DDL through TypeName (varchar versus nvarchar, binary, varbinary, varchar(max), nvarchar(max)); the Java @Nationalized marks nvarchar.",
    "CredentialEntity's @Version is mapped with [ConcurrencyCheck] on VERSION. This checks the old value but does not increment it, so it only approximates Hibernate's versioning.",
    "Hibernate-only annotations are dropped (@Access, @Fetch, @BatchSize, @Deprecated, @DynamicInsert), as are the lifecycle callbacks (@PrePersist and @PreUpdate, which used the Keycloak Time class), equals and hashCode, and the business accessors (UserAttributeEntity hashing in setValue, UserConsentClientScopeEntity Optional accessor, UserGroupMembershipEntity enum conversion, setEmail, RoleEntity realm and client side effects).",
    "UserGroupMembershipEntity.membershipType is kept as the stored string. KeycloakModelUtils.generateId() is replaced by Guid.NewGuid().ToString() as the initial value of emailConstraint.",
    "The OrganizationEntity association of GroupEntity is read as the column ORG_ID (organizationId string), as the input rewrote it; the foreign keys to REALM and ORG are outside the excerpt and are not mapped.",
    "Composite keys use [PrimaryKey] with the property names; no nested Key classes are used, so every public class of the entity files is an entity type. Constants and the static TOP_PARENT_ID field are not mapped.",
    "Entity mapping declares no indexes, unique constraints or default values; they are read from the existing tables only. NOT NULL reference properties are initialised with null! to satisfy nullable reference types."
  ]
}
```