FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(name))]
public class ClientAttributeEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    public string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT", Schema = "{{schema}}")]
[Index(nameof(realmId), nameof(clientId), IsUnique = true)]
public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    [Key]
    [Column("ID")]
    [MaxLength(ID_MAX_LENGTH)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string? clientId { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("ALWAYS_DISPLAY_IN_CONSOLE")]
    public bool alwaysDisplayInConsole { get; set; }

    [Column("SECRET")]
    [MaxLength(255)]
    public string? secret { get; set; }

    [Column("REGISTRATION_TOKEN")]
    [MaxLength(255)]
    public string? registrationToken { get; set; }

    [Column("CLIENT_AUTHENTICATOR_TYPE")]
    [MaxLength(255)]
    public string? clientAuthenticatorType { get; set; }

    [Column("NOT_BEFORE")]
    public int? notBefore { get; set; }

    [Column("PUBLIC_CLIENT")]
    public bool publicClient { get; set; }

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string? protocol { get; set; }

    [Column("FRONTCHANNEL_LOGOUT")]
    public bool frontchannelLogout { get; set; }

    [Column("FULL_SCOPE_ALLOWED")]
    public bool fullScopeAllowed { get; set; }

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [InverseProperty(nameof(WebOriginEntity.client))]
    public ICollection<WebOriginEntity> webOrigins { get; set; } = new List<WebOriginEntity>();

    [InverseProperty(nameof(RedirectUriEntity.client))]
    public ICollection<RedirectUriEntity> redirectUris { get; set; } = new List<RedirectUriEntity>();

    [InverseProperty(nameof(ClientAttributeEntity.client))]
    public ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    [InverseProperty(nameof(ProtocolMapperEntity.client))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("SURROGATE_AUTH_REQUIRED")]
    public bool surrogateAuthRequired { get; set; }

    [Column("ROOT_URL")]
    [MaxLength(255)]
    public string? rootUrl { get; set; }

    [Column("BASE_URL")]
    [MaxLength(255)]
    public string? baseUrl { get; set; }

    [Column("MANAGEMENT_URL")]
    [MaxLength(255)]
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

    [InverseProperty(nameof(ScopeMappingEntity.client))]
    public ICollection<ScopeMappingEntity> scopeMappingIds { get; set; } = new List<ScopeMappingEntity>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ATTRIBUTES", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(name))]
public class ClientScopeAttributeEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(2048)]
    public string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_CLIENT", Schema = "{{schema}}")]
[PrimaryKey(nameof(clientId), nameof(clientScopeId))]
public class ClientScopeClientMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(255)]
    public string clientScopeId { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string clientId { get; set; } = null!;

    [Column("DEFAULT_SCOPE")]
    public bool defaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE", Schema = "{{schema}}")]
[Index(nameof(realmId), nameof(name), IsUnique = true)]
public class ClientScopeEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [InverseProperty(nameof(ProtocolMapperEntity.clientScope))]
    public ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string? protocol { get; set; }

    [InverseProperty(nameof(ClientScopeAttributeEntity.clientScope))]
    public ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    [InverseProperty(nameof(ClientScopeRoleMappingEntity.clientScope))]
    public ICollection<ClientScopeRoleMappingEntity> scopeMappingIds { get; set; } = new List<ClientScopeRoleMappingEntity>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("CLIENT_SCOPE_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(SCOPE_ID), nameof(ROLE_ID))]
public class ClientScopeRoleMappingEntity
{
    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string SCOPE_ID { get; set; } = null!;

    [ForeignKey(nameof(SCOPE_ID))]
    public ClientScopeEntity clientScope { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity role { get; set; } = null!;
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("COMPOSITE_ROLE", Schema = "{{schema}}")]
[PrimaryKey(nameof(COMPOSITE), nameof(CHILD_ROLE))]
public class CompositeRoleEntity
{
    [Column("COMPOSITE")]
    [MaxLength(36)]
    public string COMPOSITE { get; set; } = null!;

    [ForeignKey(nameof(COMPOSITE))]
    public RoleEntity parentRole { get; set; } = null!;

    [Column("CHILD_ROLE")]
    [MaxLength(36)]
    public string CHILD_ROLE { get; set; } = null!;

    [ForeignKey(nameof(CHILD_ROLE))]
    public RoleEntity childRole { get; set; } = null!;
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("TYPE")]
    [MaxLength(255)]
    public string? type { get; set; }

    [Column("USER_LABEL")]
    [MaxLength(255)]
    public string? userLabel { get; set; }

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("USER_ID")]
    [MaxLength(36)]
    public string? USER_ID { get; set; }

    [ForeignKey(nameof(USER_ID))]
    public UserEntity? user { get; set; }

    [Column("SECRET_DATA")]
    public string? secretData { get; set; }

    [Column("CREDENTIAL_DATA")]
    public string? credentialData { get; set; }

    [Column("PRIORITY")]
    public int? priority { get; set; }

    [Column("SALT")]
    [MaxLength(16)]
    public byte[]? salt { get; set; }

    [ConcurrencyCheck]
    [Column("VERSION")]
    public int? version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("FEDERATED_IDENTITY", Schema = "{{schema}}")]
[PrimaryKey(nameof(identityProvider), nameof(USER_ID))]
public class FederatedIdentityEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realmId { get; set; }

    [Column("IDENTITY_PROVIDER")]
    [MaxLength(255)]
    public string identityProvider { get; set; } = null!;

    [Column("FEDERATED_USER_ID")]
    [MaxLength(255)]
    public string? userId { get; set; }

    [Column("FEDERATED_USERNAME")]
    [MaxLength(255)]
    public string? userName { get; set; }

    [Column("TOKEN")]
    public string? token { get; set; }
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity @group { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_GROUP", Schema = "{{schema}}")]
[Index(nameof(realm), nameof(parentId), nameof(name), IsUnique = true)]
public class GroupEntity
{
    public const string TOP_PARENT_ID = " ";

    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("PARENT_GROUP")]
    [MaxLength(36)]
    public string parentId { get; set; } = null!;

    [Column("REALM_ID")]
    [MaxLength(36)]
    public string? realm { get; set; }

    [Column("TYPE")]
    public int type { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("ORG_ID")]
    [MaxLength(255)]
    public string? organizationId { get; set; }

    [InverseProperty(nameof(GroupAttributeEntity.@group))]
    public ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("GROUP_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(roleId), nameof(GROUP_ID))]
public class GroupRoleMappingEntity
{
    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string GROUP_ID { get; set; } = null!;

    [ForeignKey(nameof(GROUP_ID))]
    public GroupEntity @group { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string roleId { get; set; } = null!;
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("PROTOCOL")]
    [MaxLength(255)]
    public string protocol { get; set; } = null!;

    [Column("PROTOCOL_MAPPER_NAME")]
    [MaxLength(255)]
    public string protocolMapper { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string? CLIENT_ID { get; set; }

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity? client { get; set; }

    [Column("CLIENT_SCOPE_ID")]
    [MaxLength(36)]
    public string? CLIENT_SCOPE_ID { get; set; }

    [ForeignKey(nameof(CLIENT_SCOPE_ID))]
    public ClientScopeEntity? clientScope { get; set; }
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string ROLE_ID { get; set; } = null!;

    [ForeignKey(nameof(ROLE_ID))]
    public RoleEntity role { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("KEYCLOAK_ROLE", Schema = "{{schema}}")]
[Index(nameof(name), nameof(clientRealmConstraint), IsUnique = true)]
public class RoleEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string? name { get; set; }

    [Column("DESCRIPTION")]
    [MaxLength(255)]
    public string? description { get; set; }

    [Column("REALM_ID")]
    [MaxLength(255)]
    public string? realmId { get; set; }

    [Column("CLIENT_ROLE")]
    public bool clientRole { get; set; }

    [Column("CLIENT")]
    [MaxLength(36)]
    public string? clientId { get; set; }

    [Column("CLIENT_REALM_CONSTRAINT")]
    [MaxLength(255)]
    public string? clientRealmConstraint { get; set; }

    [InverseProperty(nameof(RoleAttributeEntity.role))]
    public ICollection<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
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
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(255)]
    public string name { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string? value { get; set; }

    [Column("LONG_VALUE_HASH")]
    [MaxLength(64)]
    public byte[]? longValueHash { get; set; }

    [Column("LONG_VALUE_HASH_LOWER_CASE")]
    [MaxLength(64)]
    public byte[]? longValueHashLowerCase { get; set; }

    [Column("LONG_VALUE")]
    public string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT_CLIENT_SCOPE", Schema = "{{schema}}")]
[PrimaryKey(nameof(USER_CONSENT_ID), nameof(scopeId), nameof(parameter))]
public class UserConsentClientScopeEntity
{
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    [Column("USER_CONSENT_ID")]
    [MaxLength(36)]
    public string USER_CONSENT_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_CONSENT_ID))]
    public UserConsentEntity userConsent { get; set; } = null!;

    [Column("SCOPE_ID")]
    [MaxLength(36)]
    public string scopeId { get; set; } = null!;

    [Column("PARAMETER")]
    [MaxLength(255)]
    public string parameter { get; set; } = NOT_AVAILABLE_PARAM;
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_CONSENT", Schema = "{{schema}}")]
[Index(nameof(USER_ID), nameof(clientId), IsUnique = true)]
public class UserConsentEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("CLIENT_ID")]
    [MaxLength(255)]
    public string? clientId { get; set; }

    [Column("CLIENT_STORAGE_PROVIDER")]
    [MaxLength(36)]
    public string? clientStorageProvider { get; set; }

    [Column("EXTERNAL_CLIENT_ID")]
    [MaxLength(255)]
    public string? externalClientId { get; set; }

    [InverseProperty(nameof(UserConsentClientScopeEntity.userConsent))]
    public ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    [Column("CREATED_DATE")]
    public long? createdDate { get; set; }

    [Column("LAST_UPDATED_DATE")]
    public long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ENTITY", Schema = "{{schema}}")]
[Index(nameof(realmId), nameof(username), IsUnique = true)]
[Index(nameof(realmId), nameof(emailConstraint), IsUnique = true)]
public class UserEntity
{
    [Key]
    [Column("ID")]
    [MaxLength(36)]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string id { get; set; } = null!;

    [Column("USERNAME")]
    [MaxLength(255)]
    public string? username { get; set; }

    [Column("FIRST_NAME")]
    [MaxLength(255)]
    public string? firstName { get; set; }

    [Column("CREATED_TIMESTAMP")]
    public long? createdTimestamp { get; set; }

    [Column("LAST_MODIFIED_TIMESTAMP")]
    public long? lastModifiedTimestamp { get; set; }

    [Column("LAST_NAME")]
    [MaxLength(255)]
    public string? lastName { get; set; }

    [Column("EMAIL")]
    [MaxLength(255)]
    public string? email { get; set; }

    [Column("ENABLED")]
    public bool enabled { get; set; }

    [Column("EMAIL_VERIFIED")]
    public bool emailVerified { get; set; }

    [Column("EMAIL_CONSTRAINT")]
    [MaxLength(255)]
    public string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    [Column("REALM_ID")]
    [MaxLength(255)]
    public string? realmId { get; set; }

    [InverseProperty(nameof(UserAttributeEntity.user))]
    public ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    [InverseProperty(nameof(UserRequiredActionEntity.user))]
    public ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    [InverseProperty(nameof(CredentialEntity.user))]
    public ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    [InverseProperty(nameof(FederatedIdentityEntity.user))]
    public ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    [Column("FEDERATION_LINK")]
    [MaxLength(255)]
    public string? federationLink { get; set; }

    [Column("SERVICE_ACCOUNT_CLIENT_LINK")]
    [MaxLength(255)]
    public string? serviceAccountClientLink { get; set; }

    [Column("NOT_BEFORE")]
    public int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_GROUP_MEMBERSHIP", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(USER_ID))]
public class UserGroupMembershipEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("GROUP_ID")]
    [MaxLength(36)]
    public string groupId { get; set; } = null!;

    [Column("MEMBERSHIP_TYPE")]
    [MaxLength(255)]
    public string membershipType { get; set; } = null!;
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_REQUIRED_ACTION", Schema = "{{schema}}")]
[PrimaryKey(nameof(action), nameof(USER_ID))]
public class UserRequiredActionEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("REQUIRED_ACTION")]
    [MaxLength(255)]
    public string action { get; set; } = null!;
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

[Table("USER_ROLE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(roleId), nameof(USER_ID))]
public class UserRoleMappingEntity
{
    [Column("USER_ID")]
    [MaxLength(36)]
    public string USER_ID { get; set; } = null!;

    [ForeignKey(nameof(USER_ID))]
    public UserEntity user { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(255)]
    public string roleId { get; set; } = null!;
}
```

FILE: WebOriginEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Row of the element collection ClientEntity.webOrigins (@CollectionTable WEB_ORIGINS).
[Table("WEB_ORIGINS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class WebOriginEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string value { get; set; } = null!;
}
```

FILE: RedirectUriEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Row of the element collection ClientEntity.redirectUris (@CollectionTable REDIRECT_URIS).
[Table("REDIRECT_URIS", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(value))]
public class RedirectUriEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("VALUE")]
    [MaxLength(255)]
    public string value { get; set; } = null!;
}
```

FILE: ScopeMappingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

// Row of the element collection ClientEntity.scopeMappingIds (@CollectionTable SCOPE_MAPPING).
[Table("SCOPE_MAPPING", Schema = "{{schema}}")]
[PrimaryKey(nameof(CLIENT_ID), nameof(roleId))]
public class ScopeMappingEntity
{
    [Column("CLIENT_ID")]
    [MaxLength(36)]
    public string CLIENT_ID { get; set; } = null!;

    [ForeignKey(nameof(CLIENT_ID))]
    public ClientEntity client { get; set; } = null!;

    [Column("ROLE_ID")]
    [MaxLength(36)]
    public string roleId { get; set; } = null!;
}
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    // select client from ClientEntity client where client.id = :id and client.realmId = :realm
    public static IQueryable<ClientEntity> getClientById(DbContext ctx, string? id, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => id != null && realm != null
                && client.id == id && client.realmId == realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    // select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
    public static IQueryable getAlwaysDisplayInConsoleClients(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => realm != null
                && client.alwaysDisplayInConsole == true && client.realmId == realm)
            .OrderBy(client => client.clientId)
            .Select(client => client.id);
    }
}
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    // select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static IQueryable findClientIdByClientId(DbContext ctx, string? clientId, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => clientId != null && realm != null
                && client.clientId == clientId && client.realmId == realm)
            .Select(client => client.id);
    }
}
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    // select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
    public static IQueryable<ClientEntity> findClientByClientId(DbContext ctx, string? clientId, string? realm)
    {
        return ctx.Set<ClientEntity>()
            .Where(client => clientId != null && realm != null
                && client.clientId == clientId && client.realmId == realm);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    // select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
    public static IQueryable clientScopeClientMappingIdsByClient(DbContext ctx, string? clientId, bool defaultScope)
    {
        return ctx.Set<ClientScopeClientMappingEntity>()
            .Where(m => clientId != null
                && m.clientId == clientId && m.defaultScope == defaultScope)
            .Select(m => m.clientScopeId);
    }
}
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    // select scope.id from ClientScopeEntity scope where scope.realmId = :realm
    public static IQueryable getClientScopeIds(DbContext ctx, string? realm)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(s => realm != null && s.realmId == realm)
            .Select(s => s.id);
    }
}
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    // select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
    public static IQueryable<ClientScopeEntity> getClientScopesByProtocol(DbContext ctx, string? realm, string? protocol)
    {
        return ctx.Set<ClientScopeEntity>()
            .Where(s => realm != null && protocol != null
                && s.realmId == realm && s.protocol == protocol);
    }
}
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    // select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
    public static IQueryable<CredentialEntity> credentialByUser(DbContext ctx, string? userId)
    {
        IQueryable<UserEntity> users = ctx.Set<UserEntity>();
        return ctx.Set<CredentialEntity>()
            .Where(cred => userId != null
                && users.Any(u => cred.USER_ID == u.id && u.id == userId))
            .OrderBy(cred => cred.priority);
    }
}
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    // select link from FederatedIdentityEntity link where link.USER_ID = :userId
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUser(DbContext ctx, string? userId)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => userId != null && link.USER_ID == userId);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    // select link from FederatedIdentityEntity link where link.USER_ID = :userId and link.identityProvider = :identityProvider
    public static IQueryable<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(DbContext ctx, string? userId, string? identityProvider)
    {
        return ctx.Set<FederatedIdentityEntity>()
            .Where(link => userId != null && identityProvider != null
                && link.USER_ID == userId && link.identityProvider == identityProvider);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    // select u from UserEntity u where exists ( select link from FederatedIdentityEntity link
    //   where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
    public static IQueryable<UserEntity> findUserByFederatedIdentityAndRealm(DbContext ctx, string? realmId, string? identityProvider, string? userId)
    {
        IQueryable<FederatedIdentityEntity> links = ctx.Set<FederatedIdentityEntity>();
        return ctx.Set<UserEntity>()
            .Where(u => realmId != null && identityProvider != null && userId != null
                && links.Any(link => link.USER_ID == u.id
                    && link.realmId == realmId
                    && link.identityProvider == identityProvider
                    && link.userId == userId));
    }
}
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    // select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
    public static IQueryable<GroupAttributeEntity> getGroupAttributesByNameAndValue(DbContext ctx, string? name, string? value)
    {
        return ctx.Set<GroupAttributeEntity>()
            .Where(attr => name != null && value != null
                && attr.name == name && attr.value == value);
    }
}
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    // select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
    public static IQueryable getGroupIdsByParent(DbContext ctx, string? realm, string? parent)
    {
        return ctx.Set<GroupEntity>()
            .Where(u => realm != null && parent != null
                && u.realm == realm && u.type == 0 && u.parentId == parent)
            .OrderBy(u => u.name)
            .Select(u => u.id);
    }
}
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    // select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
    public static IQueryable getChildGroupIdsByParentIds(DbContext ctx, string? realm, IEnumerable<string> parentIds)
    {
        return ctx.Set<GroupEntity>()
            .Where(g => realm != null
                && g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
            .Select(g => g.id);
    }
}
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    // select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId and m.roleId = :roleId
    public static IQueryable<GroupRoleMappingEntity> groupHasRole(DbContext ctx, string? groupId, string? roleId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && roleId != null
                && m.GROUP_ID == groupId && m.roleId == roleId);
    }
}
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    // select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static IQueryable<GroupRoleMappingEntity> groupRoleMappings(DbContext ctx, string? groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId);
    }
}
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    // select m.roleId from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
    public static IQueryable groupRoleMappingIds(DbContext ctx, string? groupId)
    {
        return ctx.Set<GroupRoleMappingEntity>()
            .Where(m => groupId != null && m.GROUP_ID == groupId)
            .Select(m => m.roleId);
    }
}
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    // select role from RoleEntity role where role.clientId = :client order by role.name
    public static IQueryable<RoleEntity> getClientRoles(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .OrderBy(role => role.name);
    }
}
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    // select role.id from RoleEntity role where role.clientId = :client
    public static IQueryable getClientRoleIds(DbContext ctx, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    // select role from RoleEntity role where role.name = :name and role.clientId = :client
    public static IQueryable<RoleEntity> getClientRoleByName(DbContext ctx, string? name, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => name != null && client != null
                && role.name == name && role.clientId == client);
    }
}
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    // select role.id from RoleEntity role where role.name = :name and role.clientId = :client
    public static IQueryable getClientRoleIdByName(DbContext ctx, string? name, string? client)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => name != null && client != null
                && role.name == name && role.clientId == client)
            .Select(role => role.id);
    }
}
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    // select role from RoleEntity role where role.clientId = :client
    //   and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static IQueryable<RoleEntity> searchForClientRoles(DbContext ctx, string? client, string? search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => client != null && search != null
                && role.clientId == client
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    // select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
    public static IQueryable<RoleEntity> getRealmRoles(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null
                && role.clientRole == false && role.realmId == realm)
            .OrderBy(role => role.name);
    }
}
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    // select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
    public static IQueryable getRealmRoleIds(DbContext ctx, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null
                && role.clientRole == false && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    // select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static IQueryable<RoleEntity> getRealmRoleByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => name != null && realm != null
                && role.clientRole == false && role.name == name && role.realmId == realm);
    }
}
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    // select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
    public static IQueryable getRealmRoleIdByName(DbContext ctx, string? name, string? realm)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => name != null && realm != null
                && role.clientRole == false && role.name == name && role.realmId == realm)
            .Select(role => role.id);
    }
}
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    // select role from RoleEntity role where role.clientRole = false and role.realmId = :realm
    //   and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
    public static IQueryable<RoleEntity> searchForRealmRoles(DbContext ctx, string? realm, string? search)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null && search != null
                && role.clientRole == false
                && role.realmId == realm
                && (EF.Functions.Like(role.name!.ToLower(), search)
                    || EF.Functions.Like(role.description!.ToLower(), search)))
            .OrderBy(role => role.name);
    }
}
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    // select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
    public static IQueryable getRoleIdsFromIdList(DbContext ctx, string? realm, IEnumerable<string> ids)
    {
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null
                && role.realmId == realm && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    // select role.id from RoleEntity role where role.realmId = :realm
    //   and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
    public static IQueryable getRoleIdsByNameContainingFromIdList(DbContext ctx, string? realm, string? search, IEnumerable<string> ids)
    {
        // lower(concat('%', :search, '%')) is computed before the query is sent; a null :search gives a null pattern (no rows).
        string? pattern = search == null ? null : ("%" + search + "%").ToLowerInvariant();
        return ctx.Set<RoleEntity>()
            .Where(role => realm != null && pattern != null
                && role.realmId == realm
                && EF.Functions.Like(role.name!.ToLower(), pattern)
                && ids.Contains(role.id))
            .OrderBy(role => role.name)
            .Select(role => role.id);
    }
}
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    // select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
    public static IQueryable<RoleEntity> getChildRoles(DbContext ctx, string? parentRoleId)
    {
        IQueryable<CompositeRoleEntity> composites = ctx.Set<CompositeRoleEntity>();
        return ctx.Set<RoleEntity>()
            .Join(composites, r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
            .Where(x => parentRoleId != null && x.c.COMPOSITE == parentRoleId)
            .Select(x => x.r);
    }
}
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    // select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds
    public static IQueryable<RoleEntity> getChildRolesFromParentIds(DbContext ctx, IEnumerable<string> parentRoleIds)
    {
        IQueryable<CompositeRoleEntity> composites = ctx.Set<CompositeRoleEntity>();
        return ctx.Set<RoleEntity>()
            .Join(composites, r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
            .Where(x => parentRoleIds.Contains(x.c.COMPOSITE))
            .Select(x => x.r)
            .Distinct();
    }
}
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
    public static IQueryable<UserConsentEntity> userConsentByUserAndClient(DbContext ctx, string? userId, string? clientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && clientId != null
                && consent.USER_ID == userId && consent.clientId == clientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId
    //   and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
    public static IQueryable<UserConsentEntity> userConsentByUserAndExternalClient(DbContext ctx, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && clientStorageProvider != null && externalClientId != null
                && consent.USER_ID == userId
                && consent.clientStorageProvider == clientStorageProvider
                && consent.externalClientId == externalClientId);
    }
}
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    // select consent from UserConsentEntity consent where consent.user.id = :userId
    public static IQueryable<UserConsentEntity> userConsentsByUser(DbContext ctx, string? userId)
    {
        return ctx.Set<UserConsentEntity>()
            .Where(consent => userId != null && consent.USER_ID == userId);
    }
}
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    // select u from UserEntity u where u.username = :username and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByUsername(DbContext ctx, string? username, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => username != null && realmId != null
                && u.username == username && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    // select u from UserEntity u where u.email = :email and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByEmail(DbContext ctx, string? email, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => email != null && realmId != null
                && u.email == email && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    // select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByLastName(DbContext ctx, string? lastName, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => lastName != null && realmId != null
                && u.lastName == lastName && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    // select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByFirstLastName(DbContext ctx, string? first, string? last, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => first != null && last != null && realmId != null
                && u.firstName == first && u.lastName == last && u.realmId == realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    // select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
    public static IQueryable<UserEntity> getRealmUserByServiceAccount(DbContext ctx, string? clientInternalId, string? realmId)
    {
        return ctx.Set<UserEntity>()
            .Where(u => clientInternalId != null && realmId != null
                && u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    // select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndValue(DbContext ctx, string? realmId, string? name, string? value)
    {
        return ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && name != null && value != null
                && x.u.realmId == realmId && x.attr.name == name && x.attr.value == value)
            .Select(x => x.u);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    // select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
    public static IQueryable<UserEntity> getRealmUsersByAttributeNameAndLongValue(DbContext ctx, string? realmId, string? name, byte[]? longValueHash)
    {
        return ctx.Set<UserEntity>()
            .SelectMany(u => u.attributes, (u, attr) => new { u, attr })
            .Where(x => realmId != null && name != null && longValueHash != null
                && x.u.realmId == realmId && x.attr.name == name && x.attr.longValueHash == longValueHash)
            .Select(x => x.u);
    }
}
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    // select m from UserGroupMembershipEntity m where m.USER_ID = :userId and m.groupId = :groupId
    public static IQueryable<UserGroupMembershipEntity> userMemberOf(DbContext ctx, string? userId, string? groupId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && groupId != null
                && m.USER_ID == userId && m.groupId == groupId);
    }
}
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    // select m from UserGroupMembershipEntity m where m.USER_ID = :userId
    public static IQueryable<UserGroupMembershipEntity> userGroupMembership(DbContext ctx, string? userId)
    {
        return ctx.Set<UserGroupMembershipEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
    }
}
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    // select count(m.USER_ID) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
    //
    // Written as SQL so that the query always yields exactly one row (the count, also when it is 0) and is still
    // returned unexecuted. {0} is :realmId, {1} is :groupIds as a JSON array of strings (see userCountInGroups.sql).
    private const string Sql =
        "SELECT COUNT_BIG(m.[USER_ID]) AS [Value] " +
        "FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m " +
        "INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID] " +
        "WHERE u.[REALM_ID] = {0} " +
        "AND m.[GROUP_ID] IN (SELECT g.[value] FROM OPENJSON({1}) WITH ([value] nvarchar(max) '$') AS g)";

    public static IQueryable userCountInGroups(DbContext ctx, string? realmId, IEnumerable<string> groupIds)
    {
        string groupIdsJson = JsonSerializer.Serialize(groupIds);
        object realmIdValue = realmId ?? (object)DBNull.Value;
        return ctx.Database.SqlQueryRaw<long>(Sql, realmIdValue, groupIdsJson);
    }
}
```

FILE: userCountInGroups.sql | SqlQuery
```sql
SELECT COUNT_BIG(m.[USER_ID]) AS [Value]
FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] AS m
INNER JOIN [{{schema}}].[USER_ENTITY] AS u ON u.[ID] = m.[USER_ID]
WHERE u.[REALM_ID] = @p0
AND m.[GROUP_ID] IN (SELECT g.[value] FROM OPENJSON(@p1) WITH ([value] nvarchar(max) '$') AS g)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    // select m from UserRoleMappingEntity m where m.USER_ID = :userId and m.roleId = :roleId
    public static IQueryable<UserRoleMappingEntity> userHasRole(DbContext ctx, string? userId, string? roleId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && roleId != null
                && m.USER_ID == userId && m.roleId == roleId);
    }
}
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    // select m from UserRoleMappingEntity m where m.USER_ID = :userId
    public static IQueryable<UserRoleMappingEntity> userRoleMappings(DbContext ctx, string? userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId);
    }
}
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    // select m.roleId from UserRoleMappingEntity m where m.USER_ID = :userId
    public static IQueryable userRoleMappingIds(DbContext ctx, string? userId)
    {
        return ctx.Set<UserRoleMappingEntity>()
            .Where(m => userId != null && m.USER_ID == userId)
            .Select(m => m.roleId);
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM and EF Core only.",
    "The namespace is the Java package, org.keycloak.models.jpa.entities. Class names, property names (camelCase as in the Java fields), query names and parameter names are kept literally. Each query is a method named after the named query, in a static class named <queryName>Query, in the file <queryName>.cs.",
    "The HQL paths link.USER_ID, m.USER_ID and m.GROUP_ID name no mapped attribute; I read them as the foreign key column of the @Id @ManyToOne association. Every many-to-one therefore gets a scalar foreign key property named after its column (USER_ID, GROUP_ID, CLIENT_ID, SCOPE_ID, ROLE_ID, COMPOSITE, CHILD_ROLE, USER_CONSENT_ID, CLIENT_SCOPE_ID) beside the navigation. EF Core needs these properties anyway for [PrimaryKey] and [ForeignKey].",
    "Paths such as consent.user.id, c.childRole.id, c.parentRole.id and cred.user = u are compared on the foreign key column directly, as Hibernate does, without joining the referenced table.",
    "The nested IdClass Key classes are not translated; composite keys are declared with [PrimaryKey]. No other public class is added besides the three below.",
    "@ElementCollection sets of strings cannot be mapped to their own table by attributes alone. I added three entity classes for their tables: WebOriginEntity (WEB_ORIGINS), RedirectUriEntity (REDIRECT_URIS) and ScopeMappingEntity (SCOPE_MAPPING). ClientEntity.webOrigins, redirectUris and scopeMappingIds keep their names but are collections of these row entities. ClientScopeEntity.scopeMappingIds is a collection of ClientScopeRoleMappingEntity, which already maps CLIENT_SCOPE_ROLE_MAPPING.",
    "String properties are deliberately not marked non-Unicode, also for varchar columns. The Microsoft JDBC driver by default (sendStringParametersAsUnicode=true) sends every Hibernate string parameter as nvarchar, so nvarchar parameters in EF Core compare the same way. [MaxLength] carries the column lengths of the DDL. Because no schema is created, the store type only affects parameter typing.",
    "Java primitive int fields on nullable columns (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION) are int? so that a NULL does not break materialization. Reference properties are nullable exactly where the DDL column is nullable.",
    "Scalar string and byte[] parameters are declared nullable and guarded with 'param != null &&'. A null parameter then returns no rows, as 'column = NULL' does in the SQL Hibernate sends; without the guard EF Core would translate it to 'column IS NULL'. Collection parameters are IEnumerable<string> and are expected to be non-null.",
    "Queries that select a scalar are declared with return type IQueryable (the runtime object is IQueryable<string>, or IQueryable<long> for userCountInGroups). Queries that select an entity return IQueryable<TEntity>.",
    "userCountInGroups is written with SqlQueryRaw<long> so that it returns exactly one row, also when the count is 0, and is still returned unexecuted. It uses COUNT_BIG to match the Java Long result. :groupIds is passed as one JSON array parameter read with OPENJSON ... WITH; this assumes the columns use the database default collation. The .sql file shows the statement as sent: @p0 is :realmId and @p1 is the JSON array; the C# text uses the placeholders {0} and {1}.",
    "LIKE predicates use EF.Functions.Like without escaping, so wildcards in :search behave as in HQL. In getRoleIdsByNameContainingFromIdList the pattern lower(concat('%', :search, '%')) is built and lower-cased on the client (ToLowerInvariant) and sent as a parameter; under the case-insensitive collation this matches the same rows for ordinary characters.",
    "getRealmUsersByAttributeNameAndValue and getRealmUsersByAttributeNameAndLongValue keep the duplicate user rows of the inner join (SelectMany). getChildRolesFromParentIds applies DISTINCT in SQL.",
    "Unique constraints of @Table are carried over as [Index(..., IsUnique = true)] exactly as the Java annotations state them. The one on UserConsentEntity (USER_ID, CLIENT_ID) is narrower than the constraint in the DDL. @Version becomes [ConcurrencyCheck]. Assigned string ids get [DatabaseGenerated(DatabaseGeneratedOption.None)]. KEYCLOAK_ROLE.REALM stays unmapped as in the source.",
    "Entity behaviour that is not mapping is not translated: lifecycle callbacks (@PrePersist, @PreUpdate), setter side effects (RoleEntity.clientRealmConstraint, UserEntity.setEmail, UserAttributeEntity value/longValue switching, the Optional wrapper of UserConsentClientScopeEntity.parameter, the MembershipType enum conversion), equals/hashCode, and the fetch, batch and cascade settings. Only the random default of UserEntity.emailConstraint and the default '#N A#' of UserConsentClientScopeEntity.parameter are kept as property initializers."
  ]
}
```