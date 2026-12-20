FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }

    public virtual string? name { get; set; }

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

    public virtual string? id { get; set; }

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
        return obj is ClientEntity other && id != null && id == other.id;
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
    public virtual ClientScopeEntity? clientScope { get; set; }

    public virtual string? name { get; set; }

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
    public virtual string? clientScopeId { get; set; }

    public virtual string? clientId { get; set; }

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
    public virtual string? id { get; set; }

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
        return obj is ClientScopeEntity other && id != null && id == other.id;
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
    public virtual ClientScopeEntity? clientScope { get; set; }

    public virtual RoleEntity? role { get; set; }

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

    public CompositeRoleEntity(RoleEntity? parentRole, RoleEntity? childRole)
    {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public virtual RoleEntity? parentRole { get; set; }

    public virtual RoleEntity? childRole { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not CompositeRoleEntity other) return false;
        return string.Equals(parentRole?.id, other.parentRole?.id) && string.Equals(childRole?.id, other.childRole?.id);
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
    public virtual string? id { get; set; }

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
        return obj is CredentialEntity other && id != null && id == other.id;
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
    public virtual UserEntity? user { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? identityProvider { get; set; }

    public virtual string? userId { get; set; }

    public virtual string? userName { get; set; }

    public virtual string? token { get; set; }

    // Read-only view of the key column USER_ID (the column of the association "user"), used by the queries.
    public virtual string? USER_ID { get; set; }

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
    public virtual string? id { get; set; }

    public virtual GroupEntity? group { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupAttributeEntity other && id != null && id == other.id;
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

    public virtual string? id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? parentId { get; set; }

    public virtual string? realm { get; set; }

    public virtual int type { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? organizationId { get; set; }

    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupEntity other && id != null && id == other.id;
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
    public virtual GroupEntity? group { get; set; }

    public virtual string? roleId { get; set; }

    // Read-only view of the key column GROUP_ID (the column of the association "group"), used by the queries.
    public virtual string? GROUP_ID { get; set; }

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
    public virtual string? id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? protocol { get; set; }

    public virtual string? protocolMapper { get; set; }

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ProtocolMapperEntity other && id != null && id == other.id;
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
    public virtual string? id { get; set; }

    public virtual RoleEntity? role { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is RoleAttributeEntity other && id != null && id == other.id;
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
    public virtual string? id { get; set; }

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
        return obj is RoleEntity other && id != null && id == other.id;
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
    public virtual string? id { get; set; }

    public virtual UserEntity? user { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserAttributeEntity other && id != null && id == other.id;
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

    public virtual UserConsentEntity? userConsent { get; set; }

    public virtual string? scopeId { get; set; }

    public virtual string? parameter { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserConsentClientScopeEntity other) return false;
        return string.Equals(userConsent?.id, other.userConsent?.id)
            && string.Equals(scopeId, other.scopeId)
            && string.Equals(parameter, other.parameter);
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
    public virtual string? id { get; set; }

    public virtual UserEntity? user { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientStorageProvider { get; set; }

    public virtual string? externalClientId { get; set; }

    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();

    public virtual long? createdDate { get; set; }

    public virtual long? lastUpdatedDate { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserConsentEntity other && id != null && id == other.id;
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
    public virtual string? id { get; set; }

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

    public virtual void SetEmail(string? email, bool allowDuplicate)
    {
        this.email = email;
        emailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserEntity other && id != null && id == other.id;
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
    public virtual UserEntity? user { get; set; }

    public virtual string? groupId { get; set; }

    public virtual string? membershipType { get; set; }

    // Read-only view of the key column USER_ID (the column of the association "user"), used by the queries.
    public virtual string? USER_ID { get; set; }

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
    public virtual UserEntity? user { get; set; }

    public virtual string? action { get; set; }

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
    public virtual UserEntity? user { get; set; }

    public virtual string? roleId { get; set; }

    // Read-only view of the key column USER_ID (the column of the association "user"), used by the queries.
    public virtual string? USER_ID { get; set; }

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

FILE: Keycloak.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities" schema="{{schema}}">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="StringClob" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" not-null="true" />
    <property name="secret" column="SECRET" type="AnsiString" length="255" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" length="255" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" not-null="true" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" not-null="true" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" not-null="true" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" not-null="true" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" not-null="true" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" not-null="true" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" length="255" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" length="255" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" length="255" />
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" not-null="true" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" not-null="true" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" not-null="true" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" not-null="true" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" not-null="true" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" not-null="true" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="255" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" not-null="true" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" not-null="true" />
    </set>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="AnsiString" length="255" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" length="2147483647" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" length="2147483647" />
    <property name="priority" column="PRIORITY" type="Int32" />
    <property name="salt" column="SALT" type="Binary" length="16" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255" />
    </composite-id>
    <property name="USER_ID" column="USER_ID" type="AnsiString" length="36" insert="false" update="false" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" length="255" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" length="255" />
    <property name="token" column="TOKEN" type="AnsiString" length="2147483647" />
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
    <property name="type" column="TYPE" type="Int32" not-null="true" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="GROUP_ID" column="GROUP_ID" type="AnsiString" length="36" insert="false" update="false" />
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
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" not-null="true" />
    <property name="clientId" column="CLIENT" type="AnsiString" length="36" />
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
    <property name="value" column="VALUE" type="String" length="255" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" length="64" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" length="64" />
    <property name="longValue" column="LONG_VALUE" type="StringClob" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" length="255" />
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
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" length="255" />
    <property name="firstName" column="FIRST_NAME" type="String" length="255" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="lastName" column="LAST_NAME" type="String" length="255" />
    <property name="email" column="EMAIL" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="Boolean" not-null="true" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" not-null="true" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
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
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" length="255" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" not-null="true" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="USER_ID" column="USER_ID" type="AnsiString" length="36" insert="false" update="false" />
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="USER_ID" column="USER_ID" type="AnsiString" length="36" insert="false" update="false" />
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
            .SetParameter("id", id, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString)
            .SetParameter("defaultScope", defaultScope, NHibernateUtil.Boolean);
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
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("protocol", protocol, NHibernateUtil.AnsiString);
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
        const string hql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```sql
select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.USER_ID = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```sql
select link from FederatedIdentityEntity link where link.USER_ID = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.USER_ID = :userId and link.identityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.AnsiString);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```sql
select link from FederatedIdentityEntity link where link.USER_ID = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        const string hql = "select u from UserEntity u where exists ( select link.identityProvider from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.AnsiString)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```sql
select u from UserEntity u where exists ( select link.identityProvider from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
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
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("value", value, NHibernateUtil.String);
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
        const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("parent", parent, NHibernateUtil.AnsiString);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```sql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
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
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameterList("parentIds", parentIds, NHibernateUtil.AnsiString);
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
        const string hql = "select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString)
            .SetParameter("roleId", roleId, NHibernateUtil.AnsiString);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```sql
select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```sql
select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        const string hql = "select m.roleId from GroupRoleMappingEntity m where m.GROUP_ID = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```sql
select m.roleId from GroupRoleMappingEntity m where m.GROUP_ID = :groupId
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
            .SetParameter("client", client, NHibernateUtil.AnsiString);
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
            .SetParameter("client", client, NHibernateUtil.AnsiString);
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
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.AnsiString);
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
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.AnsiString);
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
            .SetParameter("client", client, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String);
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
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString);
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
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String);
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
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameterList("ids", ids, NHibernateUtil.AnsiString);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```sql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm, NHibernateUtil.AnsiString)
            .SetParameter("search", search, NHibernateUtil.String)
            .SetParameterList("ids", ids, NHibernateUtil.AnsiString);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```sql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC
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
            .SetParameter("parentRoleId", parentRoleId, NHibernateUtil.AnsiString);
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
            .SetParameterList("parentRoleIds", parentRoleIds, NHibernateUtil.AnsiString);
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
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("clientId", clientId, NHibernateUtil.AnsiString);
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
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("clientStorageProvider", clientStorageProvider, NHibernateUtil.AnsiString)
            .SetParameter("externalClientId", externalClientId, NHibernateUtil.AnsiString);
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
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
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
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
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
            .SetParameter("email", email, NHibernateUtil.AnsiString)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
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
            .SetParameter("lastName", lastName, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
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
            .SetParameter("first", first, NHibernateUtil.String)
            .SetParameter("last", last, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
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
            .SetParameter("clientInternalId", clientInternalId, NHibernateUtil.AnsiString)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString);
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
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("name", name, NHibernateUtil.AnsiString)
            .SetParameter("value", value, NHibernateUtil.String);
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
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameter("name", name, NHibernateUtil.AnsiString)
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
        const string hql = "select m from UserGroupMembershipEntity m where m.USER_ID = :userId and m.groupId = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("groupId", groupId, NHibernateUtil.AnsiString);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```sql
select m from UserGroupMembershipEntity m where m.USER_ID = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.USER_ID = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```sql
select m from UserGroupMembershipEntity m where m.USER_ID = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        const string hql = "select count(m.USER_ID) from UserGroupMembershipEntity m, UserEntity u where u.id = m.USER_ID and u.realmId = :realmId and m.groupId in (:groupIds)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId, NHibernateUtil.AnsiString)
            .SetParameterList("groupIds", groupIds, NHibernateUtil.AnsiString);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```sql
select count(m.USER_ID) from UserGroupMembershipEntity m, UserEntity u where u.id = m.USER_ID and u.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.USER_ID = :userId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString)
            .SetParameter("roleId", roleId, NHibernateUtil.AnsiString);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```sql
select m from UserRoleMappingEntity m where m.USER_ID = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.USER_ID = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```sql
select m from UserRoleMappingEntity m where m.USER_ID = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        const string hql = "select m.roleId from UserRoleMappingEntity m where m.USER_ID = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId, NHibernateUtil.AnsiString);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```sql
select m.roleId from UserRoleMappingEntity m where m.USER_ID = :userId
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system-reminder block carrying the user's account email address. It was ignored, is not used in any file, and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, model name, date). It was ignored for the translation; only the model name was taken from it for this report."
  ],
  "assumptions": [
    "The C# namespace is the Java package of the input, org.keycloak.models.jpa.entities, written file-scoped.",
    "Property names keep the JPA attribute names exactly, in camelCase (id, realmId, clientId, ...). The HQL therefore keeps the property paths of the source.",
    "The rewritten source queries refer to the key columns USER_ID and GROUP_ID as if they were attributes. Read-only properties named USER_ID (on FederatedIdentityEntity, UserGroupMembershipEntity, UserRoleMappingEntity) and GROUP_ID (on GroupRoleMappingEntity) were added. Each is mapped with insert=false update=false onto the column of the key association, so the HQL text stays as the source wrote it.",
    "userCountInGroups: the implicit inner join m.user.realmId is written as a theta join with UserEntity u on u.id = m.USER_ID. This is the same inner join, so it returns the same count.",
    "getChildRoles and getChildRolesFromParentIds: the ad-hoc 'join CompositeRoleEntity c on ...' is written as a theta join ('from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id ...'). This is an equivalent inner join.",
    "findUserByFederatedIdentityAndRealm: the EXISTS subquery selects link.identityProvider instead of the entity alias. This avoids a multi-column composite-id select list, and EXISTS semantics are unchanged.",
    "credentialByUser keeps the source text unchanged.",
    "HQL boolean literals true/false are kept. NHibernate renders them as 1/0.",
    "Collection parameters ('in :x') are written as 'in (:x)', bound with SetParameterList and taken as IEnumerable<string>. All other parameters keep the source names and are typed string, bool or byte[].",
    "Parameters are bound with explicit NHibernate types matching the column types: AnsiString for varchar, String for nvarchar, Boolean, and Binary for LONG_VALUE_HASH.",
    "Column types: varchar is mapped as AnsiString, nvarchar as String, nvarchar(MAX) as StringClob, varchar(MAX) as AnsiString with length 2147483647, varbinary/binary as Binary, bigint as Int64 (long?), int as Int32, bit as Boolean.",
    "Java primitive int fields on nullable columns (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION) stay int, as in the source. A NULL in these columns fails in both frameworks.",
    "@IdClass entities are mapped as embedded composite-ids (key-property / key-many-to-one) on the entity itself. The nested Java Key classes are therefore not translated, and the entities override Equals/GetHashCode over their key values (using the ids of the referenced entities).",
    "key-many-to-one elements carry no lazy attribute (framework default). Ordinary many-to-one elements are lazy='proxy', mirroring FetchType.LAZY.",
    "mappedBy one-to-many collections are inverse bags. CascadeType.REMOVE maps to cascade='delete'; together with orphanRemoval=true it maps to cascade='delete,delete-orphan'. @BatchSize(20) and @Fetch(SELECT) map to batch-size='20' and fetch='select'.",
    "Element collections of strings (webOrigins, redirectUris, ClientEntity.scopeMappingIds, ClientScopeEntity.scopeMappingIds) are sets over their collection tables.",
    "CredentialEntity.version (@Version) is mapped with <version>. It is exposed as a public virtual property because entity rules require mapped properties to be public virtual.",
    "Behaviour that cannot be expressed in plain mapped properties is simplified:",
    "- UserAttributeEntity: the value/longValue split and the JpaHashUtils hashing in getValue/setValue are not reproduced; value, longValue, longValueHash and longValueHashLowerCase are plain mapped properties.",
    "- RoleEntity: setRealmId/setClientId no longer also set clientRealmConstraint.",
    "- UserConsentClientScopeEntity.parameter is a plain string, not an Optional with the '#N A#' substitution.",
    "- UserGroupMembershipEntity.membershipType is the stored string; MembershipType is outside the excerpt.",
    "- ClientEntity @PrePersist/@PreUpdate methods are kept as plain methods using Unix milliseconds but are not wired to NHibernate events.",
    "- UserEntity.setEmail(email, allowDuplicate) is kept as SetEmail, with Guid.NewGuid().ToString() standing in for KeycloakModelUtils.generateId().",
    "The columns not mapped by the source stay unmapped. These include KEYCLOAK_ROLE.REALM and the CLIENT columns of the omitted element collections.",
    "All mappings are in one document, Keycloak.hbm.xml, with schema '{{schema}}' on the root, on every class and on every collection table. Each query file declares a static class named after the query in PascalCase with the suffix 'Query', holding a method with the query's own name.",
    "No query is written as native SQL or LINQ, so there are no SqlQuery or CSharpLinqQuery files."
  ]
}
```