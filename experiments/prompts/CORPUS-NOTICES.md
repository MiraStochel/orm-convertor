# Notices of the corpus

A prompt of the variant `docs` and a result of the tool `search_documentation` hold passages of the documentation of the target frameworks. The sources are listed with their addresses and hashes in [`corpus.json`](corpus.json). The passages are changed: the markup is reduced to plain text, code samples that a page includes are put in its place, the text is cut into passages, and only some passages are shown. The documentation is provided by its authors as is, without warranty of any kind.

## Dapper

- Source: `Readme.md` of https://github.com/DapperLib/Dapper at the tag `2.1.79`.
- Copyright the Dapper authors and contributors.
- Licence: Apache License, Version 2.0, https://www.apache.org/licenses/LICENSE-2.0 (the project's `License.txt`).

## Entity Framework Core

- Source: pages under `entity-framework/core/` of https://github.com/dotnet/EntityFramework.Docs at the commit `1dedd6562d0ad6825f94cfa3f4c4e688e665fa8a`, with the code samples under `samples/` that they include.
- The documentation: copyright Microsoft Corporation and contributors, licensed under the Creative Commons Attribution 4.0 International licence, https://creativecommons.org/licenses/by/4.0/ (the repository's `LICENSE`). Changed as stated above.
- The code samples: licensed under the MIT License (the repository's `LICENSE-CODE`):

```
The MIT License (MIT)
Copyright (c) Microsoft Corporation

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and
associated documentation files (the "Software"), to deal in the Software without restriction,
including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense,
and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial
portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT
NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

## NHibernate

No passage. The reference documentation of NHibernate (`doc/reference` of https://github.com/nhibernate/nhibernate-core at the tag `5.7.0`) is licensed under the GNU Free Documentation License 1.1 (`doc/LICENSE.txt`). Under it, a work that holds a portion of the documentation is a modified version that must carry the licence, a licence notice and the further conditions of its section 4, which a prompt cannot. The variant `docs` has no cell for this target, and the tool answers that no documentation is available.

## Hibernate ORM

- Source: the guides *A Short Guide to Hibernate 7* (`documentation/src/main/asciidoc/introduction/`) and *A Guide to Hibernate Query Language* (`documentation/src/main/asciidoc/querylanguage/`) of https://github.com/hibernate/hibernate-orm at the tag `7.4.5`.
- Copyright Red Hat Inc. and Hibernate Authors.
- Licence: Apache License, Version 2.0, https://www.apache.org/licenses/LICENSE-2.0 (the project's `LICENSE.txt`).

## EclipseLink

- Source: pages under `docs/` of https://github.com/eclipse-ee4j/eclipselink at the tag `5.0.0`: the JPA extensions reference (`docs.jpa`), the concepts (`docs.concepts`) and the JPA chapters of the user guide (`docs.ug`).
- Copyright (c) Oracle and/or its affiliates, and the EclipseLink contributors.
- Licence: Eclipse Public License v. 2.0, https://www.eclipse.org/legal/epl-2.0 (the project's `LICENSE.md`; the pages name the GNU General Public License, version 2 with the GNU Classpath Exception, as a secondary licence). The passages are made available under the same licence.

## MyBatis

- Source: `src/site/markdown/` of https://github.com/mybatis/mybatis-3 at the tag `mybatis-3.5.19`.
- Copyright the original author or authors.
- Licence: Apache License, Version 2.0, https://www.apache.org/licenses/LICENSE-2.0 (the project's `LICENSE`). The project's `NOTICE` reads in its first part:

```
MyBatis
Copyright 2010-2023

This product includes software developed by
The MyBatis Team (https://www.mybatis.org/).
```

  The rest of that `NOTICE` concerns code of the library (iBATIS, OGNL, the SQL builder), not its documentation.
