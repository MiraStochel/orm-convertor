FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = null!;

    public virtual string name { get; set; } = null!;

    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientAttributeEntity other
            && client?.id == other.client?.id
            && name == other.name;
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

    public virtual int? notBefore { get; set; } = 0;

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

    public virtual int? nodeReRegistrationTimeout { get; set; } = 0;

    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();

    // @PrePersist in the source: to be called before the entity is saved.
    public virtual void updateTimestampsOnCreate()
    {
        createdTimestamp ??= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        lastModifiedTimestamp ??= createdTimestamp;
    }

    // @PreUpdate in the source: to be called before a changed entity is flushed.
    public virtual void updateLastModifiedTimestamp()
    {
        lastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientEntity other && id == other.id;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientScopeAttributeEntity other
            && clientScope?.id == other.clientScope?.id
            && name == other.name;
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

/// <summary>Binding between client and clientScope.</summary>
public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = null!;

    public virtual string clientId { get; set; } = null!;

    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientScopeClientMappingEntity other
            && clientScopeId == other.clientScopeId
            && clientId == other.clientId;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientScopeEntity other && id == other.id;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientScopeRoleMappingEntity other
            && clientScope?.id == other.clientScope?.id
            && role?.id == other.role?.id;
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

/// <summary>Manages composite role relations.</summary>
public class CompositeRoleEntity
{
    public CompositeRoleEntity()
    {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole)
    {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public virtual RoleEntity parentRole { get; set; } = null!;

    public virtual RoleEntity childRole { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is CompositeRoleEntity other
            && parentRole?.id == other.parentRole?.id
            && childRole?.id == other.childRole?.id;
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

    public virtual int? priority { get; set; } = 0;

    // Needed just for backwards compatibility when migrating old credentials.
    public virtual byte[]? salt { get; set; }

    public virtual int? version { get; set; } = 0;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is CredentialEntity other && id == other.id;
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

    // The id of the user at the identity provider (FEDERATED_USER_ID), not the key of the user.
    public virtual string? userId { get; set; }

    public virtual string? userName { get; set; }

    public virtual string? token { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is FederatedIdentityEntity other
            && identityProvider == other.identityProvider
            && user?.id == other.user?.id;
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

    public virtual GroupEntity group { get; set; } = null!;

    public virtual string name { get; set; } = null!;

    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupAttributeEntity other && id == other.id;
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
    /// <summary>ID set in the PARENT column to mark the group as top level.</summary>
    public const string TOP_PARENT_ID = " ";

    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string parentId { get; set; } = null!;

    public virtual string? realm { get; set; }

    public virtual int type { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    // For a group of an organization: the organization that owns this group.
    public virtual string? organizationId { get; set; }

    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupEntity other && id == other.id;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupRoleMappingEntity other
            && roleId == other.roleId
            && group?.id == other.group?.id;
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

    public virtual string name { get; set; } = null!;

    public virtual string protocol { get; set; } = null!;

    public virtual string protocolMapper { get; set; } = null!;

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ProtocolMapperEntity other && id == other.id;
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

    public virtual RoleEntity role { get; set; } = null!;

    public virtual string name { get; set; } = null!;

    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is RoleAttributeEntity other && id == other.id;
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
    // NHibernate reads and writes these two fields directly, so that loading a row
    // does not run the setters below, which also change clientRealmConstraint.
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

    // Ensures that either name+client or name+realm are unique.
    public virtual string? clientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is RoleEntity other && id == other.id;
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
    public virtual string id { get; set; } = null!;

    public virtual UserEntity user { get; set; } = null!;

    public virtual string name { get; set; } = null!;

    // The bare column VALUE; getValue() and setValue() choose between it and longValue.
    public virtual string? value { get; set; }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    public virtual string? getValue()
    {
        if (value != null && longValue != null)
        {
            throw new InvalidOperationException(
                $"User with id {user?.id} should not have set both `value` and `longValue` for attribute {name}.");
        }

        return value ?? longValue;
    }

    public virtual void setValue(string? newValue)
    {
        if (newValue != null && newValue.Length > 255)
        {
            value = null;
            longValue = newValue;
            longValueHash = SHA512.HashData(Encoding.UTF8.GetBytes(newValue));
            longValueHashLowerCase = SHA512.HashData(Encoding.UTF8.GetBytes(newValue.ToLowerInvariant()));
        }
        else
        {
            value = newValue;
            longValue = null;
            longValueHash = null;
            longValueHashLowerCase = null;
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserAttributeEntity other && id == other.id;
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
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity userConsent { get; set; } = null!;

    public virtual string scopeId { get; set; } = null!;

    // The bare column PARAMETER; getParameter() and setParameter() translate the "not available" marker.
    public virtual string parameter { get; set; } = null!;

    public virtual string? getParameter()
    {
        return parameter == NOT_AVAILABLE_PARAM ? null : parameter;
    }

    public virtual void setParameter(string? newParameter)
    {
        parameter = newParameter ?? NOT_AVAILABLE_PARAM;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserConsentClientScopeEntity other
            && userConsent?.id == other.userConsent?.id
            && scopeId == other.scopeId
            && parameter == other.parameter;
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

    public virtual UserEntity user { get; set; } = null!;

    public virtual string? clientId { get; set; }

    public virtual string? clientStorageProvider { get; set; }

    public virtual string? externalClientId { get; set; }

    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    public virtual long? createdDate { get; set; }

    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserConsentEntity other && id == other.id;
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

    // Makes it possible to switch unique email constraints on and off in the realm settings.
    public virtual string? emailConstraint { get; set; } = Guid.NewGuid().ToString();

    public virtual string? realmId { get; set; }

    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();

    public virtual ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();

    public virtual ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();

    public virtual ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();

    public virtual string? federationLink { get; set; }

    public virtual string? serviceAccountClientLink { get; set; }

    public virtual int notBefore { get; set; }

    public virtual void setEmail(string? newEmail, bool allowDuplicate)
    {
        email = newEmail;
        emailConstraint = newEmail == null || allowDuplicate ? Guid.NewGuid().ToString() : newEmail;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserEntity other && id == other.id;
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

    public virtual string membershipType { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserGroupMembershipEntity other
            && groupId == other.groupId
            && user?.id == other.user?.id;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserRequiredActionEntity other
            && action == other.action
            && user?.id == other.user?.id;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserRoleMappingEntity other
            && roleId == other.roleId
            && user?.id == other.user?.id;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities" schema="{{schema}}">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="StringClob" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="enabled" column="ENABLED" not-null="true" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" not-null="true" />
    <property name="secret" column="SECRET" type="AnsiString" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" />
    <property name="publicClient" column="PUBLIC_CLIENT" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" not-null="true" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" not-null="true" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" not-null="true" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" not-null="true" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" not-null="true" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" />
    <property name="bearerOnly" column="BEARER_ONLY" not-null="true" />
    <property name="consentRequired" column="CONSENT_REQUIRED" not-null="true" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" not-null="true" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" not-null="true" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" not-null="true" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" not-null="true" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" not-null="true" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" not-null="true" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="description" column="DESCRIPTION" type="String" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" not-null="true" />
    </set>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" column="SCOPE_ID" class="ClientScopeEntity" />
      <key-many-to-one name="role" column="ROLE_ID" class="RoleEntity" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" column="COMPOSITE" class="RoleEntity" />
      <key-many-to-one name="childRole" column="CHILD_ROLE" class="RoleEntity" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="AnsiString" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" />
    <property name="createdDate" column="CREATED_DATE" />
    <many-to-one name="user" column="USER_ID" class="UserEntity" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" length="2147483647" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" length="2147483647" />
    <property name="priority" column="PRIORITY" />
    <property name="salt" column="SALT" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" />
    <property name="token" column="TOKEN" type="AnsiString" length="2147483647" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" column="GROUP_ID" class="GroupEntity" not-null="true" />
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" not-null="true" />
    <property name="realm" column="REALM_ID" type="AnsiString" />
    <property name="type" column="TYPE" not-null="true" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" column="GROUP_ID" class="GroupEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" not-null="true" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" not-null="true" />
    <many-to-one name="client" column="CLIENT_ID" class="ClientEntity" />
    <many-to-one name="clientScope" column="CLIENT_SCOPE_ID" class="ClientScopeEntity" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" column="ROLE_ID" class="RoleEntity" not-null="true" />
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="AnsiString" access="field.camelcase-underscore" />
    <property name="clientRole" column="CLIENT_ROLE" not-null="true" />
    <property name="clientId" column="CLIENT" type="AnsiString" access="field.camelcase-underscore" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" not-null="true" />
    <property name="name" column="NAME" type="AnsiString" not-null="true" />
    <property name="value" column="VALUE" type="String" />
    <property name="longValueHash" column="LONG_VALUE_HASH" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" />
    <property name="longValue" column="LONG_VALUE" type="StringClob" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" column="USER_CONSENT_ID" class="UserConsentEntity" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" column="USER_ID" class="UserEntity" not-null="true" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" />
    <property name="firstName" column="FIRST_NAME" type="String" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="lastName" column="LAST_NAME" type="String" />
    <property name="email" column="EMAIL" type="AnsiString" />
    <property name="enabled" column="ENABLED" not-null="true" />
    <property name="emailVerified" column="EMAIL_VERIFIED" not-null="true" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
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
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" not-null="true" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" not-null="true" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" column="USER_ID" class="UserEntity" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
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
        const string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";

        return session.CreateQuery(hql)
            .SetString("id", id)
            .SetString("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```sql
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
        const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";

        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```sql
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
        const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetString("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```sql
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
        const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetString("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```sql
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
        const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";

        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetBoolean("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```sql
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
        const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";

        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```sql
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
        const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```sql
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
        const string hql = "select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority";

        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```sql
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
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";

        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```sql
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
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";

        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";

        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("identityProvider", identityProvider)
            .SetString("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```sql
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
        const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";

        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```sql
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
        const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc";

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```sql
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
        const string hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)";

        // An empty list matches no row in the source; "in (null)" does the same here.
        var values = new List<string?>(parentIds);
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetParameterList("parentIds", values, NHibernateUtil.String);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```sql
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
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";

        return session.CreateQuery(hql)
            .SetString("groupId", groupId)
            .SetString("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```sql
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
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";

        return session.CreateQuery(hql)
            .SetString("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```sql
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
        const string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";

        return session.CreateQuery(hql)
            .SetString("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```sql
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
        const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";

        return session.CreateQuery(hql)
            .SetString("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```sql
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
        const string hql = "select role.id from RoleEntity role where role.clientId = :client";

        return session.CreateQuery(hql)
            .SetString("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```sql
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
        const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";

        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```sql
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
        const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";

        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```sql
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
        const string hql = "select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";

        return session.CreateQuery(hql)
            .SetString("client", client)
            .SetString("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```sql
select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";

        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```sql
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
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";

        return session.CreateQuery(hql)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```sql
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
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```sql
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
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```sql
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
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```sql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc";

        // An empty list matches no row in the source; "in (null)" does the same here.
        var values = new List<string?>(ids);
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetParameterList("ids", values, NHibernateUtil.String);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```sql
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
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc";

        // An empty list matches no row in the source; "in (null)" does the same here.
        var values = new List<string?>(ids);
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("search", search)
            .SetParameterList("ids", values, NHibernateUtil.String);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```sql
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
        const string hql = "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId";

        return session.CreateQuery(hql)
            .SetString("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```sql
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
        const string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)";

        // An empty list matches no row in the source; "in (null)" does the same here.
        var values = new List<string?>(parentRoleIds);
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", values, NHibernateUtil.String);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```sql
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
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";

        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```sql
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
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";

        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("clientStorageProvider", clientStorageProvider)
            .SetString("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```sql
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
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";

        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";

        return session.CreateQuery(hql)
            .SetString("username", username)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";

        return session.CreateQuery(hql)
            .SetString("email", email)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";

        return session.CreateQuery(hql)
            .SetString("lastName", lastName)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";

        return session.CreateQuery(hql)
            .SetString("first", first)
            .SetString("last", last)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";

        return session.CreateQuery(hql)
            .SetString("clientInternalId", clientInternalId)
            .SetString("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";

        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("name", name)
            .SetString("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```sql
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
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";

        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("name", name)
            .SetBinary("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```sql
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
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";

        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```sql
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
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";

        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```sql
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
        const string hql = "select count(m.user.id) from UserGroupMembershipEntity m join m.user u where u.realmId = :realmId and m.groupId in (:groupIds)";

        // An empty list matches no row in the source; "in (null)" does the same here.
        var values = new List<string?>(groupIds);
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetParameterList("groupIds", values, NHibernateUtil.String);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```sql
select count(m.user.id) from UserGroupMembershipEntity m join m.user u where u.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";

        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```sql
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
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";

        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```sql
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
        const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";

        return session.CreateQuery(hql)
            .SetString("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```sql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used for the translation: a system prompt (agent identity, writing-speed note, model name, knowledge cutoff, current date)",
    "Supplied by the interface, not used: environment details (working directory, operating system, shell, handling rules for downloaded files)",
    "Supplied by the interface, not used: the user's email address"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate 5.x alone.",
    "Names are kept literally: the namespace is org.keycloak.models.jpa.entities, the properties carry the camelCase names of the Java fields, and each query method carries the name of its named query. Method parameters follow the order of first appearance in the source query.",
    "USER_ID and GROUP_ID in the source queries (link.USER_ID, m.USER_ID, m.GROUP_ID) are no attributes of the entities; they are read as the join columns of the associations user and group and written as user.id and group.id.",
    "varchar columns are mapped as AnsiString and nvarchar columns as String or StringClob. Query parameters of type string are nevertheless bound as nvarchar (SetString), because the Microsoft JDBC driver sends strings as Unicode by default; this keeps the comparison rules of the source and avoids lossy conversion of characters outside the code page. As in the source, it can cost index seeks on varchar columns.",
    "List parameters are IEnumerable<string>. For an empty list the source is taken to return no row (count 0); the translation binds a single null, so that 'in (null)' gives the same result.",
    "The entity joins 'join CompositeRoleEntity c on ...' are written as an equivalent inner join in theta style (from RoleEntity r, CompositeRoleEntity c where ...).",
    "The subqueries under exists select a single column instead of an entity, and cred.user = u is written as cred.user.id = u.id; the result of exists does not change. The implicit join m.user.realmId in userCountInGroups is written as an explicit inner join.",
    "The columns CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY and CREDENTIAL.VERSION are nullable while the Java fields are int; they are mapped as int? with the initial value 0, so a NULL is read as null.",
    "Classes with an IdClass are mapped with an embedded composite-id, where the entity is its own key; the nested Key classes are therefore omitted, and Equals and GetHashCode are defined on the entities by the key values.",
    "Equals and GetHashCode compare the ids of associated entities, so that no proxy is loaded. They accept proxies where the Java code compares getClass().",
    "UserAttributeEntity.value and UserConsentClientScopeEntity.parameter map the bare columns; the logic of the Java accessors is in the methods getValue/setValue and getParameter/setParameter. getParameter returns null instead of an empty Optional.",
    "JpaHashUtils is not part of the input; its hashes are assumed to be SHA-512 over the UTF-8 bytes of the value and of the lower-cased value, which fits binary(64).",
    "KeycloakModelUtils.generateId is not part of the input and is assumed to generate a random UUID string; Guid.NewGuid().ToString() replaces it.",
    "The enum MembershipType is not part of the input; membershipType is exposed as the stored string.",
    "RoleEntity.realmId and RoleEntity.clientId are mapped with field access, because their setters also set clientRealmConstraint as in the source and must not do so while a row is loaded.",
    "The callbacks @PrePersist and @PreUpdate of ClientEntity are kept as the public methods updateTimestampsOnCreate and updateLastModifiedTimestamp. NHibernate does not call them without an event listener, which the caller's environment does not register; they do not affect the queries.",
    "CascadeType.REMOVE is mapped as cascade delete, with delete-orphan added where orphanRemoval is true.",
    "The column KEYCLOAK_ROLE.REALM is not mapped, because the input does not map it. Unique constraints are not repeated in the mapping, since no schema is generated.",
    "The fences of the .hql files carry the language tag sql only for display; their content is HQL."
  ]
}
```