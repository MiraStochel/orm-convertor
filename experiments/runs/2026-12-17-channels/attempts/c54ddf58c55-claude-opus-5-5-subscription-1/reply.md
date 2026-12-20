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
        return client?.id == other.client?.id && name == other.name;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = client?.id?.GetHashCode() ?? 0;
            result = 31 * result + (name?.GetHashCode() ?? 0);
            return result;
        }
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
        createdTimestamp ??= now;
        lastModifiedTimestamp ??= createdTimestamp;
    }

    public virtual void updateLastModifiedTimestamp()
    {
        lastModifiedTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientEntity that) return false;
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
    public virtual ClientScopeEntity? clientScope { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeAttributeEntity other) return false;
        return clientScope?.id == other.clientScope?.id && name == other.name;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = clientScope?.id?.GetHashCode() ?? 0;
            result = 31 * result + (name?.GetHashCode() ?? 0);
            return result;
        }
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
        return clientScopeId == other.clientScopeId && clientId == other.clientId;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = clientScopeId?.GetHashCode() ?? 0;
            result = 31 * result + (clientId?.GetHashCode() ?? 0);
            return result;
        }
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
        if (obj is not ClientScopeEntity that) return false;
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
    public virtual ClientScopeEntity? clientScope { get; set; }

    public virtual RoleEntity? role { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeRoleMappingEntity other) return false;
        return clientScope?.id == other.clientScope?.id && role?.id == other.role?.id;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = clientScope?.id?.GetHashCode() ?? 0;
            result = 31 * result + (role?.id?.GetHashCode() ?? 0);
            return result;
        }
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

    public virtual RoleEntity? parentRole { get; set; }

    public virtual RoleEntity? childRole { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not CompositeRoleEntity that) return false;
        return parentRole?.id == that.parentRole?.id && childRole?.id == that.childRole?.id;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = childRole?.id?.GetHashCode() ?? 0;
            result = 31 * result + (parentRole?.id?.GetHashCode() ?? 0);
            return result;
        }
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
        if (obj is not CredentialEntity that) return false;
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
    public virtual UserEntity? user { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? identityProvider { get; set; }

    public virtual string? userId { get; set; }

    public virtual string? userName { get; set; }

    public virtual string? token { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not FederatedIdentityEntity other) return false;
        return identityProvider == other.identityProvider && user?.id == other.user?.id;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (identityProvider?.GetHashCode() ?? 0);
            return result;
        }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not GroupAttributeEntity that) return false;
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
    public const string TOP_PARENT_ID = " ";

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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not GroupEntity that) return false;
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
    public virtual GroupEntity? group { get; set; }

    public virtual string? roleId { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not GroupRoleMappingEntity other) return false;
        return roleId == other.roleId && group?.id == other.group?.id;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = group?.id?.GetHashCode() ?? 0;
            result = 31 * result + (roleId?.GetHashCode() ?? 0);
            return result;
        }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ProtocolMapperEntity that) return false;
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

    public override bool Equals(object? obj)
    {
        if (obj is RoleAttributeEntity otherRole)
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

    public virtual string? clientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not RoleEntity that) return false;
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
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; } = null!;

    public virtual UserEntity? user { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserAttributeEntity that) return false;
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
    public const string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity? userConsent { get; set; }

    public virtual string? scopeId { get; set; }

    public virtual string? parameter { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserConsentClientScopeEntity that) return false;
        return userConsent?.id == that.userConsent?.id
            && scopeId == that.scopeId
            && parameter == that.parameter;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = userConsent?.id?.GetHashCode() ?? 0;
            result = 31 * result + (scopeId?.GetHashCode() ?? 0);
            result = 31 * result + (parameter?.GetHashCode() ?? 0);
            return result;
        }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserConsentEntity that) return false;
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
        if (obj is not UserEntity that) return false;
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
    public virtual UserEntity? user { get; set; }

    public virtual string? groupId { get; set; }

    public virtual string? membershipType { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserGroupMembershipEntity other) return false;
        return groupId == other.groupId && user?.id == other.user?.id;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (groupId?.GetHashCode() ?? 0);
            return result;
        }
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
        return action == other.action && user?.id == other.user?.id;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (action?.GetHashCode() ?? 0);
            return result;
        }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserRoleMappingEntity other) return false;
        return roleId == other.roleId && user?.id == other.user?.id;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (roleId?.GetHashCode() ?? 0);
            return result;
        }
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
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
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
      <element column="ROLE_ID" type="AnsiString" length="36" />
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
      <element column="ROLE_ID" type="AnsiString" length="36" />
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
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" access="nosetter.camelcase-underscore" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" not-null="true" />
    <property name="clientId" column="CLIENT" type="AnsiString" length="36" access="nosetter.camelcase-underscore" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete" batch-size="20" fetch="select">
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
    <bag name="attributes" inverse="true" cascade="delete" batch-size="20" fetch="select">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" batch-size="20" fetch="select">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" batch-size="20" fetch="select">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" batch-size="20" fetch="select">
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
        const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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
        const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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
        const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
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
        const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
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
        const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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
        const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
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
        const string hql = "select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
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
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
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
        const string hql = "select u from UserEntity u where exists (select link.identityProvider from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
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
        const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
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
        const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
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
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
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
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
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
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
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
        const string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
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
        const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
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
        const string hql = "select role.id from RoleEntity role where role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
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
        const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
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
        const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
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
        const string hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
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
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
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
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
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
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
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
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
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
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name ASC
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
        const string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)";
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds);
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
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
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
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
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
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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
        const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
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
        const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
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
        const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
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
        const string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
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
        const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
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
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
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
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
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
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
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
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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
        const string hql = "select count(m.user.id) from UserGroupMembershipEntity m where exists (select u.id from UserEntity u where u.id = m.user.id and u.realmId = :realmId) and m.groupId in (:groupIds)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.user.id) from UserGroupMembershipEntity m where exists (select u.id from UserEntity u where u.id = m.user.id and u.realmId = :realmId) and m.groupId in (:groupIds)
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
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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
        const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder holding the user's email address was supplied by the interface; it was ignored and not used in the translation.",
    "An environment description (working directory, platform, shell, OS version, model name, date) was supplied by the interface; it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "The C# namespace is the Java package as written: org.keycloak.models.jpa.entities. The mapping document uses it as its namespace attribute and carries no assembly attribute.",
    "Property names keep the Java attribute names exactly, in lower camel case (id, realmId, user, ...), so the HQL paths stay unchanged. Query methods keep the named-query names. Each method sits in a static class named after the query with the suffix 'Query', because C# forbids a member having the same name as its enclosing type.",
    "All mappings are in one hbm.xml file, Keycloak.hbm.xml. {{schema}} is set on the root element, on every class and on every collection table.",
    "Every @IdClass entity is mapped as an embedded composite-id (key-property / key-many-to-one) and overrides Equals/GetHashCode on the key parts. The Java nested Key classes are not translated because NHibernate does not need them.",
    "varchar columns are mapped as AnsiString and nvarchar columns (the @Nationalized attributes) as String, so parameters get the same SQL types Hibernate sends. Columns with NHibernate parameter typing use the type the HQL expects for that parameter.",
    "nvarchar(MAX) columns (CLIENT_ATTRIBUTES.VALUE, USER_ATTRIBUTE.LONG_VALUE) are mapped as StringClob. varchar(MAX) columns (SECRET_DATA, CREDENTIAL_DATA, TOKEN) are mapped as AnsiString with length 2147483647.",
    "The rewritten queries that compare the pseudo-attribute USER_ID / GROUP_ID (the key column of a @ManyToOne @Id) are written as m.user.id / m.group.id / link.user.id. NHibernate resolves these to the same foreign-key column.",
    "userCountInGroups counts m.user.id, which is the USER_ID column and is never null. Its condition on the user's realm is written as a correlated exists over UserEntity joined on the primary key, which returns the same count as the implicit inner join through m.user. This avoids relying on implicit-join navigation through a key-many-to-one.",
    "getChildRoles and getChildRolesFromParentIds express the JPA entity join 'join CompositeRoleEntity c on ...' as an equivalent theta-style inner join in the FROM/WHERE clauses.",
    "Inside exists subqueries a single column is selected (u.id, link.identityProvider) instead of the whole entity, so no multi-column select list is produced for a composite-key entity. The rows returned are unchanged.",
    "JPA 'in :param' is written as 'in (:param)' with SetParameterList. Collection parameters are typed IEnumerable<string>, and callers are assumed to pass non-empty collections.",
    "String parameters are typed string, defaultScope bool, longValueHash byte[].",
    "Boolean literals true/false are kept in the HQL. NHibernate renders them as 1/0 for SQL Server.",
    "Java behaviour beyond column mapping is simplified. UserAttributeEntity value/longValue/hash splitting (it needs JpaHashUtils) and its combined getter become plain properties for the mapped columns. UserConsentClientScopeEntity.parameter is a plain string, not Optional with the '#N A#' substitution, though NOT_AVAILABLE_PARAM is kept as a constant. UserGroupMembershipEntity.membershipType is the stored string, not the MembershipType enum.",
    "RoleEntity keeps the side effect of setRealmId/setClientId on clientRealmConstraint in its property setters. NHibernate writes these two properties through their backing fields (access nosetter.camelcase-underscore), so loading a row does not overwrite the stored constraint.",
    "UserEntity.emailConstraint defaults to Guid.NewGuid().ToString(), standing in for KeycloakModelUtils.generateId(). setEmail(email, allowDuplicate) is kept as a virtual method.",
    "The @PrePersist/@PreUpdate methods of ClientEntity are kept as plain virtual methods. They are not wired to NHibernate events, since no configuration or listener is part of the answer.",
    "CredentialEntity.version is mapped as an NHibernate <version> on the VERSION column. Java primitive int attributes over nullable columns (priority, version, CLIENT.NOT_BEFORE, NODE_REREG_TIMEOUT) stay non-nullable int, as in the source.",
    "Cascade REMOVE + orphanRemoval is mapped as cascade=\"delete,delete-orphan\", and REMOVE alone as cascade=\"delete\". All one-to-many collections are inverse bags on the child's foreign-key column. @BatchSize(20) and @Fetch(SELECT) are mapped as batch-size=\"20\" and fetch=\"select\".",
    "The element collections left out of the excerpt (authFlowBindings, registeredNodes, config) are not mapped. The element collections in the excerpt (webOrigins, redirectUris, scopeMappingIds) are mapped as sets of strings.",
    "The interface's own environment block describes tools that can run commands, but none were used. The task rules forbid them, and the environment states that no command or file tools are available."
  ]
}
```