# Notice

The SQL queries of the FIBEN benchmark (J. Sen et al., ATHENA++: Natural Language Querying for Complex Nested SQL Queries, PVLDB 13(11), 2020), published by IBM Research as the repository IBM/fiben-benchmark under the Apache License 2.0, here from its commit 96eaffc (2020-12-06). The benchmark writes its schema and its queries for Db2; the text of this input is the benchmark's query carried into T-SQL by mechanical rules, a derivative work under the same licence, whose text is LICENSE.txt.

- The query: which companies reported lowest revenue in last 4 years which was more than the average revenue reported in 2015.
- `files/Fiben165.sql` and `reference/Fiben165.sql` hold the same text. The other files under `files/` are the entity classes of the tables the query reads.
- `schema.sql` states those tables as the loaded data set `fiben-benchmark-96eaffc` has them. The fixture holds no rows: it names the tables of the data set, which is not in the repository (`datasets/README.md`).
