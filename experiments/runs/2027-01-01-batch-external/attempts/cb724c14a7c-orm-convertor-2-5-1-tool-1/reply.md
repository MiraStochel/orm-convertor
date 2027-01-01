FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientAttributeEntity
{
    public virtual string CLIENT_ID { get; set; }

    public virtual string name { get; set; }

    public virtual string? value { get; set; }

    public virtual ClientEntity client { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientAttributeEntity other)
        {
            return false;
        }

        return Equals(CLIENT_ID, other.CLIENT_ID)
            && Equals(name, other.name);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CLIENT_ID, name);
    }

}
```

FILE: ClientAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES">
        <composite-id>
            <key-property name="CLIENT_ID" column="CLIENT_ID" type="String" />
            <key-property name="name" column="NAME" type="String" />
        </composite-id>
        <property name="value" column="VALUE" />
        <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public virtual string id { get; set; }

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

    public virtual long? createdTimestamp { get; protected set; }

    public virtual long? lastModifiedTimestamp { get; protected set; }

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

    public virtual IList<ClientAttributeEntity> attributes { get; set; }

    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; }

}
```

FILE: ClientEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientEntity" table="CLIENT">
        <id name="id" column="ID" type="String">
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" />
        <property name="description" column="DESCRIPTION" />
        <property name="clientId" column="CLIENT_ID" unique-key="UQ_ClientEntity_realmId_clientId" />
        <property name="enabled" column="ENABLED" not-null="true" />
        <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" not-null="true" />
        <property name="secret" column="SECRET" />
        <property name="registrationToken" column="REGISTRATION_TOKEN" />
        <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" />
        <property name="notBefore" column="NOT_BEFORE" not-null="true" />
        <property name="publicClient" column="PUBLIC_CLIENT" not-null="true" />
        <property name="protocol" column="PROTOCOL" />
        <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" not-null="true" />
        <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" not-null="true" />
        <property name="realmId" column="REALM_ID" unique-key="UQ_ClientEntity_realmId_clientId" />
        <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
        <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
        <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" not-null="true" />
        <property name="rootUrl" column="ROOT_URL" />
        <property name="baseUrl" column="BASE_URL" />
        <property name="managementUrl" column="MANAGEMENT_URL" />
        <property name="bearerOnly" column="BEARER_ONLY" not-null="true" />
        <property name="consentRequired" column="CONSENT_REQUIRED" not-null="true" />
        <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" not-null="true" />
        <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" not-null="true" />
        <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" not-null="true" />
        <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" not-null="true" />
        <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" not-null="true" />
        <bag name="attributes" inverse="true">
            <key column="CLIENT_ID" />
            <one-to-many class="ClientAttributeEntity" />
        </bag>
        <bag name="protocolMappers" inverse="true">
            <key column="CLIENT_ID" />
            <one-to-many class="ProtocolMapperEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientScopeAttributeEntity
{
    public virtual string SCOPE_ID { get; set; }

    public virtual string name { get; set; }

    public virtual string? value { get; set; }

    public virtual ClientScopeEntity clientScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientScopeAttributeEntity other)
        {
            return false;
        }

        return Equals(SCOPE_ID, other.SCOPE_ID)
            && Equals(name, other.name);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(SCOPE_ID, name);
    }

}
```

FILE: ClientScopeAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES">
        <composite-id>
            <key-property name="SCOPE_ID" type="String">
                <column name="SCOPE_ID" length="36" />
            </key-property>
            <key-property name="name" column="NAME" type="String" />
        </composite-id>
        <property name="value" column="VALUE" length="2048" />
        <many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; }

    public virtual string clientId { get; set; }

    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientScopeClientMappingEntity other)
        {
            return false;
        }

        return Equals(clientScopeId, other.clientScopeId)
            && Equals(clientId, other.clientId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScopeId, clientId);
    }

}
```

FILE: ClientScopeClientMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT">
        <composite-id>
            <key-property name="clientScopeId" column="SCOPE_ID" type="String" />
            <key-property name="clientId" column="CLIENT_ID" type="String" />
        </composite-id>
        <property name="defaultScope" column="DEFAULT_SCOPE" not-null="true" />
    </class>
</hibernate-mapping>
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? protocol { get; set; }

    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; }

    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; }

}
```

FILE: ClientScopeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeEntity" table="CLIENT_SCOPE">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" unique-key="UQ_ClientScopeEntity_realmId_name" />
        <property name="description" column="DESCRIPTION" />
        <property name="realmId" column="REALM_ID" unique-key="UQ_ClientScopeEntity_realmId_name" />
        <property name="protocol" column="PROTOCOL" />
        <bag name="protocolMappers" inverse="true">
            <key column="CLIENT_SCOPE_ID" />
            <one-to-many class="ProtocolMapperEntity" />
        </bag>
        <bag name="attributes" inverse="true">
            <key column="SCOPE_ID" />
            <one-to-many class="ClientScopeAttributeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientScopeRoleMappingEntity
{
    public virtual string SCOPE_ID { get; set; }

    public virtual string ROLE_ID { get; set; }

    public virtual ClientScopeEntity clientScope { get; set; }

    public virtual RoleEntity role { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientScopeRoleMappingEntity other)
        {
            return false;
        }

        return Equals(SCOPE_ID, other.SCOPE_ID)
            && Equals(ROLE_ID, other.ROLE_ID);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(SCOPE_ID, ROLE_ID);
    }

}
```

FILE: ClientScopeRoleMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING">
        <composite-id>
            <key-property name="SCOPE_ID" type="String">
                <column name="SCOPE_ID" length="36" />
            </key-property>
            <key-property name="ROLE_ID" type="String">
                <column name="ROLE_ID" length="36" />
            </key-property>
        </composite-id>
        <many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" insert="false" update="false" />
        <many-to-one name="role" class="RoleEntity" column="ROLE_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class CompositeRoleEntity
{
    public virtual string COMPOSITE { get; set; }

    public virtual string CHILD_ROLE { get; set; }

    public virtual RoleEntity parentRole { get; set; }

    public virtual RoleEntity childRole { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not CompositeRoleEntity other)
        {
            return false;
        }

        return Equals(COMPOSITE, other.COMPOSITE)
            && Equals(CHILD_ROLE, other.CHILD_ROLE);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(COMPOSITE, CHILD_ROLE);
    }

}
```

FILE: CompositeRoleEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="CompositeRoleEntity" table="COMPOSITE_ROLE">
        <composite-id>
            <key-property name="COMPOSITE" type="String">
                <column name="COMPOSITE" length="36" />
            </key-property>
            <key-property name="CHILD_ROLE" type="String">
                <column name="CHILD_ROLE" length="36" />
            </key-property>
        </composite-id>
        <many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" insert="false" update="false" />
        <many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string id { get; set; }

    public virtual int version { get; set; }

    public virtual string? type { get; set; }

    public virtual string? userLabel { get; set; }

    public virtual long? createdDate { get; set; }

    public virtual string? secretData { get; set; }

    public virtual string? credentialData { get; set; }

    public virtual int priority { get; set; }

    public virtual byte[]? salt { get; set; }

    public virtual UserEntity? user { get; set; }

}
```

FILE: CredentialEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="CredentialEntity" table="CREDENTIAL">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <version name="version">
            <column name="VERSION" not-null="true" />
        </version>
        <property name="type" column="TYPE" />
        <property name="userLabel" column="USER_LABEL" />
        <property name="createdDate" column="CREATED_DATE" />
        <property name="secretData" column="SECRET_DATA" />
        <property name="credentialData" column="CREDENTIAL_DATA" />
        <property name="priority" column="PRIORITY" not-null="true" />
        <property name="salt" column="SALT" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" />
    </class>
</hibernate-mapping>
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class FederatedIdentityEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string identityProvider { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? userId { get; set; }

    public virtual string? userName { get; set; }

    public virtual string? token { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not FederatedIdentityEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(identityProvider, other.identityProvider);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, identityProvider);
    }

}
```

FILE: FederatedIdentityEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY">
        <composite-id>
            <key-property name="USER_ID" type="String">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="String" />
        </composite-id>
        <property name="realmId" column="REALM_ID" />
        <property name="userId" column="FEDERATED_USER_ID" />
        <property name="userName" column="FEDERATED_USERNAME" />
        <property name="token" column="TOKEN" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual GroupEntity? group { get; set; }

}
```

FILE: GroupAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" />
        <property name="value" column="VALUE" />
        <many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
    </class>
</hibernate-mapping>
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? parentId { get; set; }

    public virtual string? realm { get; set; }

    public virtual int type { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? organizationId { get; set; }

    public virtual IList<GroupAttributeEntity> attributes { get; set; }

}
```

FILE: GroupEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="GroupEntity" table="KEYCLOAK_GROUP">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" unique-key="UQ_GroupEntity_realm_parentId_name" />
        <property name="description" column="DESCRIPTION" />
        <property name="parentId" column="PARENT_GROUP" unique-key="UQ_GroupEntity_realm_parentId_name" />
        <property name="realm" column="REALM_ID" unique-key="UQ_GroupEntity_realm_parentId_name" />
        <property name="type" column="TYPE" not-null="true" />
        <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
        <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
        <property name="organizationId" column="ORG_ID" />
        <bag name="attributes" inverse="true">
            <key column="GROUP_ID" />
            <one-to-many class="GroupAttributeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class GroupRoleMappingEntity
{
    public virtual string GROUP_ID { get; set; }

    public virtual string roleId { get; set; }

    public virtual GroupEntity group { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not GroupRoleMappingEntity other)
        {
            return false;
        }

        return Equals(GROUP_ID, other.GROUP_ID)
            && Equals(roleId, other.roleId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GROUP_ID, roleId);
    }

}
```

FILE: GroupRoleMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING">
        <composite-id>
            <key-property name="GROUP_ID" type="String">
                <column name="GROUP_ID" length="36" />
            </key-property>
            <key-property name="roleId" column="ROLE_ID" type="String" />
        </composite-id>
        <many-to-one name="group" class="GroupEntity" column="GROUP_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? protocol { get; set; }

    public virtual string? protocolMapper { get; set; }

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

}
```

FILE: ProtocolMapperEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" />
        <property name="protocol" column="PROTOCOL" />
        <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" />
        <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
        <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" />
    </class>
</hibernate-mapping>
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual RoleEntity? role { get; set; }

}
```

FILE: RoleAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" />
        <property name="value" column="VALUE" />
        <many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    </class>
</hibernate-mapping>
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? realmId { get; set; }

    public virtual bool clientRole { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> attributes { get; set; }

}
```

FILE: RoleEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="RoleEntity" table="KEYCLOAK_ROLE">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" unique-key="UQ_RoleEntity_name_clientRealmConstraint" />
        <property name="description" column="DESCRIPTION" />
        <property name="realmId" column="REALM_ID" />
        <property name="clientRole" column="CLIENT_ROLE" not-null="true" />
        <property name="clientId" column="CLIENT" />
        <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" length="36" unique-key="UQ_RoleEntity_name_clientRealmConstraint" />
        <bag name="attributes" inverse="true">
            <key column="ROLE_ID" />
            <one-to-many class="RoleAttributeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    public virtual UserEntity? user { get; set; }

}
```

FILE: UserAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserAttributeEntity" table="USER_ATTRIBUTE">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" />
        <property name="value" column="VALUE" />
        <property name="longValueHash" column="LONG_VALUE_HASH" />
        <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" />
        <property name="longValue" column="LONG_VALUE" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" />
    </class>
</hibernate-mapping>
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserConsentClientScopeEntity
{
    public virtual string USER_CONSENT_ID { get; set; }

    public virtual string scopeId { get; set; }

    public virtual string parameter { get; set; }

    public virtual UserConsentEntity userConsent { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserConsentClientScopeEntity other)
        {
            return false;
        }

        return Equals(USER_CONSENT_ID, other.USER_CONSENT_ID)
            && Equals(scopeId, other.scopeId)
            && Equals(parameter, other.parameter);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_CONSENT_ID, scopeId, parameter);
    }

}
```

FILE: UserConsentClientScopeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE">
        <composite-id>
            <key-property name="USER_CONSENT_ID" type="String">
                <column name="USER_CONSENT_ID" length="36" />
            </key-property>
            <key-property name="scopeId" column="SCOPE_ID" type="String" />
            <key-property name="parameter" column="PARAMETER" type="String" />
        </composite-id>
        <many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientStorageProvider { get; set; }

    public virtual string? externalClientId { get; set; }

    public virtual long? createdDate { get; set; }

    public virtual long? lastUpdatedDate { get; set; }

    public virtual UserEntity? user { get; set; }

    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; }

}
```

FILE: UserConsentEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserConsentEntity" table="USER_CONSENT">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="clientId" column="CLIENT_ID" unique-key="UQ_UserConsentEntity_user_clientId" />
        <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" />
        <property name="externalClientId" column="EXTERNAL_CLIENT_ID" />
        <property name="createdDate" column="CREATED_DATE" />
        <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" unique-key="UQ_UserConsentEntity_user_clientId" />
        <bag name="grantedClientScopes" inverse="true">
            <key column="USER_CONSENT_ID" />
            <one-to-many class="UserConsentClientScopeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; }

    public virtual string? username { get; set; }

    public virtual string? firstName { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? lastName { get; set; }

    public virtual string? email { get; protected set; }

    public virtual bool enabled { get; set; }

    public virtual bool emailVerified { get; set; }

    public virtual string? emailConstraint { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? federationLink { get; set; }

    public virtual string? serviceAccountClientLink { get; set; }

    public virtual int notBefore { get; set; }

    public virtual IList<UserAttributeEntity> attributes { get; set; }

    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; }

    public virtual IList<CredentialEntity> credentials { get; set; }

    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; }

}
```

FILE: UserEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserEntity" table="USER_ENTITY">
        <id name="id" type="String">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="username" column="USERNAME" unique-key="UQ_UserEntity_realmId_username" />
        <property name="firstName" column="FIRST_NAME" />
        <property name="createdTimestamp" column="CREATED_TIMESTAMP" />
        <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" />
        <property name="lastName" column="LAST_NAME" />
        <property name="email" column="EMAIL" />
        <property name="enabled" column="ENABLED" not-null="true" />
        <property name="emailVerified" column="EMAIL_VERIFIED" not-null="true" />
        <property name="emailConstraint" column="EMAIL_CONSTRAINT" unique-key="UQ_UserEntity_realmId_emailConstraint" />
        <property name="realmId" column="REALM_ID" unique-key="UQ_UserEntity_realmId_username,UQ_UserEntity_realmId_emailConstraint" />
        <property name="federationLink" column="FEDERATION_LINK" />
        <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" />
        <property name="notBefore" column="NOT_BEFORE" not-null="true" />
        <bag name="attributes" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="UserAttributeEntity" />
        </bag>
        <bag name="requiredActions" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="UserRequiredActionEntity" />
        </bag>
        <bag name="credentials" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="CredentialEntity" />
        </bag>
        <bag name="federatedIdentities" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="FederatedIdentityEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserGroupMembershipEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string groupId { get; set; }

    public virtual string? membershipType { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserGroupMembershipEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(groupId, other.groupId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, groupId);
    }

}
```

FILE: UserGroupMembershipEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP">
        <composite-id>
            <key-property name="USER_ID" type="String">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="groupId" column="GROUP_ID" type="String" />
        </composite-id>
        <property name="membershipType" column="MEMBERSHIP_TYPE" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserRequiredActionEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string action { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserRequiredActionEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(action, other.action);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, action);
    }

}
```

FILE: UserRequiredActionEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION">
        <composite-id>
            <key-property name="USER_ID" type="String">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="action" column="REQUIRED_ACTION" type="String" />
        </composite-id>
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserRoleMappingEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string roleId { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserRoleMappingEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(roleId, other.roleId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, roleId);
    }

}
```

FILE: UserRoleMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING">
        <composite-id>
            <key-property name="USER_ID" type="String">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="roleId" column="ROLE_ID" type="String" />
        </composite-id>
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
public static IQuery GetClientById(ISession session, string id, string realm)
{
    return session.CreateQuery(
        """
        from ClientEntity client
        where client.id = :id and client.realmId = :realm
        """)
        .SetParameter("id", id)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
from ClientEntity client
where client.id = :id and client.realmId = :realm
```

FILE: GetClientByIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdLinqQuery
{
public static IQueryable<ClientEntity> GetClientById(ISession session, string id, string realm)
{
    return session.Query<ClientEntity>()
        .Where(client => client.id == id && client.realmId == realm);
}
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
public static IQuery GetAlwaysDisplayInConsoleClients(ISession session, string realm)
{
    return session.CreateQuery(
        """
        select client.id
        from ClientEntity client
        where client.alwaysDisplayInConsole = true and client.realmId = :realm
        order by client.clientId asc
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select client.id
from ClientEntity client
where client.alwaysDisplayInConsole = true and client.realmId = :realm
order by client.clientId asc
```

FILE: GetAlwaysDisplayInConsoleClientsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsLinqQuery
{
public static IQueryable GetAlwaysDisplayInConsoleClients(ISession session, string realm)
{
    return session.Query<ClientEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
public static IQuery FindClientIdByClientId(ISession session, string clientId, string realm)
{
    return session.CreateQuery(
        """
        select client.id
        from ClientEntity client
        where client.clientId = :clientId and client.realmId = :realm
        """)
        .SetParameter("clientId", clientId)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
select client.id
from ClientEntity client
where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientIdByClientIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdLinqQuery
{
public static IQueryable FindClientIdByClientId(ISession session, string clientId, string realm)
{
    return session.Query<ClientEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
public static IQuery FindClientByClientId(ISession session, string clientId, string realm)
{
    return session.CreateQuery(
        """
        from ClientEntity client
        where client.clientId = :clientId and client.realmId = :realm
        """)
        .SetParameter("clientId", clientId)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
from ClientEntity client
where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdLinqQuery
{
public static IQueryable<ClientEntity> FindClientByClientId(ISession session, string clientId, string realm)
{
    return session.Query<ClientEntity>()
        .Where(client => client.clientId == clientId && client.realmId == realm);
}
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
public static IQuery ClientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
{
    return session.CreateQuery(
        """
        select m.clientScopeId
        from ClientScopeClientMappingEntity m
        where m.clientId = :clientId and m.defaultScope = :defaultScope
        """)
        .SetParameter("clientId", clientId)
        .SetParameter("defaultScope", defaultScope);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
select m.clientScopeId
from ClientScopeClientMappingEntity m
where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: ClientScopeClientMappingIdsByClientLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientLinqQuery
{
public static IQueryable ClientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
{
    return session.Query<ClientScopeClientMappingEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
public static IQuery GetClientScopeIds(ISession session, string realm)
{
    return session.CreateQuery(
        """
        select scope.id
        from ClientScopeEntity scope
        where scope.realmId = :realm
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
select scope.id
from ClientScopeEntity scope
where scope.realmId = :realm
```

FILE: GetClientScopeIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsLinqQuery
{
public static IQueryable GetClientScopeIds(ISession session, string realm)
{
    return session.Query<ClientScopeEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
public static IQuery GetClientScopesByProtocol(ISession session, string realm, string protocol)
{
    return session.CreateQuery(
        """
        from ClientScopeEntity S
        where S.realmId = :realm and S.protocol = :protocol
        """)
        .SetParameter("realm", realm)
        .SetParameter("protocol", protocol);
}
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
from ClientScopeEntity S
where S.realmId = :realm and S.protocol = :protocol
```

FILE: GetClientScopesByProtocolLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolLinqQuery
{
public static IQueryable<ClientScopeEntity> GetClientScopesByProtocol(ISession session, string realm, string protocol)
{
    return session.Query<ClientScopeEntity>()
        .Where(S => S.realmId == realm && S.protocol == protocol);
}
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
public static IQuery CredentialByUser(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from CredentialEntity cred
        where exists (from UserEntity u where cred.user.id = u.id and u.id = :userId)
        order by cred.priority asc
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery8.hql | HqlQuery
```hql
from CredentialEntity cred
where exists (from UserEntity u where cred.user.id = u.id and u.id = :userId)
order by cred.priority asc
```

FILE: CredentialByUserLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserLinqQuery
{
public static IQueryable<CredentialEntity> CredentialByUser(ISession session, string userId)
{
    return session.Query<CredentialEntity>()
        .Where(cred => session.Query<UserEntity>().Where(u => cred.user.id == u.id && u.id == userId).Any())
        .OrderBy(cred => cred.priority);
}
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
public static IQuery FindFederatedIdentityByUser(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from FederatedIdentityEntity link
        where link.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery9.hql | HqlQuery
```hql
from FederatedIdentityEntity link
where link.USER_ID = :userId
```

FILE: FindFederatedIdentityByUserLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserLinqQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUser(ISession session, string userId)
{
    return session.Query<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId);
}
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
public static IQuery FindFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
{
    return session.CreateQuery(
        """
        from FederatedIdentityEntity link
        where link.USER_ID = :userId and link.identityProvider = :identityProvider
        """)
        .SetParameter("userId", userId)
        .SetParameter("identityProvider", identityProvider);
}
}
```

FILE: HqlQuery10.hql | HqlQuery
```hql
from FederatedIdentityEntity link
where link.USER_ID = :userId and link.identityProvider = :identityProvider
```

FILE: FindFederatedIdentityByUserAndProviderLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderLinqQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
{
    return session.Query<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
public static IQuery FindUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where exists (from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
        """)
        .SetParameter("realmId", realmId)
        .SetParameter("identityProvider", identityProvider)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery11.hql | HqlQuery
```hql
from UserEntity u
where exists (from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: FindUserByFederatedIdentityAndRealmLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmLinqQuery
{
public static IQueryable<UserEntity> FindUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
{
    return session.Query<UserEntity>()
        .Where(u => session.Query<FederatedIdentityEntity>().Where(link => link.USER_ID == u.id && link.realmId == realmId && link.identityProvider == identityProvider && link.userId == userId).Any());
}
}
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
public static IQuery GetGroupAttributesByNameAndValue(ISession session, string name, string value)
{
    return session.CreateQuery(
        """
        from GroupAttributeEntity attr
        where attr.name = :name and attr.value = :value
        """)
        .SetParameter("name", name)
        .SetParameter("value", value);
}
}
```

FILE: HqlQuery12.hql | HqlQuery
```hql
from GroupAttributeEntity attr
where attr.name = :name and attr.value = :value
```

FILE: GetGroupAttributesByNameAndValueLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueLinqQuery
{
public static IQueryable<GroupAttributeEntity> GetGroupAttributesByNameAndValue(ISession session, string name, string value)
{
    return session.Query<GroupAttributeEntity>()
        .Where(attr => attr.name == name && attr.value == value);
}
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
public static IQuery GetGroupIdsByParent(ISession session, string realm, string parent)
{
    return session.CreateQuery(
        """
        select u.id
        from GroupEntity u
        where u.realm = :realm and u.type = 0 and u.parentId = :parent
        order by u.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameter("parent", parent);
}
}
```

FILE: HqlQuery13.hql | HqlQuery
```hql
select u.id
from GroupEntity u
where u.realm = :realm and u.type = 0 and u.parentId = :parent
order by u.name asc
```

FILE: GetGroupIdsByParentLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentLinqQuery
{
public static IQueryable GetGroupIdsByParent(ISession session, string realm, string parent)
{
    return session.Query<GroupEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
public static IQuery GetChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
{
    return session.CreateQuery(
        """
        select g.id
        from GroupEntity g
        where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
        """)
        .SetParameter("realm", realm)
        .SetParameterList("parentIds", parentIds);
}
}
```

FILE: HqlQuery14.hql | HqlQuery
```hql
select g.id
from GroupEntity g
where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: GetChildGroupIdsByParentIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsLinqQuery
{
public static IQueryable GetChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
{
    return session.Query<GroupEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
public static IQuery GroupHasRole(ISession session, string groupId, string roleId)
{
    return session.CreateQuery(
        """
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId and m.roleId = :roleId
        """)
        .SetParameter("groupId", groupId)
        .SetParameter("roleId", roleId);
}
}
```

FILE: HqlQuery15.hql | HqlQuery
```hql
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId and m.roleId = :roleId
```

FILE: GroupHasRoleLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleLinqQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupHasRole(ISession session, string groupId, string roleId)
{
    return session.Query<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
public static IQuery GroupRoleMappings(ISession session, string groupId)
{
    return session.CreateQuery(
        """
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId
        """)
        .SetParameter("groupId", groupId);
}
}
```

FILE: HqlQuery16.hql | HqlQuery
```hql
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId
```

FILE: GroupRoleMappingsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsLinqQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupRoleMappings(ISession session, string groupId)
{
    return session.Query<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId);
}
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
public static IQuery GroupRoleMappingIds(ISession session, string groupId)
{
    return session.CreateQuery(
        """
        select m.roleId
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId
        """)
        .SetParameter("groupId", groupId);
}
}
```

FILE: HqlQuery17.hql | HqlQuery
```hql
select m.roleId
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId
```

FILE: GroupRoleMappingIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsLinqQuery
{
public static IQueryable GroupRoleMappingIds(ISession session, string groupId)
{
    return session.Query<GroupRoleMappingEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
public static IQuery GetClientRoles(ISession session, string client)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientId = :client
        order by role.name asc
        """)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery18.hql | HqlQuery
```hql
from RoleEntity role
where role.clientId = :client
order by role.name asc
```

FILE: GetClientRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesLinqQuery
{
public static IQueryable<RoleEntity> GetClientRoles(ISession session, string client)
{
    return session.Query<RoleEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
public static IQuery GetClientRoleIds(ISession session, string client)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.clientId = :client
        """)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery19.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.clientId = :client
```

FILE: GetClientRoleIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsLinqQuery
{
public static IQueryable GetClientRoleIds(ISession session, string client)
{
    return session.Query<RoleEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
public static IQuery GetClientRoleByName(ISession session, string name, string client)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.name = :name and role.clientId = :client
        """)
        .SetParameter("name", name)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery20.hql | HqlQuery
```hql
from RoleEntity role
where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameLinqQuery
{
public static IQueryable<RoleEntity> GetClientRoleByName(ISession session, string name, string client)
{
    return session.Query<RoleEntity>()
        .Where(role => role.name == name && role.clientId == client);
}
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
public static IQuery GetClientRoleIdByName(ISession session, string name, string client)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.name = :name and role.clientId = :client
        """)
        .SetParameter("name", name)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery21.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameLinqQuery
{
public static IQueryable GetClientRoleIdByName(ISession session, string name, string client)
{
    return session.Query<RoleEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
public static IQuery SearchForClientRoles(ISession session, string client, string search)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search)
        order by role.name asc
        """)
        .SetParameter("client", client)
        .SetParameter("search", search);
}
}
```

FILE: HqlQuery22.hql | HqlQuery
```hql
from RoleEntity role
where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search)
order by role.name asc
```

FILE: SearchForClientRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesLinqQuery
{
public static IQueryable<RoleEntity> SearchForClientRoles(ISession session, string client, string search)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientId == client && (role.name.ToLower().Like(search) || role.description.ToLower().Like(search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
public static IQuery GetRealmRoles(ISession session, string realm)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm
        order by role.name asc
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery23.hql | HqlQuery
```hql
from RoleEntity role
where role.clientRole = false and role.realmId = :realm
order by role.name asc
```

FILE: GetRealmRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesLinqQuery
{
public static IQueryable<RoleEntity> GetRealmRoles(ISession session, string realm)
{
    return session.Query<RoleEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
public static IQuery GetRealmRoleIds(ISession session, string realm)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery24.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsLinqQuery
{
public static IQueryable GetRealmRoleIds(ISession session, string realm)
{
    return session.Query<RoleEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
public static IQuery GetRealmRoleByName(ISession session, string name, string realm)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientRole = false and role.name = :name and role.realmId = :realm
        """)
        .SetParameter("name", name)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery25.hql | HqlQuery
```hql
from RoleEntity role
where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameLinqQuery
{
public static IQueryable<RoleEntity> GetRealmRoleByName(ISession session, string name, string realm)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
}
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
public static IQuery GetRealmRoleIdByName(ISession session, string name, string realm)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.clientRole = false and role.name = :name and role.realmId = :realm
        """)
        .SetParameter("name", name)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery26.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameLinqQuery
{
public static IQueryable GetRealmRoleIdByName(ISession session, string name, string realm)
{
    return session.Query<RoleEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
public static IQuery SearchForRealmRoles(ISession session, string realm, string search)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search)
        order by role.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameter("search", search);
}
}
```

FILE: HqlQuery27.hql | HqlQuery
```hql
from RoleEntity role
where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search)
order by role.name asc
```

FILE: SearchForRealmRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesLinqQuery
{
public static IQueryable<RoleEntity> SearchForRealmRoles(ISession session, string realm, string search)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm && (role.name.ToLower().Like(search) || role.description.ToLower().Like(search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
public static IQuery GetRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.realmId = :realm and role.id in (:ids)
        order by role.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameterList("ids", ids);
}
}
```

FILE: HqlQuery28.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.realmId = :realm and role.id in (:ids)
order by role.name asc
```

FILE: GetRoleIdsFromIdListLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListLinqQuery
{
public static IQueryable GetRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
{
    return session.Query<RoleEntity>()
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
public static IQuery GetRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids)
        order by role.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameter("search", search)
        .SetParameterList("ids", ids);
}
}
```

FILE: HqlQuery29.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids)
order by role.name asc
```

FILE: GetRoleIdsByNameContainingFromIdListLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListLinqQuery
{
public static IQueryable GetRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
{
    return session.Query<RoleEntity>()
        .Where(role => role.realmId == realm && role.name.ToLower().Like(("%" + search + "%").ToLower()) && ids.Contains(role.id))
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
public static IQuery GetChildRoles(ISession session, string parentRoleId)
{
    return session.CreateQuery(
        """
        select distinct r
        from RoleEntity r
            inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
        where c.COMPOSITE = :parentRoleId
        """)
        .SetParameter("parentRoleId", parentRoleId);
}
}
```

FILE: HqlQuery30.hql | HqlQuery
```hql
select distinct r
from RoleEntity r
    inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
where c.COMPOSITE = :parentRoleId
```

FILE: GetChildRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesLinqQuery
{
public static IQueryable<RoleEntity> GetChildRoles(ISession session, string parentRoleId)
{
    return session.Query<RoleEntity>()
        .Join(session.Query<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
public static IQuery GetChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
{
    return session.CreateQuery(
        """
        select distinct r
        from RoleEntity r
            inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
        where c.COMPOSITE in (:parentRoleIds)
        """)
        .SetParameterList("parentRoleIds", parentRoleIds);
}
}
```

FILE: HqlQuery31.hql | HqlQuery
```hql
select distinct r
from RoleEntity r
    inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
where c.COMPOSITE in (:parentRoleIds)
```

FILE: GetChildRolesFromParentIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsLinqQuery
{
public static IQueryable<RoleEntity> GetChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
{
    return session.Query<RoleEntity>()
        .Join(session.Query<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
public static IQuery UserConsentByUserAndClient(ISession session, string userId, string clientId)
{
    return session.CreateQuery(
        """
        from UserConsentEntity consent
        where consent.user.id = :userId and consent.clientId = :clientId
        """)
        .SetParameter("userId", userId)
        .SetParameter("clientId", clientId);
}
}
```

FILE: HqlQuery32.hql | HqlQuery
```hql
from UserConsentEntity consent
where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndClientLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientLinqQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndClient(ISession session, string userId, string clientId)
{
    return session.Query<UserConsentEntity>()
        .Where(consent => consent.user.id == userId && consent.clientId == clientId);
}
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
public static IQuery UserConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
{
    return session.CreateQuery(
        """
        from UserConsentEntity consent
        where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
        """)
        .SetParameter("userId", userId)
        .SetParameter("clientStorageProvider", clientStorageProvider)
        .SetParameter("externalClientId", externalClientId);
}
}
```

FILE: HqlQuery33.hql | HqlQuery
```hql
from UserConsentEntity consent
where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentByUserAndExternalClientLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientLinqQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
{
    return session.Query<UserConsentEntity>()
        .Where(consent => consent.user.id == userId && consent.clientStorageProvider == clientStorageProvider && consent.externalClientId == externalClientId);
}
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
public static IQuery UserConsentsByUser(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from UserConsentEntity consent
        where consent.user.id = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery34.hql | HqlQuery
```hql
from UserConsentEntity consent
where consent.user.id = :userId
```

FILE: UserConsentsByUserLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserLinqQuery
{
public static IQueryable<UserConsentEntity> UserConsentsByUser(ISession session, string userId)
{
    return session.Query<UserConsentEntity>()
        .Where(consent => consent.user.id == userId);
}
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
public static IQuery GetRealmUserByUsername(ISession session, string username, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.username = :username and u.realmId = :realmId
        """)
        .SetParameter("username", username)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery35.hql | HqlQuery
```hql
from UserEntity u
where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByUsernameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByUsername(ISession session, string username, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.username == username && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
public static IQuery GetRealmUserByEmail(ISession session, string email, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.email = :email and u.realmId = :realmId
        """)
        .SetParameter("email", email)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery36.hql | HqlQuery
```hql
from UserEntity u
where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByEmailLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByEmail(ISession session, string email, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.email == email && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
public static IQuery GetRealmUserByLastName(ISession session, string lastName, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.lastName = :lastName and u.realmId = :realmId
        """)
        .SetParameter("lastName", lastName)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery37.hql | HqlQuery
```hql
from UserEntity u
where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByLastNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByLastName(ISession session, string lastName, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.lastName == lastName && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
public static IQuery GetRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
        """)
        .SetParameter("first", first)
        .SetParameter("last", last)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery38.hql | HqlQuery
```hql
from UserEntity u
where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
public static IQuery GetRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
        """)
        .SetParameter("clientInternalId", clientInternalId)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery39.hql | HqlQuery
```hql
from UserEntity u
where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccountLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
public static IQuery GetRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
{
    return session.CreateQuery(
        """
        select distinct u
        from UserEntity u
            inner join UserAttributeEntity attr with attr.user = u
        where u.realmId = :realmId and attr.name = :name and attr.value = :value
        """)
        .SetParameter("realmId", realmId)
        .SetParameter("name", name)
        .SetParameter("value", value);
}
}
```

FILE: HqlQuery40.hql | HqlQuery
```hql
select distinct u
from UserEntity u
    inner join UserAttributeEntity attr with attr.user = u
where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndValueLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueLinqQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
{
    return session.Query<UserEntity>()
        .Join(session.Query<UserAttributeEntity>(), u => u.id, attr => attr.user.id, (u, attr) => new { u, attr })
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
public static IQuery GetRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
{
    return session.CreateQuery(
        """
        select distinct u
        from UserEntity u
            inner join UserAttributeEntity attr with attr.user = u
        where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
        """)
        .SetParameter("realmId", realmId)
        .SetParameter("name", name)
        .SetParameter("longValueHash", longValueHash);
}
}
```

FILE: HqlQuery41.hql | HqlQuery
```hql
select distinct u
from UserEntity u
    inner join UserAttributeEntity attr with attr.user = u
where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: GetRealmUsersByAttributeNameAndLongValueLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueLinqQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
{
    return session.Query<UserEntity>()
        .Join(session.Query<UserAttributeEntity>(), u => u.id, attr => attr.user.id, (u, attr) => new { u, attr })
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
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
public static IQuery UserMemberOf(ISession session, string userId, string groupId)
{
    return session.CreateQuery(
        """
        from UserGroupMembershipEntity m
        where m.USER_ID = :userId and m.groupId = :groupId
        """)
        .SetParameter("userId", userId)
        .SetParameter("groupId", groupId);
}
}
```

FILE: HqlQuery42.hql | HqlQuery
```hql
from UserGroupMembershipEntity m
where m.USER_ID = :userId and m.groupId = :groupId
```

FILE: UserMemberOfLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfLinqQuery
{
public static IQueryable<UserGroupMembershipEntity> UserMemberOf(ISession session, string userId, string groupId)
{
    return session.Query<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId && m.groupId == groupId);
}
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
public static IQuery UserGroupMembership(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from UserGroupMembershipEntity m
        where m.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery43.hql | HqlQuery
```hql
from UserGroupMembershipEntity m
where m.USER_ID = :userId
```

FILE: UserGroupMembershipLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipLinqQuery
{
public static IQueryable<UserGroupMembershipEntity> UserGroupMembership(ISession session, string userId)
{
    return session.Query<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
public static IQuery UserCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
{
    return session.CreateQuery(
        """
        select count(m.USER_ID)
        from UserGroupMembershipEntity m
            inner join UserEntity m_user with m.USER_ID = m_user.id
        where m_user.realmId = :realmId and m.groupId in (:groupIds)
        """)
        .SetParameter("realmId", realmId)
        .SetParameterList("groupIds", groupIds);
}
}
```

FILE: HqlQuery44.hql | HqlQuery
```hql
select count(m.USER_ID)
from UserGroupMembershipEntity m
    inner join UserEntity m_user with m.USER_ID = m_user.id
where m_user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
public static IQuery UserHasRole(ISession session, string userId, string roleId)
{
    return session.CreateQuery(
        """
        from UserRoleMappingEntity m
        where m.USER_ID = :userId and m.roleId = :roleId
        """)
        .SetParameter("userId", userId)
        .SetParameter("roleId", roleId);
}
}
```

FILE: HqlQuery45.hql | HqlQuery
```hql
from UserRoleMappingEntity m
where m.USER_ID = :userId and m.roleId = :roleId
```

FILE: UserHasRoleLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleLinqQuery
{
public static IQueryable<UserRoleMappingEntity> UserHasRole(ISession session, string userId, string roleId)
{
    return session.Query<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId && m.roleId == roleId);
}
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
public static IQuery UserRoleMappings(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from UserRoleMappingEntity m
        where m.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery46.hql | HqlQuery
```hql
from UserRoleMappingEntity m
where m.USER_ID = :userId
```

FILE: UserRoleMappingsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsLinqQuery
{
public static IQueryable<UserRoleMappingEntity> UserRoleMappings(ISession session, string userId)
{
    return session.Query<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
public static IQuery UserRoleMappingIds(ISession session, string userId)
{
    return session.CreateQuery(
        """
        select m.roleId
        from UserRoleMappingEntity m
        where m.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery47.hql | HqlQuery
```hql
select m.roleId
from UserRoleMappingEntity m
where m.USER_ID = :userId
```

FILE: UserRoleMappingIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsLinqQuery
{
public static IQueryable UserRoleMappingIds(ISession session, string userId)
{
    return session.Query<UserRoleMappingEntity>()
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
  "contextUsed": [],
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
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ClientAttributeEntity.CLIENT_ID): The property has no language type; it was taken over from the key part 'id' of 'ClientEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (ClientScopeAttributeEntity.SCOPE_ID): The property has no language type; it was taken over from the key part 'id' of 'ClientScopeEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (ClientScopeRoleMappingEntity.SCOPE_ID): The property has no language type; it was taken over from the key part 'id' of 'ClientScopeEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (ClientScopeRoleMappingEntity.ROLE_ID): The property has no language type; it was taken over from the key part 'id' of 'RoleEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (CompositeRoleEntity.COMPOSITE): The property has no language type; it was taken over from the key part 'id' of 'RoleEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (CompositeRoleEntity.CHILD_ROLE): The property has no language type; it was taken over from the key part 'id' of 'RoleEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (FederatedIdentityEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (GroupRoleMappingEntity.GROUP_ID): The property has no language type; it was taken over from the key part 'id' of 'GroupEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserConsentClientScopeEntity.USER_CONSENT_ID): The property has no language type; it was taken over from the key part 'id' of 'UserConsentEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserGroupMembershipEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserRequiredActionEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (UserRoleMappingEntity.USER_ID): The property has no language type; it was taken over from the key part 'id' of 'UserEntity' that its column references - derived within the conversion, but still a claim the source never made (decision 010).",
    "Convention (ClientEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ClientEntity.realmId, artifact XML): The unique constraint over (realmId, clientId) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_ClientEntity_realmId_clientId\" is written by the tool's own convention (decision 055).",
    "Convention (ClientScopeEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (ClientScopeEntity.realmId, artifact XML): The unique constraint over (realmId, name) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_ClientScopeEntity_realmId_name\" is written by the tool's own convention (decision 055).",
    "Convention (CredentialEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (GroupAttributeEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (GroupEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (GroupEntity.realm, artifact XML): The unique constraint over (realm, parentId, name) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_GroupEntity_realm_parentId_name\" is written by the tool's own convention (decision 055).",
    "Convention (ProtocolMapperEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (RoleAttributeEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (RoleEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (RoleEntity.name, artifact XML): The unique constraint over (name, clientRealmConstraint) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_RoleEntity_name_clientRealmConstraint\" is written by the tool's own convention (decision 055).",
    "Convention (UserAttributeEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (UserConsentEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (UserConsentEntity.user, artifact XML): The unique constraint over (user, clientId) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_UserConsentEntity_user_clientId\" is written by the tool's own convention (decision 055).",
    "Convention (UserEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (UserEntity.realmId, artifact XML): The unique constraint over (realmId, username) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_UserEntity_realmId_username\" is written by the tool's own convention (decision 055).",
    "Convention (UserEntity.realmId, artifact XML): The unique constraint over (realmId, emailConstraint) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_UserEntity_realmId_emailConstraint\" is written by the tool's own convention (decision 055).",
    "Convention (query getChildRoles, unit RoleEntity.java, artifact JpqlQuery): The query selects the entity 'r' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndLongValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Omitted (query userCountInGroups, unit UserGroupMembershipEntity.java, artifact CSharpLinqQuery): COUNT is projected without a grouping, and NHibernate 5.7.0 has no chain measured to answer with the one row of such a query over no rows, so the query has no LINQ form and the HQL form stands alone."
  ]
}
```
