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
        if (obj is not ClientAttributeEntity other) return false;
        return string.Equals(client?.id, other.client?.id) && string.Equals(name, other.name);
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientEntity that && string.Equals(id, that.id);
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
        if (obj is not ClientScopeAttributeEntity other) return false;
        return string.Equals(clientScope?.id, other.clientScope?.id) && string.Equals(name, other.name);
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeClientMappingEntity other) return false;
        return string.Equals(clientScopeId, other.clientScopeId) && string.Equals(clientId, other.clientId);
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
        return obj is ClientScopeEntity that && string.Equals(id, that.id);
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
        if (obj is not ClientScopeRoleMappingEntity other) return false;
        return string.Equals(clientScope?.id, other.clientScope?.id) && string.Equals(role?.id, other.role?.id);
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
        if (obj is not CompositeRoleEntity that) return false;
        return string.Equals(parentRole?.id, that.parentRole?.id) && string.Equals(childRole?.id, that.childRole?.id);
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is CredentialEntity that && string.Equals(id, that.id);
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not FederatedIdentityEntity other) return false;
        return string.Equals(identityProvider, other.identityProvider) && string.Equals(user?.id, other.user?.id);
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
        return obj is GroupAttributeEntity that && string.Equals(id, that.id);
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
    public static string TOP_PARENT_ID = " ";

    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string parentId { get; set; } = null!;

    public virtual string? realm { get; set; }

    public virtual int type { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? organizationId { get; set; }

    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupEntity that && string.Equals(id, that.id);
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
        if (obj is not GroupRoleMappingEntity other) return false;
        return string.Equals(roleId, other.roleId) && string.Equals(group?.id, other.group?.id);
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
        return obj is ProtocolMapperEntity that && string.Equals(id, that.id);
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
        return obj is RoleAttributeEntity otherRole && string.Equals(id, otherRole.id);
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
    public virtual string id { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? realmId { get; set; }

    public virtual bool clientRole { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is RoleEntity that && string.Equals(id, that.id);
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
    }
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; } = null!;

    public virtual UserEntity user { get; set; } = null!;

    public virtual string name { get; set; } = null!;

    public virtual string? value { get; set; }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserAttributeEntity that && string.Equals(id, that.id);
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

    public virtual UserConsentEntity userConsent { get; set; } = null!;

    public virtual string scopeId { get; set; } = null!;

    public virtual string parameter { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserConsentClientScopeEntity that) return false;
        return string.Equals(userConsent?.id, that.userConsent?.id)
            && string.Equals(scopeId, that.scopeId)
            && string.Equals(parameter, that.parameter);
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
        return obj is UserConsentEntity that && string.Equals(id, that.id);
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
        emailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserEntity that && string.Equals(id, that.id);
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
        if (obj is not UserGroupMembershipEntity other) return false;
        return string.Equals(groupId, other.groupId) && string.Equals(user?.id, other.user?.id);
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
        if (obj is not UserRequiredActionEntity other) return false;
        return string.Equals(action, other.action) && string.Equals(user?.id, other.user?.id);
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
        if (obj is not UserRoleMappingEntity other) return false;
        return string.Equals(roleId, other.roleId) && string.Equals(user?.id, other.user?.id);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy" />
      <key-property name="name" column="NAME" type="String" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="StringClob" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="clientId" column="CLIENT_ID" type="String" length="255" />
    <property name="enabled" column="ENABLED" not-null="true" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" not-null="true" />
    <property name="secret" column="SECRET" type="String" length="255" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="String" length="255" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="String" length="255" />
    <property name="notBefore" column="NOT_BEFORE" />
    <property name="publicClient" column="PUBLIC_CLIENT" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="String" length="255" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" not-null="true" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" not-null="true" />
    <property name="realmId" column="REALM_ID" type="String" length="36" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="String" length="255" not-null="true" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="String" length="255" not-null="true" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" not-null="true" />
    <property name="rootUrl" column="ROOT_URL" type="String" length="255" />
    <property name="baseUrl" column="BASE_URL" type="String" length="255" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="String" length="255" />
    <property name="bearerOnly" column="BEARER_ONLY" not-null="true" />
    <property name="consentRequired" column="CONSENT_REQUIRED" not-null="true" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" not-null="true" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" not-null="true" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" not-null="true" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" not-null="true" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="String" length="36" not-null="true" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" lazy="proxy" />
      <key-property name="name" column="NAME" type="String" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="String" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="String" length="255" />
      <key-property name="clientId" column="CLIENT_ID" type="String" length="255" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" not-null="true" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan" lazy="true">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" type="String" length="36" />
    <property name="protocol" column="PROTOCOL" type="String" length="255" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan" lazy="true">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="String" length="36" not-null="true" />
    </set>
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
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="String" length="255" />
    <property name="userLabel" column="USER_LABEL" type="String" length="255" />
    <property name="createdDate" column="CREATED_DATE" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="secretData" column="SECRET_DATA" type="StringClob" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="StringClob" />
    <property name="priority" column="PRIORITY" />
    <property name="salt" column="SALT" type="Binary" length="16" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="String" length="255" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="String" length="36" />
    <property name="userId" column="FEDERATED_USER_ID" type="String" length="255" />
    <property name="userName" column="FEDERATED_USERNAME" type="String" length="255" />
    <property name="token" column="TOKEN" type="StringClob" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy" />
    <property name="name" column="NAME" type="String" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="parentId" column="PARENT_GROUP" type="String" length="36" />
    <property name="realm" column="REALM_ID" type="String" length="36" />
    <property name="type" column="TYPE" not-null="true" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="organizationId" column="ORG_ID" type="String" length="255" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan" lazy="true">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy" />
      <key-property name="roleId" column="ROLE_ID" type="String" length="36" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="protocol" column="PROTOCOL" type="String" length="255" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="String" length="255" />
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy" />
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="proxy" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy" />
    <property name="name" column="NAME" type="String" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="realmId" column="REALM_ID" type="String" length="255" />
    <property name="clientRole" column="CLIENT_ROLE" not-null="true" />
    <property name="clientId" column="CLIENT" type="String" length="36" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="String" length="36" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="name" column="NAME" type="String" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" length="64" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" length="64" />
    <property name="longValue" column="LONG_VALUE" type="StringClob" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" lazy="proxy" />
      <key-property name="scopeId" column="SCOPE_ID" type="String" length="36" />
      <key-property name="parameter" column="PARAMETER" type="String" length="255" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="clientId" column="CLIENT_ID" type="String" length="255" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="String" length="36" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="String" length="255" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="String" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" length="255" />
    <property name="firstName" column="FIRST_NAME" type="String" length="255" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="lastName" column="LAST_NAME" type="String" length="255" />
    <property name="email" column="EMAIL" type="String" length="255" />
    <property name="enabled" column="ENABLED" not-null="true" />
    <property name="emailVerified" column="EMAIL_VERIFIED" not-null="true" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="String" length="255" />
    <property name="realmId" column="REALM_ID" type="String" length="255" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" type="String" length="255" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="String" length="255" />
    <property name="notBefore" column="NOT_BEFORE" not-null="true" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="groupId" column="GROUP_ID" type="String" length="36" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="String" length="255" not-null="true" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="action" column="REQUIRED_ACTION" type="String" length="255" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
      <key-property name="roleId" column="ROLE_ID" type="String" length="255" />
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
            .SetParameter("id", id)
            .SetParameter("realm", realm);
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
            .SetParameter("realm", realm);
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
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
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
            .SetParameter("realm", realm);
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
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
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
            .SetParameter("userId", userId);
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
            .SetParameter("userId", userId);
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
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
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
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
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
            .SetParameter("name", name)
            .SetParameter("value", value);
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
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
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
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds, NHibernateUtil.String);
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
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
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
            .SetParameter("groupId", groupId);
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
            .SetParameter("groupId", groupId);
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
            .SetParameter("client", client);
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
            .SetParameter("client", client);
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
            .SetParameter("name", name)
            .SetParameter("client", client);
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
            .SetParameter("name", name)
            .SetParameter("client", client);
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
        const string hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```sql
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
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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
            .SetParameter("realm", realm);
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
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```sql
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
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids, NHibernateUtil.String);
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
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids, NHibernateUtil.String);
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
            .SetParameter("parentRoleId", parentRoleId);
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
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds, NHibernateUtil.String);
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
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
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
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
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
            .SetParameter("userId", userId);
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
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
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
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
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
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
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
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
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
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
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
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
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
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash, NHibernateUtil.Binary);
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
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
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
            .SetParameter("userId", userId);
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
        const string hql = "select count(u.id) from UserGroupMembershipEntity m, UserEntity u where u.id = m.user.id and u.realmId = :realmId and m.groupId in (:groupIds)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds, NHibernateUtil.String);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```sql
select count(u.id) from UserGroupMembershipEntity m, UserEntity u where u.id = m.user.id and u.realmId = :realmId and m.groupId in (:groupIds)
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
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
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
            .SetParameter("userId", userId);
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
            .SetParameter("userId", userId);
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's account email address as context. It was ignored and not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date). It was ignored."
  ],
  "assumptions": [
    "The C# namespace is the Java package, org.keycloak.models.jpa.entities, used as a file-scoped namespace in every file. The hbm.xml root carries namespace=\"org.keycloak.models.jpa.entities\" and no assembly attribute.",
    "Property names keep the Java field names exactly, in camelCase (id, realmId, user, group, value, ...). This lets the HQL use the same property paths as the JPQL. Mapped properties are public virtual auto-properties.",
    "All 22 entity mappings are in one document, Entities.hbm.xml. Every class and every collection table carries schema=\"{{schema}}\".",
    "@IdClass entities are mapped as embedded <composite-id> (no id class), with key-property and key-many-to-one (lazy=\"proxy\"). Their properties stay directly on the entity, as with @IdClass, and the entity overrides Equals/GetHashCode over the key values (referenced entities compared by id). The nested Java Key classes are not translated because NHibernate's embedded composite id does not need them.",
    "Ids are assigned (generator=\"assigned\") because the Java code has no @GeneratedValue. CredentialEntity.version is mapped as <version> on VERSION.",
    "@ElementCollection Set<String> becomes <set> with <element> over WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING and CLIENT_SCOPE_ROLE_MAPPING. CLIENT_SCOPE_ROLE_MAPPING is also mapped by ClientScopeRoleMappingEntity, as in the source.",
    "@OneToMany(mappedBy) becomes an inverse <bag>. The cascade is \"delete,delete-orphan\" where orphanRemoval=true and \"delete\" otherwise. @BatchSize(20) becomes batch-size=\"20\". RoleEntity.attributes (Java List with no order column) is a bag over IList<T>.",
    "Java primitive int/boolean are C# int/bool and Long is long?. NOT_BEFORE, NODE_REREG_TIMEOUT and PRIORITY are nullable columns, but they stay int as in Java (Hibernate also fails to put NULL into a primitive). varchar(MAX)/nvarchar(MAX) columns use StringClob, and binary columns use Binary.",
    "The rewritten queries compare the FK column ('m.USER_ID', 'm.GROUP_ID', 'link.USER_ID'). They are written as m.user.id / m.group.id / link.user.id. NHibernate resolves these to the FK column without a join, so the predicate is the same.",
    "credentialByUser: 'cred.user = u' is written as 'cred.user.id = u.id'. The EXISTS subqueries select a single column instead of the entity; this does not change which rows EXISTS matches.",
    "getChildRoles and getChildRolesFromParentIds: the entity join 'join CompositeRoleEntity c on ...' is written as the equivalent theta-style inner join ('from RoleEntity r, CompositeRoleEntity c where ...').",
    "userCountInGroups: the implicit join 'm.user.realmId' is written as an explicit theta inner join to UserEntity u. count(m.USER_ID) becomes count(u.id), which counts the same non-null values. The result is a long (Int64).",
    "Collection-valued parameters (parentIds, ids, parentRoleIds, groupIds) are IEnumerable<string>, bound with SetParameterList as String. Behaviour with an empty collection is left to NHibernate.",
    "Scalar parameters are bound with the generic SetParameter. longValueHash is byte[], bound as Binary, and defaultScope is bool.",
    "The boolean literals true/false in HQL are rendered by the SQL Server dialect as 1/0.",
    "Java business logic beyond plain accessors is not ported: UserAttributeEntity value/longValue splitting with JpaHashUtils hashing, RoleEntity setters copying into clientRealmConstraint, the UserConsentClientScopeEntity Optional parameter getter, and the MembershipType enum conversion (membershipType is mapped as a string). ClientEntity's @PrePersist/@PreUpdate methods are kept as plain virtual methods, but NHibernate does not call them. UserEntity keeps setEmail(email, allowDuplicate), and its emailConstraint default uses Guid.NewGuid() in place of KeycloakModelUtils.generateId(). None of this affects the mapped columns or the query results.",
    "UserRequiredActionEntity.equals in Java compares action by reference. The C# version uses string equality.",
    "Element collections and query parameters use the default NHibernate String type (nvarchar parameters), also for varchar columns. This avoids lossy conversion of parameters; SQL Server's implicit conversion gives the same rows."
  ]
}
```