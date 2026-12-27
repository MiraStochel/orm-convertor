FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientAttributeEntity key) return false;
        return string.Equals(this.client?.id, key.client?.id) && string.Equals(this.name, key.name);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.client?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.name?.GetHashCode() ?? 0);
            return result;
        }
    }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeAttributeEntity key) return false;
        return string.Equals(this.clientScope?.id, key.clientScope?.id) && string.Equals(this.name, key.name);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.clientScope?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.name?.GetHashCode() ?? 0);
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeClientMappingEntity key) return false;
        return string.Equals(this.clientScopeId, key.clientScopeId) && string.Equals(this.clientId, key.clientId);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.clientScopeId?.GetHashCode() ?? 0;
            result = 31 * result + (this.clientId?.GetHashCode() ?? 0);
            return result;
        }
    }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ClientScopeRoleMappingEntity key) return false;
        return string.Equals(this.clientScope?.id, key.clientScope?.id) && string.Equals(this.role?.id, key.role?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.clientScope?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.role?.id?.GetHashCode() ?? 0);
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not CompositeRoleEntity that) return false;
        return string.Equals(this.parentRole?.id, that.parentRole?.id) && string.Equals(this.childRole?.id, that.childRole?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.childRole?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.parentRole?.id?.GetHashCode() ?? 0);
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
    public virtual string? id { get; set; }

    public virtual int version { get; set; }

    public virtual string? type { get; set; }

    public virtual string? userLabel { get; set; }

    public virtual long? createdDate { get; set; }

    public virtual UserEntity? user { get; set; }

    public virtual string? secretData { get; set; }

    public virtual string? credentialData { get; set; }

    public virtual int priority { get; set; }

    public virtual byte[]? salt { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not CredentialEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not FederatedIdentityEntity key) return false;
        return string.Equals(this.identityProvider, key.identityProvider) && string.Equals(this.user?.id, key.user?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.identityProvider?.GetHashCode() ?? 0);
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
    public virtual string? id { get; set; }

    public virtual GroupEntity? group { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not GroupAttributeEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
    }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public const string TOP_PARENT_ID = " ";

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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not GroupEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not GroupRoleMappingEntity key) return false;
        return string.Equals(this.roleId, key.roleId) && string.Equals(this.group?.id, key.group?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.group?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.roleId?.GetHashCode() ?? 0);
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
    public virtual string? id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? protocol { get; set; }

    public virtual string? protocolMapper { get; set; }

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not ProtocolMapperEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not RoleAttributeEntity otherRole) return false;
        return this.id != null && string.Equals(this.id, otherRole.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
    }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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

    public virtual void setRealmId(string? realmId)
    {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    public virtual void setClientId(string? clientId)
    {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not RoleEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserAttributeEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserConsentClientScopeEntity that) return false;
        return string.Equals(this.userConsent?.id, that.userConsent?.id)
            && string.Equals(this.scopeId, that.scopeId)
            && string.Equals(this.parameter, that.parameter);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.userConsent?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.scopeId?.GetHashCode() ?? 0);
            result = 31 * result + (this.parameter?.GetHashCode() ?? 0);
            return result;
        }
    }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
using System.Collections.Generic;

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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserConsentEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
    }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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

    public virtual void setEmail(string? email, bool allowDuplicate)
    {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? Guid.NewGuid().ToString() : email;
    }

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserEntity that) return false;
        return this.id != null && string.Equals(this.id, that.id);
    }

    public override int GetHashCode()
    {
        return this.id == null ? 0 : this.id.GetHashCode();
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserGroupMembershipEntity key) return false;
        return string.Equals(this.groupId, key.groupId) && string.Equals(this.user?.id, key.user?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.groupId?.GetHashCode() ?? 0);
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserRequiredActionEntity key) return false;
        return string.Equals(this.action, key.action) && string.Equals(this.user?.id, key.user?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.action?.GetHashCode() ?? 0);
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

    public override bool Equals(object? o)
    {
        if (ReferenceEquals(this, o)) return true;
        if (o is not UserRoleMappingEntity key) return false;
        return string.Equals(this.roleId, key.roleId) && string.Equals(this.user?.id, key.user?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = this.user?.id?.GetHashCode() ?? 0;
            result = 31 * result + (this.roleId?.GetHashCode() ?? 0);
            return result;
        }
    }
}
```

FILE: Keycloak.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="org.keycloak.models.jpa.entities"
                   schema="{{schema}}">

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <property name="clientId" column="CLIENT_ID" type="String"/>
    <property name="enabled" column="ENABLED" type="Boolean"/>
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean"/>
    <property name="secret" column="SECRET" type="String"/>
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="String"/>
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="String"/>
    <property name="notBefore" column="NOT_BEFORE" type="Int32"/>
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean"/>
    <property name="protocol" column="PROTOCOL" type="String"/>
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean"/>
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean"/>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="String"/>
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="String"/>
    </set>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete-orphan">
      <key column="CLIENT_ID"/>
      <one-to-many class="ClientAttributeEntity"/>
    </bag>
    <bag name="protocolMappers" inverse="true" lazy="true" cascade="delete-orphan">
      <key column="CLIENT_ID"/>
      <one-to-many class="ProtocolMapperEntity"/>
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean"/>
    <property name="rootUrl" column="ROOT_URL" type="String"/>
    <property name="baseUrl" column="BASE_URL" type="String"/>
    <property name="managementUrl" column="MANAGEMENT_URL" type="String"/>
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean"/>
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean"/>
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean"/>
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean"/>
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean"/>
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean"/>
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32"/>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="ROLE_ID" type="String"/>
    </set>
  </class>

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy"/>
      <key-property name="name" column="NAME" type="String"/>
    </composite-id>
    <property name="value" column="VALUE" type="String"/>
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <bag name="protocolMappers" inverse="true" lazy="true" cascade="delete-orphan">
      <key column="CLIENT_SCOPE_ID"/>
      <one-to-many class="ProtocolMapperEntity"/>
    </bag>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="protocol" column="PROTOCOL" type="String"/>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete-orphan">
      <key column="SCOPE_ID"/>
      <one-to-many class="ClientScopeAttributeEntity"/>
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID"/>
      <element column="ROLE_ID" type="String"/>
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" lazy="proxy"/>
      <key-property name="name" column="NAME" type="String"/>
    </composite-id>
    <property name="value" column="VALUE" type="String"/>
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="String"/>
      <key-property name="clientId" column="CLIENT_ID" type="String"/>
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean"/>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" lazy="proxy"/>
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy"/>
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" lazy="proxy"/>
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" lazy="proxy"/>
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <version name="version" column="VERSION" type="Int32"/>
    <property name="type" column="TYPE" type="String"/>
    <property name="userLabel" column="USER_LABEL" type="String"/>
    <property name="createdDate" column="CREATED_DATE" type="Int64"/>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" fetch="select"/>
    <property name="secretData" column="SECRET_DATA" type="String"/>
    <property name="credentialData" column="CREDENTIAL_DATA" type="String"/>
    <property name="priority" column="PRIORITY" type="Int32"/>
    <property name="salt" column="SALT"/>
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="String"/>
    </composite-id>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="userId" column="FEDERATED_USER_ID" type="String"/>
    <property name="userName" column="FEDERATED_USERNAME" type="String"/>
    <property name="token" column="TOKEN" type="String"/>
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy" fetch="select"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <property name="parentId" column="PARENT_GROUP" type="String"/>
    <property name="realm" column="REALM_ID" type="String"/>
    <property name="type" column="TYPE" type="Int32"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="organizationId" column="ORG_ID" type="String"/>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete-orphan">
      <key column="GROUP_ID"/>
      <one-to-many class="GroupAttributeEntity"/>
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy"/>
      <key-property name="roleId" column="ROLE_ID" type="String"/>
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <property name="name" column="NAME" type="String"/>
    <property name="protocol" column="PROTOCOL" type="String"/>
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="String"/>
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy" fetch="select"/>
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="proxy" fetch="select"/>
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy" fetch="select"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <property name="name" column="NAME" type="String"/>
    <property name="description" column="DESCRIPTION" type="String"/>
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean"/>
    <property name="clientId" column="CLIENT" type="String"/>
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="String"/>
    <bag name="attributes" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete">
      <key column="ROLE_ID"/>
      <one-to-many class="RoleAttributeEntity"/>
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" fetch="select"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
    <property name="longValueHash" column="LONG_VALUE_HASH"/>
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE"/>
    <property name="longValue" column="LONG_VALUE" type="String"/>
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" lazy="proxy"/>
      <key-property name="scopeId" column="SCOPE_ID" type="String"/>
      <key-property name="parameter" column="PARAMETER" type="String"/>
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" fetch="select"/>
    <property name="clientId" column="CLIENT_ID" type="String"/>
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="String"/>
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="String"/>
    <bag name="grantedClientScopes" inverse="true" lazy="true" cascade="delete-orphan">
      <key column="USER_CONSENT_ID"/>
      <one-to-many class="UserConsentClientScopeEntity"/>
    </bag>
    <property name="createdDate" column="CREATED_DATE" type="Int64"/>
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64"/>
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <property name="username" column="USERNAME" type="String"/>
    <property name="firstName" column="FIRST_NAME" type="String"/>
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64"/>
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64"/>
    <property name="lastName" column="LAST_NAME" type="String"/>
    <property name="email" column="EMAIL" type="String"/>
    <property name="enabled" column="ENABLED" type="Boolean"/>
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean"/>
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="String"/>
    <property name="realmId" column="REALM_ID" type="String"/>
    <bag name="attributes" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete">
      <key column="USER_ID"/>
      <one-to-many class="UserAttributeEntity"/>
    </bag>
    <bag name="requiredActions" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete-orphan">
      <key column="USER_ID"/>
      <one-to-many class="UserRequiredActionEntity"/>
    </bag>
    <bag name="credentials" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete-orphan">
      <key column="USER_ID"/>
      <one-to-many class="CredentialEntity"/>
    </bag>
    <bag name="federatedIdentities" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete-orphan">
      <key column="USER_ID"/>
      <one-to-many class="FederatedIdentityEntity"/>
    </bag>
    <property name="federationLink" column="FEDERATION_LINK" type="String"/>
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="String"/>
    <property name="notBefore" column="NOT_BEFORE" type="Int32"/>
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="groupId" column="GROUP_ID" type="String"/>
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="String"/>
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="action" column="REQUIRED_ACTION" type="String"/>
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="roleId" column="ROLE_ID" type="String"/>
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    private const string Hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";

    public static IQuery getClientById(ISession session, string? id, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("id", id, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: getClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    private const string Hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";

    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    private const string Hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

    public static IQuery findClientIdByClientId(ISession session, string? clientId, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientId", clientId, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    private const string Hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";

    public static IQuery findClientByClientId(ISession session, string? clientId, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientId", clientId, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    private const string Hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";

    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string? clientId, bool? defaultScope)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientId", clientId, NHibernateUtil.String)
            .SetParameter("defaultScope", defaultScope, NHibernateUtil.Boolean);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    private const string Hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";

    public static IQuery getClientScopeIds(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    private const string Hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";

    public static IQuery getClientScopesByProtocol(ISession session, string? realm, string? protocol)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String)
            .SetParameter("protocol", protocol, NHibernateUtil.String);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    private const string Hql = "select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority";

    public static IQuery credentialByUser(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    private const string Hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";

    public static IQuery findFederatedIdentityByUser(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    private const string Hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";

    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string? userId, string? identityProvider)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.String);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    private const string Hql = "select u from UserEntity u where exists (select link.realmId from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";

    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string? realmId, string? identityProvider, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId, NHibernateUtil.String)
            .SetParameter("identityProvider", identityProvider, NHibernateUtil.String)
            .SetParameter("userId", userId, NHibernateUtil.String);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select link.realmId from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    private const string Hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";

    public static IQuery getGroupAttributesByNameAndValue(ISession session, string? name, string? value)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("value", value, NHibernateUtil.String);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    private const string Hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc";

    public static IQuery getGroupIdsByParent(ISession session, string? realm, string? parent)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String)
            .SetParameter("parent", parent, NHibernateUtil.String);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    private const string Hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)";

    public static IQuery getChildGroupIdsByParentIds(ISession session, string? realm, IEnumerable<string?>? parentIds)
    {
        var parentIdList = new List<string?>(parentIds ?? Enumerable.Empty<string?>());
        if (parentIdList.Count == 0)
        {
            parentIdList.Add(null);
        }

        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String)
            .SetParameterList("parentIds", parentIdList, NHibernateUtil.String);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    private const string Hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";

    public static IQuery groupHasRole(ISession session, string? groupId, string? roleId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupId", groupId, NHibernateUtil.String)
            .SetParameter("roleId", roleId, NHibernateUtil.String);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    private const string Hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";

    public static IQuery groupRoleMappings(ISession session, string? groupId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupId", groupId, NHibernateUtil.String);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    private const string Hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";

    public static IQuery groupRoleMappingIds(ISession session, string? groupId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupId", groupId, NHibernateUtil.String);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    private const string Hql = "select role from RoleEntity role where role.clientId = :client order by role.name";

    public static IQuery getClientRoles(ISession session, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("client", client, NHibernateUtil.String);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    private const string Hql = "select role.id from RoleEntity role where role.clientId = :client";

    public static IQuery getClientRoleIds(ISession session, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("client", client, NHibernateUtil.String);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    private const string Hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";

    public static IQuery getClientRoleByName(ISession session, string? name, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.String);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    private const string Hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";

    public static IQuery getClientRoleIdByName(ISession session, string? name, string? client)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("client", client, NHibernateUtil.String);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    private const string Hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";

    public static IQuery searchForClientRoles(ISession session, string? client, string? search)
    {
        return session.CreateQuery(Hql)
            .SetParameter("client", client, NHibernateUtil.String)
            .SetParameter("search", search, NHibernateUtil.String);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    private const string Hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";

    public static IQuery getRealmRoles(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    private const string Hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";

    public static IQuery getRealmRoleIds(ISession session, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    private const string Hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

    public static IQuery getRealmRoleByName(ISession session, string? name, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    private const string Hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";

    public static IQuery getRealmRoleIdByName(ISession session, string? name, string? realm)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("realm", realm, NHibernateUtil.String);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    private const string Hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";

    public static IQuery searchForRealmRoles(ISession session, string? realm, string? search)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String)
            .SetParameter("search", search, NHibernateUtil.String);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    private const string Hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc";

    public static IQuery getRoleIdsFromIdList(ISession session, string? realm, IEnumerable<string?>? ids)
    {
        var idList = new List<string?>(ids ?? Enumerable.Empty<string?>());
        if (idList.Count == 0)
        {
            idList.Add(null);
        }

        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String)
            .SetParameterList("ids", idList, NHibernateUtil.String);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    private const string Hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc";

    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string? realm, string? search, IEnumerable<string?>? ids)
    {
        var idList = new List<string?>(ids ?? Enumerable.Empty<string?>());
        if (idList.Count == 0)
        {
            idList.Add(null);
        }

        return session.CreateQuery(Hql)
            .SetParameter("realm", realm, NHibernateUtil.String)
            .SetParameter("search", search, NHibernateUtil.String)
            .SetParameterList("ids", idList, NHibernateUtil.String);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    private const string Hql = "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId";

    public static IQuery getChildRoles(ISession session, string? parentRoleId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("parentRoleId", parentRoleId, NHibernateUtil.String);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    private const string Hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)";

    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string?>? parentRoleIds)
    {
        var parentRoleIdList = new List<string?>(parentRoleIds ?? Enumerable.Empty<string?>());
        if (parentRoleIdList.Count == 0)
        {
            parentRoleIdList.Add(null);
        }

        return session.CreateQuery(Hql)
            .SetParameterList("parentRoleIds", parentRoleIdList, NHibernateUtil.String);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    private const string Hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";

    public static IQuery userConsentByUserAndClient(ISession session, string? userId, string? clientId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String)
            .SetParameter("clientId", clientId, NHibernateUtil.String);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    private const string Hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";

    public static IQuery userConsentByUserAndExternalClient(ISession session, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String)
            .SetParameter("clientStorageProvider", clientStorageProvider, NHibernateUtil.String)
            .SetParameter("externalClientId", externalClientId, NHibernateUtil.String);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    private const string Hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";

    public static IQuery userConsentsByUser(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    private const string Hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";

    public static IQuery getRealmUserByUsername(ISession session, string? username, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.String);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    private const string Hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";

    public static IQuery getRealmUserByEmail(ISession session, string? email, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("email", email, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.String);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    private const string Hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";

    public static IQuery getRealmUserByLastName(ISession session, string? lastName, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("lastName", lastName, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.String);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    private const string Hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";

    public static IQuery getRealmUserByFirstLastName(ISession session, string? first, string? last, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("first", first, NHibernateUtil.String)
            .SetParameter("last", last, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.String);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    private const string Hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";

    public static IQuery getRealmUserByServiceAccount(ISession session, string? clientInternalId, string? realmId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("clientInternalId", clientInternalId, NHibernateUtil.String)
            .SetParameter("realmId", realmId, NHibernateUtil.String);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    private const string Hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";

    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string? realmId, string? name, string? value)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId, NHibernateUtil.String)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("value", value, NHibernateUtil.String);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    private const string Hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";

    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string? realmId, string? name, byte[]? longValueHash)
    {
        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId, NHibernateUtil.String)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetParameter("longValueHash", longValueHash, NHibernateUtil.Binary);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    private const string Hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";

    public static IQuery userMemberOf(ISession session, string? userId, string? groupId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String)
            .SetParameter("groupId", groupId, NHibernateUtil.String);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    private const string Hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";

    public static IQuery userGroupMembership(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    private const string Hql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)";

    public static IQuery userCountInGroups(ISession session, string? realmId, IEnumerable<string?>? groupIds)
    {
        var groupIdList = new List<string?>(groupIds ?? Enumerable.Empty<string?>());
        if (groupIdList.Count == 0)
        {
            groupIdList.Add(null);
        }

        return session.CreateQuery(Hql)
            .SetParameter("realmId", realmId, NHibernateUtil.String)
            .SetParameterList("groupIds", groupIdList, NHibernateUtil.String);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    private const string Hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";

    public static IQuery userHasRole(ISession session, string? userId, string? roleId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String)
            .SetParameter("roleId", roleId, NHibernateUtil.String);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    private const string Hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";

    public static IQuery userRoleMappings(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    private const string Hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";

    public static IQuery userRoleMappingIds(ISession session, string? userId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("userId", userId, NHibernateUtil.String);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached context block (system reminder) holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The environment description of the interface's system prompt (working directory, platform, shell, OS version, current date, notes on handling downloaded files, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate 5.x and Hibernate ORM only.",
    "The Java package org.keycloak.models.jpa.entities is used verbatim as the C# namespace of every file and as the namespace attribute of the mapping document.",
    "Property names keep the Java attribute (field) names in their camelCase spelling (id, realmId, group, value, ...), so the HQL paths stay as in the input; the Java getters and setters became auto-properties.",
    "Each query method carries the name of its named query; its static class is named <queryName>Query, because a C# member cannot bear the name of its enclosing type. Method parameters follow the order of first appearance in the source query.",
    "Method parameters are declared nullable (string?, bool?, byte[]?, IEnumerable<string?>?) so that nullable and non-nullable arguments both compile; collection-valued parameters are IEnumerable<string?>.",
    "The paths link.USER_ID, m.USER_ID and m.GROUP_ID are not mapped attributes; I could not confirm that Hibernate 7.4.5 accepts them. They were read as the foreign-key column of the user/group association and translated to x.user.id / x.group.id, which NHibernate renders as that column without a join. count(m.USER_ID) became count(m.user.id).",
    "'in :param' is written 'in (:param)' and bound with SetParameterList. An empty or null list is bound as a single NULL element, so the query yields no rows (count: 0) instead of NHibernate's error for empty lists; this assumes Hibernate returns no rows for an empty list.",
    "getChildRoles and getChildRolesFromParentIds: the entity join 'join CompositeRoleEntity c on r.id = c.childRole.id' is written as a theta join (from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and ...), which is the same inner join and avoids relying on NHibernate's entity-join syntax.",
    "credentialByUser and findUserByFederatedIdentityAndRealm: the EXISTS subqueries select a scalar (u.id, link.realmId) instead of the entity, and 'cred.user = u' is written 'cred.user.id = u.id'; an EXISTS predicate is unaffected by this.",
    "All string properties and parameters use the NHibernate String type (nvarchar parameters), for @Nationalized and plain columns alike. This assumes the Java side runs with the mssql-jdbc default sendStringParametersAsUnicode=true, so Hibernate also sends every string parameter as nvarchar.",
    "concat('%', :search, '%') is rendered by NHibernate's SQL Server dialect with the + operator; a null :search then yields no rows. I assume a null search is not passed, or that Hibernate renders the concatenation the same way.",
    "The @IdClass Key classes are not translated as separate types: each such entity is mapped with an embedded <composite-id> (key-many-to-one / key-property) and overrides Equals and GetHashCode on the key values. Equality compares identifiers of associated entities, so lazy proxies are not initialised.",
    "Columns mapped to Java primitives (boolean, int) are mapped to non-nullable bool/int and are assumed to contain no NULLs, as Hibernate requires too; Long became long?.",
    "@Version on CredentialEntity is mapped with <version>; the private Java field became a public virtual property.",
    "LAZY many-to-one associations are lazy=proxy; @OneToMany(mappedBy) collections are inverse lazy bags; @ElementCollection sets are <set> with <element>. Cascade REMOVE with orphanRemoval=true is cascade=delete-orphan, without it cascade=delete; @BatchSize(20) and @Fetch(SELECT) are batch-size=20 and fetch=select.",
    "Write-side helper logic is only partly carried over: ClientEntity's @PrePersist/@PreUpdate methods exist as plain methods but are not wired to NHibernate events (the caller registers no listeners); RoleEntity.setRealmId/setClientId and UserEntity.setEmail are plain helper methods; the value/longValue/hash switching of UserAttributeEntity, the Optional handling of UserConsentClientScopeEntity.parameter and the MembershipType enum conversion are omitted, and those properties expose the raw column values.",
    "One mapping document (Keycloak.hbm.xml) maps all entities; it has no assembly attribute, and {{schema}} is written on the root element and again on every class and collection table.",
    "No table or column name is quoted: none of them is a reserved word in T-SQL.",
    "Unique constraints and column lengths of the input are DDL-only and are not reproduced, since the translation creates no schema."
  ]
}
```