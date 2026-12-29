# attempt

The driver that makes the attempts of a run. It reads the ledger of the run, sends each waiting attempt of one producer through the producer's channel, and writes the reply and the row. It judges nothing.

It exchanges only files with the rest of this folder, in the formats of [`FORMATS.md`](../../FORMATS.md), and compiles the source files of [`../Shared/`](../Shared/) that `exp` compiles too: the feedback of a verdict, the start of a judge and the corpus of the documentation.

| Reads | Writes |
|---|---|
| `run.json` (`seed`, `producers`) | `attempts.tsv`: the columns of FORMATS 6.1 from `model` on |
| `attempts.tsv` | `attempts/<attempt>/reply.md` |
| `prompts/<prompt>.md`: the file the row names, one per cell or one per repair attempt | `attempts/<attempt>/records.json` (tool only) |
| `cells.tsv` | `attempts/<attempt>/turns.json` (variant `tools` only) |
| `producers/<key>.json` | `attempts/<attempt>/refused-<k>.md`, `.txt` |
| `inputs/<set>/<input>/` (tool, and the tool `check`) | `timings.tsv` (tool only) |
| `judge/judges.json` and the judge it names, `prompts/corpus.json`, `prompts/forbidden.txt` and `corpus/` (variant `tools` only) | `work/transcripts/`, `work/captures/`, `work/logs/`, `work/tools/`, `work/batches/` (not in git) |

## Build and test

.NET SDK 10. Packages: `Microsoft.Data.SqlClient` (the catalog database of the tool), `System.Security.Cryptography.Pkcs` (pinned above the version `Microsoft.Data.SqlClient` pulls, which has a known advisory), and for the tests xUnit v3. `packages.lock.json` beside each project pins the whole graph.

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
| `--dry-run` | checks the producer file as the channel reads it (what a request would carry, the settings of the driver; not the key, the client or the server), checks the prompts, for the tool reads the input of every waiting cell and makes its units, lists the attempts in their order, sends and writes nothing. The way to check a new producer file |
| `--retry-failed` | also makes the attempts with the status `failed`: those without a reply for a cause of the infrastructure. A reply cut by the time bound is `truncated` and is not made again |
| `--retry-refused` | also makes the attempts with the status `refused` |
| `--measure-context` | protocol `client`: one attempt whose context is printed, not judged |
| `--cold` | protocol `orm-convertor-http`: restarts the instance before the first request of every cell |
| `--producers <folder>` | producer files. Default `../../producers` of the run folder |
| `--inputs <folder>` | inputs. Default: the inputs of the commit of the run, taken out of git into `work/inputs-<12 characters of the commit>/` of the run on first use; the working tree's `../../inputs` where the run names no commit or git cannot give it, with a line that says so (drivers/README.md, *The inputs of a run*). The tool and the tool `check` read the input files from there |
| `--max-consecutive-failures <n>` | stops after n failed requests in a row. Default 3. Not applied by the protocol `anthropic-batch`, whose requests are out together |

Exit code: `0` every waiting attempt was made and counts. `3` an attempt failed, was refused, or still waits. `2` the call, the producer file or a file of the run is wrong, and nothing further was sent.

## What a call does

0. **Settings of the run.** Where `run.json` holds a copy of the producer file (`producerSettings`, written by `exp run init` and `exp run add-producer`), the cost is priced by the price list and the machine rate of that copy, and a producer file that defines another request than the copy stops the call with exit code 2 and nothing sent: every field but `note`, `prices`, `machine` and the operational fields of `extra` (`measuredContext`, `volatilePatterns`, `stopAfterAttempts`, `pauseSecondsBetweenAttempts`, `stopAtUtilization`, `stopAtUtilizationOf`, `timeoutSeconds`, `pollSeconds`, `workingDirectory`, `workingDirectoryVariable`, `keepEnvironment`, `instructionFiles`) is compared. A changed request is a new producer key.
1. **Selection.** The rows whose `producer` is the key and whose `status` is empty. A row with a status is never sent again, unless `--retry-failed` or `--retry-refused` names its status. A row that `exp repair` carried (its note begins `carried from `) was no request and is never selected. Rows of the variant `tools` stop the call with exit code 2 and nothing sent where the protocol does not serve the variant (`client`; `exp run init` and `exp run add-producer` give such a producer no row of it), and need the judges and the corpus: `judge/judges.json` is found and the judge of every waiting target is checked, and so are the files of the corpus of every waiting target, before the first request (*The variant `tools`*).
2. **Order.** Random by default: a Fisher-Yates shuffle of the waiting rows by xoshiro256**, seeded through SplitMix64. The generator is part of the program, so a seed gives the same order on every runtime. The seed is printed and written to `work/logs/`.
3. **Prompt check.** Before the first request, the SHA-256 of every waiting prompt is compared with `promptSha256`. A mismatch stops the call with exit code 2 and nothing sent. The bytes sent are the bytes the hash names. Where a checkout turned the line ends of the file into CRLF and the LF form has the recorded hash, the LF form is sent.
4. **One attempt at a time**, but for the protocol `anthropic-batch`, which sends them together (*`anthropic-batch`*). Before the request, the row gets its `startedUtc` and an empty status. After the request, the row is filled. Every write locks `attempts.tsv.lock`, reads the ledger again, changes one row, writes a temporary file and renames it. Two calls for different producers can run on one run.
5. **Stop.** After `--limit`, after `extra.stopAfterAttempts`, after the given number of failed requests in a row, or when a usage window reaches `extra.stopAtUtilization` or its own bound in `extra.stopAtUtilizationOf`. The next call continues.

The ledger is read by its header. A column the driver does not know is kept. A column of FORMATS 6.1 the file lacks is added at the end. CRLF is tolerated and kept.

### Status

| Status | When | Files |
|---|---|---|
| `ok` | the channel gave a complete reply | `reply.md` |
| `truncated` | the channel names the output cap as the stop reason (`length`, `max_tokens`), or a client asked the model to go on after it, or the time bound (`timeoutSeconds`) cut the reply after the output had begun (a first token, text or reasoning; for a client a message of the assistant, a streamed event or a count of thinking tokens): the reply is the text received, and `note` says `cut by the time bound of <n> s after the output began`. Variant `tools`: also a call past the bound of tool calls, and a request of the loop cut so, whose text (or the last text of the loop) is the reply | `reply.md` |
| `refused` | the driver did not accept the attempt: the capture check, the turn count, a name of `prompts/forbidden.txt` in the reply (any letter case), the version or the catalog state of the tool's instance, a control request | `refused-<k>.txt` with the reason, `refused-<k>.md` with the reply |
| `failed` | no reply, for a cause of the infrastructure: a status outside 2xx, an error event, a connection that broke, a stream that ended early, no output within the time bound, a client process that exits with an error, prints no result or reports an error. `note` begins with the cause (`cause: HTTP error before any output; …`, `cause: the connection; …`, `cause: no output within the time bound; …`, `cause: the client process; …`). Variant `tools`: also a request of the loop that failed so, or a tool that could not be run (the call stops) | none. A partial reply goes to `work/transcripts/` |

A failed row is the only one `--retry-failed` makes again, and it enters no share of the summary. A truncated row is judged and counts like any other: a reply cut by the time bound is a result of the producer, as one cut at the output cap.

A refusal by the model's safety classifier (`stop_reason` `refusal`) is a reply: status `ok`, the stop reason in `note`.

`reply.md` is the text as received, in UTF-8, with CRLF turned into LF and nothing else changed. Reasoning that a channel streams apart from the reply (`reasoning_content`, `thinking` blocks) is written to `work/transcripts/<attempt>.reasoning.md` and never into `reply.md`.

### Every request is accounted for

- A failed or refused request keeps its row, with `seconds`, the tokens and the cost the channel reported, and the reason in `note`.
- When such a row is made again, what it recorded moves into the head of `note`: `earlier requests: <f> failed, <r> refused, <i> interrupted, tokensIn <n>, tokensOut <n>, costUsd <x>`, and `, unknown <k>` where k of these requests have no tokens on record. The sums grow with every repetition and cover the requests with tokens; where none has any, they are written empty (`tokensIn , tokensOut , costUsd , unknown 1`), never as zero. A summary that adds up cost adds these and counts the unknown ones beside the sums.
- `interrupted` counts a request that was out when the driver was stopped: the row had a start and no status. Its tokens are unknown. A failed or refused row without tokens is unknown too.

### Ledger columns

| Column | Value |
|---|---|
| `model` | as the channel reported it. Otherwise the producer file's |
| `version` | producer file. `openai`: the server's `system_fingerprint` where the file names none. Tool: `toolVersion` of the response |
| `channel` | producer file |
| `frontend` | `attempt <version>` for a request the driver makes itself. Protocol `client`: the name of the command and the first line its version flag prints |
| `site` | `--site` |
| `startedUtc` | UTC, ISO 8601 with milliseconds, taken just before the request |
| `seconds` | monotonic clock (`Stopwatch`) from just before the request is sent to the end of the reply. Protocol `client`: around the client process, its start-up included. Tool: the first conversion request of the cell. Protocol `anthropic-batch`: empty |
| `secondsToFirstToken` | same clock, to the first streamed token of the model, reasoning included. Empty where the channel does not stream to the driver (`client`, `anthropic-batch`, tool) |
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

- Body: `model`, one `user` message whose content is the prompt, `stream: true`, `stream_options.include_usage: true`. `temperature`, `max_tokens` (or the field `extra.outputCapField` names: `max_completion_tokens` for the reasoning models of OpenAI, which reject `max_tokens`), `seed` and `reasoning_effort` only where the producer file sets `temperature`, `maxTokens`, `seed` and `effort`. No system message, and no tools outside the variant `tools`.
- Every field of `extra` is merged into the body, except the driver's own settings `reasoningTokensInOutput`, `timeoutSeconds`, `headers`, `maxToolCalls`, `outputCapField` and `reasoningField`. Example: `"cache_prompt": false` for a llama.cpp server. An `extra` that adds `tools`, `system` or a `cache_control` is refused.
- Key: `Authorization: Bearer` with the value of the environment variable `apiKeyVariable`. Without the field no key is sent.
- Read from the stream: `choices[0].delta.content` (the reply), `delta.reasoning_content` or `delta.reasoning` (transcript only), `finish_reason`, `model`, `system_fingerprint`, and `usage` of the last chunk: `prompt_tokens`, `completion_tokens`, `completion_tokens_details.reasoning_tokens`, `prompt_tokens_details.cached_tokens`.
- `finish_reason` `length` is `truncated`. A stream that ends without a `finish_reason` and without `[DONE]` is `failed`.
- Channel `local`: `note` carries the tokens per second after the first token by the driver's clock, and the server's own figure where it reports one (`timings.predicted_per_second`).

### `anthropic`

Channel `api`. `POST <url>/v1/messages`, the vendor's Messages API with streaming. `url` defaults to `https://api.anthropic.com`.

- Headers: `x-api-key` from the environment variable `apiKeyVariable`, `anthropic-version` from `extra.anthropicVersion` (default `2026-10-21`), `anthropic-beta` from `extra.anthropicBeta` where given.
- Body: `model`, `max_tokens` (required: `maxTokens`), one `user` message whose content is the prompt, `stream: true`, `output_config.effort` where `effort` is set, `temperature` where `temperature` is set. Every other field of `extra` is merged into the body, for example `thinking`.
- Not sent: a system prompt, tools outside the variant `tools`, `cache_control` markers, `fallbacks`. A producer file whose `extra` adds one of them is refused. `extra.maxToolCalls` is a setting of the driver and not sent. The model that answers is the model of the producer file.
- API version `2026-10-21` rejects `temperature`, `top_p` and `top_k`. A producer file for it leaves `temperature` out, and the run records the temperature as the default.
- Read from the stream: `message_start` (model, first usage), `content_block_delta` (`text_delta` is the reply, `thinking_delta` goes to the transcript), `message_delta` (`stop_reason`, cumulative usage), `message_stop`, `error`.
- Usage: `input_tokens`, `cache_read_input_tokens`, `cache_creation_input_tokens`, `output_tokens`, and `output_tokens_details.thinking_tokens` where the API reports it. `tokensIn` is the sum of the first three.
- `stop_reason` `max_tokens` is `truncated`. An `error` event or a stream without `message_stop` is `failed`.
- The time to the first token is the time to the first `content_block_delta` that is no signature.

### `anthropic-batch`

Channel `api-batch`. The vendor's Message Batches API: `POST <url>/v1/messages/batches`, then `GET …/<id>` every `extra.pollSeconds` until `processing_status` is `ended`, then `GET …/<id>/results`, one JSON object per line in any order.

- Each request of a batch carries the body of `anthropic` without `stream`. Headers, reasoning, usage and stop reasons are those of `anthropic`. `extra.timeoutSeconds` and `extra.speed` are refused.
- **Rounds.** The attempts of a call run at once. When each of them waits for an answer, their requests go out as one batch. An attempt without tools takes one round, an attempt of `tools` one for each of its requests. The tools run one at a time between two rounds. A round above 100 000 requests or 200 MB is sent as several batches.
- **Names.** `custom_id` is `<attempt>-r<request>`, or a hash of it where the vendor's 64 characters or its alphabet do not hold it.
- **No time.** `seconds` and `secondsToFirstToken` stay empty. `note` names every batch the attempt was in.
- A request that ended as `errored`, `expired` or `canceled` is `failed` with zero tokens, because it is not billed.
- **The record.** `work/batches/<producer>.json` holds every batch before it is sent, and beside it are the results and the results of the tools. A call that stops leaves the batch with the vendor: the next call asks for it and sends none of its requests again. A batch whose creation got no answer is looked for among the vendor's batches by its names first, and sent again only where it was not created. **Deleting the folder while a row has a start and no status loses answers that are paid for.**
- A batch the vendor rejects (a status 4xx) stops the call with exit code 2, and the rows stay as they were. One call per producer and run at a time: a second one stops with exit code 2.
- A tool that cannot be run fails its attempt and stops the call. The other attempts stay on record and go on in the next call.

### The variant `tools`

Protocols `openai`, `anthropic` and `anthropic-batch` (channels `api`, `api-batch` and `local`). The request declares the tools of the driver, the model calls them on its own, and the driver runs the loop. The tool's driver takes a cell of `tools` as one of `schema`, and so a cell of `few-shot` and of `docs`, which for every other channel are one request with its prompt. The protocol `client` does not serve the variant (exit code 2, nothing sent), neither does a package, and neither does a producer whose file has `"servesTools": false`.

| Tool | Argument | What the driver does | Result |
|---|---|---|---|
| `check` | `reply`: a whole reply document in the form of the answer | writes it as `reply.md` of a scratch attempt folder `work/tools/<attempt>-check-<k>/`, starts the judge of the target from `judge/judges.json` as `exp judge` does, with `--normalize`, the verdict `work/tools/<attempt>-check-<k>.normalized.json` and the work folder `work/tools/judge`; where the settings say `batch` (both judges), as a batch of that one line, `work/tools/<attempt>-check-<k>.batch.tsv` | the feedback of the verdict (FORMATS 6.4), nothing of the reference |
| `search_documentation` | `query`: the words to search for | ranks the passages of the corpus of the target of the cell for the words as one part, as `exp corpus search` does (FORMATS 4.1, `Shared/CorpusIndex.cs`), and takes the best within 6 000 characters, skipping a passage that holds a name of `prompts/forbidden.txt` | `Passages of the <title of the documentation>, the best match first:` and the excerpts, each with its source and headings; that no passage matches; that no documentation of the target is available, where the corpus has none; that the call carries no `query` |

- The tools are the list `ToolList.All` in `Channels/Tools.cs`: a name, a description, the JSON schema of the arguments and a function from the arguments to the text of the result. A tool is added there, and named in the template. Every attempt of the variant is offered every tool.
- The judges are found in the folder `EXPERIMENTS_ROOT` names, or in the first folder that holds `judge/judges.json` above the inputs, the run, the current folder and the program. The judge starts from that folder, with the paths under it relative to it. Its output goes to `<verdict>.log`. A judge that is missing (a file it `requires`) stops the call before the first request, exit code 2.
- The corpus is found in the same folder: `prompts/corpus.json` and the files under `corpus/` that `exp corpus fetch` downloads. Before the first request the driver checks that the manifest has the SHA-256 `run.json` records under `corpus`, where it records one, and that every file of every waiting target is there with the SHA-256 of the manifest. Otherwise the call stops with exit code 2 and nothing sent. A target the corpus has no documentation of needs no file.
- **The loop.** Requests until the model answers without a tool call. The text of that answer is `reply.md`. Each call is run in its order and its result goes back in the next request.
- **The bound.** `extra.maxToolCalls` (default 10, 0 to 1000) counts every call. The result of the call that reaches it ends with the sentence that no call is left. A further call of the same turn is not run and gets that sentence as its result. A turn after that which still calls ends the attempt: `truncated`, with the text the model last wrote as `reply.md`, and the bound named in `note`.
- A turn that stops at the output cap ends the attempt as `truncated`, with its text. The output cap of every request is `maxTokens`.
- A call to an unknown tool, or with arguments that are no JSON object, gets a result that says so. It counts towards the bound.
- A tool that cannot be run (the judge ends with another exit code than 0 or writes no verdict) fails the attempt and stops the call. A request of the loop that fails fails the attempt.
- **The row.** One row per attempt. The tokens are the sums over the requests and the cost is computed from the sums. `seconds` is the whole loop, the tools included, `secondsToFirstToken` that of the first request, `startedUtc` the start of the first. `note` begins with `requests <n>, check <k>, search_documentation <m>, tool seconds <x>`: the requests, and the calls of every tool by its name.
- **The turns.** `attempts/<attempt>/turns.json` (FORMATS 6.4) keeps every turn and every result, because they cannot be produced again. A failed attempt has them in `work/transcripts/<attempt>.turns.json`. Every request body goes to `work/transcripts/<attempt>.request-<i>.json`, the streams to `work/transcripts/<attempt>.stream.txt`.

| | `openai` | `anthropic` |
|---|---|---|
| Declared | `tools`: `{ type: function, function: { name, description, parameters } }` | `tools`: `{ name, description, input_schema }` |
| A call streams as | `delta.tool_calls[]` under its `index`: `id`, `function.name`, then fragments of `function.arguments`. `finish_reason` `tool_calls` | a block `tool_use` (`content_block_start` with `id` and `name`), then `input_json_delta` fragments of `partial_json`. `stop_reason` `tool_use` |
| Sent back | the assistant message (`content`, or null, and `tool_calls` with the arguments as received), then one message `{ role: tool, tool_call_id, content }` per result | the assistant turn with every block as it came, in its order: `thinking` with its `signature`, `redacted_thinking`, `text`, `tool_use` with `input` as the parsed arguments. Then one user message of `tool_result` blocks (`tool_use_id`, `content`). An empty text block is left out |
| Reasoning | sent back where `extra.reasoningField` names the field of the assistant message that takes it (`reasoning` or `reasoning_content`): the reasoning of the turn, as it streamed. Not sent back otherwise | thinking blocks sent back unchanged |

A call without an identifier gets `call_<request>_<index>` (`openai`) or `toolu_<request>_<index>` (`anthropic`). A name that streams once is kept; a call whose `content_block_start` carries the whole `input` takes it as the arguments.

### `client`

Channel `subscription`. One call of a command-line client per attempt, described by `extra`.

| `extra` | Meaning |
|---|---|
| `command` | the executable: a path, or a name looked up on `PATH` |
| `args` | array of arguments. `{model}`, `{effort}` and `{maxTokens}` are replaced by the fields of the producer file |
| `versionArgs` | arguments that make the client print its version. Default `["--version"]` |
| `workingDirectory` | the folder the client runs in |
| `workingDirectoryVariable` | instead: the environment variable that holds that folder, so that a producer file in git names no path. One of the two |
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
| `stopAtUtilizationOf` | the same share for a window by its name, which takes precedence: `{ "five_hour": 0.85 }` |

- **Working directory.** Checked before the client is asked for its version and before every attempt: it exists, it is empty, and neither it nor any folder above it holds `.git`, `AGENTS.md`, a Markdown file whose name begins with the name of the command in capitals (the instruction file a client reads on its own), or a name of `instructionFiles`. Otherwise the call stops with exit code 2 and the client does not run.
- **The call.** The prompt bytes go to the standard input. The clock runs around the process. A client that does not finish within `timeoutSeconds` is stopped with its process tree, and what it printed is read: where the output had begun, the attempt is `truncated` with the text of the messages of the assistant it printed and the usage of the last of them; otherwise it is `failed` (`cause: no output within the time bound`).
- **The result.** The standard output is read as one JSON object, a JSON array of events, or one JSON event per line. The result is the event of the type `result`: `result` (the reply), `is_error` (`failed`, with `subtype` and `api_error_status` in `note`), `num_turns` (other than 1: `refused`, the turns after the output cap aside), `stop_reason` (`max_tokens`: `truncated`), `usage` (`input_tokens`, `cache_read_input_tokens`, `cache_creation_input_tokens`, `output_tokens`, `output_tokens_details.thinking_tokens`), `total_cost_usd`, `modelUsage`.
- **The output cap.** Claude Code names no stop reason where a reply reaches the cap: it asks the model to go on by itself, in a message marked `isSynthetic` that begins `Output token limit hit`. Such an attempt is `truncated`: the reply is the text before the first such message, the capture check judges the first request, and as many further requests are expected as the client announced. `note` says `cut at the output cap`; `seconds`, the tokens and the cost are of the whole call.
- **Cost.** `costUsd` is computed from the tokens by the price list of the producer as for the channel `api`: every input token, those read from and written to a cache included, at the plain input price, and the output tokens at the output price, without the cache pricing the client applies. `costBasis` is `list price`; the summary calls it a list-price equivalent, because a subscription bills none. It is never `billed`. The figure the client reports itself (`total_cost_usd`, with its cache pricing) stands in `note` as `client cost <x>`.
- **Usage windows.** Every `utilization` the output states is written to `note` with the name of its window. The share an event states for the window it is about goes under the name of that window (`rateLimitType`). With `stopAtUtilization` the call stops once a window is at the bound, with `stopAtUtilizationOf` at the bound of that window. A window the client lists under `others`, a scope the request did not draw on (the weekly window of another model), is written with `(not of this call)` and stops nothing.
- **Frontend.** The client is asked for its version once per call. `frontend` is the name of the command and the first line of the answer.

#### The capture check

With `capture: true` the driver starts a reverse proxy on `127.0.0.1` for each attempt, on a free port, and gives the client its address in `baseUrlVariable`. The proxy forwards every request unchanged to `upstream` and streams the answer back chunk by chunk. It keeps the method, the path and the body of each request in `work/captures/<attempt>.json`. Headers are not kept: they carry the credentials of the account. The capture is written under `work/` and nowhere else.

An attempt is accepted only when all of these hold:

1. Exactly one request went to the model (a `POST` whose path ends with `/messages`), beside those the client announced after the output cap (*The output cap*).
2. A text block of a `user` message equals the prompt. Both sides are compared with LF line ends and without surrounding white space.
3. The request carries no tools and no MCP servers.
4. Every message has the role `user` or `system`, and every block is text.
5. Every other text block (the blocks of `system`, reminders beside the prompt, an environment section) has, after normalization, a SHA-256 listed in `measuredContext`.
6. The request asks for what the producer settings set: `model` equal to `model`, `max_tokens` equal to `maxTokens`, `output_config.effort` equal to `effort`, and `thinking.type` equal to `extra.thinking.type` where the settings name one, or not absent and not `disabled` where they set an effort. A client that falls back to another model or setting does not stand for the producer.
7. No other request carries `messages` (a second completion whose tokens the usage of the reply may not hold), a count of tokens (`…/count_tokens`) aside.

Normalization of a block: CRLF to LF. The working directory, in the forms a client writes it, becomes `<cwd>`. E-mail addresses become `<email>`. Dates (ISO with or without a time, `8/12/2026`, `8. 12. 2026`, `December 8, 2026`, `8 Dec 2026`) become `<date>`. Matches of `volatilePatterns` become `<volatile>`. Surrounding white space is trimmed. The hash is over the UTF-8 bytes of the result.

A rejected attempt has the status `refused`, the reasons in `note` and in `refused-<k>.txt`, and its tokens and cost in the row. An accepted one has `capture accepted: 1 request, <n> context blocks, <m> characters` in `note`, and, where the client sent other requests, their method and path: Claude Code sends `HEAD /api/hello`, with no body and no model, before the request to the model. Without `capture` the row carries `unverified context`.

`--measure-context` makes one attempt, prints every block beside the prompt (place, size, hash, normalized text) and the line `"measuredContext": [...]` for the producer file, and writes the same to `work/captures/<attempt>.context.json`. The attempt is a control request: its row is `refused` with its tokens and cost, and `--retry-refused` makes it again once the producer file holds the hashes. The size of the measured context goes into the run manifest by hand.

### `orm-convertor-http`

Channel `tool`, kind `tool`. `POST <instance>/convert` of a running instance of the tool, one cell at a time. The prompt is not used: the tool gets the files of the input.

| Field | Meaning |
|---|---|
| `url` | the instance for the variants `schema`, `few-shot`, `tools`, `docs` and `caution`, with its path base: `http://localhost:5072/orm` |
| `version` | the released version. The instance must report it |
| `machine` | `watts`, `usdPerKwh`: the machine rate of the cost |
| `extra.urlNoSchema` | the instance for the variant `no-schema`: one with no catalog database |
| `extra.catalogConnection` | ADO.NET connection string of the database the first instance reads its catalog from. The driver owns that database. A string with a password is refused |
| `extra.catalogConnectionVariable` | instead: the environment variable that holds the connection string |
| `extra.catalogSchema` | the schema the tables of a cell are created in. Default `exp` |
| `extra.wholeFiles` | `true`: the request asks for every query as a whole source file (`wholeFiles` of the conversion request, from the release `2.5.1`). Left out: the field is not sent, and a query comes as a bare method |
| `extra.warmRepeats` | number of warm requests. Default: until at least 3 requests and at least 1 s in total |
| `extra.stopCommand`, `extra.startCommand`, `extra.readyUrl` | for `--cold`: how the instance of `url` is stopped and started, and the address that answers 2xx once it is up. A command is an array (executable and arguments) or a string for the shell |
| `extra.stopCommandNoSchema`, `extra.startCommandNoSchema`, `extra.readyUrlNoSchema` | the same for the instance of `urlNoSchema` |
| `extra.commandTimeoutSeconds` | for `--cold`: how long the stop command may run. Default 120 |
| `extra.readyTimeoutSeconds` | for `--cold`: how long after the start command the instance may take to answer `readyUrl`. Default 120 |
| `extra.timeoutSeconds` | per request. Default 600 |

**Per cell**

1. Variant `schema`, and `few-shot`, `tools`, `docs` and `caution`, which the tool takes as `schema` (the same request to the same instance; the tool reads no prompt): in the database of `catalogConnection`, every foreign key of or into the tables of `catalogSchema` and then every table of that schema is dropped, the schema is created where missing, and the input's `schema.sql` is run with `{{schema}}` replaced by the schema's name. Batches are split on lines that hold only `GO`. The connection must name a database that is no system database. Variant `no-schema`: no database work.
2. Request: `sourceOrm` and `targetOrm` as the numbers of the API (`Dapper` 10, `NHibernate` 20, `EFCore` 30, `Hibernate` 40, `EclipseLink` 50, `MyBatis` 60), and one unit per entry of `files` with its name, its content with LF line ends and `{{schema}}` replaced by the schema's name, and its content type. With `extra.wholeFiles` also `wholeFiles: true`.
3. Content type of a file, from `lang` and the source framework: `csharp` 90, `java` 100, `xml` 30, `sql` 40, `jpql` 80, `hql` 50 for the source `NHibernate` and 80 otherwise. An entry of `files` may carry `contentType` (a name such as `SqlQuery`, or the number), which wins.
4. The reply, in the form of FORMATS 5: one `FILE: <name> | <role>` block per returned artifact, in the order returned, with the content as returned and the role being the artifact's content type (`CSharpEntity`, `CSharpQuery`, `CSharpLinqQuery`, `XML`, `SqlQuery`, `HqlQuery`, `JavaEntity`, `JavaQuery`, `JpqlQuery`). Then `REPORT:` with `model` = `tool <version>`, `contextUsed` = `database catalog: <state>` for the variants `schema`, `few-shot`, `tools` and `docs`, and `assumptions` = one sentence per diagnostic record: `<Kind> (<entity>.<property>, query <q>, unit <u>, artifact <role>): <reason>`. Nothing is repaired: a query is written as returned, a whole file or a bare method.
5. An artifact has no file name. It is named `<Entity><extension>`; with `extra.wholeFiles` a query that declares a public type `<Type><extension>`, the name a Java compiler demands of its file; any other `<Role><extension>`. A repeated name gets `2`, `3` before the extension (`JavaQuery2.java`), so that the name stays an identifier a judge can name a wrapper class after. Extensions: `.cs`, `.java`, `.xml` (`.hbm.xml` for the target `NHibernate`), `.sql`, `.hql`, `.jpql`.
6. `{{schema}}` is written back into the artifacts and the assumptions where the schema's name stands as a schema: before the dot of a qualified name (`exp.Products`, `[exp].[Products]`) and alone between quotes or brackets (`Schema = "exp"`). `records.json` holds the records exactly as returned.
7. A conversion the tool refuses is `ok` with a reply that holds no `FILE:` block: an answer with no artifacts, or `400` with a problem document, whose `detail` becomes the assumption `Refused: …`.
8. With `n` > 1, `note` says whether the reply has the same bytes as the reply of the first attempt of the cell.

**The instance is checked.** The attempt is `refused` when the reported `toolVersion` is not the producer file's `version` (or that version followed by `+…`), when the variant `schema`, `few-shot`, `tools`, `docs` or `caution` meets the catalog state `NotConfigured` or `Unreachable`, or when the variant `no-schema` meets any state but `NotConfigured`. `version` of the ledger is `toolVersion` as reported. The tool reports its version number without the commit it was built from, so the check cannot tell a build of the release tag from a build of a later tree with the same number: which build answers is the operator's to ensure ([`producers/README.md`](../../producers/README.md)).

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
| `openai`, `anthropic`, `anthropic-batch` with `prices` | (`tokensIn` × `usdPerMillionIn` + `tokensOut` × `usdPerMillionOut`) / 1 000 000, at the prices of `prices.above` where the request has more input tokens than its `inputTokens`. An attempt of `tools`: the sum of its requests, each priced so on its own | `list price` |
| `openai` on the channel `local` with `machine` | `seconds` × `watts` / 3 600 000 × `usdPerKwh` | `machine` |
| `client` with `prices` | as `anthropic`, from the tokens the client reports; `total_cost_usd` of the client goes into `note` as `client cost` | `list price` (a list-price equivalent) |
| `orm-convertor-http` with `machine` | `seconds` × `watts` / 3 600 000 × `usdPerKwh`, with `seconds` of the first request | `machine` |
| none of the above | empty | empty |

- No cache discount: `tokensIn` holds the cache-read and cache-written tokens, and all of it is priced as plain input.
- Reasoning tokens are priced as output. Both APIs count them inside `tokensOut`, so they are not added again. For a channel that reports them apart, `extra.reasoningTokensInOutput: false` adds `tokensReasoning` × `usdPerMillionOut`.
- The cost is never `billed`: the billed amount is read from the vendor's console.

## Limits

- No request is repeated by the driver. A rate limit is a `failed` row, and `--retry-failed` is a new call.
- Every reply is read for the names of `prompts/forbidden.txt` of the folder of the experiments (two levels above the run), in any letter case, before it is stored: a reply that holds one is `refused`.
- Reasoning that a server writes into the content of the reply itself, for example between `<think>` tags, is part of the reply as received. A local server is configured to send it apart.
- The time to the first token counts streamed reasoning. A model whose reasoning is not streamed shows the wait as the time to the first token of the reply.
- The capture check knows text blocks only. A client that sends its context in another form is refused.
- The normalization of dates knows the forms listed above. Another volatile part of a client's context needs a pattern in `volatilePatterns`.
- The write-back of `{{schema}}` is by the name of the schema. A cell whose input names a schema equal to `catalogSchema` gets the placeholder in both places, and `note` says so. A name that no input uses avoids it.
- The file names of the tool's artifacts are the driver's, not the tool's.
- The tool names a query method by its own rule, spelled for the target language: the name the source gives the query (the method of a query in code, the `id` of a mapper statement, the name of a named query), and the name of the source file where the source names none, as a bare SQL, HQL or JPQL text does. A statement `id` that two mapper namespaces of one input declare is named after the last segments of its namespace (`orderMapperFindAll`); no input of the folder has one. A source method named `Query` keeps that name, and several of them in one input are numbered (`Query05`). The driver renames nothing, so such a method does not carry the name of the item.
- `--cold` measures the first conversion after the instance answers `readyUrl`. The request to `readyUrl` itself is not a conversion. The stop command is waited for, at most `extra.commandTimeoutSeconds`. The start command is not waited for and is started detached, without the console and the output handles of the driver (on Windows through the shell in a hidden window, elsewhere with its standard streams on `/dev/null`), so that a caller that reads the output of the driver does not wait for the restarted instance. A start command that should keep a log writes it itself.
- The schema variant of the tool runs one cell at a time on one catalog schema. Two calls on the same catalog database at once would mix their tables.
- The loop of the variant `tools` ran against stub servers only. The wire forms of the table in *The variant `tools`* are those the stubs speak. A server that streams a tool call in another form gives a call without arguments, which the model is told.
- The tool `check` judges one reply at a time, and its time is in `seconds`. A judge in a container (the Java judge) starts its container for every call.
- The tool `search_documentation` finds passages by their words, not by their meaning, and a query in the words of another framework or language finds little. The corpus of a target is read and cut into passages once per call of the driver, at its first use.

## Tests

`experiments/drivers/Attempt.Tests`, xUnit v3. No request leaves the machine.

| Area | Against |
|---|---|
| ledger file, order, history of a row, cost, normalization, placeholder | nothing |
| `openai`, `anthropic` | stub HTTP servers inside the test process that stream events |
| `anthropic-batch` | a stub of the Message Batches API: rounds, results out of order, the loop of `tools`, a call that ended before its batch, a batch whose creation got no answer, requests without a reply. The vendor's API has answered none of its requests |
| `client` | `StubClient`, a small console program run through `dotnet`, with the capture proxy in front of a stub server |
| `orm-convertor-http` | a stub of `/convert` that answers in the shape of the tool's response |
| database work of the variant `schema`, and cells of `few-shot`, `tools`, `docs` and `caution` taken as ones of `schema` | SQL Server LocalDB, database `ExperimentsCatalogTest`, created and dropped by the test. Skipped with a message where LocalDB is absent |
| the variant `tools` | the stub servers of both protocols, streaming calls of both tools, a stub of the start of the judge that writes a verdict, and a corpus of two files written by the test. The refusals of `client`, of a judge that is not built, and of a corpus that is missing, changed or not the run's |
