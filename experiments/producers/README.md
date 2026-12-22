# Producers

One file per producer: `producers/<key>.json`. The file fixes the settings of the producer before the first attempt ([`METHODOLOGY.md`](../METHODOLOGY.md), 9). The ledger names a producer by its key, and the driver [`attempt`](../drivers/Attempt/README.md) reads the file.

- The name of the file is the key with `.json`.
- An API key is never in the file. The file names the environment variable that holds it. The driver refuses a file with a field named `apiKey`, `token`, `password` or the like, or with a value that looks like a key.
- A field that does not apply is left out.
- A price list is part of the file: prices per million tokens, the date, and the address they were read from.
- [`examples/`](examples/) holds one file per protocol a driver serves, with placeholder values, and two of `openai` (`api` and `local`). An example is no producer of a run. A file of `manual` is in the form of `chatgpt-web.json`.
- A key is `<vendor or model>-<channel>`: `claude-opus-5-5-api`, `chatgpt-web`. The tool's key carries its release: `orm-convertor-2-5-0-tool`.

## The producers

Every method tried before this method has a file: the channels of the runs [`PRELIMINARY.md`](../PRELIMINARY.md) lists, and the trials it names that have no record in git. So has each further model the method recommends ([`METHODOLOGY.md`](../METHODOLOGY.md), 12). A file is settings, not a result: what was tried before was tried under earlier protocols.

| Key | Channel | Protocol | Model | Tried before |
|---|---|---|---|---|
| [`orm-convertor-2-5-0-tool`](orm-convertor-2-5-0-tool.json) | `tool` | `orm-convertor-http` | the tool, release `2.5.0` | the rehearsals of this folder ran the driver against instances of the working tree, never of a release |
| [`claude-fable-5-2-api`](claude-fable-5-2-api.json) | `api` | `anthropic` | `claude-fable-5-2` | the channel `api` with Claude Fable 5.1 (2026-11-05), through the vendor's endpoint compatible with OpenAI. Fable 5.2 not tried |
| [`claude-opus-5-5-api`](claude-opus-5-5-api.json) | `api` | `anthropic` | `claude-opus-5-5` | not over the API; through Claude Code, below |
| [`claude-sonnet-5-5-api`](claude-sonnet-5-5-api.json) | `api` | `anthropic` | `claude-sonnet-5-5` | no |
| [`claude-haiku-5-5-api`](claude-haiku-5-5-api.json) | `api` | `anthropic` | `claude-haiku-5-5` | no |
| [`qwen3-5-9b-local`](qwen3-5-9b-local.json) | `local` | `openai` | Qwen3.5-9B, Q4_K_M, on llama.cpp | the pilot (2026-11-01), on the same server and weight file |
| [`claude-fable-5-2-subscription`](claude-fable-5-2-subscription.json) | `subscription` | `client` | `claude-fable-5-2` in Claude Code | Claude Code with Claude Fable 5.1 (2026-11-03), the requests captured as here |
| [`claude-opus-5-5-subscription`](claude-opus-5-5-subscription.json) | `subscription` | `client` | `claude-opus-5-5` in Claude Code | Claude Code with Claude Opus 5.5 (2026-11-06) |
| [`codex-subscription`](codex-subscription.json) | `subscription` | `manual` | what OpenAI Codex names | tried by hand, with no record in git (`PRELIMINARY.md`). No driver of this folder ran it |
| [`chatgpt-web`](chatgpt-web.json) | `web` | `manual` | what the ChatGPT frontend names | by hand in the free tier (2026-10-26), with no record in git (`PRELIMINARY.md`) |

The model files of `api` take their values from the vendor's documentation of 2026-12-17: the model ids and their output maximum from [the overview of the models](https://platform.claude.com/docs/en/about-claude/models/overview), the training data cutoff from the overview of the models, the levels of `effort` from [Effort](https://platform.claude.com/docs/en/build-with-claude/effort), the prices from [Pricing](https://platform.claude.com/docs/en/about-claude/pricing).

| Setting | Value | Reason |
|---|---|---|
| `maxTokens` | 128000 | the maximum of each of the four models ("128K tokens"; for Sonnet 5.5 the page on effort names 128,000 as its maximum) |
| `effort` | `high` for every model | every one of the four takes the five levels; `high` is the default of Fable 5.2 and Sonnet 5.5 and one level above the default `medium` of Opus 5.5 and Haiku 5.5, so the setting is written, not left to the default |
| `extra.thinking` | `{ "type": "adaptive" }` | the mode each of the four runs when the field is omitted; written so that the request says it. Fable 5.2 and Opus 5.5 reject any other mode |
| `trainingCutoff` | `2026-06` for every model | the training data cutoff the overview states for each of the four ("Jun 2026"), as a month |
| `temperature` | left out | the API version `2026-10-21` rejects it on every model; the run records the default |
| `prices` | Fable 5.2 8 / 40, Opus 5.5 4 / 20, Sonnet 5.5 2 / 10, Haiku 5.5 0.10 / 0.50 USD per million tokens in / out | Haiku 5.5 is priced by the length of the prompt: 0.50 / 2.50 for a prompt of more than 100 000 tokens, which the file holds as the tier `prices.above`. The longest prompt of a cell of 2026-12-17 has about 70 000 tokens by the estimate of four characters per token, but a request of the loop of `tools` carries the turns before it |

### The machine rate

`orm-convertor-2-5-0-tool` and `qwen3-5-9b-local` carry `machine`: 30 W and 0.2 USD per kWh. The cost of a conversion and of a local attempt is machine time × that rate ([`METHODOLOGY.md`](../METHODOLOGY.md), 8), about 0.0000017 USD a second.

- 0.2 USD per kWh is the price of electricity at the site (5 CZK per kWh).
- 30 W is an estimate of the draw of the measuring machine under load, a notebook with a processor of 15 W, not a measurement. The cost it gives is an order of magnitude.
- The runs of 2026-12-17 were made before the block was set: their rows of the tool have no cost, and their `deviations` name it.

### The local server

`qwen3-5-9b-local` needs a server the site starts before the first attempt. Its settings go into `environment` of the run manifest (METHODOLOGY 5.3), with the hardware and the processor state.

| Part | Value |
|---|---|
| weights | `Qwen3.5-9B-Q4_K_M.gguf` of `unsloth/Qwen3.5-9B-GGUF` (a quantization of `Qwen/Qwen3.5-9B`, Apache 2.0), 5 680 522 464 bytes, SHA-256 `03b74727a860a56338e042c4420bb3f04b2fec5734175f4cb9fa853daf52b7e8`. The file is not in git |
| server | `ghcr.io/ggml-org/llama.cpp:server` at `sha256:e67d88af487390098c76d7982b1761484339fa147b7e41d3c64ae1318759f78b` (build `b12030-a91eab67d`), on the CPU |
| flags | `-c 32768 -t 4 --load-mode none --jinja`, and no flag of sampling: the request carries every setting of the file (temperature, `top_p`, `top_k`, `min_p`, `presence_penalty`, `repeat_penalty`, the seed, the cap, `chat_template_kwargs` with thinking off). The settings are the model card's for its non-thinking mode (Best Practices of `Qwen/Qwen3.5-9B`, read 2026-12-20). Thinking is off and the cap is 8 192 tokens so that a run ends in about a night: on this processor the model reads about 13 tokens a second and writes about 3 (the pilot of 2026-11-01), and with thinking an attempt writes tens of thousands of tokens; the pilot's replies never needed 4 000. `presence_penalty` 1.5 is the card's means against endless repetition, which ran 12 of the pilot's 39 attempts to the cap. The context of 32 768 tokens leaves 24 576 for the prompt, at 3.5 characters a token 86 000 characters (`maxPromptCharacters`): the server's tokenizer counted 3.57 to 4.23 characters a token over the 42 prompts of the channels list, so the bound admits 36 of them, every cell of the adversarial populations and of `untranslatable` and 4 of the 10 of `external`, the longest with 21 029 tokens. The rehearsal of 2026-12-20 measured the rest (*The rehearsal of the local server*, below). |
| address | `http://127.0.0.1:8080/v1`, the file's `url` |

#### The rehearsal of the local server

On 2026-12-20, before the producer's first attempt of `runs/2026-12-17-channels`, with the flags above, over scratch runs of cells of the channels list (three attempts made to the end over two cells, a fourth stopped; not kept):

| Measured | Value |
|---|---|
| memory of the container | 6.6 GiB after the model is loaded, 7.5 GiB at most with 19 687 tokens in the context, of the 11.7 GiB of the Docker VM |
| tokens of the longest admitted prompt | 21 029 by the server's tokenizer (`cb706197e76`, 75 102 characters), with the chat template and thinking off; with the cap 29 221 of the 32 768 |
| identity | the two attempts of `c1d438ba7aa` gave byte-identical replies (3 631 tokens in, 2 691 out), on two different slots of the server |
| replies cut at the cap | one of the two cells: the excerpt `chinook-EFCore` to NHibernate wrote its files and the start of its report in about 6 200 tokens and then repeated the lines of its `assumptions` to the cap of 8 192, as in the pilot; `presence_penalty` 1.5 does not prevent it |
| speed, turbo on | reading 15 to 18 tokens a second, writing 2.1 to 2.9 (the more context, the slower); an attempt took 18 minutes with a short prompt and a short reply and 79 minutes with 11 496 tokens in and the cap reached |

By these speeds the 36 cells take about a day and a half, not the 13 hours estimated from the pilot: the replies that loop to the cap take the most of it.

In the run of 2026-12-21 (`runs/2026-12-17-channels`) the 36 attempts took 16.5 hours. The memory of the container grew with every request up to the 11.7 GiB of the VM, and the kernel ended the server three times: this build of the server keeps the states of earlier prompts in a cache of its own of up to 8 GiB (`--cache-ram`, default 8192 MiB), which `cache_prompt: false` of the request does not turn off. A server started for a later run adds `--cache-ram 0`; the cache only serves a prompt sent again, so the flag changes no reply.

The variant `tools` over this server was not tried. Whether the server streams tool calls in the form the driver reads is checked in a rehearsal before a run gives it cells of `tools`.

### To fill at the freeze

A value that could not be read from an official source or measured is not in a file. These are set, read or measured at the freeze ([`METHODOLOGY.md`](../METHODOLOGY.md), 10), in the file or in the run manifest:

| What | Where | Why it is open |
|---|---|---|
| `extra.measuredContext` | `claude-*-subscription` | measured for the version of Claude Code the run pins, with `attempt make <run> --producer <key> --measure-context`; its size goes into the manifest. The files hold the context of Claude Code 2.1.353, measured on 2026-12-19; another version of the client is measured again |
| the version of Claude Code and of Codex | run manifest, `frontend` of the ledger | pinned for the run |
| the memory the server takes, the tokens of the longest prompt, the identity of two attempts, the share of replies that loop to the cap | rehearsal of `qwen3-5-9b-local`, run manifest | measured on 2026-12-20 (*The rehearsal of the local server*, above); the share of loops of a run is in its ledger |
| `trainingCutoff` | `qwen3-5-9b-local` | its vendor states none; the summary says "not stated" |
| `extra.stopCommand`, `startCommand` and their `NoSchema` pair | `orm-convertor-2-5-0-tool` | commands of the site; without them `--cold` is refused |
| `maxTokens` | the files of `api` and `subscription` | the pages say "128K tokens". `max_tokens` of the Models API (`GET /v1/models/<id>`) is checked once |
| the prices | the files of `api` | a price holds for its date. They are read again on the day of the attempts (METHODOLOGY 8) |
| the retention of the organization | `claude-fable-5-2-*` | Fable 5.2 requires a retention of 30 days; an organization under zero data retention gets an error |
| the environment variables | the site | `ANTHROPIC_API_KEY`, `EXPERIMENTS_CLIENT_FOLDER`, `EXPERIMENTS_CATALOG_CONNECTION` |
| the model and its effort | ledger of `codex-subscription` and `chatgpt-web` | named by the client or the frontend at the time of the attempt |
| the training cutoff | `environment.json` of the package of `codex-subscription` and `chatgpt-web` | that of the model the client or the frontend names, where its vendor states one; the import writes it into `trainingCutoffs` of `run.json` |

## Adding a method

A producer can be added before the freeze, and after it with `exp run add-producer` ([`drivers/README.md`](../drivers/README.md), 1; [`METHODOLOGY.md`](../METHODOLOGY.md), 10.1).

`exp run init` and `exp run add-producer` copy the file whole into `producerSettings` of `run.json`. The run reads its settings from that copy: the summary its channel, model and price list, `attempt make` the prices and the machine rate it costs an attempt by. A later change of the file changes nothing of the run, and a change of what the request carries (any field but `note`, `prices`, `machine` and the operational fields of `extra`: the measured context, the bounds and pauses of a usage window, the time bound, the working directory) stops `attempt make` on that run: a changed request is a new key.

| Case | What it takes |
|---|---|
| a new model, or new settings, of a protocol that exists | one file `producers/<key>.json` in the form of [`examples/`](examples/) or of a file above. `attempt make <run> --producer <key> --dry-run` checks it and sends nothing |
| a method a person or another tool operates (a frontend, a client no driver serves) | one file with `"protocol": "manual"` and the operator's rules in `note`; the attempts go through a package ([`PACKAGE.md`](../PACKAGE.md)). Its rows are marked `unverified context` |
| a new protocol a driver serves | a channel class in [`drivers/Attempt/Channels`](../drivers/Attempt/Channels) (`IChannel`: settings check, preparation, one attempt), its name in `MakeCommand`, its fields in this README and in `drivers/Attempt/README.md`, tests against a stub in `Attempt.Tests`, and an example file. A protocol that cannot carry the driver's tools serves no `tools`, and `ProducerFile.ToolsProtocols` of `exp` does not name it |

## Fields of every protocol

| Field | Meaning |
|---|---|
| `key` | the key of the producer. Equal to the file name |
| `kind` | `model` or `tool` |
| `channel` | `api`, `local`, `subscription`, `web` or `tool`. Written into the ledger |
| `protocol` | `openai`, `anthropic`, `client`, `orm-convertor-http`, or `manual` for attempts a person makes |
| `note` | free text, read by no program. In a file of `manual` it holds the operator's rules, which a package shows |
| `model` | exact identifier of the model. The ledger records the identifier the channel reports |
| `version` | version or date of the model. For the tool: its released version |
| `trainingCutoff` | the training cutoff of the model as its vendor states it: a month `2026-06` or a day `2026-06-30`. Left out where none is stated. `exp run init` copies it into `trainingCutoffs` of `run.json`, and the summary splits correctness by it (METHODOLOGY 3.4) |
| `maxPromptCharacters` | the longest rendered prompt the producer takes, in characters. `exp run init` and `exp run add-producer` give it no row of a cell whose prompt is longer and list the cell in `excludedCells` of `run.json` (METHODOLOGY 3.3) |
| `prices` | `date`, `source`, `usdPerMillionIn`, `usdPerMillionOut`, and optionally `above`: `{ "inputTokens", "usdPerMillionIn", "usdPerMillionOut" }`, the prices of a request whose input tokens are above `inputTokens`, applied to that request as a whole. An attempt of `tools` prices each of its requests on its own |
| `machine` | `watts`, `usdPerKwh`: power draw of the site's machine and its price of electricity |
| `extra` | settings of the protocol, below |

## `openai`

| Field | Meaning |
|---|---|
| `url` | base address of the endpoint, up to and without `/chat/completions`: `https://…/v1`, `http://127.0.0.1:8080/v1` |
| `apiKeyVariable` | environment variable with the key. Left out for a local server without one |
| `temperature`, `maxTokens`, `seed`, `effort` | sent as `temperature`, `max_tokens`, `seed`, `reasoning_effort` where set |
| `prices` | channel `api`: the cost is tokens × prices |
| `machine` | channel `local`: the cost is machine time × machine rate |
| `extra.<field>` | any other field is merged into the request body: `"cache_prompt": false` |
| `extra.reasoningTokensInOutput` | `false` where the endpoint reports reasoning tokens outside its output tokens. Default `true` |
| `extra.timeoutSeconds` | per request. Default 3600 |
| `extra.headers` | further request headers. No credentials |
| `extra.maxToolCalls` | the bound of tool calls of one attempt of the variant `tools`, 0 to 1000. Default 10. Not sent |

## `anthropic`

| Field | Meaning |
|---|---|
| `url` | default `https://api.anthropic.com` |
| `apiKeyVariable` | environment variable with the key. Required |
| `model`, `maxTokens` | required. `maxTokens` is `max_tokens`: the maximum of the model |
| `effort` | sent as `output_config.effort` |
| `temperature` | sent where set. API version `2026-10-21` rejects it: leave it out and record the temperature as the default |
| `extra.anthropicVersion` | header `anthropic-version`. Default `2026-10-21` |
| `extra.anthropicBeta` | header `anthropic-beta`: a string or an array |
| `extra.<field>` | any other field is merged into the request body: `"thinking": { "type": "adaptive" }` |
| `extra.reasoningTokensInOutput`, `extra.timeoutSeconds`, `extra.headers`, `extra.maxToolCalls` | as for `openai` |

No `cache_control`, `tools`, `system` and `fallbacks` in `extra`: the driver refuses the file. The tools of the variant `tools` are the driver's, declared by it alone.

## `client`

| Field | Meaning |
|---|---|
| `model`, `effort`, `maxTokens` | fill `{model}`, `{effort}`, `{maxTokens}` in `args` and `environment`. With the capture, the captured request must ask for the same `model`, `max_tokens` and `output_config.effort`, and for thinking that is not off, or the attempt is refused |
| `prices` | the cost: tokens × prices as for `api`, the tokens read from and written to a cache at the plain input price. A list-price equivalent; the figure the client reports goes into `note` as `client cost` |
| `extra.thinking` | optional: `{ "type": "…" }`, the kind of thinking the captured request must carry |
| `extra.command` | the executable |
| `extra.args` | arguments of every call |
| `extra.versionArgs` | arguments that print the version. Default `["--version"]` |
| `extra.workingDirectory` | an empty folder outside any repository, with no instruction file in it or above it |
| `extra.workingDirectoryVariable` | instead: the environment variable that holds that folder, so that a file in git names no path of a machine. One of the two |
| `extra.instructionFiles` | further file names the check of the working directory refuses |
| `extra.environment` | variables to set |
| `extra.unsetEnvironment` | names to remove, `*` as a wildcard |
| `extra.keepEnvironment` | names that stay although a pattern matches |
| `extra.timeoutSeconds` | default 7200 |
| `extra.capture` | `true`: every request passes the capture proxy and is checked |
| `extra.upstream` | where the proxy forwards to. Default `https://api.anthropic.com` |
| `extra.baseUrlVariable` | default `ANTHROPIC_BASE_URL` |
| `extra.measuredContext` | hashes of the context blocks an accepted request may carry, printed by `attempt make … --measure-context` |
| `extra.volatilePatterns` | regular expressions of further volatile parts of the context |
| `extra.stopAfterAttempts`, `extra.pauseSecondsBetweenAttempts`, `extra.stopAtUtilization`, `extra.stopAtUtilizationOf` | bounds for a usage window: the most attempts of a call, the pause between two, the share at which a call stops, and that share for a window by its name |

`measuredContext` holds for one version of the client at one site. A new version of the client is measured again. A client does not serve the variant `tools`: the call stops before it sends anything.

## `orm-convertor-http`

| Field | Meaning |
|---|---|
| `url` | instance for the variants `schema`, `tools` and `docs` (the tool takes a cell of either as one of `schema`), with the path base: `http://localhost:5072/orm` |
| `version` | released version of the tool. The driver refuses an instance that reports another |
| `machine` | the cost of a conversion is its time × the machine rate |
| `extra.urlNoSchema` | instance for the variant `no-schema`, started without a catalog connection |
| `extra.catalogConnection` | ADO.NET connection string of the database the first instance reads its catalog from. It names the database. The driver drops and creates tables in it. The driver refuses a string with a password |
| `extra.catalogConnectionVariable` | instead: the environment variable that holds the connection string, for a server that needs a password |
| `extra.catalogSchema` | default `exp`. A plain identifier that no input uses as a schema name |
| `extra.warmRepeats` | default: until at least 3 requests and 1 s |
| `extra.stopCommand`, `extra.startCommand`, `extra.readyUrl` | for `--cold`, instance of `url` |
| `extra.stopCommandNoSchema`, `extra.startCommandNoSchema`, `extra.readyUrlNoSchema` | for `--cold`, instance of `urlNoSchema` |
| `extra.commandTimeoutSeconds` | for `--cold`: the longest a stop command may run. Default 120 |
| `extra.readyTimeoutSeconds` | for `--cold`: the longest the instance may take after its start command to answer the ready address. Default 120 |
| `extra.timeoutSeconds` | per request. Default 600 |

**The build of the instances.** The tool reports in `toolVersion` its version number alone (`2.5.0`), not the commit it was built from, so the driver cannot tell a build of the release tag from a build of a later tree that carries the same number. A run measures a released version ([`METHODOLOGY.md`](../METHODOLOGY.md), 9 and 10), so before the first attempt the operator:

1. checks out the tag the producer file names (`git worktree add <folder> <version>`) and publishes the application from that checkout (`dotnet publish <folder>/ORMConvertor/ORMConvertorAPI/ORMConvertorAPI.csproj -c Release -o <publish folder>`);
2. starts both instances from that publish folder, the one of `url` with the catalog connection and the one of `urlNoSchema` without it;
3. reads the informational version of the published `ORMConvertorAPI.dll`, which carries `+<commit>` after the number (PowerShell: `(Get-Item <publish folder>/ORMConvertorAPI.dll).VersionInfo.ProductVersion`), and checks that the commit is the one the tag names (`git rev-list -n 1 <version>`);
4. writes that commit into `sites` of `run.json`, beside the site.

An instance started from the working tree, or with `dotnet run`, is no measured version, whatever it reports.
