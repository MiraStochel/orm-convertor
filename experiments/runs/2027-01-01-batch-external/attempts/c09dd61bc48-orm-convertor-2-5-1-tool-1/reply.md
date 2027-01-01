FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string CLIENT_ID { get; set; }

    [Column("NAME", TypeName="varchar")]
    [MaxLength(255)]
    public required string name { get; set; }

    [Column("VALUE", TypeName="nvarchar")]
    public string? value { get; set; }

    [ForeignKey("CLIENT_ID")]
    public required ClientEntity client { get; set; }

}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT", Schema = "{{schema}}")]
[Index(nameof(realmId), nameof(clientId), IsUnique = true, Name = "UK_B71CJLBENV945RB6GCON438AT")]
public class ClientEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("CLIENT_ID", TypeName="varchar")]
    [MaxLength(255)]
    public string? clientId { get; set; }

    [Column("ENABLED", TypeName="bit")]
    public required bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE", TypeName="bit")]
    public required bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET", TypeName="varchar")]
    [MaxLength(255)]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN", TypeName="varchar")]
    [MaxLength(255)]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE", TypeName="varchar")]
    [MaxLength(255)]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE", TypeName="int")]
    public required int notBefore { get; set; }

    [Column("PUBLIC_CLIENT", TypeName="bit")]
    public required bool publicClient { get; set; }

    [Column("PROTOCOL", TypeName="varchar")]
    [MaxLength(255)]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT", TypeName="bit")]
    public required bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED", TypeName="bit")]
    public required bool fullScopeAllowed { get; set; }

    [Column("REALM_ID", TypeName="varchar")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP", TypeName="bigint")]
    public long? createdTimestamp { get; private set; }

    [Column("LAST_MODIFIED_TIMESTAMP", TypeName="bigint")]
    public long? lastModifiedTimestamp { get; private set; }

    [Column("SURROGATE_AUTH_REQUIRED", TypeName="bit")]
    public required bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL", TypeName="varchar")]
    [MaxLength(255)]
    public string? rootUrl { get; set; }

    [Column("BASE_URL", TypeName="varchar")]
    [MaxLength(255)]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL", TypeName="varchar")]
    [MaxLength(255)]
    public string? managementUrl { get; set; }

    [Column("BEARER_ONLY", TypeName="bit")]
    public required bool bearerOnly { get; set; }

    [Column("CONSENT_REQUIRED", TypeName="bit")]
    public required bool consentRequired { get; set; }

    [Column("STANDARD_FLOW_ENABLED", TypeName="bit")]
    public required bool standardFlowEnabled { get; set; }

    [Column("IMPLICIT_FLOW_ENABLED", TypeName="bit")]
    public required bool implicitFlowEnabled { get; set; }

    [Column("DIRECT_ACCESS_GRANTS_ENABLED", TypeName="bit")]
    public required bool directAccessGrantsEnabled { get; set; }

    [Column("SERVICE_ACCOUNTS_ENABLED", TypeName="bit")]
    public required bool serviceAccountsEnabled { get; set; }

    [Column("NODE_REREG_TIMEOUT", TypeName="int")]
    public required int nodeReRegistrationTimeout { get; set; }

    public required List<ClientAttributeEntity> attributes { get; set; }

    public required List<ProtocolMapperEntity> protocolMappers { get; set; }

}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(name))]
public class ClientScopeAttributeEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string SCOPE_ID { get; set; }

    [Column("NAME", TypeName="varchar")]
    [MaxLength(255)]
    public required string name { get; set; }

    [Column("VALUE", TypeName="varchar")]
    [MaxLength(2048)]
    public string? value { get; set; }

    [ForeignKey("SCOPE_ID")]
    public required ClientScopeEntity clientScope { get; set; }

}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientScopeId), nameof(clientId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID", TypeName="varchar")]
    [MaxLength(255)]
    public required string clientScopeId { get; set; }

    [Column("CLIENT_ID", TypeName="varchar")]
    [MaxLength(255)]
    public required string clientId { get; set; }

    [Column("DEFAULT_SCOPE", TypeName="bit")]
    public required bool defaultScope { get; set; }

}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
[Index(nameof(realmId), nameof(name), IsUnique = true, Name = "UK_CLI_SCOPE")]
public class ClientScopeEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME", TypeName="varchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("REALM_ID", TypeName="varchar")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("PROTOCOL", TypeName="varchar")]
    [MaxLength(255)]
    public string? protocol { get; set; }

    public required List<ProtocolMapperEntity> protocolMappers { get; set; }

    public required List<ClientScopeAttributeEntity> attributes { get; set; }

}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string SCOPE_ID { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string ROLE_ID { get; set; }

    [ForeignKey("SCOPE_ID")]
    public required ClientScopeEntity clientScope { get; set; }

    [ForeignKey("ROLE_ID")]
    public required RoleEntity role { get; set; }

}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(COMPOSITE), nameof(CHILD_ROLE))]
public class CompositeRoleEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string COMPOSITE { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string CHILD_ROLE { get; set; }

    [ForeignKey("COMPOSITE")]
    public required RoleEntity parentRole { get; set; }

    [ForeignKey("CHILD_ROLE")]
    public required RoleEntity childRole { get; set; }

}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CREDENTIAL", Schema = "{{schema}}")]
public class CredentialEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("TYPE", TypeName="varchar")]
    [MaxLength(255)]
    public string? type { get; set; }

    [Column("USER_LABEL", TypeName="varchar")]
    [MaxLength(255)]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE", TypeName="bigint")]
    public long? createdDate { get; set; }

    [Column("SECRET_DATA", TypeName="varchar")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA", TypeName="varchar")]
    public string? credentialData { get; set; }

    [Column("PRIORITY", TypeName="int")]
    public required int priority { get; set; }

    [Column("SALT", TypeName="varbinary")]
    [MaxLength(16)]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION", TypeName="int")]
    public required int version { get; set; }

    [Column("USER_ID")]
    public string? userid { get; set; }

    [ForeignKey("userid")]
    public UserEntity? user { get; set; }

}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(identityProvider))]
public class FederatedIdentityEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("IDENTITY_PROVIDER", TypeName="varchar")]
    [MaxLength(255)]
    public required string identityProvider { get; set; }

    [Column("REALM_ID", TypeName="varchar")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("FEDERATED_USER_ID", TypeName="varchar")]
    [MaxLength(255)]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME", TypeName="varchar")]
    [MaxLength(255)]
    public string? userName { get; set; }

    [Column("TOKEN", TypeName="varchar")]
    public string? token { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("GROUP_ATTRIBUTE", Schema = "{{schema}}")]
public class GroupAttributeEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Required]
    [Column("NAME", TypeName="varchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("VALUE", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? value { get; set; }

    [Column("GROUP_ID")]
    public string? groupid { get; set; }

    [ForeignKey("groupid")]
    public GroupEntity? group { get; set; }

}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
[Index(nameof(realm), nameof(parentId), nameof(name), IsUnique = true, Name = "SIBLING_NAMES")]
public class GroupEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Required]
    [Column("PARENT_GROUP", TypeName="varchar")]
    [MaxLength(36)]
    public string? parentId { get; set; }

    [Column("REALM_ID", TypeName="varchar")]
    [MaxLength(36)]
    public string? realm { get; set; }

    [Column("TYPE", TypeName="int")]
    public required int type { get; set; }

    [Column("CREATED_TIMESTAMP", TypeName="bigint")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP", TypeName="bigint")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("ORG_ID", TypeName="varchar")]
    [MaxLength(255)]
    public string? organizationId { get; set; }

    public required List<GroupAttributeEntity> attributes { get; set; }

}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(GROUP_ID), nameof(roleId))]
public class GroupRoleMappingEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string GROUP_ID { get; set; }

    [Column("ROLE_ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string roleId { get; set; }

    [ForeignKey("GROUP_ID")]
    public required GroupEntity group { get; set; }

}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("PROTOCOL_MAPPER", Schema = "{{schema}}")]
public class ProtocolMapperEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Required]
    [Column("NAME", TypeName="varchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Required]
    [Column("PROTOCOL", TypeName="varchar")]
    [MaxLength(255)]
    public string? protocol { get; set; }

    [Required]
    [Column("PROTOCOL_MAPPER_NAME", TypeName="varchar")]
    [MaxLength(255)]
    public string? protocolMapper { get; set; }

    [Column("CLIENT_ID")]
    public string? clientid { get; set; }

    [ForeignKey("clientid")]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    public string? clientScopeid { get; set; }

    [ForeignKey("clientScopeid")]
    public ClientScopeEntity? clientScope { get; set; }

}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ROLE_ATTRIBUTE", Schema = "{{schema}}")]
public class RoleAttributeEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Required]
    [Column("NAME", TypeName="varchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("VALUE", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? value { get; set; }

    [Column("ROLE_ID")]
    public string? roleid { get; set; }

    [ForeignKey("roleid")]
    public RoleEntity? role { get; set; }

}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
[Index(nameof(name), nameof(clientRealmConstraint), IsUnique = true, Name = "UK_J3RWUVD56ONTGSUHOGM184WW2-2")]
public class RoleEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("NAME", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("REALM_ID", TypeName="varchar")]
    [MaxLength(255)]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE", TypeName="bit")]
    public required bool clientRole { get; set; }

    [Column("CLIENT", TypeName="varchar")]
    [MaxLength(36)]
    public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT", TypeName="varchar")]
    [MaxLength(36)]
    public string? clientRealmConstraint { get; set; }

    public required List<RoleAttributeEntity> attributes { get; set; }

}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_ATTRIBUTE", Schema = "{{schema}}")]
public class UserAttributeEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Required]
    [Column("NAME", TypeName="varchar")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("VALUE", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH", TypeName="binary")]
    [MaxLength(64)]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE", TypeName="binary")]
    [MaxLength(64)]
    public byte[]? longValueHashLowerCase { get; set; }

    [Column("LONG_VALUE", TypeName="nvarchar")]
    public string? longValue { get; set; }

    [Column("USER_ID")]
    public string? userid { get; set; }

    [ForeignKey("userid")]
    public UserEntity? user { get; set; }

}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string USER_CONSENT_ID { get; set; }

    [Column("SCOPE_ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string scopeId { get; set; }

    [Column("PARAMETER", TypeName="varchar")]
    [MaxLength(255)]
    public required string parameter { get; set; }

    [ForeignKey("USER_CONSENT_ID")]
    public required UserConsentEntity userConsent { get; set; }

}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_CONSENT", Schema = "{{schema}}")]
[Index(nameof(userid), nameof(clientId), IsUnique = true)]
[Index(nameof(clientId), nameof(clientStorageProvider), nameof(externalClientId), nameof(userid), IsUnique = true, Name = "UK_JKUWUVD56ONTGSUHOGM8UEWRT")]
public class UserConsentEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("CLIENT_ID", TypeName="varchar")]
    [MaxLength(255)]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER", TypeName="varchar")]
    [MaxLength(36)]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID", TypeName="varchar")]
    [MaxLength(255)]
    public string? externalClientId { get; set; }

    [Column("CREATED_DATE", TypeName="bigint")]
    public long? createdDate { get; set; }

    [Column("LAST_UPDATED_DATE", TypeName="bigint")]
    public long? lastUpdatedDate { get; set; }

    [Column("USER_ID")]
    public string? userid { get; set; }

    [ForeignKey("userid")]
    public UserEntity? user { get; set; }

    public required List<UserConsentClientScopeEntity> grantedClientScopes { get; set; }

}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_ENTITY", Schema = "{{schema}}")]
[Index(nameof(realmId), nameof(username), IsUnique = true, Name = "UK_RU8TT6T700S9V50BU18WS5HA6")]
[Index(nameof(realmId), nameof(emailConstraint), IsUnique = true, Name = "UK_DYKN684SL8UP1CRFEI6ECKHD7")]
public class UserEntity
{
    [Key]
    [Column("ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string id { get; set; }

    [Column("USERNAME", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? username { get; set; }

    [Column("FIRST_NAME", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP", TypeName="bigint")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP", TypeName="bigint")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME", TypeName="nvarchar")]
    [MaxLength(255)]
    public string? lastName { get; set; }

    [Column("EMAIL", TypeName="varchar")]
    [MaxLength(255)]
    public string? email { get; private set; }

    [Column("ENABLED", TypeName="bit")]
    public required bool enabled { get; set; }

    [Column("EMAIL_VERIFIED", TypeName="bit")]
    public required bool emailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT", TypeName="varchar")]
    [MaxLength(255)]
    public string? emailConstraint { get; set; }

    [Column("REALM_ID", TypeName="varchar")]
    [MaxLength(255)]
    public string? realmId { get; set; }

    [Column("FEDERATION_LINK", TypeName="varchar")]
    [MaxLength(255)]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK", TypeName="varchar")]
    [MaxLength(255)]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE", TypeName="int")]
    public required int notBefore { get; set; }

    public required List<UserAttributeEntity> attributes { get; set; }

    public required List<UserRequiredActionEntity> requiredActions { get; set; }

    public required List<CredentialEntity> credentials { get; set; }

    public required List<FederatedIdentityEntity> federatedIdentities { get; set; }

}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(groupId))]
public class UserGroupMembershipEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("GROUP_ID", TypeName="varchar")]
    [MaxLength(36)]
    public required string groupId { get; set; }

    [Required]
    [Column("MEMBERSHIP_TYPE", TypeName="varchar")]
    [MaxLength(255)]
    public string? membershipType { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(action))]
public class UserRequiredActionEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("REQUIRED_ACTION", TypeName="varchar")]
    [MaxLength(255)]
    public required string action { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_ID), nameof(roleId))]
public class UserRoleMappingEntity
{
    [Column(TypeName="varchar")]
    [MaxLength(36)]
    public required string USER_ID { get; set; }

    [Column("ROLE_ID", TypeName="varchar")]
    [MaxLength(255)]
    public required string roleId { get; set; }

    [ForeignKey("USER_ID")]
    public required UserEntity user { get; set; }

}
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
public static IQueryable<ClientEntity> GetClientById(DbContext ctx, string id, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.id == id && client.realmId == realm);
}
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
public static IQueryable GetAlwaysDisplayInConsoleClients(DbContext ctx, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.alwaysDisplayInConsole == true && client.realmId == realm)
        .OrderBy(client => client.clientId)
        .Select(client => new { id = client.id });
}
}
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
public static IQueryable FindClientIdByClientId(DbContext ctx, string clientId, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.clientId == clientId && client.realmId == realm)
        .Select(client => new { id = client.id });
}
}
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
public static IQueryable<ClientEntity> FindClientByClientId(DbContext ctx, string clientId, string realm)
{
    return ctx.Set<ClientEntity>()
        .Where(client => client.clientId == clientId && client.realmId == realm);
}
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
public static IQueryable ClientScopeClientMappingIdsByClient(DbContext ctx, string clientId, bool defaultScope)
{
    return ctx.Set<ClientScopeClientMappingEntity>()
        .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
        .Select(m => new { clientScopeId = m.clientScopeId });
}
}
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
public static IQueryable GetClientScopeIds(DbContext ctx, string realm)
{
    return ctx.Set<ClientScopeEntity>()
        .Where(scope => scope.realmId == realm)
        .Select(scope => new { id = scope.id });
}
}
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
public static IQueryable<ClientScopeEntity> GetClientScopesByProtocol(DbContext ctx, string realm, string protocol)
{
    return ctx.Set<ClientScopeEntity>()
        .Where(S => S.realmId == realm && S.protocol == protocol);
}
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
public static IQueryable<CredentialEntity> CredentialByUser(DbContext ctx, string userId)
{
    return ctx.Set<CredentialEntity>()
        .Where(cred => ctx.Set<UserEntity>().Where(u => cred.userid == u.id && u.id == userId).Any())
        .OrderBy(cred => cred.priority);
}
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUser(DbContext ctx, string userId)
{
    return ctx.Set<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId);
}
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUserAndProvider(DbContext ctx, string userId, string identityProvider)
{
    return ctx.Set<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
public static IQueryable<UserEntity> FindUserByFederatedIdentityAndRealm(DbContext ctx, string realmId, string identityProvider, string userId)
{
    return ctx.Set<UserEntity>()
        .Where(u => ctx.Set<FederatedIdentityEntity>().Where(link => link.USER_ID == u.id && link.realmId == realmId && link.identityProvider == identityProvider && link.userId == userId).Any());
}
}
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
public static IQueryable<GroupAttributeEntity> GetGroupAttributesByNameAndValue(DbContext ctx, string name, string value)
{
    return ctx.Set<GroupAttributeEntity>()
        .Where(attr => attr.name == name && attr.value == value);
}
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
public static IQueryable GetGroupIdsByParent(DbContext ctx, string realm, string parent)
{
    return ctx.Set<GroupEntity>()
        .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
        .OrderBy(u => u.name)
        .Select(u => new { id = u.id });
}
}
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
public static IQueryable GetChildGroupIdsByParentIds(DbContext ctx, string realm, IEnumerable<string> parentIds)
{
    return ctx.Set<GroupEntity>()
        .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
        .Select(g => new { id = g.id });
}
}
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupHasRole(DbContext ctx, string groupId, string roleId)
{
    return ctx.Set<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupRoleMappings(DbContext ctx, string groupId)
{
    return ctx.Set<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId);
}
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
public static IQueryable GroupRoleMappingIds(DbContext ctx, string groupId)
{
    return ctx.Set<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId)
        .Select(m => new { roleId = m.roleId });
}
}
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
public static IQueryable<RoleEntity> GetClientRoles(DbContext ctx, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientId == client)
        .OrderBy(role => role.name);
}
}
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
public static IQueryable GetClientRoleIds(DbContext ctx, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientId == client)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
public static IQueryable<RoleEntity> GetClientRoleByName(DbContext ctx, string name, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.name == name && role.clientId == client);
}
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
public static IQueryable GetClientRoleIdByName(DbContext ctx, string name, string client)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.name == name && role.clientId == client)
        .Select(role => new { id = role.id });
}
}
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
public static IQueryable<RoleEntity> SearchForClientRoles(DbContext ctx, string client, string search)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientId == client && (EF.Functions.Like(role.name.ToLower(), search) || EF.Functions.Like(role.description.ToLower(), search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
public static IQueryable<RoleEntity> GetRealmRoles(DbContext ctx, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm)
        .OrderBy(role => role.name);
}
}
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
public static IQueryable GetRealmRoleIds(DbContext ctx, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
public static IQueryable<RoleEntity> GetRealmRoleByName(DbContext ctx, string name, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
}
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
public static IQueryable GetRealmRoleIdByName(DbContext ctx, string name, string realm)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
        .Select(role => new { id = role.id });
}
}
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
public static IQueryable<RoleEntity> SearchForRealmRoles(DbContext ctx, string realm, string search)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm && (EF.Functions.Like(role.name.ToLower(), search) || EF.Functions.Like(role.description.ToLower(), search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
public static IQueryable GetRoleIdsFromIdList(DbContext ctx, string realm, IEnumerable<string> ids)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.realmId == realm && ids.Contains(role.id))
        .OrderBy(role => role.name)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
public static IQueryable GetRoleIdsByNameContainingFromIdList(DbContext ctx, string realm, string search, IEnumerable<string> ids)
{
    return ctx.Set<RoleEntity>()
        .Where(role => role.realmId == realm && EF.Functions.Like(role.name.ToLower(), ("%" + search + "%").ToLower()) && ids.Contains(role.id))
        .OrderBy(role => role.name)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
public static IQueryable<RoleEntity> GetChildRoles(DbContext ctx, string parentRoleId)
{
    return ctx.Set<RoleEntity>()
        .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
        .Where(t => t.c.COMPOSITE == parentRoleId)
        .Select(t => t.r)
        .Distinct();
}
}
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
public static IQueryable<RoleEntity> GetChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
{
    return ctx.Set<RoleEntity>()
        .Join(ctx.Set<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
        .Where(t => parentRoleIds.Contains(t.c.COMPOSITE))
        .Select(t => t.r)
        .Distinct();
}
}
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndClient(DbContext ctx, string userId, string clientId)
{
    return ctx.Set<UserConsentEntity>()
        .Where(consent => consent.userid == userId && consent.clientId == clientId);
}
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndExternalClient(DbContext ctx, string userId, string clientStorageProvider, string externalClientId)
{
    return ctx.Set<UserConsentEntity>()
        .Where(consent => consent.userid == userId && consent.clientStorageProvider == clientStorageProvider && consent.externalClientId == externalClientId);
}
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
public static IQueryable<UserConsentEntity> UserConsentsByUser(DbContext ctx, string userId)
{
    return ctx.Set<UserConsentEntity>()
        .Where(consent => consent.userid == userId);
}
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
public static IQueryable<UserEntity> GetRealmUserByUsername(DbContext ctx, string username, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.username == username && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
public static IQueryable<UserEntity> GetRealmUserByEmail(DbContext ctx, string email, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.email == email && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
public static IQueryable<UserEntity> GetRealmUserByLastName(DbContext ctx, string lastName, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.lastName == lastName && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
public static IQueryable<UserEntity> GetRealmUserByFirstLastName(DbContext ctx, string first, string last, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
public static IQueryable<UserEntity> GetRealmUserByServiceAccount(DbContext ctx, string clientInternalId, string realmId)
{
    return ctx.Set<UserEntity>()
        .Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndValue(DbContext ctx, string realmId, string name, string value)
{
    return ctx.Set<UserEntity>()
        .Join(ctx.Set<UserAttributeEntity>(), u => u.id, attr => attr.userid, (u, attr) => new { u, attr })
        .Where(t => t.u.realmId == realmId && t.attr.name == name && t.attr.value == value)
        .Select(t => t.u)
        .Distinct();
}
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndLongValue(DbContext ctx, string realmId, string name, byte[] longValueHash)
{
    return ctx.Set<UserEntity>()
        .Join(ctx.Set<UserAttributeEntity>(), u => u.id, attr => attr.userid, (u, attr) => new { u, attr })
        .Where(t => t.u.realmId == realmId && t.attr.name == name && t.attr.longValueHash == longValueHash)
        .Select(t => t.u)
        .Distinct();
}
}
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
public static IQueryable<UserGroupMembershipEntity> UserMemberOf(DbContext ctx, string userId, string groupId)
{
    return ctx.Set<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId && m.groupId == groupId);
}
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
public static IQueryable<UserGroupMembershipEntity> UserGroupMembership(DbContext ctx, string userId)
{
    return ctx.Set<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
public static IQueryable UserCountInGroups(DbContext ctx, string realmId, IEnumerable<string> groupIds)
{
    return ctx.Set<UserGroupMembershipEntity>()
        .Join(ctx.Set<UserEntity>(), m => m.USER_ID, m_user => m_user.id, (m, m_user) => new { m, m_user })
        .Where(t => t.m_user.realmId == realmId && groupIds.Contains(t.m.groupId))
        .GroupBy(t => 1)
        .Select(g => new { USER_ID = (int?)(g.Count(t => t.m.USER_ID != null)) })
        .DefaultIfEmpty()
        .Select(r => new { USER_ID = r.USER_ID ?? 0 });
}
}
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
public static IQueryable<UserRoleMappingEntity> UserHasRole(DbContext ctx, string userId, string roleId)
{
    return ctx.Set<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId && m.roleId == roleId);
}
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
public static IQueryable<UserRoleMappingEntity> UserRoleMappings(DbContext ctx, string userId)
{
    return ctx.Set<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
public static IQueryable UserRoleMappingIds(DbContext ctx, string userId)
{
    return ctx.Set<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId)
        .Select(m => new { roleId = m.roleId });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (ClientAttributeEntity.client, unit ClientAttributeEntity.java, artifact JavaEntity): @Id on the relation 'client' (derived identity) is read as its join column(s) 'CLIENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.webOrigins, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.redirectUris, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.scopeMappingIds, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.id, unit ClientEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeAttributeEntity.clientScope, unit ClientScopeAttributeEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new HashSet<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientScopeEntity.id, unit ClientScopeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeRoleMappingEntity.clientScope, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeRoleMappingEntity.role, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'role' (derived identity) is read as its join column(s) 'ROLE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.parentRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'parentRole' (derived identity) is read as its join column(s) 'COMPOSITE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.childRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'childRole' (derived identity) is read as its join column(s) 'CHILD_ROLE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CredentialEntity.id, unit CredentialEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (CredentialEntity.salt, unit CredentialEntity.java, artifact JavaEntity): The annotation @Deprecated has no counterpart in the intermediate representation and was dropped.",
    "Loss (FederatedIdentityEntity.user, unit FederatedIdentityEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (GroupAttributeEntity.id, unit GroupAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (GroupEntity.id, unit GroupEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupRoleMappingEntity.group, unit GroupRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'group' (derived identity) is read as its join column(s) 'GROUP_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ProtocolMapperEntity.id, unit ProtocolMapperEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleAttributeEntity.id, unit RoleAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (RoleEntity.id, unit RoleEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserAttributeEntity.id, unit UserAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentClientScopeEntity.userConsent, unit UserConsentClientScopeEntity.java, artifact JavaEntity): @Id on the relation 'userConsent' (derived identity) is read as its join column(s) 'USER_CONSENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserConsentEntity.id, unit UserConsentEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.emailConstraint, unit UserEntity.java, artifact JavaEntity): The initializer 'KeycloakModelUtils.generateId()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.id, unit UserEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserGroupMembershipEntity.user, unit UserGroupMembershipEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRequiredActionEntity.user, unit UserRequiredActionEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRoleMappingEntity.user, unit UserRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Supplied (ClientAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.CLIENT_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.CLIENT_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.CLIENT_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.name): Assigned generation supplied by the database catalog: 'NAME' of '{{schema}}.CLIENT_ATTRIBUTES' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.id): Length 36 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.description): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientId): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.enabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.alwaysDisplayInConsole): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.secret): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.secret): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.secret): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.registrationToken): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.registrationToken): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.registrationToken): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientAuthenticatorType): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientAuthenticatorType): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientAuthenticatorType): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.notBefore): Database type Integer supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Conflict (ClientEntity.notBefore): The source states the property is not nullable, the catalog column 'NOT_BEFORE' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ClientEntity.publicClient): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.protocol): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.protocol): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.frontchannelLogout): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.fullScopeAllowed): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.realmId): Length 36 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.createdTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.lastModifiedTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.surrogateAuthRequired): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.rootUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.rootUrl): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.rootUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.baseUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.baseUrl): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.baseUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.managementUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.managementUrl): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.managementUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.bearerOnly): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.consentRequired): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.standardFlowEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.implicitFlowEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.directAccessGrantsEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.serviceAccountsEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.nodeReRegistrationTimeout): Database type Integer supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Conflict (ClientEntity.nodeReRegistrationTimeout): The source states the property is not nullable, the catalog column 'NODE_REREG_TIMEOUT' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ClientEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CLIENT' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.SCOPE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.SCOPE_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.SCOPE_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.name): Assigned generation supplied by the database catalog: 'NAME' of '{{schema}}.CLIENT_SCOPE_ATTRIBUTES' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeClientMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeClientMappingEntity.clientScopeId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientScopeId): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientScopeId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientId): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.defaultScope): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Conflict (ClientScopeClientMappingEntity): The source states the primary key (SCOPE_ID, CLIENT_ID), the catalog states (CLIENT_ID, SCOPE_ID) for '{{schema}}.CLIENT_SCOPE_CLIENT'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ClientScopeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.description): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.realmId): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.protocol): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.protocol): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CLIENT_SCOPE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeRoleMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeRoleMappingEntity.SCOPE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.SCOPE_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.SCOPE_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.ROLE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.ROLE_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.ROLE_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (CompositeRoleEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CompositeRoleEntity.COMPOSITE): Database type VarChar supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.COMPOSITE): Length 36 supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.COMPOSITE): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.CHILD_ROLE): Database type VarChar supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.CHILD_ROLE): Length 36 supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.CHILD_ROLE): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CredentialEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CredentialEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.type): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.type): Length 255 supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.type): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.userLabel): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.userLabel): Length 255 supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.userLabel): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.createdDate): Database type BigInt supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.createdDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.secretData): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.secretData): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.credentialData): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.credentialData): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.priority): Database type Integer supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Conflict (CredentialEntity.priority): The source states the property is not nullable, the catalog column 'PRIORITY' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (CredentialEntity.salt): Database type VarBinary supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.salt): Length 16 supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.salt): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.version): Database type Integer supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Conflict (CredentialEntity.version): The source states the property is not nullable, the catalog column 'VERSION' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (CredentialEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CREDENTIAL' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (FederatedIdentityEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FederatedIdentityEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.realmId): Length 36 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.identityProvider): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.identityProvider): Length 255 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.identityProvider): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userId): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userId): Length 255 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userId): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userName): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userName): Length 255 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userName): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.token): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.token): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Conflict (FederatedIdentityEntity): The source states the primary key (USER_ID, IDENTITY_PROVIDER), the catalog states (IDENTITY_PROVIDER, USER_ID) for '{{schema}}.FEDERATED_IDENTITY'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (GroupAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (GroupAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.value): Length 255 supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Incompleteness (GroupAttributeEntity.id): The key column 'ID' of '{{schema}}.GROUP_ATTRIBUTE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (GroupEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (GroupEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.name): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.description): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.parentId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.parentId): Length 36 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.parentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.realm): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.realm): Length 36 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.realm): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.type): Database type Integer supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.createdTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.lastModifiedTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.organizationId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.organizationId): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.organizationId): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.KEYCLOAK_GROUP' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (GroupRoleMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (GroupRoleMappingEntity.roleId): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.roleId): Length 36 supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.roleId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.GROUP_ID): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.GROUP_ID): Length 36 supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.GROUP_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Conflict (GroupRoleMappingEntity): The source states the primary key (GROUP_ID, ROLE_ID), the catalog states (ROLE_ID, GROUP_ID) for '{{schema}}.GROUP_ROLE_MAPPING'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ProtocolMapperEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ProtocolMapperEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.name): Length 255 supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocol): Length 255 supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocol): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocolMapper): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocolMapper): Length 255 supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocolMapper): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.PROTOCOL_MAPPER' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (RoleAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (RoleAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.value): Length 255 supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.ROLE_ATTRIBUTE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (RoleEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (RoleEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.name): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.description): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.realmId): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientRole): Database type Boolean supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientId): Length 36 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientRealmConstraint): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Conflict (RoleEntity.clientRealmConstraint): The source states length 36, the catalog column 'CLIENT_REALM_CONSTRAINT' has 255. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (RoleEntity.clientRealmConstraint): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.KEYCLOAK_ROLE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.value): Length 255 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHash): Database type Binary supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHash): Length 64 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHash): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHashLowerCase): Database type Binary supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHashLowerCase): Length 64 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHashLowerCase): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValue): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValue): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Incompleteness (UserAttributeEntity.id): The key column 'ID' of '{{schema}}.USER_ATTRIBUTE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (UserConsentClientScopeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Length 36 supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.parameter): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.parameter): Length 255 supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.parameter): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.USER_CONSENT_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.USER_CONSENT_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.USER_CONSENT_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Assigned generation supplied by the database catalog: 'SCOPE_ID' of '{{schema}}.USER_CONSENT_CLIENT_SCOPE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Incompleteness (UserConsentClientScopeEntity.parameter): The key column 'PARAMETER' of '{{schema}}.USER_CONSENT_CLIENT_SCOPE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (UserConsentEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserConsentEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientId): Length 255 supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientStorageProvider): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientStorageProvider): Length 36 supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientStorageProvider): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.externalClientId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.externalClientId): Length 255 supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.externalClientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.createdDate): Database type BigInt supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.createdDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.lastUpdatedDate): Database type BigInt supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.lastUpdatedDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.USER_CONSENT' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.username): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.username): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.username): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.firstName): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.firstName): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.firstName): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.createdTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastModifiedTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastName): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastName): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastName): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.email): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.email): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.email): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.enabled): Database type Boolean supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailVerified): Database type Boolean supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailConstraint): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailConstraint): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailConstraint): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.realmId): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.federationLink): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.federationLink): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.federationLink): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.serviceAccountClientLink): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.serviceAccountClientLink): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.serviceAccountClientLink): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.notBefore): Database type Integer supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.USER_ENTITY' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserGroupMembershipEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserGroupMembershipEntity.groupId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.groupId): Length 36 supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.groupId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.membershipType): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.membershipType): Length 255 supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.membershipType): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Conflict (UserGroupMembershipEntity): The source states the primary key (USER_ID, GROUP_ID), the catalog states (GROUP_ID, USER_ID) for '{{schema}}.USER_GROUP_MEMBERSHIP'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (UserRequiredActionEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserRequiredActionEntity.action): Database type VarChar supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.action): Length 255 supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.action): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Conflict (UserRequiredActionEntity): The source states the primary key (USER_ID, REQUIRED_ACTION), the catalog states (REQUIRED_ACTION, USER_ID) for '{{schema}}.USER_REQUIRED_ACTION'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (UserRoleMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserRoleMappingEntity.roleId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.roleId): Length 255 supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.roleId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Conflict (UserRoleMappingEntity): The source states the primary key (USER_ID, ROLE_ID), the catalog states (ROLE_ID, USER_ID) for '{{schema}}.USER_ROLE_MAPPING'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (CompositeRoleEntity): The whole primary key of '{{schema}}.COMPOSITE_ROLE' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (ClientEntity): Name 'UK_B71CJLBENV945RB6GCON438AT' of the unique constraint over (realmId, clientId) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientScopeEntity): Name 'UK_CLI_SCOPE' of the unique constraint over (realmId, name) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (GroupEntity): Name 'SIBLING_NAMES' of the unique constraint over (realm, parentId, name) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (RoleEntity): Name 'UK_J3RWUVD56ONTGSUHOGM184WW2-2' of the unique constraint over (name, clientRealmConstraint) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (UserConsentEntity): Unique constraint 'UK_JKUWUVD56ONTGSUHOGM8UEWRT' (CLIENT_ID, CLIENT_STORAGE_PROVIDER, EXTERNAL_CLIENT_ID, USER_ID) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserEntity): Name 'UK_DYKN684SL8UP1CRFEI6ECKHD7' of the unique constraint over (realmId, emailConstraint) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity): Name 'UK_RU8TT6T700S9V50BU18WS5HA6' of the unique constraint over (realmId, username) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Convention (ClientAttributeEntity.CLIENT_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeAttributeEntity.SCOPE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeRoleMappingEntity.SCOPE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeRoleMappingEntity.ROLE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (CompositeRoleEntity.COMPOSITE): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (CompositeRoleEntity.CHILD_ROLE): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (FederatedIdentityEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (GroupRoleMappingEntity.GROUP_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserConsentClientScopeEntity.USER_CONSENT_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserGroupMembershipEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserRequiredActionEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserRoleMappingEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Loss (CredentialEntity.version, artifact CSharpEntity): The source states a version its framework increments itself; EF Core's annotations cannot state the increment, so [ConcurrencyCheck] compares the value on write and the application has to increment it ([Timestamp] would claim the database produces it).",
    "Convention (query getChildRoles, unit RoleEntity.java, artifact JpqlQuery): The query selects the entity 'r' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndLongValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows."
  ]
}
```
