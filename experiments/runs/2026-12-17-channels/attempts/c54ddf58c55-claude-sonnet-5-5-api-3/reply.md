FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = null!;

    public virtual string name { get; set; } = null!;

    public virtual string? value { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientAttributeEntity key) return false;
        return client?.id == key.client?.id && name == key.name;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(client?.id, name);
    }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? clientId { get; set; }

    public virtual bool enabled { get; set; }

    public virtual bool alwaysDisplayInConsole { get; set; }

    public virtual string? secret { get; set; }

    public virtual string? registrationToken { get; set; }

    public virtual string? clientAuthenticatorType { get; set; }

    public virtual int notBefore { get; set; }

    public virtual bool publicClient { get; set; }

    public virtual string? protocol { get; set; }

    public virtual bool frontchannelLogout { get; set; }

    public virtual bool fullScopeAllowed { get; set; }

    public virtual string? realmId { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();

    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();

    public virtual ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();

    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual bool surrogateAuthRequired { get; set; }

    public virtual string? rootUrl { get; set; }

    public virtual string? baseUrl { get; set; }

    public virtual string? managementUrl { get; set; }

    public virtual bool bearerOnly { get; set; }

    public virtual bool consentRequired { get; set; }

    public virtual bool standardFlowEnabled { get; set; }

    public virtual bool implicitFlowEnabled { get; set; }

    public virtual bool directAccessGrantsEnabled { get; set; }

    public virtual bool serviceAccountsEnabled { get; set; }

    public virtual int nodeReRegistrationTimeout { get; set; }

    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    public virtual void updateTimestampsOnCreate()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        if (createdTimestamp == null)
        {
            createdTimestamp = now;
        }
        if (lastModifiedTimestamp == null)
        {
            lastModifiedTimestamp = createdTimestamp;
        }
    }

    public virtual void updateLastModifiedTimestamp()
    {
        lastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;

    public virtual string name { get; set; } = null!;

    public virtual string? value { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeAttributeEntity key) return false;
        return clientScope?.id == key.clientScope?.id && name == key.name;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScope?.id, name);
    }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = null!;

    public virtual string clientId { get; set; } = null!;

    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeClientMappingEntity key) return false;
        return clientScopeId == key.clientScopeId && clientId == key.clientId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScopeId, clientId);
    }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();

    public virtual string? realmId { get; set; }

    public virtual string? protocol { get; set; }

    public virtual ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();

    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = null!;

    public virtual RoleEntity role { get; set; } = null!;

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeRoleMappingEntity key) return false;
        return clientScope?.id == key.clientScope?.id && role?.id == key.role?.id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScope?.id, role?.id);
    }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity parentRole { get; set; } = null!;

    public virtual RoleEntity childRole { get; set; } = null!;

    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not CompositeRoleEntity that) return false;
        return parentRole?.id == that.parentRole?.id && childRole?.id == that.childRole?.id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(childRole?.id, parentRole?.id);
    }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string id { get; set; } = null!;

    public virtual string? type { get; set; }

    public virtual string? userLabel { get; set; }

    public virtual long? createdDate { get; set; }

    public virtual UserEntity? user { get; set; }

    public virtual string? secretData { get; set; }

    public virtual string? credentialData { get; set; }

    public virtual int priority { get; set; }

    public virtual byte[]? salt { get; set; }

    public virtual int version { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not CredentialEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; } = null!;

    public virtual string? realmId { get; set; }

    public virtual string identityProvider { get; set; } = null!;

    public virtual string? userId { get; set; }

    public virtual string? userName { get; set; }

    public virtual string? token { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not FederatedIdentityEntity key) return false;
        return identityProvider == key.identityProvider && user?.id == key.user?.id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, identityProvider);
    }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; } = null!;

    public virtual GroupEntity? group { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not GroupAttributeEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    /// <summary>
    /// ID set in the PARENT column to mark the group as top level.
    /// </summary>
    public static string TOP_PARENT_ID = " ";

    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? parentId { get; set; }

    public virtual string? realm { get; set; }

    public virtual int type { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? organizationId { get; set; }

    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not GroupEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; } = null!;

    public virtual string roleId { get; set; } = null!;

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not GroupRoleMappingEntity key) return false;
        return roleId == key.roleId && group?.id == key.group?.id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(group?.id, roleId);
    }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? protocol { get; set; }

    public virtual string? protocolMapper { get; set; }

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ProtocolMapperEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; } = null!;

    public virtual RoleEntity? role { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? o)
    {
        if (o is RoleAttributeEntity otherRole)
        {
            return id == otherRole.id;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    private string? _realmId;
    private string? _clientId;

    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? realmId
    {
        get => _realmId;
        set
        {
            _realmId = value;
            clientRealmConstraint = value;
        }
    }

    public virtual bool clientRole { get; set; }

    public virtual string? clientId
    {
        get => _clientId;
        set
        {
            _clientId = value;
            clientRealmConstraint = value;
        }
    }

    // Hack to ensure that either name+client or name+realm are unique.
    public virtual string? clientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not RoleEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
using System.Security.Cryptography;
using System.Text;

namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    private string? _value;

    public virtual string id { get; set; } = null!;

    public virtual UserEntity? user { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value
    {
        get
        {
            if (_value != null && longValue != null)
            {
                throw new InvalidOperationException(
                    $"User with id {user?.id} should not have set both `value` and `longValue` for attribute {name}.");
            }
            return _value ?? longValue;
        }
        set
        {
            if (value == null)
            {
                _value = null;
                longValue = null;
                longValueHash = null;
                longValueHashLowerCase = null;
            }
            else if (value.Length > 255)
            {
                _value = null;
                longValue = value;
                longValueHash = hashOf(value);
                longValueHashLowerCase = hashOf(value.ToLowerInvariant());
            }
            else
            {
                _value = value;
                longValue = null;
                longValueHash = null;
                longValueHashLowerCase = null;
            }
        }
    }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    private static byte[] hashOf(string s)
    {
        return SHA512.HashData(Encoding.UTF8.GetBytes(s));
    }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserAttributeEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    private string? _parameter;

    public virtual UserConsentEntity userConsent { get; set; } = null!;

    public virtual string scopeId { get; set; } = null!;

    public virtual string? parameter
    {
        get => NOT_AVAILABLE_PARAM == _parameter ? null : _parameter;
        set => _parameter = value ?? NOT_AVAILABLE_PARAM;
    }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserConsentClientScopeEntity that) return false;
        return userConsent?.id == that.userConsent?.id
            && scopeId == that.scopeId
            && parameter == that.parameter;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(userConsent?.id, scopeId, parameter);
    }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; } = null!;

    public virtual UserEntity? user { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientStorageProvider { get; set; }

    public virtual string? externalClientId { get; set; }

    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    public virtual long? createdDate { get; set; }

    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserConsentEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; } = null!;

    public virtual string? username { get; set; }

    public virtual string? firstName { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? lastName { get; set; }

    public virtual string? email { get; set; }

    public virtual bool enabled { get; set; }

    public virtual bool emailVerified { get; set; }

    // This is necessary to be able to dynamically switch unique email constraints on and off in the realm settings
    public virtual string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    public virtual string? realmId { get; set; }

    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    public virtual ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public virtual ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    public virtual ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    public virtual string? federationLink { get; set; }

    public virtual string? serviceAccountClientLink { get; set; }

    public virtual int notBefore { get; set; }

    public virtual void setEmail(string? email, bool allowDuplicate)
    {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserEntity that) return false;
        return id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; } = null!;

    public virtual string groupId { get; set; } = null!;

    public virtual string? membershipType { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserGroupMembershipEntity key) return false;
        return groupId == key.groupId && user?.id == key.user?.id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, groupId);
    }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; } = null!;

    public virtual string action { get; set; } = null!;

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserRequiredActionEntity key) return false;
        return action == key.action && user?.id == key.user?.id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, action);
    }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; } = null!;

    public virtual string roleId { get; set; } = null!;

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserRoleMappingEntity key) return false;
        return roleId == key.roleId && user?.id == key.user?.id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(user?.id, roleId);
    }
}
```

FILE: Entities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities" default-lazy="true">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="String" length="4001" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" />
    <property name="secret" column="SECRET" type="AnsiString" length="255" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" length="255" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" />
    <property name="publicClient" column="PUBLIC_CLIENT" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" length="255" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" length="255" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" length="255" />
    <property name="bearerOnly" column="BEARER_ONLY" />
    <property name="consentRequired" column="CONSENT_REQUIRED" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" lazy="proxy" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="255" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" />
    </set>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" lazy="proxy" />
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" lazy="proxy" />
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" lazy="proxy" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="AnsiString" length="255" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" length="8001" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" length="8001" />
    <property name="priority" column="PRIORITY" />
    <property name="salt" column="SALT" type="Binary" length="16" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" length="255" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" length="255" />
    <property name="token" column="TOKEN" type="AnsiString" length="8001" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" length="36" />
    <property name="realm" column="REALM_ID" type="AnsiString" length="36" />
    <property name="type" column="TYPE" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="36" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" length="255" />
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy" />
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="proxy" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" access="field.camelcase-underscore" />
    <property name="clientRole" column="CLIENT_ROLE" />
    <property name="clientId" column="CLIENT" type="AnsiString" length="36" access="field.camelcase-underscore" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="String" length="255" access="field.camelcase-underscore" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" length="64" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" length="64" />
    <property name="longValue" column="LONG_VALUE" type="String" length="4001" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" lazy="proxy" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" length="255" access="field.camelcase-underscore" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" length="36" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" length="255" />
    <property name="firstName" column="FIRST_NAME" type="String" length="255" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="lastName" column="LAST_NAME" type="String" length="255" />
    <property name="email" column="EMAIL" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" />
    <property name="emailVerified" column="EMAIL_VERIFIED" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" length="255" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="255" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        var query = session.CreateQuery("select client from ClientEntity client where client.id = :id and client.realmId = :realm");
        query.SetParameter("id", id);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getClientById.hql | HqlQuery
```
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        var query = session.CreateQuery("select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId");
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        var query = session.CreateQuery("select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm");
        query.SetParameter("clientId", clientId);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        var query = session.CreateQuery("select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm");
        query.SetParameter("clientId", clientId);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        var query = session.CreateQuery("select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope");
        query.SetParameter("clientId", clientId);
        query.SetParameter("defaultScope", defaultScope);
        return query;
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        var query = session.CreateQuery("select scope.id from ClientScopeEntity scope where scope.realmId = :realm");
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        var query = session.CreateQuery("select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol");
        query.SetParameter("realm", realm);
        query.SetParameter("protocol", protocol);
        return query;
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        var query = session.CreateQuery("select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority");
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        var query = session.CreateQuery("select link from FederatedIdentityEntity link where link.user.id = :userId");
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        var query = session.CreateQuery("select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider");
        query.SetParameter("userId", userId);
        query.SetParameter("identityProvider", identityProvider);
        return query;
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        var query = session.CreateQuery("select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)");
        query.SetParameter("realmId", realmId);
        query.SetParameter("identityProvider", identityProvider);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        var query = session.CreateQuery("select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value");
        query.SetParameter("name", name);
        query.SetParameter("value", value);
        return query;
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        var query = session.CreateQuery("select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc");
        query.SetParameter("realm", realm);
        query.SetParameter("parent", parent);
        return query;
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        var query = session.CreateQuery("select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)");
        query.SetParameter("realm", realm);
        query.SetParameterList("parentIds", parentIds);
        return query;
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        var query = session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId");
        query.SetParameter("groupId", groupId);
        query.SetParameter("roleId", roleId);
        return query;
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        var query = session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId");
        query.SetParameter("groupId", groupId);
        return query;
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        var query = session.CreateQuery("select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId");
        query.SetParameter("groupId", groupId);
        return query;
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        var query = session.CreateQuery("select role from RoleEntity role where role.clientId = :client order by role.name");
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        var query = session.CreateQuery("select role.id from RoleEntity role where role.clientId = :client");
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        var query = session.CreateQuery("select role from RoleEntity role where role.name = :name and role.clientId = :client");
        query.SetParameter("name", name);
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        var query = session.CreateQuery("select role.id from RoleEntity role where role.name = :name and role.clientId = :client");
        query.SetParameter("name", name);
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        var query = session.CreateQuery("select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name");
        query.SetParameter("client", client);
        query.SetParameter("search", search);
        return query;
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        var query = session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name");
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        var query = session.CreateQuery("select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm");
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        var query = session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm");
        query.SetParameter("name", name);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        var query = session.CreateQuery("select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm");
        query.SetParameter("name", name);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        var query = session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name");
        query.SetParameter("realm", realm);
        query.SetParameter("search", search);
        return query;
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        var query = session.CreateQuery("select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc");
        query.SetParameter("realm", realm);
        query.SetParameterList("ids", ids);
        return query;
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        var query = session.CreateQuery("select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc");
        query.SetParameter("realm", realm);
        query.SetParameter("search", search);
        query.SetParameterList("ids", ids);
        return query;
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        var query = session.CreateQuery("select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId");
        query.SetParameter("parentRoleId", parentRoleId);
        return query;
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        var query = session.CreateQuery("select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)");
        query.SetParameterList("parentRoleIds", parentRoleIds);
        return query;
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        var query = session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId");
        query.SetParameter("userId", userId);
        query.SetParameter("clientId", clientId);
        return query;
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        var query = session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId");
        query.SetParameter("userId", userId);
        query.SetParameter("clientStorageProvider", clientStorageProvider);
        query.SetParameter("externalClientId", externalClientId);
        return query;
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        var query = session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId");
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        var query = session.CreateQuery("select u from UserEntity u where u.username = :username and u.realmId = :realmId");
        query.SetParameter("username", username);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        var query = session.CreateQuery("select u from UserEntity u where u.email = :email and u.realmId = :realmId");
        query.SetParameter("email", email);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        var query = session.CreateQuery("select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId");
        query.SetParameter("lastName", lastName);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        var query = session.CreateQuery("select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId");
        query.SetParameter("first", first);
        query.SetParameter("last", last);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        var query = session.CreateQuery("select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId");
        query.SetParameter("clientInternalId", clientInternalId);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        var query = session.CreateQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value");
        query.SetParameter("realmId", realmId);
        query.SetParameter("name", name);
        query.SetParameter("value", value);
        return query;
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        var query = session.CreateQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash");
        query.SetParameter("realmId", realmId);
        query.SetParameter("name", name);
        query.SetParameter("longValueHash", longValueHash);
        return query;
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        var query = session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId");
        query.SetParameter("userId", userId);
        query.SetParameter("groupId", groupId);
        return query;
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        var query = session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId");
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        var query = session.CreateQuery("select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)");
        query.SetParameter("realmId", realmId);
        query.SetParameterList("groupIds", groupIds);
        return query;
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        var query = session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId");
        query.SetParameter("userId", userId);
        query.SetParameter("roleId", roleId);
        return query;
    }
}
```

FILE: userHasRole.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        var query = session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId");
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        var query = session.CreateQuery("select m.roleId from UserRoleMappingEntity m where m.user.id = :userId");
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "C# namespace is the Java package written literally: org.keycloak.models.jpa.entities (entities and query classes); the hbm.xml root declares the same namespace.",
    "C# property names keep the Java field/property names exactly (camelCase, e.g. realmId, clientRole), so HQL uses the same property names as the input. Boolean getters isXxx became properties named xxx.",
    "Composite @IdClass entities are mapped as NHibernate embedded composite ids (composite-id with key-property/key-many-to-one, no id class). The nested Java Key classes are dropped because they are unused; every entity overrides Equals/GetHashCode, which NHibernate needs for composite ids.",
    "All public members of entity classes are virtual (lazy proxies); collections are ICollection<T>/IList<T> mapped as inverse bags, ISet<string> for element collections. Cascade REMOVE + orphanRemoval became cascade=\"delete,delete-orphan\" (REMOVE only where orphanRemoval=false).",
    "Java varchar columns map to type AnsiString, @Nationalized columns to String (nvarchar). varchar(MAX) uses AnsiString length 8001 and nvarchar(MAX) uses String length 4001. LONG_VALUE_HASH columns are Binary(64), SALT is Binary(16).",
    "Property accessors with side effects (RoleEntity.realmId/clientId, UserAttributeEntity.value, UserConsentClientScopeEntity.parameter) use access=\"field.camelcase-underscore\", so loading does not run the setter logic, as Hibernate field access did.",
    "JpaHashUtils.hashForAttributeValue is not available, so UserAttributeEntity hashes with SHA-512 over UTF-8 (64 bytes, matching binary(64)); the lower-case variant uses ToLowerInvariant. KeycloakModelUtils.generateId() is replaced with Guid.NewGuid().ToString(). Time.currentTimeMillis() is replaced with DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().",
    "@PrePersist/@PreUpdate in ClientEntity cannot run without configuration or listeners, so they stay as public virtual methods (updateTimestampsOnCreate, updateLastModifiedTimestamp) that are not called automatically. The excerpt's queries are read-only, so this does not affect results.",
    "UserGroupMembershipEntity.membershipType is kept as a plain string property, because the MembershipType enum is outside the excerpt. UserConsentClientScopeEntity.getParameter() returning Optional<String> became a string? property (null when the stored value is '#N A#').",
    "@Version on CredentialEntity became a <version> mapping with a public virtual int property named version.",
    "The Java queries that compare a key column (m.USER_ID, m.GROUP_ID, link.USER_ID) are written with association id paths (m.user.id, m.group.id, link.user.id). This compares the same FK column and needs no join. userCountInGroups counts m.user.id; the path m.user.realmId in the where clause stays and implies a join to USER_ENTITY.",
    "Exists subqueries select a scalar (u.id, link.identityProvider) instead of the entity alias, and credentialByUser uses cred.user.id = u.id instead of cred.user = u. The returned rows are the same.",
    "getChildRoles and getChildRolesFromParentIds use an implicit cross join (from RoleEntity r, CompositeRoleEntity c where ...) instead of an HQL 'join ... on' entity join, with the same inner-join semantics.",
    "Collection parameters (in :x) are written as in (:x) and set with SetParameterList; the method parameters are IEnumerable<string>. Method parameters follow the order in which the parameters first appear in the query text; HQL parameter names are as in the input (first, last, value, name, etc.).",
    "Query class names are the query name with an initial capital plus 'Query' (the method cannot share its class's name); method names are the Java named-query names unchanged.",
    "Element collections of maps (authFlowBindings, registeredNodes, config) are absent from the input and so absent here. The two foreign keys leading out of the excerpt are not mapped. Keys are mapped as in the Java entities; ClientEntity.notBefore and similar primitive int columns that are NULLable in the database stay int as in the input.",
    "All query files are HQL (CSharpQuery + HqlQuery); no LINQ or native SQL is used, so there are no SqlQuery files."
  ]
}
```