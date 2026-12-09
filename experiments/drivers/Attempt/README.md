# attempt

The driver that makes the attempts of a run. It reads the ledger of the run, sends each waiting attempt of one producer through the producer's channel, and writes the reply and the row. It judges nothing.

It shares only files with the rest of this folder, in the formats of [`FORMATS.md`](../../FORMATS.md).

| Reads | Writes |
|---|---|
| `run.json` (`seed`, `producers`) | `attempts.tsv`: the columns of FORMATS 6.1 from `model` on |
| `attempts.tsv` | `attempts/<attempt>/reply.md` |
| `prompts/<cell>.md` | `attempts/<attempt>/records.json` (tool only) |
| `cells.tsv` (tool only) | `attempts/<attempt>/refused-<k>.md`, `.txt` |
| `producers/<key>.json` | `timings.tsv` (tool only) |
| `inputs/<set>/<input>/` (tool only) | `work/transcripts/`, `work/captures/`, `work/logs/` (not in git) |

## Build and test

.NET SDK 10. Packages: `Microsoft.Data.SqlClient` (the catalog database of the tool), and for the tests xUnit v3.

```sh
dotnet build experiments/drivers/Attempt -c Release
dotnet test experiments/drivers/Attempt.Tests -c Release
```

The program is `experiments/drivers/Attempt/bin/Release/net10.0/attempt` (`attempt.exe` on Windows), or `dotnet run --project experiments/drivers/Attempt -c Release -- <arguments>`.

## Command

```
attempt make <run folder> --producer <key> [options]
```

| Option | Meaning |
|---|---|
| `--site <name>` | written into the column `site` |
| `--limit <n>` | at most n attempts in this call |
| `--order random\|ledger` | order of the attempts. Default `random` |
| `--seed <n>` | seed of the random order. Default: `seed` of `run.json`. Without both: the clock, printed |
| `--dry-run` | checks the prompts, for the tool reads the input of every waiting cell and makes its units, lists the attempts in their order, sends and writes nothing |
| `--retry-failed` | also makes the attempts with the status `failed` |
| `--retry-refused` | also makes the attempts with the status `refused` |
| `--measure-context` | protocol `client`: one attempt whose context is printed, not judged |
| `--cold` | protocol `orm-convertor-http`: restarts the instance before the first request of every cell |
| `--producers <folder>` | producer files. Default `../../producers` of the run folder |
| `--inputs <folder>` | inputs. Default `../../inputs` of the run folder |
| `--max-consecutive-failures <n>` | stops after n failed requests in a row. Default 3 |

Exit code: `0` every waiting attempt was made and counts. `3` an attempt failed, was refused, or still waits. `2` the call, the producer file or a file of the run is wrong, and nothing further was sent.

## What a call does

1. **Selection.** The rows whose `producer` is the key and whose `status` is empty. A row with a status is never sent again, unless `--retry-failed` or `--retry-refused` names its status.
2. **Order.** Random by default: a Fisher-Yates shuffle of the waiting rows by xoshiro256**, seeded through SplitMix64. The generator is part of the program, so a seed gives the same order on every runtime. The seed is printed and written to `work/logs/`.
3. **Prompt check.** Before the first request, the SHA-256 of every waiting prompt is compared with `promptSha256`. A mismatch stops the call with exit code 2 and nothing sent. The bytes sent are the bytes the hash names. Where a checkout turned the line ends of the file into CRLF and the LF form has the recorded hash, the LF form is sent.
4. **One attempt at a time.** Before the request, the row gets its `startedUtc` and an empty status. After the request, the row is filled. Every write locks `attempts.tsv.lock`, reads the ledger again, changes one row, writes a temporary file and renames it. Two calls for different producers can run on one run.
5. **Stop.** After `--limit`, after `extra.stopAfterAttempts`, after the given number of failed requests in a row, or when a usage window reaches `extra.stopAtUtilization`. The next call continues.

The ledger is read by its header. A column the driver does not know is kept. A column of FORMATS 6.1 the file lacks is added at the end. CRLF is tolerated and kept.

### Status

| Status | When | Files |
|---|---|---|
| `ok` | the channel gave a complete reply | `reply.md` |
| `truncated` | the channel names the output cap as the stop reason (`length`, `max_tokens`) | `reply.md` |
| `refused` | the driver did not accept the attempt: the capture check, the turn count, the version or the catalog state of the tool's instance, a control request | `refused-<k>.txt` with the reason, `refused-<k>.md` with the reply |
| `failed` | the request failed: network error, status outside 2xx, an error event, a stream that broke, a timeout, a client that exits with an error | none. A partial reply goes to `work/transcripts/` |

A refusal by the model's safety classifier (`stop_reason` `refusal`) is a reply: status `ok`, the stop reason in `note`.

`reply.md` is the text as received, in UTF-8, with CRLF turned into LF and nothing else changed. Reasoning that a channel streams apart from the reply (`reasoning_content`, `thinking` blocks) is written to `work/transcripts/<attempt>.reasoning.md` and never into `reply.md`.

### Every request is accounted for

- A failed or refused request keeps its row, with `seconds`, the tokens and the cost the channel reported, and the reason in `note`.
- When such a row is made again, what it recorded moves into the head of `note`: `earlier requests: <f> failed, <r> refused, <i> interrupted, tokensIn <n>, tokensOut <n>, costUsd <x>`. The sums grow with every repetition. A summary that adds up cost adds these.
- `interrupted` counts a request that was out when the driver was stopped: the row had a start and no status. Its tokens are unknown.

### Ledger columns

| Column | Value |
|---|---|
| `model` | as the channel reported it. Otherwise the producer file's |
| `version` | producer file. `openai`: the server's `system_fingerprint` where the file names none. Tool: `toolVersion` of the response |
| `channel` | producer file |
| `frontend` | `attempt <version>` for a request the driver makes itself. Protocol `client`: the name of the command and the first line its version flag prints |
| `site` | `--site` |
| `startedUtc` | UTC, ISO 8601 with milliseconds, taken just before the request |
| `seconds` | monotonic clock (`Stopwatch`) from just before the request is sent to the end of the reply. Protocol `client`: around the client process, its start-up included. Tool: the first conversion request of the cell |
| `secondsToFirstToken` | same clock, to the first streamed token of the model, reasoning included. Empty where the channel does not stream to the driver (`client`, tool) |
| `tokensIn` | every input token of the request, the ones read from a cache and written to it included |
| `tokensOut` | output tokens as reported |
| `tokensReasoning` | reasoning tokens where the channel reports the split |
| `tokensCacheRead`, `tokensCacheWrite` | the part of `tokensIn` read from a cache and written to it |
| `costUsd`, `costBasis` | see *Cost* |
| `note` | earlier requests, the reason of a failure or refusal, deviations, `unverified context` |

## Protocols

The field `protocol` of the producer file chooses one. The fields of the producer file are in [`producers/README.md`](../../producers/README.md).

### `openai`

Channels `api` and `local`. `POST <url>/chat/completions`.

- Body: `model`, one `user` message whose content is the prompt, `stream: true`, `stream_options.include_usage: true`. `temperature`, `max_tokens`, `seed` and `reasoning_effort` only where the producer file sets `temperature`, `maxTokens`, `seed` and `effort`. No system message, no tools.
- Every field of `extra` is merged into the body, except the driver's own settings `reasoningTokensInOutput`, `timeoutSeconds` and `headers`. Example: `"cache_prompt": false` for a llama.cpp server. An `extra` that adds `tools`, `system` or a `cache_control` is refused.
- Key: `Authorization: Bearer` with the value of the environment variable `apiKeyVariable`. Without the field no key is sent.
- Read from the stream: `choices[0].delta.content` (the reply), `delta.reasoning_content` or `delta.reasoning` (transcript only), `finish_reason`, `model`, `system_fingerprint`, and `usage` of the last chunk: `prompt_tokens`, `completion_tokens`, `completion_tokens_details.reasoning_tokens`, `prompt_tokens_details.cached_tokens`.
- `finish_reason` `length` is `truncated`. A stream that ends without a `finish_reason` and without `[DONE]` is `failed`.
- Channel `local`: `note` carries the tokens per second after the first token by the driver's clock, and the server's own figure where it reports one (`timings.predicted_per_second`).

### `anthropic`

Channel `api`. `POST <url>/v1/messages`, the vendor's Messages API with streaming. `url` defaults to `https://api.anthropic.com`.

- Headers: `x-api-key` from the environment variable `apiKeyVariable`, `anthropic-version` from `extra.anthropicVersion` (default `2026-10-21`), `anthropic-beta` from `extra.anthropicBeta` where given.
- Body: `model`, `max_tokens` (required: `maxTokens`), one `user` message whose content is the prompt, `stream: true`, `output_config.effort` where `effort` is set, `temperature` where `temperature` is set. Every other field of `extra` is merged into the body, for example `thinking`.
- Not sent: a system prompt, tools, `cache_control` markers, `fallbacks`. A producer file whose `extra` adds one of them is refused. The model that answers is the model of the producer file.
- API version `2026-10-21` rejects `temperature`, `top_p` and `top_k`. A producer file for it leaves `temperature` out, and the run records the temperature as the default.
- Read from the stream: `message_start` (model, first usage), `content_block_delta` (`text_delta` is the reply, `thinking_delta` goes to the transcript), `message_delta` (`stop_reason`, cumulative usage), `message_stop`, `error`.
- Usage: `input_tokens`, `cache_read_input_tokens`, `cache_creation_input_tokens`, `output_tokens`, and `output_tokens_details.thinking_tokens` where the API reports it. `tokensIn` is the sum of the first three.
- `stop_reason` `max_tokens` is `truncated`. An `error` event or a stream without `message_stop` is `failed`.
- The time to the first token is the time to the first `content_block_delta` that is no signature.

### `client`

Channel `subscription`. One call of a command-line client per attempt, described by `extra`.

| `extra` | Meaning |
|---|---|
| `command` | the executable: a path, or a name looked up on `PATH` |
| `args` | array of arguments. `{model}`, `{effort}` and `{maxTokens}` are replaced by the fields of the producer file |
| `versionArgs` | arguments that make the client print its version. Default `["--version"]` |
| `workingDirectory` | the folder the client runs in |
| `instructionFiles` | further file names that must not stand at or above the working directory |
| `environment` | variables to set. The same placeholders as in `args` |
| `unsetEnvironment` | names to remove from the client's environment, `*` as a wildcard: `ANTHROPIC_*`, `CLAUDE_CODE_*` |
| `keepEnvironment` | names that stay although a pattern of `unsetEnvironment` matches them |
| `timeoutSeconds` | the client is stopped after this time. Default 7200 |
| `capture` | `true`: every request of the client passes the capture proxy |
| `upstream` | where the proxy forwards to. Default `https://api.anthropic.com` |
| `baseUrlVariable` | the environment variable that points the client at the proxy. Default `ANTHROPIC_BASE_URL` |
| `measuredContext` | the SHA-256 hashes of the context blocks an accepted request may carry. An entry is a string or `{ "sha256": "…", "note": "…" }` |
| `volatilePatterns` | further regular expressions whose matches are replaced by `<volatile>` before a block is hashed |
| `stopAfterAttempts` | the most attempts of one call |
| `pauseSecondsBetweenAttempts` | pause between two attempts |
| `stopAtUtilization` | share of a usage window (0 to 1) at which the call stops |

- **Working directory.** Checked before the client is asked for its version and before every attempt: it exists, it is empty, and neither it nor any folder above it holds `.git`, `AGENTS.md`, a Markdown file whose name begins with the name of the command in capitals (the instruction file a client reads on its own), or a name of `instructionFiles`. Otherwise the call stops with exit code 2 and the client does not run.
- **The call.** The prompt bytes go to the standard input. The clock runs around the process. A client that does not finish within `timeoutSeconds` is stopped with its process tree, and the attempt is `failed`.
- **The result.** The standard output is read as one JSON object, a JSON array of events, or one JSON event per line. The result is the event of the type `result`: `result` (the reply), `is_error` (`failed`), `num_turns` (other than 1: `refused`), `stop_reason` (`max_tokens`: `truncated`), `usage` (`input_tokens`, `cache_read_input_tokens`, `cache_creation_input_tokens`, `output_tokens`, `output_tokens_details.thinking_tokens`), `total_cost_usd`, `modelUsage`.
- **Cost.** `costUsd` is `total_cost_usd`, the list-price equivalent the client reports. `costBasis` is `list price`. It is never `billed`. Where the client reports no cost and the producer file has `prices`, the cost is computed from them and `note` says so.
- **Usage windows.** Every `utilization` the output states is written to `note` with the name of its window. With `stopAtUtilization` the call stops once a window is at the bound.
- **Frontend.** The client is asked for its version once per call. `frontend` is the name of the command and the first line of the answer.

#### The capture check

With `capture: true` the driver starts a reverse proxy on `127.0.0.1` for each attempt, on a free port, and gives the client its address in `baseUrlVariable`. The proxy forwards every request unchanged to `upstream` and streams the answer back chunk by chunk. It keeps the method, the path and the body of each request in `work/captures/<attempt>.json`. Headers are not kept: they carry the credentials of the account. The capture is written under `work/` and nowhere else.

An attempt is accepted only when all of these hold:

1. Exactly one request went to the model (a `POST` whose path ends with `/messages`).
2. A text block of a `user` message equals the prompt. Both sides are compared with LF line ends and without surrounding white space.
3. The request carries no tools and no MCP servers.
4. Every message has the role `user` or `system`, and every block is text.
5. Every other text block (the blocks of `system`, reminders beside the prompt, an environment section) has, after normalization, a SHA-256 listed in `measuredContext`.

Normalization of a block: CRLF to LF. The working directory, in the forms a client writes it, becomes `<cwd>`. E-mail addresses become `<email>`. Dates (ISO with or without a time, `8/12/2026`, `8. 12. 2026`, `December 8, 2026`, `8 Dec 2026`) become `<date>`. Matches of `volatilePatterns` become `<volatile>`. Surrounding white space is trimmed. The hash is over the UTF-8 bytes of the result.

A rejected attempt has the status `refused`, the reasons in `note` and in `refused-<k>.txt`, and its tokens and cost in the row. An accepted one has `capture accepted: 1 request, <n> context blocks, <m> characters` in `note`. Without `capture` the row carries `unverified context`.

`--measure-context` makes one attempt, prints every block beside the prompt (place, size, hash, normalized text) and the line `"measuredContext": [...]` for the producer file, and writes the same to `work/captures/<attempt>.context.json`. The attempt is a control request: its row is `refused` with its tokens and cost, and `--retry-refused` makes it again once the producer file holds the hashes. The size of the measured context goes into the run manifest by hand.

### `orm-convertor-http`

Channel `tool`, kind `tool`. `POST <instance>/convert` of a running instance of the tool, one cell at a time. The prompt is not used: the tool gets the files of the input.

| Field | Meaning |
|---|---|
| `url` | the instance for the variant `schema`, with its path base: `http://localhost:5072/orm` |
| `version` | the released version. The instance must report it |
| `machine` | `watts`, `usdPerKwh`: the machine rate of the cost |
| `extra.urlNoSchema` | the instance for the variant `no-schema`: one with no catalog database |
| `extra.catalogConnection` | ADO.NET connection string of the database the first instance reads its catalog from. The driver owns that database. A string with a password is refused |
| `extra.catalogConnectionVariable` | instead: the environment variable that holds the connection string |
| `extra.catalogSchema` | the schema the tables of a cell are created in. Default `exp` |
| `extra.warmRepeats` | number of warm requests. Default: until at least 3 requests and at least 1 s in total |
| `extra.stopCommand`, `extra.startCommand`, `extra.readyUrl` | for `--cold`: how the instance of `url` is stopped and started, and the address that answers 2xx once it is up. A command is an array (executable and arguments) or a string for the shell |
| `extra.stopCommandNoSchema`, `extra.startCommandNoSchema`, `extra.readyUrlNoSchema` | the same for the instance of `urlNoSchema` |
| `extra.timeoutSeconds` | per request. Default 600 |

**Per cell**

1. Variant `schema`: in the database of `catalogConnection`, every foreign key of or into the tables of `catalogSchema` and then every table of that schema is dropped, the schema is created where missing, and the input's `schema.sql` is run with `{{schema}}` replaced by the schema's name. Batches are split on lines that hold only `GO`. The connection must name a database that is no system database. Variant `no-schema`: no database work.
2. Request: `sourceOrm` and `targetOrm` as the numbers of the API (`Dapper` 10, `NHibernate` 20, `EFCore` 30, `Hibernate` 40, `EclipseLink` 50, `MyBatis` 60), and one unit per entry of `files` with its name, its content with LF line ends and `{{schema}}` replaced by the schema's name, and its content type.
3. Content type of a file, from `lang` and the source framework: `csharp` 90, `java` 100, `xml` 30, `sql` 40, `jpql` 80, `hql` 50 for the source `NHibernate` and 80 otherwise. An entry of `files` may carry `contentType` (a name such as `SqlQuery`, or the number), which wins.
4. The reply, in the form of FORMATS 5: one `FILE: <name> | <role>` block per returned artifact, in the order returned, with the content as returned and the role being the artifact's content type (`CSharpEntity`, `CSharpQuery`, `CSharpLinqQuery`, `XML`, `SqlQuery`, `HqlQuery`, `JavaEntity`, `JavaQuery`, `JpqlQuery`). Then `REPORT:` with `model` = `tool <version>`, `contextUsed` = `database catalog: <state>` for the variant `schema`, and `assumptions` = one sentence per diagnostic record: `<Kind> (<entity>.<property>, query <q>, unit <u>, artifact <role>): <reason>`. Nothing is repaired: a bare query method is written as returned.
5. An artifact has no file name. It is named `<Entity><extension>`, or `<Role><extension>` where it belongs to no entity. A repeated name gets `-2`, `-3`. Extensions: `.cs`, `.java`, `.xml` (`.hbm.xml` for the target `NHibernate`), `.sql`, `.hql`, `.jpql`.
6. `{{schema}}` is written back into the artifacts and the assumptions where the schema's name stands as a schema: before the dot of a qualified name (`exp.Products`, `[exp].[Products]`) and alone between quotes or brackets (`Schema = "exp"`). `records.json` holds the records exactly as returned.
7. A conversion the tool refuses is `ok` with a reply that holds no `FILE:` block: an answer with no artifacts, or `400` with a problem document, whose `detail` becomes the assumption `Refused: …`.
8. With `n` > 1, `note` says whether the reply has the same bytes as the reply of the first attempt of the cell.

**The instance is checked.** The attempt is `refused` when the reported `toolVersion` is not the producer file's `version` (or that version followed by `+…`), when the variant `schema` meets the catalog state `NotConfigured` or `Unreachable`, or when the variant `no-schema` meets any state but `NotConfigured`.

**Timing.** The clock runs from just before a conversion request is sent to the last byte of its answer. The database work is outside it.

| `timings.tsv` | Value |
|---|---|
| `cell`, `attempt` | the row of the ledger |
| `firstMs` | the first conversion request of the cell. The same request is `seconds` of the ledger |
| `warmMedianMs`, `warmRuns` | median and number of the identical requests that follow |
| `catalogReadMs` | `catalogReadMilliseconds` of the first response: the time the tool spent reading the database |
| `inputBytes` | UTF-8 bytes of the unit contents sent |
| `coldMs` | with `--cold` and the three settings for the instance: the first request after the restart. That request is then also `firstMs`. Empty otherwise |

A warm request whose artifacts or records differ from the first answer is noted. One row per attempt: a repeated attempt replaces its row.

A catalog database that cannot be reached, or that rejects the schema of an input, stops the call with exit code 2. Nothing was sent, and the row stays as it was.

## Cost

| Case | `costUsd` | `costBasis` |
|---|---|---|
| `openai`, `anthropic` with `prices` | (`tokensIn` × `usdPerMillionIn` + `tokensOut` × `usdPerMillionOut`) / 1 000 000 | `list price` |
| `openai` on the channel `local` with `machine` | `seconds` × `watts` / 3 600 000 × `usdPerKwh` | `machine` |
| `client` | `total_cost_usd` as the client reports it | `list price` |
| `orm-convertor-http` with `machine` | `seconds` × `watts` / 3 600 000 × `usdPerKwh`, with `seconds` of the first request | `machine` |
| none of the above | empty | empty |

- No cache discount: `tokensIn` holds the cache-read and cache-written tokens, and all of it is priced as plain input.
- Reasoning tokens are priced as output. Both APIs count them inside `tokensOut`, so they are not added again. For a channel that reports them apart, `extra.reasoningTokensInOutput: false` adds `tokensReasoning` × `usdPerMillionOut`.
- The cost is never `billed`: the billed amount is read from the vendor's console.

## Limits

- No request is repeated by the driver. A rate limit is a `failed` row, and `--retry-failed` is a new call.
- Reasoning that a server writes into the content of the reply itself, for example between `<think>` tags, is part of the reply as received. A local server is configured to send it apart.
- The time to the first token counts streamed reasoning. A model whose reasoning is not streamed shows the wait as the time to the first token of the reply.
- The capture check knows text blocks only. A client that sends its context in another form is refused.
- The normalization of dates knows the forms listed above. Another volatile part of a client's context needs a pattern in `volatilePatterns`.
- The write-back of `{{schema}}` is by the name of the schema. A cell whose input names a schema equal to `catalogSchema` gets the placeholder in both places, and `note` says so. A name that no input uses avoids it.
- The file names of the tool's artifacts are the driver's, not the tool's.
- The tool names a query method by its own rule: the name the source gives the query (the `id` of a mapper statement, the name of a named query), spelled for the target language, and `Query` or `query` where the source names none, as a bare SQL, HQL or JPQL text and a query in code do. The driver renames nothing, so such a method does not carry the name of the item.
- `--cold` measures the first conversion after the instance answers `readyUrl`. The request to `readyUrl` itself is not a conversion.
- The schema variant of the tool runs one cell at a time on one catalog schema. Two calls on the same catalog database at once would mix their tables.

## Tests

`experiments/drivers/Attempt.Tests`, xUnit v3. No request leaves the machine.

| Area | Against |
|---|---|
| ledger file, order, history of a row, cost, normalization, placeholder | nothing |
| `openai`, `anthropic` | stub HTTP servers inside the test process that stream events |
| `client` | `StubClient`, a small console program run through `dotnet`, with the capture proxy in front of a stub server |
| `orm-convertor-http` | a stub of `/convert` that answers in the shape of the tool's response |
| database work of the variant `schema` | SQL Server LocalDB, database `ExperimentsCatalogTest`, created and dropped by the test. Skipped with a message where LocalDB is absent |
