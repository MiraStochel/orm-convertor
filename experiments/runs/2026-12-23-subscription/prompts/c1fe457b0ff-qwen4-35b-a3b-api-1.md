Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Hibernate ORM 7.4.5.Final. Translate it into NHibernate 5.7.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless NHibernate requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one) whose mapped properties are `public virtual`, with no attributes.
- **Mapping documents**, role `XML`: `hbm.xml` documents (`<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" …>`), one per entity class or one for all of them, the file name ending in `.hbm.xml`. The root element carries no `assembly` attribute: the caller's build supplies the name of its own assembly, and a name written into the document is replaced by it.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using NHibernate;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQuery MethodName(ISession session, …)`, which returns `session.CreateQuery(hql)` with every parameter set and does not list it; beside it the HQL text alone as a file of role `HqlQuery` (`MethodName.hql`). Where you write the query with NHibernate's LINQ provider instead, the method is `public static IQueryable<TEntity> MethodName(ISession session, …)` over `session.Query<TEntity>()` (`using NHibernate.Linq;`), the role of the file is `CSharpLinqQuery`, and there is no HQL file. The caller compiles the file as it is, together with the entity files, in a project that references NHibernate and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- Where you write a query as native SQL (`session.CreateSQLQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `NHibernate` of the version named above with its dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity`, `CSharpQuery` and `CSharpLinqQuery`, `.xml` for `XML`, `.hql` for `HqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no session factory, no configuration, no connection string.

## How the query is called

Each query method takes the open session (`ISession session`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation and lets the framework accept it.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The session factory is built from the mapping documents of the answer alone, with these properties: `dialect` = `NHibernate.Dialect.MsSql2012Dialect`, `connection.driver_class` = `NHibernate.Driver.MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` = `none`. Every other property has its default.
- With `hbm2ddl.keywords` = `none`, NHibernate does not quote reserved words by itself.
- The caller sets no `default_schema` and registers no naming strategy, no user type, no filter, no custom function and no LINQ generator. The flush mode is `Auto`.

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[USER_ENTITY]
(
    [ID] varchar(36) NOT NULL,
    [EMAIL] varchar(255) NULL,
    [EMAIL_CONSTRAINT] varchar(255) NULL,
    [EMAIL_VERIFIED] bit NOT NULL DEFAULT 0,
    [ENABLED] bit NOT NULL DEFAULT 0,
    [FEDERATION_LINK] varchar(255) NULL,
    [FIRST_NAME] nvarchar(255) NULL,
    [LAST_NAME] nvarchar(255) NULL,
    [REALM_ID] varchar(255) NULL,
    [USERNAME] nvarchar(255) NULL,
    [CREATED_TIMESTAMP] bigint NULL,
    [SERVICE_ACCOUNT_CLIENT_LINK] varchar(255) NULL,
    [NOT_BEFORE] int NOT NULL DEFAULT 0,
    [LAST_MODIFIED_TIMESTAMP] bigint NULL,
    CONSTRAINT [CONSTRAINT_FB] PRIMARY KEY ([ID]),
    CONSTRAINT [UK_DYKN684SL8UP1CRFEI6ECKHD7] UNIQUE ([REALM_ID], [EMAIL_CONSTRAINT]),
    CONSTRAINT [UK_RU8TT6T700S9V50BU18WS5HA6] UNIQUE ([REALM_ID], [USERNAME])
);

CREATE TABLE [{{schema}}].[USER_ATTRIBUTE]
(
    [NAME] varchar(255) NOT NULL,
    [VALUE] nvarchar(255) NULL,
    [USER_ID] varchar(36) NOT NULL,
    [ID] varchar(36) NOT NULL DEFAULT 'sybase-needs-something-here',
    [LONG_VALUE_HASH] binary(64) NULL,
    [LONG_VALUE_HASH_LOWER_CASE] binary(64) NULL,
    [LONG_VALUE] nvarchar(MAX) NULL,
    CONSTRAINT [CONSTRAINT_USER_ATTRIBUTE_PK] PRIMARY KEY ([ID])
);

CREATE TABLE [{{schema}}].[CREDENTIAL]
(
    [ID] varchar(36) NOT NULL,
    [SALT] varbinary(16) NULL,
    [TYPE] varchar(255) NULL,
    [USER_ID] varchar(36) NULL,
    [CREATED_DATE] bigint NULL,
    [USER_LABEL] varchar(255) NULL,
    [SECRET_DATA] varchar(MAX) NULL,
    [CREDENTIAL_DATA] varchar(MAX) NULL,
    [PRIORITY] int NULL,
    [VERSION] int NULL DEFAULT 0,
    CONSTRAINT [CONSTRAINT_F] PRIMARY KEY ([ID])
);

CREATE TABLE [{{schema}}].[FEDERATED_IDENTITY]
(
    [IDENTITY_PROVIDER] varchar(255) NOT NULL,
    [REALM_ID] varchar(36) NULL,
    [FEDERATED_USER_ID] varchar(255) NULL,
    [FEDERATED_USERNAME] varchar(255) NULL,
    [TOKEN] varchar(MAX) NULL,
    [USER_ID] varchar(36) NOT NULL,
    CONSTRAINT [CONSTRAINT_40] PRIMARY KEY ([IDENTITY_PROVIDER], [USER_ID])
);

CREATE TABLE [{{schema}}].[USER_CONSENT]
(
    [ID] varchar(36) NOT NULL,
    [CLIENT_ID] varchar(255) NULL,
    [USER_ID] varchar(36) NOT NULL,
    [CREATED_DATE] bigint NULL,
    [LAST_UPDATED_DATE] bigint NULL,
    [CLIENT_STORAGE_PROVIDER] varchar(36) NULL,
    [EXTERNAL_CLIENT_ID] varchar(255) NULL,
    CONSTRAINT [CONSTRAINT_GRNTCSNT_PM] PRIMARY KEY ([ID]),
    CONSTRAINT [UK_JKUWUVD56ONTGSUHOGM8UEWRT] UNIQUE ([CLIENT_ID], [CLIENT_STORAGE_PROVIDER], [EXTERNAL_CLIENT_ID], [USER_ID])
);

CREATE TABLE [{{schema}}].[USER_CONSENT_CLIENT_SCOPE]
(
    [USER_CONSENT_ID] varchar(36) NOT NULL,
    [SCOPE_ID] varchar(36) NOT NULL,
    [PARAMETER] varchar(255) NOT NULL DEFAULT '#N A#',
    CONSTRAINT [CONSTRAINT_GRNTCSNT_CLSC_PM] PRIMARY KEY ([USER_CONSENT_ID], [SCOPE_ID], [PARAMETER])
);

CREATE TABLE [{{schema}}].[USER_REQUIRED_ACTION]
(
    [USER_ID] varchar(36) NOT NULL,
    [REQUIRED_ACTION] varchar(255) NOT NULL DEFAULT ' ',
    CONSTRAINT [CONSTRAINT_REQUIRED_ACTION] PRIMARY KEY ([REQUIRED_ACTION], [USER_ID])
);

CREATE TABLE [{{schema}}].[USER_ROLE_MAPPING]
(
    [ROLE_ID] varchar(255) NOT NULL,
    [USER_ID] varchar(36) NOT NULL,
    CONSTRAINT [CONSTRAINT_C] PRIMARY KEY ([ROLE_ID], [USER_ID])
);

CREATE TABLE [{{schema}}].[USER_GROUP_MEMBERSHIP]
(
    [GROUP_ID] varchar(36) NOT NULL,
    [USER_ID] varchar(36) NOT NULL,
    [MEMBERSHIP_TYPE] varchar(255) NOT NULL,
    CONSTRAINT [CONSTRAINT_USER_GROUP] PRIMARY KEY ([GROUP_ID], [USER_ID])
);

CREATE TABLE [{{schema}}].[KEYCLOAK_ROLE]
(
    [ID] varchar(36) NOT NULL,
    [CLIENT_REALM_CONSTRAINT] varchar(255) NULL,
    [CLIENT_ROLE] bit NOT NULL DEFAULT 0,
    [DESCRIPTION] nvarchar(255) NULL,
    [NAME] nvarchar(255) NULL,
    [REALM_ID] varchar(255) NULL,
    [CLIENT] varchar(36) NULL,
    [REALM] varchar(36) NULL,
    CONSTRAINT [CONSTRAINT_A] PRIMARY KEY ([ID]),
    CONSTRAINT [UK_J3RWUVD56ONTGSUHOGM184WW2-2] UNIQUE ([NAME], [CLIENT_REALM_CONSTRAINT])
);

CREATE TABLE [{{schema}}].[ROLE_ATTRIBUTE]
(
    [ID] varchar(36) NOT NULL,
    [ROLE_ID] varchar(36) NOT NULL,
    [NAME] varchar(255) NOT NULL,
    [VALUE] nvarchar(255) NULL,
    CONSTRAINT [CONSTRAINT_ROLE_ATTRIBUTE_PK] PRIMARY KEY ([ID])
);

CREATE TABLE [{{schema}}].[COMPOSITE_ROLE]
(
    [COMPOSITE] varchar(36) NOT NULL,
    [CHILD_ROLE] varchar(36) NOT NULL,
    CONSTRAINT [CONSTRAINT_COMPOSITE_ROLE] PRIMARY KEY ([COMPOSITE], [CHILD_ROLE])
);

CREATE TABLE [{{schema}}].[KEYCLOAK_GROUP]
(
    [ID] varchar(36) NOT NULL,
    [NAME] nvarchar(255) NULL,
    [PARENT_GROUP] varchar(36) NOT NULL,
    [REALM_ID] varchar(36) NULL,
    [TYPE] int NOT NULL DEFAULT 0,
    [DESCRIPTION] nvarchar(255) NULL,
    [ORG_ID] varchar(255) NULL,
    [CREATED_TIMESTAMP] bigint NULL,
    [LAST_MODIFIED_TIMESTAMP] bigint NULL,
    CONSTRAINT [CONSTRAINT_GROUP] PRIMARY KEY ([ID]),
    CONSTRAINT [SIBLING_NAMES] UNIQUE ([REALM_ID], [PARENT_GROUP], [NAME])
);

CREATE TABLE [{{schema}}].[GROUP_ATTRIBUTE]
(
    [ID] varchar(36) NOT NULL DEFAULT 'sybase-needs-something-here',
    [NAME] varchar(255) NOT NULL,
    [VALUE] nvarchar(255) NULL,
    [GROUP_ID] varchar(36) NOT NULL,
    CONSTRAINT [CONSTRAINT_GROUP_ATTRIBUTE_PK] PRIMARY KEY ([ID])
);

CREATE TABLE [{{schema}}].[GROUP_ROLE_MAPPING]
(
    [ROLE_ID] varchar(36) NOT NULL,
    [GROUP_ID] varchar(36) NOT NULL,
    CONSTRAINT [CONSTRAINT_GROUP_ROLE] PRIMARY KEY ([ROLE_ID], [GROUP_ID])
);

CREATE TABLE [{{schema}}].[CLIENT]
(
    [ID] varchar(36) NOT NULL,
    [ENABLED] bit NOT NULL DEFAULT 0,
    [FULL_SCOPE_ALLOWED] bit NOT NULL DEFAULT 0,
    [CLIENT_ID] varchar(255) NULL,
    [NOT_BEFORE] int NULL,
    [PUBLIC_CLIENT] bit NOT NULL DEFAULT 0,
    [SECRET] varchar(255) NULL,
    [BASE_URL] varchar(255) NULL,
    [BEARER_ONLY] bit NOT NULL DEFAULT 0,
    [MANAGEMENT_URL] varchar(255) NULL,
    [SURROGATE_AUTH_REQUIRED] bit NOT NULL DEFAULT 0,
    [REALM_ID] varchar(36) NULL,
    [PROTOCOL] varchar(255) NULL,
    [NODE_REREG_TIMEOUT] int NULL DEFAULT 0,
    [FRONTCHANNEL_LOGOUT] bit NOT NULL DEFAULT 0,
    [CONSENT_REQUIRED] bit NOT NULL DEFAULT 0,
    [NAME] nvarchar(255) NULL,
    [SERVICE_ACCOUNTS_ENABLED] bit NOT NULL DEFAULT 0,
    [CLIENT_AUTHENTICATOR_TYPE] varchar(255) NULL,
    [ROOT_URL] varchar(255) NULL,
    [DESCRIPTION] nvarchar(255) NULL,
    [REGISTRATION_TOKEN] varchar(255) NULL,
    [STANDARD_FLOW_ENABLED] bit NOT NULL DEFAULT 1,
    [IMPLICIT_FLOW_ENABLED] bit NOT NULL DEFAULT 0,
    [DIRECT_ACCESS_GRANTS_ENABLED] bit NOT NULL DEFAULT 0,
    [ALWAYS_DISPLAY_IN_CONSOLE] bit NOT NULL DEFAULT 0,
    [CREATED_TIMESTAMP] bigint NULL,
    [LAST_MODIFIED_TIMESTAMP] bigint NULL,
    CONSTRAINT [CONSTRAINT_7] PRIMARY KEY ([ID]),
    CONSTRAINT [UK_B71CJLBENV945RB6GCON438AT] UNIQUE ([REALM_ID], [CLIENT_ID])
);

CREATE TABLE [{{schema}}].[CLIENT_ATTRIBUTES]
(
    [CLIENT_ID] varchar(36) NOT NULL,
    [NAME] varchar(255) NOT NULL,
    [VALUE] nvarchar(MAX) NULL,
    CONSTRAINT [CONSTRAINT_3C] PRIMARY KEY ([CLIENT_ID], [NAME])
);

CREATE TABLE [{{schema}}].[CLIENT_SCOPE]
(
    [ID] varchar(36) NOT NULL,
    [NAME] varchar(255) NULL,
    [REALM_ID] varchar(36) NULL,
    [DESCRIPTION] nvarchar(255) NULL,
    [PROTOCOL] varchar(255) NULL,
    CONSTRAINT [PK_CLI_TEMPLATE] PRIMARY KEY ([ID]),
    CONSTRAINT [UK_CLI_SCOPE] UNIQUE ([REALM_ID], [NAME])
);

CREATE TABLE [{{schema}}].[CLIENT_SCOPE_ATTRIBUTES]
(
    [SCOPE_ID] varchar(36) NOT NULL,
    [VALUE] varchar(2048) NULL,
    [NAME] varchar(255) NOT NULL,
    CONSTRAINT [PK_CL_TMPL_ATTR] PRIMARY KEY ([SCOPE_ID], [NAME])
);

CREATE TABLE [{{schema}}].[CLIENT_SCOPE_CLIENT]
(
    [CLIENT_ID] varchar(255) NOT NULL,
    [SCOPE_ID] varchar(255) NOT NULL,
    [DEFAULT_SCOPE] bit NOT NULL DEFAULT 0,
    CONSTRAINT [C_CLI_SCOPE_BIND] PRIMARY KEY ([CLIENT_ID], [SCOPE_ID])
);

CREATE TABLE [{{schema}}].[CLIENT_SCOPE_ROLE_MAPPING]
(
    [SCOPE_ID] varchar(36) NOT NULL,
    [ROLE_ID] varchar(36) NOT NULL,
    CONSTRAINT [PK_TEMPLATE_SCOPE] PRIMARY KEY ([SCOPE_ID], [ROLE_ID])
);

CREATE TABLE [{{schema}}].[PROTOCOL_MAPPER]
(
    [ID] varchar(36) NOT NULL,
    [NAME] varchar(255) NOT NULL,
    [PROTOCOL] varchar(255) NOT NULL,
    [PROTOCOL_MAPPER_NAME] varchar(255) NOT NULL,
    [CLIENT_ID] varchar(36) NULL,
    [CLIENT_SCOPE_ID] varchar(36) NULL,
    CONSTRAINT [CONSTRAINT_PCM] PRIMARY KEY ([ID])
);

CREATE TABLE [{{schema}}].[REDIRECT_URIS]
(
    [CLIENT_ID] varchar(36) NOT NULL,
    [VALUE] varchar(255) NOT NULL,
    CONSTRAINT [CONSTRAINT_REDIRECT_URIS] PRIMARY KEY ([CLIENT_ID], [VALUE])
);

CREATE TABLE [{{schema}}].[WEB_ORIGINS]
(
    [CLIENT_ID] varchar(36) NOT NULL,
    [VALUE] varchar(255) NOT NULL,
    CONSTRAINT [CONSTRAINT_WEB_ORIGINS] PRIMARY KEY ([CLIENT_ID], [VALUE])
);

CREATE TABLE [{{schema}}].[SCOPE_MAPPING]
(
    [CLIENT_ID] varchar(36) NOT NULL,
    [ROLE_ID] varchar(36) NOT NULL,
    CONSTRAINT [CONSTRAINT_81] PRIMARY KEY ([CLIENT_ID], [ROLE_ID])
);

ALTER TABLE [{{schema}}].[USER_ATTRIBUTE] ADD CONSTRAINT [FK_5HRM2VLF9QL5FU043KQEPOVBR] FOREIGN KEY ([USER_ID]) REFERENCES [{{schema}}].[USER_ENTITY] ([ID]);
ALTER TABLE [{{schema}}].[CREDENTIAL] ADD CONSTRAINT [FK_PFYR0GLASQYL0DEI3KL69R6V0] FOREIGN KEY ([USER_ID]) REFERENCES [{{schema}}].[USER_ENTITY] ([ID]);
ALTER TABLE [{{schema}}].[FEDERATED_IDENTITY] ADD CONSTRAINT [FK404288B92EF007A6] FOREIGN KEY ([USER_ID]) REFERENCES [{{schema}}].[USER_ENTITY] ([ID]);
ALTER TABLE [{{schema}}].[USER_CONSENT] ADD CONSTRAINT [FK_GRNTCSNT_USER] FOREIGN KEY ([USER_ID]) REFERENCES [{{schema}}].[USER_ENTITY] ([ID]);
ALTER TABLE [{{schema}}].[USER_CONSENT_CLIENT_SCOPE] ADD CONSTRAINT [FK_GRNTCSNT_CLSC_USC] FOREIGN KEY ([USER_CONSENT_ID]) REFERENCES [{{schema}}].[USER_CONSENT] ([ID]);
ALTER TABLE [{{schema}}].[USER_REQUIRED_ACTION] ADD CONSTRAINT [FK_6QJ3W1JW9CVAFHE19BWSIUVMD] FOREIGN KEY ([USER_ID]) REFERENCES [{{schema}}].[USER_ENTITY] ([ID]);
ALTER TABLE [{{schema}}].[USER_ROLE_MAPPING] ADD CONSTRAINT [FK_C4FQV34P1MBYLLOXANG7B1Q3L] FOREIGN KEY ([USER_ID]) REFERENCES [{{schema}}].[USER_ENTITY] ([ID]);
ALTER TABLE [{{schema}}].[USER_GROUP_MEMBERSHIP] ADD CONSTRAINT [FK_USER_GROUP_USER] FOREIGN KEY ([USER_ID]) REFERENCES [{{schema}}].[USER_ENTITY] ([ID]);
ALTER TABLE [{{schema}}].[ROLE_ATTRIBUTE] ADD CONSTRAINT [FK_ROLE_ATTRIBUTE_ID] FOREIGN KEY ([ROLE_ID]) REFERENCES [{{schema}}].[KEYCLOAK_ROLE] ([ID]);
ALTER TABLE [{{schema}}].[COMPOSITE_ROLE] ADD CONSTRAINT [FK_A63WVEKFTU8JO1PNJ81E7MCE2] FOREIGN KEY ([COMPOSITE]) REFERENCES [{{schema}}].[KEYCLOAK_ROLE] ([ID]);
ALTER TABLE [{{schema}}].[COMPOSITE_ROLE] ADD CONSTRAINT [FK_GR7THLLB9LU8Q4VQA4524JJY8] FOREIGN KEY ([CHILD_ROLE]) REFERENCES [{{schema}}].[KEYCLOAK_ROLE] ([ID]);
ALTER TABLE [{{schema}}].[GROUP_ATTRIBUTE] ADD CONSTRAINT [FK_GROUP_ATTRIBUTE_GROUP] FOREIGN KEY ([GROUP_ID]) REFERENCES [{{schema}}].[KEYCLOAK_GROUP] ([ID]);
ALTER TABLE [{{schema}}].[GROUP_ROLE_MAPPING] ADD CONSTRAINT [FK_GROUP_ROLE_GROUP] FOREIGN KEY ([GROUP_ID]) REFERENCES [{{schema}}].[KEYCLOAK_GROUP] ([ID]);
ALTER TABLE [{{schema}}].[CLIENT_ATTRIBUTES] ADD CONSTRAINT [FK3C47C64BEACCA966] FOREIGN KEY ([CLIENT_ID]) REFERENCES [{{schema}}].[CLIENT] ([ID]);
ALTER TABLE [{{schema}}].[CLIENT_SCOPE_ATTRIBUTES] ADD CONSTRAINT [FK_CL_SCOPE_ATTR_SCOPE] FOREIGN KEY ([SCOPE_ID]) REFERENCES [{{schema}}].[CLIENT_SCOPE] ([ID]);
ALTER TABLE [{{schema}}].[CLIENT_SCOPE_ROLE_MAPPING] ADD CONSTRAINT [FK_CL_SCOPE_RM_SCOPE] FOREIGN KEY ([SCOPE_ID]) REFERENCES [{{schema}}].[CLIENT_SCOPE] ([ID]);
ALTER TABLE [{{schema}}].[PROTOCOL_MAPPER] ADD CONSTRAINT [FK_PCM_REALM] FOREIGN KEY ([CLIENT_ID]) REFERENCES [{{schema}}].[CLIENT] ([ID]);
ALTER TABLE [{{schema}}].[PROTOCOL_MAPPER] ADD CONSTRAINT [FK_CLI_SCOPE_MAPPER] FOREIGN KEY ([CLIENT_SCOPE_ID]) REFERENCES [{{schema}}].[CLIENT_SCOPE] ([ID]);
ALTER TABLE [{{schema}}].[REDIRECT_URIS] ADD CONSTRAINT [FK_1BURS8PB4OUJ97H5WUPPAHV9F] FOREIGN KEY ([CLIENT_ID]) REFERENCES [{{schema}}].[CLIENT] ([ID]);
ALTER TABLE [{{schema}}].[WEB_ORIGINS] ADD CONSTRAINT [FK_LOJPHO213XCX4WNKOG82SSRFY] FOREIGN KEY ([CLIENT_ID]) REFERENCES [{{schema}}].[CLIENT] ([ID]);
ALTER TABLE [{{schema}}].[SCOPE_MAPPING] ADD CONSTRAINT [FK_OUSE064PLMLR732LXJCN1Q5F1] FOREIGN KEY ([CLIENT_ID]) REFERENCES [{{schema}}].[CLIENT] ([ID]);
```

## The input

FILE: ClientAttributeEntity.java
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import org.hibernate.annotations.Nationalized;


/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Table(name="CLIENT_ATTRIBUTES")
@Entity
@IdClass(ClientAttributeEntity.Key.class)
public class ClientAttributeEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    protected ClientEntity client;

    @Id
    @Column(name="NAME")
    protected String name;

    @Nationalized
    @Column(name = "VALUE")
    protected String value;

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity client) {
        this.client = client;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }


    public static class Key implements Serializable {

        protected ClientEntity client;

        protected String name;

        public Key() {
        }

        public Key(ClientEntity client, String name) {
            this.client = client;
            this.name = name;
        }

        public ClientEntity getClient() {
            return client;
        }

        public String getName() {
            return name;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            ClientAttributeEntity.Key key = (ClientAttributeEntity.Key) o;

            if (client != null ? !client.getId().equals(key.client != null ? key.client.getId() : null) : key.client != null) return false;
            if (name != null ? !name.equals(key.name != null ? key.name : null) : key.name != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = client != null ? client.getId().hashCode() : 0;
            result = 31 * result + (name != null ? name.hashCode() : 0);
            return result;
        }
    }


    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientAttributeEntity)) return false;

        ClientAttributeEntity key = (ClientAttributeEntity) o;

        if (client != null ? !client.getId().equals(key.client != null ? key.client.getId() : null) : key.client != null) return false;
        if (name != null ? !name.equals(key.name != null ? key.name : null) : key.name != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = client != null ? client.getId().hashCode() : 0;
        result = 31 * result + (name != null ? name.hashCode() : 0);
        return result;
    }
}
```

FILE: ClientEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Map;
import java.util.Set;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapKeyColumn;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PrePersist;
import jakarta.persistence.PreUpdate;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

import org.keycloak.common.util.Time;

import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name="CLIENT", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "CLIENT_ID"})})
@NamedQueries({
        @NamedQuery(name="getClientById", query="select client from ClientEntity client where client.id = :id and client.realmId = :realm"),
        @NamedQuery(name="getAlwaysDisplayInConsoleClients", query="select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId"),
        @NamedQuery(name="findClientIdByClientId", query="select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm"),
        @NamedQuery(name="findClientByClientId", query="select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
})
public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

    @Id
    @Column(name="ID", length = ID_MAX_LENGTH)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    private String id;
    @Nationalized
    @Column(name = "NAME")
    private String name;
    @Nationalized
    @Column(name = "DESCRIPTION")
    private String description;
    @Column(name = "CLIENT_ID")
    private String clientId;
    @Column(name="ENABLED")
    private boolean enabled;
    @Column(name = "ALWAYS_DISPLAY_IN_CONSOLE")
    private boolean alwaysDisplayInConsole;
    @Column(name="SECRET")
    private String secret;
    @Column(name="REGISTRATION_TOKEN")
    private String registrationToken;
    @Column(name="CLIENT_AUTHENTICATOR_TYPE")
    private String clientAuthenticatorType;
    @Column(name="NOT_BEFORE")
    private int notBefore;
    @Column(name="PUBLIC_CLIENT")
    private boolean publicClient;
    @Column(name="PROTOCOL")
    private String protocol;
    @Column(name="FRONTCHANNEL_LOGOUT")
    private boolean frontchannelLogout;
    @Column(name="FULL_SCOPE_ALLOWED")
    private boolean fullScopeAllowed;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    @ElementCollection
    @Column(name="VALUE")
    @CollectionTable(name = "WEB_ORIGINS", joinColumns={ @JoinColumn(name="CLIENT_ID") })
    protected Set<String> webOrigins;

    @ElementCollection
    @Column(name="VALUE")
    @CollectionTable(name = "REDIRECT_URIS", joinColumns={ @JoinColumn(name="CLIENT_ID") })
    protected Set<String> redirectUris;

    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    protected Collection<ClientAttributeEntity> attributes = new LinkedList<>();


    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name="SURROGATE_AUTH_REQUIRED")
    private boolean surrogateAuthRequired;

    @Column(name="ROOT_URL")
    private String rootUrl;

    @Column(name="BASE_URL")
    private String baseUrl;

    @Column(name="MANAGEMENT_URL")
    private String managementUrl;

    @Column(name="BEARER_ONLY")
    private boolean bearerOnly;

    @Column(name="CONSENT_REQUIRED")
    private boolean consentRequired;

    @Column(name="STANDARD_FLOW_ENABLED")
    private boolean standardFlowEnabled;

    @Column(name="IMPLICIT_FLOW_ENABLED")
    private boolean implicitFlowEnabled;

    @Column(name="DIRECT_ACCESS_GRANTS_ENABLED")
    private boolean directAccessGrantsEnabled;

    @Column(name="SERVICE_ACCOUNTS_ENABLED")
    private boolean serviceAccountsEnabled;

    @Column(name="NODE_REREG_TIMEOUT")
    private int nodeReRegistrationTimeout;

    @ElementCollection
    @Column(name="ROLE_ID")
    @CollectionTable(name="SCOPE_MAPPING", joinColumns = { @JoinColumn(name="CLIENT_ID")})
    private Set<String> scopeMappingIds;


    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    @PrePersist
    public void updateTimestampsOnCreate() {
        long now = Time.currentTimeMillis();
        if (createdTimestamp == null) {
            createdTimestamp = now;
        }
        if (lastModifiedTimestamp == null) {
            lastModifiedTimestamp = createdTimestamp;
        }
    }

    @PreUpdate
    public void updateLastModifiedTimestamp() {
        lastModifiedTimestamp = Time.currentTimeMillis();
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public boolean isAlwaysDisplayInConsole() {
        return alwaysDisplayInConsole;
    }

    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) {
        this.alwaysDisplayInConsole = alwaysDisplayInConsole;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public Set<String> getWebOrigins() {
        if (webOrigins == null) {
            webOrigins = new HashSet<>();
        }
        return webOrigins;
    }

    public void setWebOrigins(Set<String> webOrigins) {
        this.webOrigins = webOrigins;
    }

    public Set<String> getRedirectUris() {
        if (redirectUris == null) {
            redirectUris = new HashSet<>();
        }
        return redirectUris;
    }

    public void setRedirectUris(Set<String> redirectUris) {
        this.redirectUris = redirectUris;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String clientAuthenticatorType) {
        this.clientAuthenticatorType = clientAuthenticatorType;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String secret) {
        this.secret = secret;
    }

    public String getRegistrationToken() {
        return registrationToken;
    }

    public void setRegistrationToken(String registrationToken) {
        this.registrationToken = registrationToken;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int notBefore) {
        this.notBefore = notBefore;
    }

    public boolean isPublicClient() {
        return publicClient;
    }

    public void setPublicClient(boolean publicClient) {
        this.publicClient = publicClient;
    }

    public boolean isFullScopeAllowed() {
        return fullScopeAllowed;
    }

    public void setFullScopeAllowed(boolean fullScopeAllowed) {
        this.fullScopeAllowed = fullScopeAllowed;
    }

    public Collection<ClientAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<ClientAttributeEntity> attributes) {
        this.attributes = attributes;
    }


    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public boolean isFrontchannelLogout() {
        return frontchannelLogout;
    }

    public void setFrontchannelLogout(boolean frontchannelLogout) {
        this.frontchannelLogout = frontchannelLogout;
    }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
    }

    public boolean isSurrogateAuthRequired() {
        return surrogateAuthRequired;
    }

    public void setSurrogateAuthRequired(boolean surrogateAuthRequired) {
        this.surrogateAuthRequired = surrogateAuthRequired;
    }

    public String getRootUrl() {
        return rootUrl;
    }

    public void setRootUrl(String rootUrl) {
        this.rootUrl = rootUrl;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String baseUrl) {
        this.baseUrl = baseUrl;
    }

    public String getManagementUrl() {
        return managementUrl;
    }

    public void setManagementUrl(String managementUrl) {
        this.managementUrl = managementUrl;
    }

    public boolean isBearerOnly() {
        return bearerOnly;
    }

    public void setBearerOnly(boolean bearerOnly) {
        this.bearerOnly = bearerOnly;
    }

    public boolean isConsentRequired() {
        return consentRequired;
    }

    public void setConsentRequired(boolean consentRequired) {
        this.consentRequired = consentRequired;
    }

    public boolean isStandardFlowEnabled() {
        return standardFlowEnabled;
    }

    public void setStandardFlowEnabled(boolean standardFlowEnabled) {
        this.standardFlowEnabled = standardFlowEnabled;
    }

    public boolean isImplicitFlowEnabled() {
        return implicitFlowEnabled;
    }

    public void setImplicitFlowEnabled(boolean implicitFlowEnabled) {
        this.implicitFlowEnabled = implicitFlowEnabled;
    }

    public boolean isDirectAccessGrantsEnabled() {
        return directAccessGrantsEnabled;
    }

    public void setDirectAccessGrantsEnabled(boolean directAccessGrantsEnabled) {
        this.directAccessGrantsEnabled = directAccessGrantsEnabled;
    }

    public boolean isServiceAccountsEnabled() {
        return serviceAccountsEnabled;
    }

    public void setServiceAccountsEnabled(boolean serviceAccountsEnabled) {
        this.serviceAccountsEnabled = serviceAccountsEnabled;
    }

    public int getNodeReRegistrationTimeout() {
        return nodeReRegistrationTimeout;
    }

    public void setNodeReRegistrationTimeout(int nodeReRegistrationTimeout) {
        this.nodeReRegistrationTimeout = nodeReRegistrationTimeout;
    }


    public Set<String> getScopeMappingIds() {
        if (scopeMappingIds == null) {
            scopeMappingIds = new HashSet<>();
        }
        return scopeMappingIds;
    }

    public void setScopeMapping(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ClientEntity)) return false;

        ClientEntity that = (ClientEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: ClientScopeAttributeEntity.java
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Table(name="CLIENT_SCOPE_ATTRIBUTES")
@Entity
@IdClass(ClientScopeAttributeEntity.Key.class)
public class ClientScopeAttributeEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @Column(name="NAME")
    protected String name;

    @Column(name = "VALUE", length = 2048)
    protected String value;

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }


    public static class Key implements Serializable {

        protected ClientScopeEntity clientScope;

        protected String name;

        public Key() {
        }

        public Key(ClientScopeEntity clientScope, String name) {
            this.clientScope = clientScope;
            this.name = name;
        }

        public ClientScopeEntity getClientScope() {
            return clientScope;
        }

        public String getName() {
            return name;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            ClientScopeAttributeEntity.Key key = (ClientScopeAttributeEntity.Key) o;

            if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
            if (name != null ? !name.equals(key.name != null ? key.name : null) : key.name != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = clientScope != null ? clientScope.getId().hashCode() : 0;
            result = 31 * result + (name != null ? name.hashCode() : 0);
            return result;
        }
    }


    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientScopeAttributeEntity)) return false;

        ClientScopeAttributeEntity key = (ClientScopeAttributeEntity) o;

        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        if (name != null ? !name.equals(key.name != null ? key.name : null) : key.name != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        result = 31 * result + (name != null ? name.hashCode() : 0);
        return result;
    }
}
```

FILE: ClientScopeClientMappingEntity.java
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * Binding between client and clientScope
 *
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@NamedQueries({
        @NamedQuery(name="clientScopeClientMappingIdsByClient", query="select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope")
})
@Entity
@Table(name="CLIENT_SCOPE_CLIENT")
@IdClass(ClientScopeClientMappingEntity.Key.class)
public class ClientScopeClientMappingEntity {

    @Id
    @Column(name = "SCOPE_ID")
    protected String clientScopeId;

    @Id
    @Column(name="CLIENT_ID")
    protected String clientId;

    @Column(name="DEFAULT_SCOPE")
    protected boolean defaultScope;

    public String getClientScopeId() {
        return clientScopeId;
    }

    public void setClientScopeId(String clientScopeId) {
        this.clientScopeId = clientScopeId;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public boolean isDefaultScope() {
        return defaultScope;
    }

    public void setDefaultScope(boolean defaultScope) {
        this.defaultScope = defaultScope;
    }

    public static class Key implements Serializable {

        protected String clientScopeId;

        protected String clientId;

        public Key() {
        }

        public Key(String clientScopeId, String clientId) {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        public String getClientScopeId() {
            return clientScopeId;
        }

        public String getClientId() {
            return clientId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            ClientScopeClientMappingEntity.Key key = (ClientScopeClientMappingEntity.Key) o;

            if (clientScopeId != null ? !clientScopeId.equals(key.getClientScopeId() != null ? key.getClientScopeId() : null) : key.getClientScopeId() != null) return false;
            if (clientId != null ? !clientId.equals(key.getClientId() != null ? key.getClientId() : null) : key.getClientId() != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
            result = 31 * result + (clientId != null ? clientId.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientScopeClientMappingEntity)) return false;

        ClientScopeClientMappingEntity key = (ClientScopeClientMappingEntity) o;

        if (clientScopeId != null ? !clientScopeId.equals(key.getClientScopeId() != null ? key.getClientScopeId() : null) : key.getClientScopeId() != null) return false;
        if (clientId != null ? !clientId.equals(key.getClientId() != null ? key.getClientId() : null) : key.getClientId() != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
        result = 31 * result + (clientId != null ? clientId.hashCode() : 0);
        return result;
    }
}
```

FILE: ClientScopeEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name="CLIENT_SCOPE", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "NAME"})})
@NamedQueries({
        @NamedQuery(name="getClientScopeIds", query="select scope.id from ClientScopeEntity scope where scope.realmId = :realm"),
        @NamedQuery(name = "getClientScopesByProtocol",
                    query = "select S from ClientScopeEntity S " +
                            "where S.realmId = :realm and S.protocol = :protocol")
})
public class ClientScopeEntity {

    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    private String id;
    @Column(name = "NAME")
    private String name;
    @Nationalized
    @Column(name = "DESCRIPTION")
    private String description;
    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name="PROTOCOL")
    private String protocol;

    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    protected Collection<ClientScopeAttributeEntity> attributes = new LinkedList<>();

    @ElementCollection
    @Column(name="ROLE_ID")
    @CollectionTable(name="CLIENT_SCOPE_ROLE_MAPPING", joinColumns = { @JoinColumn(name="SCOPE_ID")})
    private Set<String> scopeMappingIds = new HashSet<>();

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Set<String> getScopeMappingIds() {
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ClientScopeEntity)) return false;

        ClientScopeEntity that = (ClientScopeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: ClientScopeRoleMappingEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name="CLIENT_SCOPE_ROLE_MAPPING")
@Entity
@IdClass(ClientScopeRoleMappingEntity.Key.class)
public class ClientScopeRoleMappingEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="ROLE_ID")
    protected RoleEntity role;

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
        this.role = role;
    }

    public static class Key implements Serializable {

        protected ClientScopeEntity clientScope;

        protected RoleEntity role;

        public Key() {
        }

        public Key(ClientScopeEntity clientScope, RoleEntity role) {
            this.clientScope = clientScope;
            this.role = role;
        }

        public ClientScopeEntity getClientScope() {
            return clientScope;
        }

        public RoleEntity getRole() {
            return role;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
            if (role != null ? !role.getId().equals(key.role != null ? key.role.getId() : null) : key.role != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = clientScope != null ? clientScope.getId().hashCode() : 0;
            result = 31 * result + (role != null ? role.getId().hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientScopeRoleMappingEntity)) return false;

        ClientScopeRoleMappingEntity key = (ClientScopeRoleMappingEntity) o;

        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        if (role != null ? !role.getId().equals(key.role != null ? key.role.getId() : null) : key.role != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        result = 31 * result + (role != null ? role.getId().hashCode() : 0);
        return result;
    }


}
```

FILE: CompositeRoleEntity.java
```java
/*
 * Copyright 2026 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * Manage compmosite role relations.
 * This used to be a @ManyToMany relation in RoleEntity, and before that there was a native query which lead to stale entities.
 * After those attempts, this is now a separate table that avoids iterating over a lot of parents their entries by applying a simple JPA deletion.
 */
@Entity
@Table(name="COMPOSITE_ROLE")
@IdClass(CompositeRoleEntity.Key.class)
public class CompositeRoleEntity {
    @Id
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="COMPOSITE")
    private RoleEntity parentRole;

    @Id
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="CHILD_ROLE")
    private RoleEntity childRole;

    public CompositeRoleEntity() {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        // Fields must not be null otherwise the automatic dependency detection of Hibernate will not work
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public RoleEntity getParentRole() {
        return parentRole;
    }

    public void setParentRole(RoleEntity parentRole) {
        this.parentRole = parentRole;
    }

    public RoleEntity getChildRole() {
        return childRole;
    }

    public void setChildRole(RoleEntity childRole) {
        this.childRole = childRole;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof CompositeRoleEntity that)) return false;

        return parentRole.equals(that.parentRole) && childRole.equals(that.childRole);
    }

    @Override
    public int hashCode() {
        return Objects.hash(childRole, parentRole);
    }

    public static class Key implements Serializable {
        private RoleEntity childRole;
        private RoleEntity parentRole;

        public Key() {
        }

        public Key(RoleEntity parentRole, RoleEntity childRole) {
            this.childRole = childRole;
            this.parentRole = parentRole;
        }

        public RoleEntity getChildRole() {
            return childRole;
        }

        public void setChildRole(RoleEntity childRole) {
            this.childRole = childRole;
        }

        public RoleEntity getParentRole() {
            return parentRole;
        }

        public void setParentRole(RoleEntity parentRole) {
            this.parentRole = parentRole;
        }

        @Override
        public boolean equals(Object o) {
            if (!(o instanceof Key key)) return false;
            return Objects.equals(childRole, key.childRole) && Objects.equals(parentRole, key.parentRole);
        }

        @Override
        public int hashCode() {
            return Objects.hash(childRole, parentRole);
        }
    }
}
```

FILE: CredentialEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.Version;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name = "credentialByUser", query = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority")
})
@Table(name="CREDENTIAL")
@Entity
public class CredentialEntity {
    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    protected String id;

    @Column(name="TYPE")
    protected String type;

    @Column(name="USER_LABEL")
    protected String userLabel;

    @Column(name="CREATED_DATE")
    protected Long createdDate;
    
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Column(name="SECRET_DATA")
    protected String secretData;

    @Column(name="CREDENTIAL_DATA")
    protected String credentialData;

    @Column(name="PRIORITY")
    protected int priority;

    @Deprecated // Needed just for backwards compatibility when migrating old credentials
    @Column(name="SALT")
    protected byte[] salt;

    @Version
    @Column(name="VERSION")
    private int version;

    public String getId() {
        return id;
    }
    public void setId(String id) {
        this.id = id;
    }

    public String getType() {
        return type;
    }
    public void setType(String type) {
        this.type = type;
    }

    public String getUserLabel() {
        return userLabel;
    }
    public void setUserLabel(String userLabel) {
        this.userLabel = userLabel;
    }

    public UserEntity getUser() {
        return user;
    }
    public void setUser(UserEntity user) {
        this.user = user;
    }

    @Deprecated
    public byte[] getSalt() {
        return salt;
    }

    @Deprecated
    public void setSalt(byte[] salt) {
        this.salt = salt;
    }

    public Long getCreatedDate() {
        return createdDate;
    }
    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
    }

    public String getSecretData() {
        return secretData;
    }
    public void setSecretData(String secretData) {
        this.secretData = secretData;
    }

    public String getCredentialData() {
        return credentialData;
    }
    public void setCredentialData(String credentialData) {
        this.credentialData = credentialData;
    }

    public int getPriority() {
        return priority;
    }

    public void setPriority(int priority) {
        this.priority = priority;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof CredentialEntity)) return false;

        CredentialEntity that = (CredentialEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: FederatedIdentityEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name = "findFederatedIdentityByUser", query = "select link from FederatedIdentityEntity link where link.USER_ID = :userId"),
        @NamedQuery(name = "findFederatedIdentityByUserAndProvider", query = "select link from FederatedIdentityEntity link where link.USER_ID = :userId and link.identityProvider = :identityProvider"),
        @NamedQuery(name = "findUserByFederatedIdentityAndRealm", query = "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)")
})
@Table(name="FEDERATED_IDENTITY")
@Entity
@IdClass(FederatedIdentityEntity.Key.class)
public class FederatedIdentityEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    private UserEntity user;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Id
    @Column(name = "IDENTITY_PROVIDER")
    protected String identityProvider;
    @Column(name = "FEDERATED_USER_ID")
    protected String userId;
    @Column(name = "FEDERATED_USERNAME")
    protected String userName;

    @Column(name = "TOKEN")
    protected String token;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    public String getIdentityProvider() {
        return identityProvider;
    }

    public void setIdentityProvider(String identityProvider) {
        this.identityProvider = identityProvider;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public void setToken(String token) {
        this.token = token;
    }

    public String getToken() {
        return token;
    }

    public static class Key implements Serializable {

        protected UserEntity user;

        protected String identityProvider;

        public Key() {
        }

        public Key(UserEntity user, String identityProvider) {
            this.user = user;
            this.identityProvider = identityProvider;
        }

        public UserEntity getUser() {
            return user;
        }

        public String getIdentityProvider() {
            return identityProvider;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (identityProvider != null ? !identityProvider.equals(key.identityProvider) : key.identityProvider != null)
                return false;
            if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user != null ? user.getId().hashCode() : 0;
            result = 31 * result + (identityProvider != null ? identityProvider.hashCode() : 0);
            return result;
        }

        @Override
        public String toString() {
            return "FederatedIdentityEntity.Key [user=" + (user != null ? user.getId() : null) + ", identityProvider=" + identityProvider + "]";
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof FederatedIdentityEntity)) return false;

        FederatedIdentityEntity key = (FederatedIdentityEntity) o;

        if (identityProvider != null ? !identityProvider.equals(key.identityProvider) : key.identityProvider != null)
            return false;
        if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        result = 31 * result + (identityProvider != null ? identityProvider.hashCode() : 0);
        return result;
    }


}
```

FILE: GroupAttributeEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name="getGroupAttributesByNameAndValue", query="select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value")
})
@Table(name="GROUP_ATTRIBUTE")
@Entity
public class GroupAttributeEntity {

    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    protected String id;

    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Column(name = "NAME")
    protected String name;
    @Nationalized
    @Column(name = "VALUE")
    protected String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
        this.group = group;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupAttributeEntity)) return false;

        GroupAttributeEntity that = (GroupAttributeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }

}
```

FILE: GroupEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name="getGroupIdsByParent", query="select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC"),
        @NamedQuery(name="getChildGroupIdsByParentIds", query="select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds")
})
@Entity
@Table(name="KEYCLOAK_GROUP",
        uniqueConstraints = { @UniqueConstraint(columnNames = {"REALM_ID", "PARENT_GROUP", "NAME"})}
)
public class GroupEntity {

    /**
     * ID set in the PARENT column to mark the group as top level.
     */
    public static String TOP_PARENT_ID = " ";

    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    protected String id;

    @Nationalized
    @Column(name = "NAME")
    protected String name;

    @Nationalized
    @Column(name = "DESCRIPTION")
    protected String description;

    @Column(name = "PARENT_GROUP")
    private String parentId;

    @Column(name = "REALM_ID")
    private String realm;

    @Column(name = "TYPE")
    private int type;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    /**
     * In case of {@link org.keycloak.models.GroupModel.Type#ORGANIZATION},
     * this points to the Organization that owns this group
     */
    @Column(name = "ORG_ID")
    private String organizationId;

    @OneToMany(
            cascade = CascadeType.REMOVE,
            orphanRemoval = true, mappedBy="group")
    protected Collection<GroupAttributeEntity> attributes = new LinkedList<>();

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Collection<GroupAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<GroupAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getRealm() {
        return realm;
    }

    public void setRealm(String realm) {
        this.realm = realm;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String parentId) {
        this.parentId = parentId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String organizationId) {
        this.organizationId = organizationId;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupEntity)) return false;

        GroupEntity that = (GroupEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: GroupRoleMappingEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name = "groupHasRole", query = "select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId and m.roleId = :roleId"),
        @NamedQuery(name = "groupRoleMappings", query = "select m from GroupRoleMappingEntity m where m.GROUP_ID = :groupId"),
        @NamedQuery(name = "groupRoleMappingIds", query = "select m.roleId from GroupRoleMappingEntity m where m.GROUP_ID = :groupId")
})
@Table(name="GROUP_ROLE_MAPPING")
@Entity
@IdClass(GroupRoleMappingEntity.Key.class)
public class GroupRoleMappingEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="GROUP_ID")
    protected GroupEntity group;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
        this.group = group;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }

    public static class Key implements Serializable {

        protected GroupEntity group;

        protected String roleId;

        public Key() {
        }

        public Key(GroupEntity group, String roleId) {
            this.group = group;
            this.roleId = roleId;
        }

        public GroupEntity getGroup() {
            return group;
        }

        public String getRoleId() {
            return roleId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (!roleId.equals(key.roleId)) return false;
            if (!group.equals(key.group)) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = group.hashCode();
            result = 31 * result + roleId.hashCode();
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupRoleMappingEntity)) return false;

        GroupRoleMappingEntity key = (GroupRoleMappingEntity) o;

        if (!roleId.equals(key.roleId)) return false;
        if (!group.equals(key.group)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = group.hashCode();
        result = 31 * result + roleId.hashCode();
        return result;
    }

}
```

FILE: ProtocolMapperEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.util.Map;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.MapKeyColumn;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name="PROTOCOL_MAPPER")
public class ProtocolMapperEntity {

    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    protected String id;

    @Column(name="NAME")
    protected String name;

    @Column(name = "PROTOCOL")
    protected String protocol;
    @Column(name = "PROTOCOL_MAPPER_NAME")
    protected String protocolMapper;


    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    private ClientEntity client;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_SCOPE_ID")
    private ClientScopeEntity clientScope;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public String getProtocolMapper() {
        return protocolMapper;
    }

    public void setProtocolMapper(String protocolMapper) {
        this.protocolMapper = protocolMapper;
    }


    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity client) {
        this.client = client;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
    }


    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ProtocolMapperEntity)) return false;

        ProtocolMapperEntity that = (ProtocolMapperEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleAttributeEntity.java
```java
/*
 * Copyright 2018 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:leon.graser@bosch-si.com">Leon Graser</a>
 */
@Table(name = "ROLE_ATTRIBUTE")
@Entity
public class RoleAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    @Access(AccessType.PROPERTY)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

    @Column(name = "NAME")
    protected String name;

    @Nationalized
    @Column(name = "VALUE")
    protected String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
        this.role = role;
    }

    @Override
    public boolean equals(Object o) {
        boolean result = false;

        if (o instanceof RoleAttributeEntity) {
            RoleAttributeEntity otherRole = (RoleAttributeEntity) o;
            result = id.equals(otherRole.id);
        }

        return result;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

package org.keycloak.models.jpa.entities;

import java.util.LinkedList;
import java.util.List;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

import org.hibernate.annotations.BatchSize;
import org.hibernate.annotations.Fetch;
import org.hibernate.annotations.FetchMode;
import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
//@DynamicInsert
//@DynamicUpdate
@Table(name="KEYCLOAK_ROLE", uniqueConstraints = {
        @UniqueConstraint(columnNames = { "NAME", "CLIENT_REALM_CONSTRAINT" })
})
@NamedQueries({
        @NamedQuery(name="getClientRoles", query="select role from RoleEntity role where role.clientId = :client order by role.name"),
        @NamedQuery(name="getClientRoleIds", query="select role.id from RoleEntity role where role.clientId = :client"),
        @NamedQuery(name="getClientRoleByName", query="select role from RoleEntity role where role.name = :name and role.clientId = :client"),
        @NamedQuery(name="getClientRoleIdByName", query="select role.id from RoleEntity role where role.name = :name and role.clientId = :client"),
        @NamedQuery(name="searchForClientRoles", query="select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name"),
        @NamedQuery(name="getRealmRoles", query="select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name"),
        @NamedQuery(name="getRealmRoleIds", query="select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm"),
        @NamedQuery(name="getRealmRoleByName", query="select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm"),
        @NamedQuery(name="getRealmRoleIdByName", query="select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm"),
        @NamedQuery(name="searchForRealmRoles", query="select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name"),
        @NamedQuery(name="getRoleIdsFromIdList", query="select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC"),
        @NamedQuery(name="getRoleIdsByNameContainingFromIdList", query="select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC"),
        @NamedQuery(name="getChildRoles", query="select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId"),
        @NamedQuery(name="getChildRolesFromParentIds", query="select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds")
})

public class RoleEntity {
    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    private String id;

    @Nationalized
    @Column(name = "NAME")
    private String name;
    @Nationalized
    @Column(name = "DESCRIPTION")
    private String description;

    // hax! couldn't get constraint to work properly
    @Column(name = "REALM_ID")
    private String realmId;

    @Column(name="CLIENT_ROLE")
    private boolean clientRole;

    @Column(name="CLIENT")
    private String clientId;

    // Hack to ensure that either name+client or name+realm are unique. Needed due to MS-SQL as it don't allow multiple NULL values in the column, which is part of constraint
    @Column(name="CLIENT_REALM_CONSTRAINT", length = 36)
    private String clientRealmConstraint;

    // Explicitly not using OrphanRemoval as we're handling the removal manually through HQL but at the same time we still
    // want to remove elements from the entity's collection in a manual way. Without this, Hibernate would do a duplicit
    // delete query.
    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy="role")
    @Fetch(FetchMode.SELECT)
    @BatchSize(size = 20)
    protected List<RoleAttributeEntity> attributes = new LinkedList<>();

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    public List<RoleAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public boolean isClientRole() {
        return clientRole;
    }

    public void setClientRole(boolean clientRole) {
        this.clientRole = clientRole;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
        this.clientRealmConstraint = clientId;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String clientRealmConstraint) {
        this.clientRealmConstraint = clientRealmConstraint;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof RoleEntity)) return false;

        RoleEntity that = (RoleEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserAttributeEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

import org.keycloak.storage.jpa.JpaHashUtils;

import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Table(name="USER_ATTRIBUTE")
@Entity
public class UserAttributeEntity {

    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    protected String id;

    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "NAME")
    protected String name;
    @Nationalized
    @Column(name = "VALUE")
    protected String value;

    @Column(name = "LONG_VALUE_HASH")
    private byte[] longValueHash;
    @Column(name = "LONG_VALUE_HASH_LOWER_CASE")
    private byte[] longValueHashLowerCase;
    @Nationalized
    @Column(name = "LONG_VALUE")
    private String longValue;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        if (value != null && longValue != null) {
            throw new IllegalStateException(String.format("User with id %s should not have set both `value` and `longValue` for attribute %s.", user.getId(), name));
        }
        return value != null ? value : longValue;
    }

    public void setValue(String value) {
        if (value == null) {
            this.value = null;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        } else if (value.length() > 255) {
            this.value = null;
            this.longValue = value;
            this.longValueHash = JpaHashUtils.hashForAttributeValue(value);
            this.longValueHashLowerCase = JpaHashUtils.hashForAttributeValueLowerCase(value);
        } else {
            this.value = value;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        }
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserAttributeEntity)) return false;

        UserAttributeEntity that = (UserAttributeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }


}
```

FILE: UserConsentClientScopeEntity.java
```java
/*
 * Copyright 2017 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Optional;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Entity
@Table(name="USER_CONSENT_CLIENT_SCOPE")
@IdClass(UserConsentClientScopeEntity.Key.class)
public class UserConsentClientScopeEntity {

    public static String NOT_AVAILABLE_PARAM = "#N A#";

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "USER_CONSENT_ID")
    protected UserConsentEntity userConsent;

    @Id
    @Column(name="SCOPE_ID")
    protected String scopeId;

    @Id
    @Column(name="PARAMETER")
    protected String parameter;

    public UserConsentEntity getUserConsent() {
        return userConsent;
    }

    public void setUserConsent(UserConsentEntity userConsent) {
        this.userConsent = userConsent;
    }

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String scopeId) {
        this.scopeId = scopeId;
    }

    public Optional<String> getParameter() {
        return Optional.ofNullable(NOT_AVAILABLE_PARAM.equals(parameter)
                ? null
                : parameter);
    }

    public void setParameter(String parameter) {
        this.parameter = parameter == null
                ? NOT_AVAILABLE_PARAM
                : parameter;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserConsentClientScopeEntity)) return false;

        UserConsentClientScopeEntity that = (UserConsentClientScopeEntity)o;
        UserConsentClientScopeEntity.Key myKey = new UserConsentClientScopeEntity.Key(this.userConsent, this.scopeId, this.parameter);
        UserConsentClientScopeEntity.Key hisKey = new UserConsentClientScopeEntity.Key(that.userConsent, that.scopeId, that.parameter);
        return myKey.equals(hisKey);
    }

    @Override
    public int hashCode() {
        UserConsentClientScopeEntity.Key myKey = new UserConsentClientScopeEntity.Key(this.userConsent, this.scopeId, this.parameter);
        return myKey.hashCode();
    }

    public static class Key implements Serializable {

        protected UserConsentEntity userConsent;

        protected String scopeId;

        protected String parameter;

        public Key() {
        }

        public Key(UserConsentEntity userConsent, String scopeId, String parameter) {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        public UserConsentEntity getUserConsent() {
            return userConsent;
        }

        public String getScopeId() {
            return scopeId;
        }

        public String getParameter() {
            return parameter;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            UserConsentClientScopeEntity.Key key = (UserConsentClientScopeEntity.Key) o;

            if (userConsent != null ? !userConsent.getId().equals(key.userConsent != null ? key.userConsent.getId() : null) : key.userConsent != null) return false;
            if (scopeId != null ? !scopeId.equals(key.scopeId) : key.scopeId != null) return false;
            if (parameter != null ? !parameter.equals(key.parameter) : key.parameter != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = userConsent != null ? userConsent.getId().hashCode() : 0;
            result = 31 * result + (scopeId != null ? scopeId.hashCode() : 0);
            result = 31 * result + (parameter != null ? parameter.hashCode() : 0);
            return result;
        }
    }
}
```

FILE: UserConsentEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

/**
 * @author <a href="mailto:mposolda@redhat.com">Marek Posolda</a>
 */
@Entity
@Table(name="USER_CONSENT", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"USER_ID", "CLIENT_ID"})
})
@NamedQueries({
        @NamedQuery(name = "userConsentByUserAndClient", query = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId"),
        @NamedQuery(name = "userConsentByUserAndExternalClient", query = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId"),
        @NamedQuery(name = "userConsentsByUser", query = "select consent from UserConsentEntity consent where consent.user.id = :userId")
})
public class UserConsentEntity {

    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    protected String id;

    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Column(name="CLIENT_ID")
    protected String clientId;

    @Column(name="CLIENT_STORAGE_PROVIDER")
    protected String clientStorageProvider;

    @Column(name="EXTERNAL_CLIENT_ID")
    protected String externalClientId;

    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "userConsent")
    Collection<UserConsentClientScopeEntity> grantedClientScopes = new LinkedList<>();

    @Column(name = "CREATED_DATE")
    private Long createdDate;

    @Column(name = "LAST_UPDATED_DATE")
    private Long lastUpdatedDate;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        if (grantedClientScopes == null) {
            grantedClientScopes = new LinkedList<>();
        }
        return grantedClientScopes;
    }

    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) {
        this.grantedClientScopes = grantedClientScopes;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
    }

    public Long getLastUpdatedDate() {
        return lastUpdatedDate;
    }

    public void setLastUpdatedDate(Long lastUpdatedDate) {
        this.lastUpdatedDate = lastUpdatedDate;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public String getClientStorageProvider() {
        return clientStorageProvider;
    }

    public void setClientStorageProvider(String clientStorageProvider) {
        this.clientStorageProvider = clientStorageProvider;
    }

    public String getExternalClientId() {
        return externalClientId;
    }

    public void setExternalClientId(String externalClientId) {
        this.externalClientId = externalClientId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserConsentEntity)) return false;

        UserConsentEntity that = (UserConsentEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

import org.keycloak.models.utils.KeycloakModelUtils;

import org.hibernate.annotations.BatchSize;
import org.hibernate.annotations.Fetch;
import org.hibernate.annotations.FetchMode;
import org.hibernate.annotations.Nationalized;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name="getRealmUserByUsername", query="select u from UserEntity u where u.username = :username and u.realmId = :realmId"),
        @NamedQuery(name="getRealmUserByEmail", query="select u from UserEntity u where u.email = :email and u.realmId = :realmId"),
        @NamedQuery(name="getRealmUserByLastName", query="select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId"),
        @NamedQuery(name="getRealmUserByFirstLastName", query="select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId"),
        @NamedQuery(name="getRealmUserByServiceAccount", query="select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId"),
        @NamedQuery(name="getRealmUsersByAttributeNameAndValue", query="select u from UserEntity u join u.attributes attr " +
                "where u.realmId = :realmId and attr.name = :name and attr.value = :value"),
        @NamedQuery(name="getRealmUsersByAttributeNameAndLongValue", query="select u from UserEntity u join u.attributes attr " +
                "where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash")
})
@Entity
@Table(name="USER_ENTITY", uniqueConstraints = {
        @UniqueConstraint(columnNames = { "REALM_ID", "USERNAME" }),
        @UniqueConstraint(columnNames = { "REALM_ID", "EMAIL_CONSTRAINT" })
})
public class UserEntity {
    @Id
    @Column(name="ID", length = 36)
    @Access(AccessType.PROPERTY) // we do this because relationships often fetch id, but not entity.  This avoids an extra SQL
    protected String id;

    @Nationalized
    @Column(name = "USERNAME")
    protected String username;
    @Nationalized
    @Column(name = "FIRST_NAME")
    protected String firstName;
    @Column(name = "CREATED_TIMESTAMP")
    protected Long createdTimestamp;
    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    protected Long lastModifiedTimestamp;
    @Nationalized
    @Column(name = "LAST_NAME")
    protected String lastName;
    @Column(name = "EMAIL")
    protected String email;
    @Column(name = "ENABLED")
    protected boolean enabled;
    @Column(name = "EMAIL_VERIFIED")
    protected boolean emailVerified;

    // This is necessary to be able to dynamically switch unique email constraints on and off in the realm settings
    @Column(name = "EMAIL_CONSTRAINT")
    protected String emailConstraint = KeycloakModelUtils.generateId();

    @Column(name = "REALM_ID")
    protected String realmId;

    // Explicitly not using OrphanRemoval as we're handling the removal manually through HQL but at the same time we still
    // want to remove elements from the entity's collection in a manual way. Without this, Hibernate would do a duplicit
    // delete query.
    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy="user")
    @Fetch(FetchMode.SELECT)
    @BatchSize(size = 20)
    protected Collection<UserAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy="user")
    @Fetch(FetchMode.SELECT)
    @BatchSize(size = 20)
    protected Collection<UserRequiredActionEntity> requiredActions = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy="user")
    @Fetch(FetchMode.SELECT)
    @BatchSize(size = 20)
    protected Collection<CredentialEntity> credentials = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy="user")
    @Fetch(FetchMode.SELECT)
    @BatchSize(size = 20)
    protected Collection<FederatedIdentityEntity> federatedIdentities = new LinkedList<>();

    @Column(name="FEDERATION_LINK")
    protected String federationLink;

    @Column(name="SERVICE_ACCOUNT_CLIENT_LINK")
    protected String serviceAccountClientLink;

    @Column(name="NOT_BEFORE")
    protected int notBefore;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long timestamp) {
        createdTimestamp = timestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long timestamp) {
        lastModifiedTimestamp = timestamp;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email, boolean allowDuplicate) {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? KeycloakModelUtils.generateId() : email;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String emailConstraint) {
        this.emailConstraint = emailConstraint;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean emailVerified) {
        this.emailVerified = emailVerified;
    }

    public Collection<UserAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<UserAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        if (requiredActions == null) {
            requiredActions = new LinkedList<>();
        }
        return requiredActions;
    }

    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) {
        this.requiredActions = requiredActions;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public Collection<CredentialEntity> getCredentials() {
        if (credentials == null) {
            credentials = new LinkedList<>();
        }
        return credentials;
    }

    public void setCredentials(Collection<CredentialEntity> credentials) {
        this.credentials = credentials;
    }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        if (federatedIdentities == null) {
            federatedIdentities = new LinkedList<>();
        }
        return federatedIdentities;
    }

    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) {
        this.federatedIdentities = federatedIdentities;
    }

    public String getFederationLink() {
        return federationLink;
    }

    public void setFederationLink(String federationLink) {
        this.federationLink = federationLink;
    }

    public String getServiceAccountClientLink() {
        return serviceAccountClientLink;
    }

    public void setServiceAccountClientLink(String serviceAccountClientLink) {
        this.serviceAccountClientLink = serviceAccountClientLink;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int notBefore) {
        this.notBefore = notBefore;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserEntity)) return false;

        UserEntity that = (UserEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserGroupMembershipEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

import org.keycloak.representations.idm.MembershipType;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name = "userMemberOf", query = "select m from UserGroupMembershipEntity m where m.USER_ID = :userId and m.groupId = :groupId"),
        @NamedQuery(name = "userGroupMembership", query = "select m from UserGroupMembershipEntity m where m.USER_ID = :userId"),
        @NamedQuery(name = "userCountInGroups", query = "select count(m.USER_ID) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds")
})
@Table(name="USER_GROUP_MEMBERSHIP")
@Entity
@IdClass(UserGroupMembershipEntity.Key.class)
public class UserGroupMembershipEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "GROUP_ID")
    protected String groupId;

    @Column(name = "MEMBERSHIP_TYPE")
    private String membershipType;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String groupId) {
        this.groupId = groupId;
    }

    public MembershipType getMembershipType() {
        return MembershipType.valueOf(membershipType);
    }

    public void setMembershipType(MembershipType membershipType) {
        this.membershipType = membershipType.toString();
    }

    public static class Key implements Serializable {

        protected UserEntity user;

        protected String groupId;

        public Key() {
        }

        public Key(UserEntity user, String groupId) {
            this.user = user;
            this.groupId = groupId;
        }

        public UserEntity getUser() {
            return user;
        }

        public String getGroupId() {
            return groupId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (!groupId.equals(key.groupId)) return false;
            if (!user.equals(key.user)) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user.hashCode();
            result = 31 * result + groupId.hashCode();
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserGroupMembershipEntity)) return false;

        UserGroupMembershipEntity key = (UserGroupMembershipEntity) o;

        if (!groupId.equals(key.groupId)) return false;
        if (!user.equals(key.user)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        result = 31 * result + groupId.hashCode();
        return result;
    }

}
```

FILE: UserRequiredActionEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@Entity
@Table(name="USER_REQUIRED_ACTION")
@IdClass(UserRequiredActionEntity.Key.class)
public class UserRequiredActionEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Id
    @Column(name="REQUIRED_ACTION")
    protected String action;

    public String getAction() {
        return action;
    }

    public void setAction(String action) {
        this.action = action;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    public static class Key implements Serializable {

        protected UserEntity user;

        protected String action;

        public Key() {
        }

        public Key(UserEntity user, String action) {
            this.user = user;
            this.action = action;
        }

        public UserEntity getUser() {
            return user;
        }

        public String getAction() {
            return action;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (action != key.action) return false;
            if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user != null ? user.getId().hashCode() : 0;
            result = 31 * result + (action != null ? action.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserRequiredActionEntity)) return false;

        UserRequiredActionEntity key = (UserRequiredActionEntity) o;

        if (action != key.action) return false;
        if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        result = 31 * result + (action != null ? action.hashCode() : 0);
        return result;
    }


}
```

FILE: UserRoleMappingEntity.java
```java
/*
 * Copyright 2016 Red Hat, Inc. and/or its affiliates
 * and other contributors as indicated by the @author tags.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;

/**
 * @author <a href="mailto:bill@burkecentral.com">Bill Burke</a>
 * @version $Revision: 1 $
 */
@NamedQueries({
        @NamedQuery(name = "userHasRole", query = "select m from UserRoleMappingEntity m where m.USER_ID = :userId and m.roleId = :roleId"),
        @NamedQuery(name = "userRoleMappings", query = "select m from UserRoleMappingEntity m where m.USER_ID = :userId"),
        @NamedQuery(name = "userRoleMappingIds", query = "select m.roleId from UserRoleMappingEntity m where m.USER_ID = :userId")
})
@Table(name="USER_ROLE_MAPPING")
@Entity
@IdClass(UserRoleMappingEntity.Key.class)
public class UserRoleMappingEntity  {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }


    public static class Key implements Serializable {

        protected UserEntity user;

        protected String roleId;

        public Key() {
        }

        public Key(UserEntity user, String roleId) {
            this.user = user;
            this.roleId = roleId;
        }

        public UserEntity getUser() {
            return user;
        }

        public String getRoleId() {
            return roleId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;

            if (!roleId.equals(key.roleId)) return false;
            if (!user.equals(key.user)) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = user.hashCode();
            result = 31 * result + roleId.hashCode();
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserRoleMappingEntity)) return false;

        UserRoleMappingEntity key = (UserRoleMappingEntity) o;

        if (!roleId.equals(key.roleId)) return false;
        if (!user.equals(key.user)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        result = 31 * result + roleId.hashCode();
        return result;
    }

}
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `XML`, `CSharpQuery`, `HqlQuery`, `CSharpLinqQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.
````

## The answer that was given

````markdown
FILE: Entities.cs | CSharpEntity
```csharp
#nullable disable

using System;
using System.Collections.Generic;

namespace Shop;

public class ClientAttributeEntity
{
    public virtual ClientEntity Client { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class ClientEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual string ClientId { get; set; }
    public virtual bool Enabled { get; set; }
    public virtual bool AlwaysDisplayInConsole { get; set; }
    public virtual string Secret { get; set; }
    public virtual string RegistrationToken { get; set; }
    public virtual string ClientAuthenticatorType { get; set; }
    public virtual int NotBefore { get; set; }
    public virtual bool PublicClient { get; set; }
    public virtual string Protocol { get; set; }
    public virtual bool FrontchannelLogout { get; set; }
    public virtual bool FullScopeAllowed { get; set; }
    public virtual string RealmId { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual ISet<string> WebOrigins { get; set; }
    public virtual ISet<string> RedirectUris { get; set; }
    public virtual ICollection<ClientAttributeEntity> Attributes { get; set; }
    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; }
    public virtual bool SurrogateAuthRequired { get; set; }
    public virtual string RootUrl { get; set; }
    public virtual string BaseUrl { get; set; }
    public virtual string ManagementUrl { get; set; }
    public virtual bool BearerOnly { get; set; }
    public virtual bool ConsentRequired { get; set; }
    public virtual bool StandardFlowEnabled { get; set; }
    public virtual bool ImplicitFlowEnabled { get; set; }
    public virtual bool DirectAccessGrantsEnabled { get; set; }
    public virtual bool ServiceAccountsEnabled { get; set; }
    public virtual int NodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> ScopeMappingIds { get; set; }
}

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class ClientScopeClientMappingEntity
{
    public virtual string ClientScopeId { get; set; }
    public virtual string ClientId { get; set; }
    public virtual bool DefaultScope { get; set; }
}

public class ClientScopeEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> ProtocolMappers { get; set; }
    public virtual string RealmId { get; set; }
    public virtual string Protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> Attributes { get; set; }
    public virtual ISet<string> ScopeMappingIds { get; set; }
}

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity ClientScope { get; set; }
    public virtual RoleEntity Role { get; set; }
}

public class CompositeRoleEntity
{
    public virtual RoleEntity ParentRole { get; set; }
    public virtual RoleEntity ChildRole { get; set; }
}

public class CredentialEntity
{
    public virtual string Id { get; set; }
    public virtual string Type { get; set; }
    public virtual string UserLabel { get; set; }
    public virtual long? CreatedDate { get; set; }
    public virtual UserEntity User { get; set; }
    public virtual string SecretData { get; set; }
    public virtual string CredentialData { get; set; }
    public virtual int Priority { get; set; }
    public virtual byte[] Salt { get; set; }
    public virtual int Version { get; set; }
}

public class FederatedIdentityEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string RealmId { get; set; }
    public virtual string IdentityProvider { get; set; }
    public virtual string UserId { get; set; }
    public virtual string UserName { get; set; }
    public virtual string Token { get; set; }
}

public class GroupAttributeEntity
{
    public virtual string Id { get; set; }
    public virtual GroupEntity Group { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class GroupEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual string ParentId { get; set; }
    public virtual string Realm { get; set; }
    public virtual int Type { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual string OrganizationId { get; set; }
    public virtual ICollection<GroupAttributeEntity> Attributes { get; set; }
}

public class GroupRoleMappingEntity
{
    public virtual GroupEntity Group { get; set; }
    public virtual string RoleId { get; set; }
}

public class ProtocolMapperEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Protocol { get; set; }
    public virtual string ProtocolMapper { get; set; }
    public virtual ClientEntity Client { get; set; }
    public virtual ClientScopeEntity ClientScope { get; set; }
}

public class RoleAttributeEntity
{
    public virtual string Id { get; set; }
    public virtual RoleEntity Role { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
}

public class RoleEntity
{
    public virtual string Id { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
    public virtual string RealmId { get; set; }
    public virtual bool ClientRole { get; set; }
    public virtual string ClientId { get; set; }
    public virtual string ClientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> Attributes { get; set; }
}

public class UserAttributeEntity
{
    public virtual string Id { get; set; }
    public virtual UserEntity User { get; set; }
    public virtual string Name { get; set; }
    public virtual string Value { get; set; }
    public virtual byte[] LongValueHash { get; set; }
    public virtual byte[] LongValueHashLowerCase { get; set; }
    public virtual string LongValue { get; set; }
}

public class UserConsentClientScopeEntity
{
    public virtual UserConsentEntity UserConsent { get; set; }
    public virtual string ScopeId { get; set; }
    public virtual string Parameter { get; set; }
}

public class UserConsentEntity
{
    public virtual string Id { get; set; }
    public virtual UserEntity User { get; set; }
    public virtual string ClientId { get; set; }
    public virtual string ClientStorageProvider { get; set; }
    public virtual string ExternalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> GrantedClientScopes { get; set; }
    public virtual long? CreatedDate { get; set; }
    public virtual long? LastUpdatedDate { get; set; }
}

public class UserEntity
{
    public virtual string Id { get; set; }
    public virtual string Username { get; set; }
    public virtual string FirstName { get; set; }
    public virtual long? CreatedTimestamp { get; set; }
    public virtual long? LastModifiedTimestamp { get; set; }
    public virtual string LastName { get; set; }
    public virtual string Email { get; set; }
    public virtual bool Enabled { get; set; }
    public virtual bool EmailVerified { get; set; }
    public virtual string EmailConstraint { get; set; }
    public virtual string RealmId { get; set; }
    public virtual ICollection<UserAttributeEntity> Attributes { get; set; }
    public virtual ICollection<UserRequiredActionEntity> RequiredActions { get; set; }
    public virtual ICollection<CredentialEntity> Credentials { get; set; }
    public virtual ICollection<FederatedIdentityEntity> FederatedIdentities { get; set; }
    public virtual string FederationLink { get; set; }
    public virtual string ServiceAccountClientLink { get; set; }
    public virtual int NotBefore { get; set; }
}

public class UserGroupMembershipEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string GroupId { get; set; }
    public virtual string MembershipType { get; set; }
}

public class UserRequiredActionEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string Action { get; set; }
}

public class UserRoleMappingEntity
{
    public virtual UserEntity User { get; set; }
    public virtual string RoleId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ClientId" column="CLIENT_ID"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="AlwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE"/>
    <property name="Secret" column="SECRET"/>
    <property name="RegistrationToken" column="REGISTRATION_TOKEN"/>
    <property name="ClientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <property name="PublicClient" column="PUBLIC_CLIENT"/>
    <property name="Protocol" column="PROTOCOL"/>
    <property name="FrontchannelLogout" column="FRONTCHANNEL_LOGOUT"/>
    <property name="FullScopeAllowed" column="FULL_SCOPE_ALLOWED"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="SurrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED"/>
    <property name="RootUrl" column="ROOT_URL"/>
    <property name="BaseUrl" column="BASE_URL"/>
    <property name="ManagementUrl" column="MANAGEMENT_URL"/>
    <property name="BearerOnly" column="BEARER_ONLY"/>
    <property name="ConsentRequired" column="CONSENT_REQUIRED"/>
    <property name="StandardFlowEnabled" column="STANDARD_FLOW_ENABLED"/>
    <property name="ImplicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED"/>
    <property name="DirectAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED"/>
    <property name="ServiceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED"/>
    <property name="NodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT"/>
    <set name="WebOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element type="String" column="VALUE"/>
    </set>
    <set name="RedirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element type="String" column="VALUE"/>
    </set>
    <set name="ScopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID"/>
      <element type="String" column="ROLE_ID"/>
    </set>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
      <one-to-many class="Shop.ClientAttributeEntity"/>
    </bag>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID"/>
      <one-to-many class="Shop.ProtocolMapperEntity"/>
    </bag>
  </class>

  <class name="Shop.ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Client" class="Shop.ClientEntity" column="CLIENT_ID" not-null="true"/>
      <key-property name="Name" column="NAME" length="255"/>
    </composite-id>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="Protocol" column="PROTOCOL"/>
    <bag name="ProtocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_SCOPE_ID"/>
      <one-to-many class="Shop.ProtocolMapperEntity"/>
    </bag>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="SCOPE_ID"/>
      <one-to-many class="Shop.ClientScopeAttributeEntity"/>
    </bag>
    <set name="ScopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID"/>
      <element type="String" column="ROLE_ID"/>
    </set>
  </class>

  <class name="Shop.ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="SCOPE_ID" not-null="true"/>
      <key-property name="Name" column="NAME" length="255"/>
    </composite-id>
    <property name="Value" column="VALUE" length="2048"/>
  </class>

  <class name="Shop.ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="ClientScopeId" column="SCOPE_ID" length="255"/>
      <key-property name="ClientId" column="CLIENT_ID" length="255"/>
    </composite-id>
    <property name="DefaultScope" column="DEFAULT_SCOPE"/>
  </class>

  <class name="Shop.ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="SCOPE_ID" not-null="true"/>
      <key-many-to-one name="Role" class="Shop.RoleEntity" column="ROLE_ID" not-null="true"/>
    </composite-id>
  </class>

  <class name="Shop.CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="ParentRole" class="Shop.RoleEntity" column="COMPOSITE" not-null="true"/>
      <key-many-to-one name="ChildRole" class="Shop.RoleEntity" column="CHILD_ROLE" not-null="true"/>
    </composite-id>
  </class>

  <class name="Shop.CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Type" column="TYPE"/>
    <property name="UserLabel" column="USER_LABEL"/>
    <property name="CreatedDate" column="CREATED_DATE"/>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID" lazy="true" not-null="false"/>
    <property name="SecretData" column="SECRET_DATA"/>
    <property name="CredentialData" column="CREDENTIAL_DATA"/>
    <property name="Priority" column="PRIORITY"/>
    <property name="Salt" column="SALT"/>
    <version name="Version" column="VERSION"/>
  </class>

  <class name="Shop.FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID" not-null="true"/>
      <key-property name="IdentityProvider" column="IDENTITY_PROVIDER" length="255"/>
    </composite-id>
    <property name="RealmId" column="REALM_ID"/>
    <property name="UserId" column="FEDERATED_USER_ID"/>
    <property name="UserName" column="FEDERATED_USERNAME"/>
    <property name="Token" column="TOKEN"/>
  </class>

  <class name="Shop.GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="ParentId" column="PARENT_GROUP"/>
    <property name="Realm" column="REALM_ID"/>
    <property name="Type" column="TYPE"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="OrganizationId" column="ORG_ID"/>
    <bag name="Attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="GROUP_ID"/>
      <one-to-many class="Shop.GroupAttributeEntity"/>
    </bag>
  </class>

  <class name="Shop.GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Group" class="Shop.GroupEntity" column="GROUP_ID" lazy="true" not-null="true"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="Group" class="Shop.GroupEntity" column="GROUP_ID" not-null="true"/>
      <key-property name="RoleId" column="ROLE_ID" length="255"/>
    </composite-id>
  </class>

  <class name="Shop.ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Protocol" column="PROTOCOL"/>
    <property name="ProtocolMapper" column="PROTOCOL_MAPPER_NAME"/>
    <many-to-one name="Client" class="Shop.ClientEntity" column="CLIENT_ID" lazy="true" not-null="false"/>
    <many-to-one name="ClientScope" class="Shop.ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="true" not-null="false"/>
  </class>

  <class name="Shop.RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="NAME"/>
    <property name="Description" column="DESCRIPTION"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="ClientRole" column="CLIENT_ROLE"/>
    <property name="ClientId" column="CLIENT"/>
    <property name="ClientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" length="36"/>
    <bag name="Attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="ROLE_ID"/>
      <one-to-many class="Shop.RoleAttributeEntity"/>
    </bag>
  </class>

  <class name="Shop.RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Role" class="Shop.RoleEntity" column="ROLE_ID" lazy="true" not-null="true"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
  </class>

  <class name="Shop.UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <property name="Username" column="USERNAME"/>
    <property name="FirstName" column="FIRST_NAME"/>
    <property name="CreatedTimestamp" column="CREATED_TIMESTAMP"/>
    <property name="LastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP"/>
    <property name="LastName" column="LAST_NAME"/>
    <property name="Email" column="EMAIL"/>
    <property name="Enabled" column="ENABLED"/>
    <property name="EmailVerified" column="EMAIL_VERIFIED"/>
    <property name="EmailConstraint" column="EMAIL_CONSTRAINT"/>
    <property name="RealmId" column="REALM_ID"/>
    <property name="FederationLink" column="FEDERATION_LINK"/>
    <property name="ServiceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK"/>
    <property name="NotBefore" column="NOT_BEFORE"/>
    <bag name="Attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.UserAttributeEntity"/>
    </bag>
    <bag name="RequiredActions" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.UserRequiredActionEntity"/>
    </bag>
    <bag name="Credentials" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.CredentialEntity"/>
    </bag>
    <bag name="FederatedIdentities" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID"/>
      <one-to-many class="Shop.FederatedIdentityEntity"/>
    </bag>
  </class>

  <class name="Shop.UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID" lazy="true" not-null="true"/>
    <property name="Name" column="NAME"/>
    <property name="Value" column="VALUE"/>
    <property name="LongValueHash" column="LONG_VALUE_HASH"/>
    <property name="LongValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE"/>
    <property name="LongValue" column="LONG_VALUE"/>
  </class>

  <class name="Shop.UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="Id" column="ID" length="36" unsaved-value="null">
      <generator class="assigned"/>
    </id>
    <many-to-one name="User" class="Shop.UserEntity" column="USER_ID" lazy="true" not-null="true"/>
    <property name="ClientId" column="CLIENT_ID"/>
    <property name="ClientStorageProvider" column="CLIENT_STORAGE_PROVIDER"/>
    <property name="ExternalClientId" column="EXTERNAL_CLIENT_ID"/>
    <property name="CreatedDate" column="CREATED_DATE"/>
    <property name="LastUpdatedDate" column="LAST_UPDATED_DATE"/>
    <bag name="GrantedClientScopes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID"/>
      <one-to-many class="Shop.UserConsentClientScopeEntity"/>
    </bag>
  </class>

  <class name="Shop.UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="UserConsent" class="Shop.UserConsentEntity" column="USER_CONSENT_ID" not-null="true"/>
      <key-property name="ScopeId" column="SCOPE_ID" length="255"/>
      <key-property name="Parameter" column="PARAMETER" length="255"/>
    </composite-id>
  </class>

  <class name="Shop.UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID" not-null="true"/>
      <key-property name="Action" column="REQUIRED_ACTION" length="255"/>
    </composite-id>
  </class>

  <class name="Shop.UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID" not-null="true"/>
      <key-property name="RoleId" column="ROLE_ID" length="255"/>
    </composite-id>
  </class>

  <class name="Shop.UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="User" class="Shop.UserEntity" column="USER_ID" not-null="true"/>
      <key-property name="GroupId" column="GROUP_ID" length="255"/>
    </composite-id>
    <property name="MembershipType" column="MEMBERSHIP_TYPE"/>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        const string hql = "select client from Shop.ClientEntity client where client.Id = :id and client.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```
select client from Shop.ClientEntity client where client.Id = :id and client.RealmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        const string hql = "select client.Id from Shop.ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```
select client.Id from Shop.ClientEntity client where client.AlwaysDisplayInConsole = true and client.RealmId = :realm order by client.ClientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client.Id from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```
select client.Id from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        const string hql = "select client from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```
select client from Shop.ClientEntity client where client.ClientId = :clientId and client.RealmId = :realm
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        const string hql = "select scope.Id from Shop.ClientScopeEntity scope where scope.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```
select scope.Id from Shop.ClientScopeEntity scope where scope.RealmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        const string hql = "select S from Shop.ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```
select S from Shop.ClientScopeEntity S where S.RealmId = :realm and S.Protocol = :protocol
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ClientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        const string hql = "select m.ClientScopeId from Shop.ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope";
        return session.CreateQuery(hql)
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```
select m.ClientScopeId from Shop.ClientScopeClientMappingEntity m where m.ClientId = :clientId and m.DefaultScope = :defaultScope
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class CredentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        const string hql = "select cred from Shop.CredentialEntity cred where exists (select u from Shop.UserEntity u where u.Id = cred.User.Id and u.Id = :userId) order by cred.Priority";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```
select cred from Shop.CredentialEntity cred where exists (select u from Shop.UserEntity u where u.Id = cred.User.Id and u.Id = :userId) order by cred.Priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        const string hql = "select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```
select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        const string hql = "select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```
select link from Shop.FederatedIdentityEntity link where link.User.Id = :userId and link.IdentityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        const string hql = "select u from Shop.UserEntity u where exists (select link from Shop.FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```
select u from Shop.UserEntity u where exists (select link from Shop.FederatedIdentityEntity link where link.User.Id = u.Id and link.RealmId = :realmId and link.IdentityProvider = :identityProvider and link.UserId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        const string hql = "select attr from Shop.GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```
select attr from Shop.GroupAttributeEntity attr where attr.Name = :name and attr.Value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        const string hql = "select u.Id from Shop.GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```
select u.Id from Shop.GroupEntity u where u.Realm = :realm and u.Type = 0 and u.ParentId = :parent order by u.Name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IList<string> parentIds)
    {
        const string hql = "select g.Id from Shop.GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in :parentIds";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds.ToList());
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```
select g.Id from Shop.GroupEntity g where g.Realm = :realm and g.Type = 0 and g.ParentId in :parentIds
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GroupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        const string hql = "select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```
select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId and m.RoleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GroupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        const string hql = "select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```
select m from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GroupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        const string hql = "select m.RoleId from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```
select m.RoleId from Shop.GroupRoleMappingEntity m where m.Group.Id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientId = :client order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientId = :client order by role.Name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.ClientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.ClientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        const string hql = "select role from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.Name = :name and role.ClientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientId = :client and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientId = :client and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm order by role.Name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm";
        return session.CreateQuery(hql)
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.ClientRole = false and role.Name = :name and role.RealmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        const string hql = "select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```
select role from Shop.RoleEntity role where role.ClientRole = false and role.RealmId = :realm and (lower(role.Name) like :search or lower(role.Description) like :search) order by role.Name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IList<string> ids)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.RealmId = :realm and role.Id in :ids order by role.Name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids.ToList());
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.RealmId = :realm and role.Id in :ids order by role.Name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IList<string> ids)
    {
        const string hql = "select role.Id from Shop.RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(:search) and role.Id in :ids order by role.Name ASC";
        return session.CreateQuery(hql)
            .SetParameter("realm", realm)
            .SetParameter("search", "%" + search + "%")
            .SetParameterList("ids", ids.ToList());
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```
select role.Id from Shop.RoleEntity role where role.RealmId = :realm and lower(role.Name) like lower(:search) and role.Id in :ids order by role.Name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        const string hql = "select r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId";
        return session.CreateQuery(hql)
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```
select r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class GetChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IList<string> parentRoleIds)
    {
        const string hql = "select distinct r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in :parentRoleIds";
        return session.CreateQuery(hql)
            .SetParameterList("parentRoleIds", parentRoleIds.ToList());
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```
select distinct r from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and c.ParentRole.Id in :parentRoleIds
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        const string hql = "select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```
select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        const string hql = "select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```
select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId and consent.ClientStorageProvider = :clientStorageProvider and consent.ExternalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        const string hql = "select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```
select consent from Shop.UserConsentEntity consent where consent.User.Id = :userId
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.Username = :username and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```
select u from Shop.UserEntity u where u.Username = :username and u.RealmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.Email = :email and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```
select u from Shop.UserEntity u where u.Email = :email and u.RealmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.LastName = :lastName and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```
select u from Shop.UserEntity u where u.LastName = :lastName and u.RealmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```
select u from Shop.UserEntity u where u.FirstName = :first and u.LastName = :last and u.RealmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        const string hql = "select u from Shop.UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId";
        return session.CreateQuery(hql)
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```
select u from Shop.UserEntity u where u.ServiceAccountClientLink = :clientInternalId and u.RealmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        const string hql = "select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```
select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.Value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        const string hql = "select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```
select u from Shop.UserEntity u join u.Attributes attr where u.RealmId = :realmId and attr.Name = :name and attr.LongValueHash = :longValueHash
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        const string hql = "select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```
select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId and m.GroupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        const string hql = "select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```
select m from Shop.UserGroupMembershipEntity m where m.User.Id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace Shop;

public static class UserCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IList<string> groupIds)
    {
        const string hql = "select count(m.User.Id) from Shop.UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in :groupIds";
        return session.CreateQuery(hql)
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds.ToList());
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```
select count(m.User.Id) from Shop.UserGroupMembershipEntity m where m.User.RealmId = :realmId and m.GroupId in :groupIds
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        const string hql = "select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```
select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId and m.RoleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        const string hql = "select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```
select m from Shop.UserRoleMappingEntity m where m.User.Id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class UserRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        const string hql = "select m.RoleId from Shop.UserRoleMappingEntity m where m.User.Id = :userId";
        return session.CreateQuery(hql)
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```
select m.RoleId from Shop.UserRoleMappingEntity m where m.User.Id = :userId
```

REPORT:

```json
{
  "model": "Claude (claude-opus-4) via the Hugging Face REST API interface, identified as Qwen in the system notice; the notice's self-identification was not used.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: every entity class and every query class is placed in the file-scoped namespace 'Shop', as shown by the answer form; the Java package org.keycloak.models.jpa.entities is not a valid C# namespace here. Class names, property names, query names and parameter names are kept from the input (property names in C# PascalCase, e.g. clientId -> ClientId, realmId -> RealmId).",
    "All 22 entity classes are written into one CSharpEntity file (Entities.cs); the input's nested @IdClass 'Key' inner classes and the helper/getter logic (equals/hashCode, @PrePersist/@PreUpdate, Optional-returning getters, MembershipType enum conversion, UserAttributeEntity long-value hashing, ClientEntity.setRealmId side effect) are not part of the mapping and were dropped.",
    "Mapping class names in Shop.hbm.xml are fully qualified ('Shop.ClientEntity') and the HQL refers to entities by the same fully qualified name, so no 'assembly' or short-name resolution is needed; the caller supplies the assembly attribute on the mapping root.",
    "Composite identifiers (@IdClass) are mapped with <composite-id> containing <key-many-to-one> for the association parts and <key-property> for the scalar parts, without a separate key class.",
    "cascade={REMOVE} with orphanRemoval=true is mapped as cascade=\"all-delete-orphan\"; cascade={REMOVE} with orphanRemoval=false (UserEntity.attributes, RoleEntity.attributes) as cascade=\"delete\". @Fetch(FetchMode.SELECT)/@BatchSize(20) are mapped as batch-size=\"20\" (NHibernate collections are lazy by default).",
    "@Nationalized columns (nvarchar) are mapped as plain String properties; NHibernate binds String parameters as nvarchar on SQL Server, and varchar/nvarchar comparisons under collation SQL_Latin1_General_CP1_CI_AS return the same rows. byte[] properties (SALT, LONG_VALUE_HASH, LONG_VALUE_HASH_LOWER_CASE) are mapped with no explicit type, letting NHibernate infer a binary type.",
    "The element collections (WEB_ORIGINS, REDIRECT_URIS, SCOPE_MAPPING, CLIENT_SCOPE_ROLE_MAPPING) are mapped as <set> with a 'schema' attribute; no named query reads them. If NHibernate ignores 'schema' on collections, only those collections would resolve against the login's default schema - none of the translated queries touch them.",
    "credentialByUser: the source subquery 'exists (select u from UserEntity u where cred.user = u and u.id = :userId)' is written as 'u.Id = cred.User.Id and u.Id = :userId' (identifier comparison instead of entity comparison). USER_ID has a foreign key to USER_ENTITY, so the row set is identical.",
    "getRoleIdsByNameContainingFromIdList: NHibernate HQL has no reliable 'concat' here for this dialect, so the '%'+'%'+search pattern is built in C# ('%' + search + '%') and the HQL keeps 'lower(role.Name) like lower(:search)', which is equivalent to the source's lower(concat('%',:search,'%')).",
    "getChildRoles / getChildRolesFromParentIds: the source 'join CompositeRoleEntity c on r.id = c.childRole.id' is not a valid HQL join, so it is written as a theta-style join ('from Shop.RoleEntity r, Shop.CompositeRoleEntity c where r.Id = c.ChildRole.Id and ...'), keeping the duplicate-row semantics (no distinct) of getChildRoles and 'select distinct' for getChildRolesFromParentIds.",
    "Collection-valued query parameters (parentIds, ids, parentRoleIds, groupIds) are declared as IList<string> and bound with SetParameterList after ToList(); search parameters keep the source names (search, client, realm, userId, etc.).",
    "UserConsentClientScopeEntity.Parameter, UserGroupMembershipEntity.MembershipType and UserAttributeEntity.Value are mapped as the raw columns (string) without the Java-side conventions ('#N A#' sentinel, enum conversion, long-value fallback); the database rows read are the same.",
    "Nothing is created, altered or dropped: no DDL, no schema generation. Every table and collection table is written with schema '{{schema}}'. No table or column name used is a T-SQL reserved word, so hbm2ddl.keywords=none is harmless."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `not accepted` and reached level 2 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- building the session factory: MappingException: (string)(56,83): XML validation error: The 'not-null' attribute is not declared. ---> XmlSchemaValidationException: The 'not-null' attribute is not declared.

Queries: none is run for this task; the check ends when the framework accepts the mapping.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
