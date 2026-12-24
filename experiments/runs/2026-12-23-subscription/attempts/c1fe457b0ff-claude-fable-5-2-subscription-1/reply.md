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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientEntity that && id != null && id == that.id;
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
        return string.Equals(clientScopeId, other.clientScopeId) && string.Equals(clientId, other.clientId);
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ClientScopeEntity that && id != null && id == that.id;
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
        if (obj is not CompositeRoleEntity other) return false;
        return string.Equals(parentRole?.id, other.parentRole?.id) && string.Equals(childRole?.id, other.childRole?.id);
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
        return obj is CredentialEntity that && id != null && id == that.id;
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
        return string.Equals(identityProvider, other.identityProvider) && string.Equals(user?.id, other.user?.id);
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
    public virtual string? id { get; set; }

    public virtual GroupEntity? @group { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupAttributeEntity that && id != null && id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is GroupEntity that && id != null && id == that.id;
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
    public virtual GroupEntity? @group { get; set; }

    public virtual string? roleId { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not GroupRoleMappingEntity other) return false;
        return string.Equals(roleId, other.roleId) && string.Equals(@group?.id, other.@group?.id);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int result = @group?.id?.GetHashCode() ?? 0;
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
    public virtual string? id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? protocol { get; set; }

    public virtual string? protocolMapper { get; set; }

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is ProtocolMapperEntity that && id != null && id == that.id;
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
        return obj is RoleAttributeEntity that && id != null && id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is RoleEntity that && id != null && id == that.id;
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
        return obj is UserAttributeEntity that && id != null && id == that.id;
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
        if (obj is not UserConsentClientScopeEntity other) return false;
        return string.Equals(userConsent?.id, other.userConsent?.id)
               && string.Equals(scopeId, other.scopeId)
               && string.Equals(parameter, other.parameter);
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserConsentEntity that && id != null && id == that.id;
    }

    public override int GetHashCode()
    {
        return id?.GetHashCode() ?? 0;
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        return obj is UserEntity that && id != null && id == that.id;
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
        return string.Equals(groupId, other.groupId) && string.Equals(user?.id, other.user?.id);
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
        return string.Equals(action, other.action) && string.Equals(user?.id, other.user?.id);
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
        return string.Equals(roleId, other.roleId) && string.Equals(user?.id, other.user?.id);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="org.keycloak.models.jpa.entities"
                   schema="{{schema}}"
                   auto-import="true"
                   default-lazy="true">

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
    <property name="federationLink" column="FEDERATION_LINK" type="String"/>
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="String"/>
    <property name="notBefore" column="NOT_BEFORE" type="Int32"/>
    <bag name="attributes" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete">
      <key column="USER_ID"/>
      <one-to-many class="UserAttributeEntity"/>
    </bag>
    <bag name="requiredActions" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete,delete-orphan">
      <key column="USER_ID"/>
      <one-to-many class="UserRequiredActionEntity"/>
    </bag>
    <bag name="credentials" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete,delete-orphan">
      <key column="USER_ID"/>
      <one-to-many class="CredentialEntity"/>
    </bag>
    <bag name="federatedIdentities" inverse="true" lazy="true" fetch="select" batch-size="20" cascade="delete,delete-orphan">
      <key column="USER_ID"/>
      <one-to-many class="FederatedIdentityEntity"/>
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

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" fetch="select"/>
    <property name="clientId" column="CLIENT_ID" type="String"/>
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="String"/>
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="String"/>
    <property name="createdDate" column="CREATED_DATE" type="Int64"/>
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64"/>
    <bag name="grantedClientScopes" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID"/>
      <one-to-many class="UserConsentClientScopeEntity"/>
    </bag>
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" lazy="proxy"/>
      <key-property name="scopeId" column="SCOPE_ID" type="String"/>
      <key-property name="parameter" column="PARAMETER" type="String"/>
    </composite-id>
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

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy"/>
      <key-property name="groupId" column="GROUP_ID" type="String"/>
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="String"/>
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

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy" fetch="select"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" lazy="proxy"/>
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" lazy="proxy"/>
    </composite-id>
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
    <bag name="attributes" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID"/>
      <one-to-many class="GroupAttributeEntity"/>
    </bag>
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="String">
      <generator class="assigned"/>
    </id>
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy" fetch="select"/>
    <property name="name" column="NAME" type="String"/>
    <property name="value" column="VALUE" type="String"/>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy"/>
      <key-property name="roleId" column="ROLE_ID" type="String"/>
    </composite-id>
  </class>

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
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="String"/>
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element column="VALUE" type="String"/>
    </set>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID"/>
      <one-to-many class="ClientAttributeEntity"/>
    </bag>
    <bag name="protocolMappers" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID"/>
      <one-to-many class="ProtocolMapperEntity"/>
    </bag>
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
    <property name="realmId" column="REALM_ID" type="String"/>
    <property name="protocol" column="PROTOCOL" type="String"/>
    <bag name="protocolMappers" inverse="true" lazy="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID"/>
      <one-to-many class="ProtocolMapperEntity"/>
    </bag>
    <bag name="attributes" inverse="true" lazy="true" cascade="delete,delete-orphan">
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

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
    public static IQuery getClientById(ISession session, string? id, string? realm)
    {
        const string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("id", id)
            .SetString("realm", realm);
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

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string? realm)
    {
        const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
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

public static class FindClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string? clientId, string? realm)
    {
        const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetString("realm", realm);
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

public static class FindClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string? clientId, string? realm)
    {
        const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetString("realm", realm);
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

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string? clientId, bool defaultScope)
    {
        const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        return session.CreateQuery(hql)
            .SetString("clientId", clientId)
            .SetBoolean("defaultScope", defaultScope);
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

public static class GetClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string? realm)
    {
        const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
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

public static class GetClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string? realm, string? protocol)
    {
        const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("protocol", protocol);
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

public static class CredentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string? userId)
    {
        const string hql = "select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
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

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string? userId)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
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

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string? userId, string? identityProvider)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("identityProvider", identityProvider);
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

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string? realmId, string? identityProvider, string? userId)
    {
        const string hql = "select u from UserEntity u where exists (select link.realmId from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("identityProvider", identityProvider)
            .SetString("userId", userId);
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

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string? name, string? value)
    {
        const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("value", value);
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

public static class GetGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string? realm, string? parent)
    {
        const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name asc";
        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("parent", parent);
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

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string? realm, IEnumerable<string?>? parentIds)
    {
        const string hql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)";
        List<string?> parentIdList = parentIds?.ToList() ?? new List<string?>();
        if (parentIdList.Count == 0)
        {
            // An empty list matches no row, as in Hibernate: "in (NULL)" is never true.
            parentIdList.Add(null);
        }
        return session.CreateQuery(hql)
            .SetString("realm", realm)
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

public static class GroupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string? groupId, string? roleId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetString("groupId", groupId)
            .SetString("roleId", roleId);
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

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string? groupId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetString("groupId", groupId);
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

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string? groupId)
    {
        const string hql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        return session.CreateQuery(hql)
            .SetString("groupId", groupId);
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

public static class GetClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string? client)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        return session.CreateQuery(hql)
            .SetString("client", client);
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

public static class GetClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string? client)
    {
        const string hql = "select role.id from RoleEntity role where role.clientId = :client";
        return session.CreateQuery(hql)
            .SetString("client", client);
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

public static class GetClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string? name, string? client)
    {
        const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("client", client);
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

public static class GetClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string? name, string? client)
    {
        const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("client", client);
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

public static class SearchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string? client, string? search)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetString("client", client)
            .SetString("search", search);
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

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string? realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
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

public static class GetRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string? realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("realm", realm);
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

public static class GetRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string? name, string? realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("realm", realm);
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

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string? name, string? realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        return session.CreateQuery(hql)
            .SetString("name", name)
            .SetString("realm", realm);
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

public static class SearchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string? realm, string? search)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("search", search);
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

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string? realm, IEnumerable<string?>? ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name asc";
        List<string?> idList = ids?.ToList() ?? new List<string?>();
        if (idList.Count == 0)
        {
            // An empty list matches no row, as in Hibernate: "in (NULL)" is never true.
            idList.Add(null);
        }
        return session.CreateQuery(hql)
            .SetString("realm", realm)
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

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string? realm, string? search, IEnumerable<string?>? ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids) order by role.name asc";
        List<string?> idList = ids?.ToList() ?? new List<string?>();
        if (idList.Count == 0)
        {
            // An empty list matches no row, as in Hibernate: "in (NULL)" is never true.
            idList.Add(null);
        }
        return session.CreateQuery(hql)
            .SetString("realm", realm)
            .SetString("search", search)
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

public static class GetChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string? parentRoleId)
    {
        const string hql = "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId";
        return session.CreateQuery(hql)
            .SetString("parentRoleId", parentRoleId);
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

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string?>? parentRoleIds)
    {
        const string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)";
        List<string?> parentRoleIdList = parentRoleIds?.ToList() ?? new List<string?>();
        if (parentRoleIdList.Count == 0)
        {
            // An empty list matches no row, as in Hibernate: "in (NULL)" is never true.
            parentRoleIdList.Add(null);
        }
        return session.CreateQuery(hql)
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

public static class UserConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string? userId, string? clientId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("clientId", clientId);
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

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string? userId, string? clientStorageProvider, string? externalClientId)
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
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string? userId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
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

public static class GetRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string? username, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("username", username)
            .SetString("realmId", realmId);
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

public static class GetRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string? email, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("email", email)
            .SetString("realmId", realmId);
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

public static class GetRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string? lastName, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("lastName", lastName)
            .SetString("realmId", realmId);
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

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string? first, string? last, string? realmId)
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
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string? clientInternalId, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        return session.CreateQuery(hql)
            .SetString("clientInternalId", clientInternalId)
            .SetString("realmId", realmId);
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

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string? realmId, string? name, string? value)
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
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string? realmId, string? name, byte[]? longValueHash)
    {
        const string hql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetString("name", name)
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

public static class UserMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string? userId, string? groupId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("groupId", groupId);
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

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string? userId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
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

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string? realmId, IEnumerable<string?>? groupIds)
    {
        const string hql = "select count(*) from UserGroupMembershipEntity m, UserEntity u where m.user.id = u.id and u.realmId = :realmId and m.groupId in (:groupIds)";
        List<string?> groupIdList = groupIds?.ToList() ?? new List<string?>();
        if (groupIdList.Count == 0)
        {
            // An empty list matches no row, as in Hibernate: "in (NULL)" is never true.
            groupIdList.Add(null);
        }
        return session.CreateQuery(hql)
            .SetString("realmId", realmId)
            .SetParameterList("groupIds", groupIdList, NHibernateUtil.String);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```hql
select count(*) from UserGroupMembershipEntity m, UserEntity u where m.user.id = u.id and u.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string? userId, string? roleId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        return session.CreateQuery(hql)
            .SetString("userId", userId)
            .SetString("roleId", roleId);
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

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string? userId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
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

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string? userId)
    {
        const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        return session.CreateQuery(hql)
            .SetString("userId", userId);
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached account note containing the user's e-mail address; it was ignored and is not used or repeated anywhere in the answer.",
    "An automatically supplied environment description (working directory, platform, shell, OS version, current date, model name); it was used only to name the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7 and is untested.",
    "The C# namespace is the Java package name written literally: org.keycloak.models.jpa.entities.",
    "Property names are the Java persistent attribute (field) names in their original camelCase spelling, so the HQL paths stay as in the source.",
    "Each query method is named exactly like its named query and lives in a static class named <QueryNameInPascalCase>Query, because a C# member cannot carry the name of its enclosing type; files are <queryName>.cs and <queryName>.hql.",
    "Method parameters follow the order of first appearance in the source query; list parameters are IEnumerable<string>, string parameters are nullable strings, defaultScope is bool, longValueHash is byte[].",
    "The source paths link.USER_ID, m.USER_ID and m.GROUP_ID are taken to mean the foreign key column of the association; they are written as link.user.id, m.user.id and m.group.id, which NHibernate resolves to the same column without a join.",
    "count(m.USER_ID) is written as count(*): USER_ID is NOT NULL (part of the primary key), so both count the same rows; the implicit join m.user.realmId is written as an explicit theta join to UserEntity on the key, which is the same inner join.",
    "The ad hoc entity joins (join CompositeRoleEntity c on r.id = c.childRole.id) are written as theta joins (from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id ...), which return the same rows as the inner join.",
    "Hibernate's 'in :list' is written as 'in (:list)' with SetParameterList. For an empty or null list a single NULL element is bound, so the predicate matches no row, which mirrors the always-false predicate Hibernate 7 renders for an empty list.",
    "In the exists subqueries a scalar column is selected instead of the entity (u.id, link.realmId) and 'cred.user = u' is written as 'cred.user.id = u.id'; the existence test is unchanged.",
    "All string columns are mapped with the NHibernate String type (nvarchar parameters) for varchar and nvarchar columns alike, assuming the Java side runs the Microsoft JDBC driver with its default sendStringParametersAsUnicode=true, so both sides compare with the same parameter type.",
    "IdClass entities are mapped as embedded composite-id (no separate key class) with key-many-to-one and key-property; the nested Java Key classes are therefore not translated as separate classes, and Equals/GetHashCode are implemented on the entities themselves.",
    "Entities expose the raw mapped state as auto-properties: Java accessor logic that is not part of the mapping (UserAttributeEntity.getValue falling back to longValue, UserConsentClientScopeEntity.getParameter returning Optional, UserGroupMembershipEntity.getMembershipType returning an enum, the RoleEntity and UserEntity setter side effects) is not reproduced, because NHibernate property access would run it during hydration.",
    "The JPA lifecycle callbacks PrePersist and PreUpdate of ClientEntity are not translated; the queries only read and the caller registers no listeners.",
    "Java primitive int and boolean attributes stay non-nullable int and bool even where the column is nullable (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION), mirroring Hibernate, which also fails on NULL for a primitive attribute.",
    "The byte[] properties carry no explicit type in the mapping and rely on NHibernate's reflection default (Binary).",
    "Cascade REMOVE is mapped as cascade=delete, and with orphanRemoval=true as delete,delete-orphan; all one-to-many collections are inverse lazy bags, element collections are lazy sets, to-one associations are lazy proxies, and BatchSize(20) is batch-size=20.",
    "{{schema}} is written unquoted as the schema attribute of the mapping root, of every class and of every collection table; table and column names are unquoted because none is a T-SQL reserved word.",
    "The unmapped column KEYCLOAK_ROLE.REALM stays unmapped, as in the source."
  ]
}
```