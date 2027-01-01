# Producers

One file per producer: `producers/<key>.json`. The file fixes the settings of the producer before the first attempt ([`METHODOLOGY.md`](../METHODOLOGY.md), 9). The ledger names a producer by its key, and the driver [`attempt`](../drivers/Attempt/README.md) reads the file.

- The name of the file is the key with `.json`.
- An API key is never in the file. The file names the environment variable that holds it. The driver refuses a file with a field named `apiKey`, `token`, `password` or the like, or with a value that looks like a key.
- A field that does not apply is left out.
- A price list is part of the file: prices per million tokens, the date, and the address they were read from.
- [`examples/`](examples/) holds one file per protocol a driver serves, with placeholder values, and two of `openai` (`api` and `local`). An example is no producer of a run. A file of `manual` is in the form of `chatgpt-web.json`.
- A key is `<vendor or model>-<channel>`: `claude-opus-5-5-api`, `chatgpt-web`. The tool's key carries its release: `orm-convertor-2-5-1-tool`.

## The producers

Every method tried before this method has a file: the channels of the runs [`PRELIMINARY.md`](../PRELIMINARY.md) lists, and the trials it names that have no record in git. So has each further model the method recommends ([`METHODOLOGY.md`](../METHODOLOGY.md), 12). A file is settings, not a result: what was tried before was tried under earlier protocols.

| Key | Channel | Protocol | Model | Tried before |
|---|---|---|---|---|
| [`orm-convertor-2-5-1-tool`](orm-convertor-2-5-1-tool.json) | `tool` | `orm-convertor-http` | the tool, release `2.5.1`, its queries as whole files (`extra.wholeFiles`) | no |
| [`orm-convertor-check-tool`](orm-convertor-check-tool.json) | `tool` | `orm-convertor-http` | the tool built from the working tree by `tool/check.compose.yml`: for a check in a rehearsal, never a measured version | no |
| [`orm-convertor-2-5-0-tool`](orm-convertor-2-5-0-tool.json) | `tool` | `orm-convertor-http` | the tool, release `2.5.0`: the producer of the runs of version 1 | in the three runs of version 1 |
| [`claude-fable-5-2-api`](claude-fable-5-2-api.json) | `api` | `anthropic` | `claude-fable-5-2` | the channel `api` with Claude Fable 5.1 (2026-11-05), through the vendor's endpoint compatible with OpenAI. Fable 5.2 not tried |
| [`claude-opus-5-5-api`](claude-opus-5-5-api.json) | `api` | `anthropic` | `claude-opus-5-5` | not over the API; through Claude Code, below |
| [`claude-sonnet-5-5-api`](claude-sonnet-5-5-api.json) | `api` | `anthropic` | `claude-sonnet-5-5` | no |
| [`claude-haiku-5-5-api`](claude-haiku-5-5-api.json) | `api` | `anthropic` | `claude-haiku-5-5` | no |
| [`claude-fable-5-2-api-batch`](claude-fable-5-2-api-batch.json) | `api-batch` | `anthropic-batch` | `claude-fable-5-2` | no: no request was sent with the file |
| [`claude-sonnet-5-5-api-batch`](claude-sonnet-5-5-api-batch.json) | `api-batch` | `anthropic-batch` | `claude-sonnet-5-5` | no: no request was sent with the file |
| [`claude-haiku-5-5-api-batch`](claude-haiku-5-5-api-batch.json) | `api-batch` | `anthropic-batch` | `claude-haiku-5-5` | no: no request was sent with the file |
| [`claude-opus-5-6-api-batch`](claude-opus-5-6-api-batch.json) | `api-batch` | `anthropic-batch` | `claude-opus-5-6` | not over the API; through Claude Code, below |
| [`gpt-6-2-sol-api`](gpt-6-2-sol-api.json) | `api` | `openai` | `gpt-6.2-sol` | no: no request was sent with the file |
| [`deepseek-v4-1-flash-1214-api`](deepseek-v4-1-flash-1214-api.json) | `api` | `openai` | DeepSeek V4.1 Flash 1214, published weights, through OpenRouter on one host | no: no request was sent with the file |
| [`qwen4-35b-a3b-api`](qwen4-35b-a3b-api.json) | `api` | `openai` | Qwen4-35B-A3B, published weights, through OpenRouter on one host | no: no request was sent with the file |
| [`qwen3-5-9b-local`](qwen3-5-9b-local.json) | `local` | `openai` | Qwen3.5-9B, Q4_K_M, on llama.cpp | the pilot (2026-11-01), on the same server and weight file |
| [`qwen3-5-9b-local-64k`](qwen3-5-9b-local-64k.json) | `local` | `openai` | the same, with twice the context and the cap | `qwen3-5-9b-local` in `runs/2026-12-17-channels` |
| [`claude-fable-5-2-subscription`](claude-fable-5-2-subscription.json) | `subscription` | `client` | `claude-fable-5-2` in Claude Code | Claude Code with Claude Fable 5.1 (2026-11-03), the requests captured as here |
| [`claude-opus-5-5-subscription`](claude-opus-5-5-subscription.json) | `subscription` | `client` | `claude-opus-5-5` in Claude Code | Claude Code with Claude Opus 5.5 (2026-11-06) |
| [`claude-opus-5-6-subscription`](claude-opus-5-6-subscription.json) | `subscription` | `client` | `claude-opus-5-6` in Claude Code | no; `claude-opus-5-5-subscription` in `runs/2026-12-17-channels` |
| [`claude-opus-5-6-subscription-low`](claude-opus-5-6-subscription-low.json), [`-medium`](claude-opus-5-6-subscription-medium.json), [`-max`](claude-opus-5-6-subscription-max.json) | `subscription` | `client` | `claude-opus-5-6` in Claude Code at another effort | no; the settings of `claude-opus-5-6-subscription` but for `effort` |
| [`codex-subscription`](codex-subscription.json) | `subscription` | `manual` | what OpenAI Codex names | tried by hand, with no record in git (`PRELIMINARY.md`). No driver of this folder ran it |
| [`gpt-6-2-sol-subscription-xhigh`](gpt-6-2-sol-subscription-xhigh.json) | `subscription` | `manual` | `gpt-6.2-sol` at the effort `xhigh` in OpenAI Codex, by the operator's word | no: written when an open package came back from another site, made with the client in place of a chat |
| [`chatgpt-web`](chatgpt-web.json) | `web` | `manual` | what the ChatGPT frontend names | by hand in the free tier (2026-10-26), with no record in git (`PRELIMINARY.md`) |

The files of the Anthropic models of `api` take their values from the vendor's documentation of 2026-12-17: the model ids and their output maximum from [the overview of the models](https://platform.claude.com/docs/en/about-claude/models/overview), the training data cutoff from the overview of the models, the levels of `effort` from [Effort](https://platform.claude.com/docs/en/build-with-claude/effort), the prices from [Pricing](https://platform.claude.com/docs/en/about-claude/pricing).

| Setting | Value | Reason |
|---|---|---|
| `maxTokens` | 128000 | the maximum of each of the four models ("128K tokens"; for Sonnet 5.5 the page on effort names 128,000 as its maximum) |
| `effort` | `high` for every model | every one of the four takes the five levels; `high` is the default of Fable 5.2 and Sonnet 5.5 and one level above the default `medium` of Opus 5.5 and Haiku 5.5, so the setting is written, not left to the default |
| `extra.thinking` | `{ "type": "adaptive" }` | the mode each of the four runs when the field is omitted; written so that the request says it. Fable 5.2 and Opus 5.5 reject any other mode |
| `trainingCutoff` | `2026-06` for every model | the training data cutoff the overview states for each of the four ("Jun 2026"), as a month |
| `temperature` | left out | the API version `2026-10-21` rejects it on every model; the run records the default |
| Claude Opus 5.6 (`claude-opus-5-6-subscription`) | `maxTokens` 128000, `effort` `high`, `trainingCutoff` `2026-10`, prices 4 / 20 | read from the same pages on 2026-12-25: the output maximum "128K tokens", the training data cutoff "Oct 2026", the default effort `medium`, so `high` is written as for the others. `claude-opus-5-6-subscription-low`, `-medium` and `-max` differ from it in `effort` alone (METHODOLOGY 9). `claude-opus-5-6-api-batch` has the same values with the prices for batches, 2 / 10, read on 2026-12-31 |
| `prices` | Fable 5.2 8 / 40, Opus 5.5 4 / 20, Sonnet 5.5 2 / 10, Haiku 5.5 0.10 / 0.50 USD per million tokens in / out | Haiku 5.5 is priced by the length of the prompt: 0.50 / 2.50 for a prompt of more than 100 000 tokens, which the file holds as the tier `prices.above`. The longest prompt of a cell of 2026-12-17 has about 70 000 tokens by the estimate of four characters per token, but a request of the loop of `tools` carries the turns before it |

### The second vendor

`gpt-6-2-sol-api` is a model of OpenAI, so that a result over the models of one vendor can be told from a result over models (METHODOLOGY 11, 12). Its values were read on 2026-12-22 from the vendor's documentation (`developers.openai.com/api/docs`):

| Setting | Value | Source and reason |
|---|---|---|
| `model` | `gpt-6.2-sol` | [the page of the model](https://developers.openai.com/api/docs/models/gpt-6.2-sol): Chat Completions with streaming, 1 050 000 tokens of context. The one model of the vendor at the price of Claude Sonnet 5.5 |
| `maxTokens`, `extra.outputCapField` | 128 000 as `max_completion_tokens` | the page of the model; reasoning models reject `max_tokens`, and the cap holds the reasoning too |
| `effort` | `high` | as for every model of a vendor that takes it (METHODOLOGY 9); the default is `medium` |
| `temperature` | left out | the vendor's guide of the model says to omit it |
| `trainingCutoff` | `2026-06-01` | the page of the model |
| `prices` | 2 / 10 USD per million tokens in / out, 4 / 15 for a request above 272 000 input tokens | [Pricing](https://developers.openai.com/api/docs/pricing) |
| `extra.prompt_cache_options` | `{ "mode": "explicit" }` | [Prompt caching](https://developers.openai.com/api/docs/guides/prompt-caching): without a breakpoint the request uses no cache, so no cache write is billed at a higher rate |
| `servesTools` | `false` | the vendor offers this model tool calls over its Responses API alone, which no driver serves |

### Published weights over an API

`deepseek-v4-1-flash-1214-api` and `qwen4-35b-a3b-api` are models whose weights are published, served by a host a reviewer can name or replace by a download. Both go through OpenRouter (`https://openrouter.ai/api/v1`, the key in `OPENROUTER_API_KEY`), which forwards a request to one of many hosts unless the request pins one. Their values were read on 2026-12-30.

| Setting | `deepseek-v4-1-flash-1214-api` | `qwen4-35b-a3b-api` | Source and reason |
|---|---|---|---|
| `model` | `deepseek/deepseek-v4.1-flash-1214` | `qwen/qwen4-35b-a3b` | the identifiers of OpenRouter; the first carries the date of the build, the second has one build |
| `version` | `deepseek-ai/DeepSeek-V4.1-Flash-1214` (MIT) | `Qwen/Qwen4-35B-A3B` (Apache 2.0) | the repository of the weights on Hugging Face. No host states which commit it serves; the commit of the day is in `note` |
| `extra.provider` | `only` `deepinfra/fp8` | `only` `coreweave/bf16` | the list of endpoints of the model (`/api/v1/models/<model>/endpoints`): one host at the precision the weights are published in. `allow_fallbacks: false` forbids another host, `require_parameters: true` a host that would drop a parameter of the request ([Provider Routing](https://openrouter.ai/docs/guides/routing/provider-selection)) |
| sampling | `temperature` 1.0, `top_p` 1.0 | `temperature` 1.0, `top_p` 0.95, `top_k` 20, `presence_penalty` 0, `repetition_penalty` 1 | what each model card recommends, for Qwen4 in its thinking mode (METHODOLOGY 9). The card's `min_p` 0 is not sent: the endpoint does not list it, and 0 turns it off |
| `effort` | `high` | `high` | the default of both models, written so that the request says it |
| `maxTokens` | 393 216 | 393 216 | reasoning and answer together: the maximum the endpoint of DeepSeek lists (its card asks for at least 256K), and the 262 144 and 131 072 the card of Qwen4 suggests for the two |
| `seed`, `trainingCutoff` | left out | left out | no seed, so the attempts of a cell differ; neither vendor states a cutoff |
| `extra.reasoningField` | `reasoning` | `reasoning` | a model that reasons between its tool calls gets its reasoning back in a loop of `tools`: the vendor's guide of DeepSeek demands it, Qwen4 keeps it by default ([Reasoning Tokens](https://openrouter.ai/docs/guides/best-practices/reasoning-tokens)) |
| `prices` | 0.098 / 0.294 | 0.06 / 0.36 | USD per million tokens in / out of the pinned endpoint, from the list of endpoints. OpenRouter charges a fee on a purchase of credits, which no row of a ledger holds |

- The pin is a host, a precision and a model identifier, not a commit of the weights. A run records the host that answered in the raw stream of every request (`work/transcripts/`, not in git), and its manifest names the endpoint.
- A host can drop a model within months. A later repetition is then the same weights at another host, a new producer key.
- What a request to the endpoint really takes is unknown until the rehearsal: the output cap as served, the tokens of reasoning, the form of a streamed tool call.

### The machine rate

The files of the tool and both files of Qwen3.5-9B carry `machine`: 30 W and 0.2 USD per kWh. The cost of a conversion and of a local attempt is machine time × that rate ([`METHODOLOGY.md`](../METHODOLOGY.md), 8), about 0.0000017 USD a second.

- 0.2 USD per kWh is the price of electricity at the site (5 CZK per kWh).
- 30 W is an upper bound of the draw of the measuring machine under load, a notebook with a processor of 15 W. Measured on 2026-12-22 by the energy counters of the processor (RAPL, `\Energy Meter(RAPL_Package0_PKG)\Energy` of Windows), windows of 11 s on mains power: 12.5 to 12.8 W while the tool converts one input after another (about 230 conversions a second), 12.1 to 12.3 W with four threads busy, 6.5 W in the one window without other load. The counters see the processor alone; the memory, the disk, the display and the loss of the charger are not measured, and the rate leaves 17 W for them. The rate stays at 30 W, so the cost of the tool and of the local model is overstated rather than understated, by a factor of 2.4 at most, and stays comparable between the runs.
- The runs of 2026-12-17 were made before the block was set: their rows of the tool have no cost, and their `deviations` name it.

### The local server

`qwen3-5-9b-local` and `qwen3-5-9b-local-64k` need a server the site starts before the first attempt. Both run the same model with the same sampling and differ in the server's context, the output cap, the bound of a prompt and the time bound of a request. The settings of the server go into `environment` of the run manifest (METHODOLOGY 5.3), with the hardware and the processor state.

| Part | Value |
|---|---|
| weights | `Qwen3.5-9B-Q4_K_M.gguf` of `unsloth/Qwen3.5-9B-GGUF` (a quantization of `Qwen/Qwen3.5-9B`, Apache 2.0), 5 680 522 464 bytes, SHA-256 `03b74727a860a56338e042c4420bb3f04b2fec5734175f4cb9fa853daf52b7e8`. The file is not in git |
| server | `ghcr.io/ggml-org/llama.cpp:server` at `sha256:e67d88af487390098c76d7982b1761484339fa147b7e41d3c64ae1318759f78b` (build `b12030-a91eab67d`), on the CPU |
| sampling | no flag: the request carries every setting of the file (temperature, `top_p`, `top_k`, `min_p`, `presence_penalty`, `repeat_penalty`, the seed, the cap, `chat_template_kwargs` with thinking off), the settings the model card gives for its non-thinking mode (Best Practices of `Qwen/Qwen3.5-9B`, read 2026-12-20). Thinking stays off so that a run ends in a day or two: with thinking an attempt writes tens of thousands of tokens |
| flags of `qwen3-5-9b-local` | `-c 32768 -t 4 --load-mode none --jinja` |
| flags of `qwen3-5-9b-local-64k` | `-c 65536 -t 4 --load-mode none --jinja --cache-ram 0`. `--cache-ram 0` turns off the server's own cache of earlier prompts, 8 GiB by default in this build, which `cache_prompt: false` of the request does not turn off and which grows the memory of the container past the limit of the VM; the cache serves only a prompt sent again, so the flag changes no reply |
| address | `http://127.0.0.1:8080/v1`, the files' `url` |

| Setting | `qwen3-5-9b-local` | `qwen3-5-9b-local-64k` |
|---|---|---|
| context of the server | 32 768 tokens | 65 536 tokens |
| `maxTokens` | 8 192 | 16 384 |
| `maxPromptCharacters` | 86 000: 24 576 tokens at 3.5 characters a token; 36 of the 42 cells of the channels list | 172 000: 49 152 tokens at 3.5 characters a token; 40 of the 42 |
| `extra.timeoutSeconds` | 7 200 | 28 800, so that the cap and not the clock ends an attempt |
| a run of the channels list | 16.5 hours (2026-12-21) | about two days, estimated from the speeds below |

#### What the settings rest on

Measured on the site's machine (Intel Core i7-1065G7, the Docker VM with 4 processors and 11.7 GiB, turbo on) from 2026-12-20 to 2026-12-22, with this server and weight file:

| Measured | Value |
|---|---|
| memory of the container | the model and its buffers about 5.6 GiB, the context about 1 GiB per 32 768 tokens: 6.6 GiB loaded at `-c 32768`, 7.6 GiB at `-c 65536`, 9.6 GiB at `-c 131072`; `-c 262144` does not load. Up to about 1 GiB more while the model writes. Without `--cache-ram 0` the memory grows with every request to the limit of the VM, and the kernel ends the server |
| tokens of a prompt | the server's tokenizer, with the chat template and thinking off, counts 3.57 to 4.23 characters a token over the 42 prompts of the channels list: 1.7 to 4.9 thousand tokens for the cells of the adversarial populations and of `untranslatable`, 13 to 37 thousand for 8 cells of `external`, 67 thousand for the two of `cofoundry-EFCore` |
| length of a complete reply | replies of this model that end before the cap: 600 to 7 000 tokens. Replies of Claude Sonnet 5.5 and Claude Opus 5.5 to the cells of `external` (characters / 4): 6 to 23 thousand tokens, 14 to 36 thousand for `cofoundry-EFCore` |
| speed | reading about 15 tokens a second up to 5 thousand tokens of prompt, 11 at 21 thousand; writing about 0.30 s a token plus 0.017 ms for every token already in the context, so 3.3 tokens a second after a short prompt and 1.5 after one of 21 thousand. The longest prompt `qwen3-5-9b-local-64k` admits, with a reply at its cap, takes about 5.5 hours |
| identity | two attempts of one cell gave byte-identical replies (3 631 tokens in, 2 691 out), on two slots of the server: one attempt per cell |
| replies that loop | of the 36 attempts of `qwen3-5-9b-local` in `runs/2026-12-17-channels`, two repeated the assumptions of their report after their files until the cap; `presence_penalty` 1.5 does not prevent it |

The cells of `cofoundry-EFCore` stay out of both: their prompt with a complete reply needs about 100 000 tokens of context, and an attempt would take 10 to 22 hours.

The variant `tools` over this server was not tried. Whether the server streams tool calls in the form the driver reads is checked in a rehearsal before a run gives it cells of `tools`.

### To fill at the freeze

A value that could not be read from an official source or measured is not in a file. These are set, read or measured at the freeze ([`METHODOLOGY.md`](../METHODOLOGY.md), 10), in the file or in the run manifest:

| What | Where | Why it is open |
|---|---|---|
| `extra.measuredContext` | `claude-*-subscription` | measured for the version of Claude Code the run pins, with `attempt make <run> --producer <key> --measure-context`; its size goes into the manifest. `claude-fable-5-2-subscription` holds the context of Claude Code 2.1.357, measured on 2026-12-23, `claude-opus-5-5-subscription` that of 2.1.353, measured on 2026-12-19, `claude-opus-5-6-subscription` that of 2.1.357, measured on 2026-12-25: the header is the one beside a request for Claude Fable 5.2, the block of the environment names the model and is its own; another version of the client is measured again: its header names the version, with a suffix that differs between the prompts of the first round and those of `repair`, so an update changes two hashes, and each is measured |
| the version of Claude Code and of Codex | run manifest, `frontend` of the ledger | pinned for the run |
| the memory the server takes, the tokens of the longest prompt, the identity of two attempts, the share of replies that loop to the cap | `qwen3-5-9b-local`, `qwen3-5-9b-local-64k`, run manifest | measured from 2026-12-20 to 2026-12-22 (*What the settings rest on*, above); the share of loops of a run is in its ledger |
| `trainingCutoff` | `qwen3-5-9b-local`, `qwen3-5-9b-local-64k` | its vendor states none; the summary says "not stated" |
| `maxTokens` | the files of `api`, `api-batch` and `subscription` | the pages say "128K tokens". `max_tokens` of the Models API (`GET /v1/models/<id>`) is checked once |
| the prices | the files of `api` and `api-batch` | a price holds for its date. They are read again on the day of the attempts (METHODOLOGY 8) |
| the retention of the organization | `claude-fable-5-2-*`, `claude-opus-5-6-subscription` | Fable 5.2 and Opus 5.6 require a retention of 30 days; an organization under zero data retention gets an error |
| the environment variables | the site | `ANTHROPIC_API_KEY`, `OPENAI_API_KEY`, `OPENROUTER_API_KEY`, `EXPERIMENTS_TOOL_COMMIT`, `EXPERIMENTS_CLIENT_FOLDER`, `EXPERIMENTS_CATALOG_CONNECTION` |
| the model and its effort | ledger of `codex-subscription` and `chatgpt-web` | named by the client or the frontend at the time of the attempt |
| the training cutoff | `environment.json` of the package of `codex-subscription` and `chatgpt-web` | that of the model the client or the frontend names, where its vendor states one; the import writes it into `trainingCutoffs` of `run.json` |

## Adding a method

A producer can be added before the freeze, and after it with `exp run add-producer` ([`drivers/README.md`](../drivers/README.md), 1; [`METHODOLOGY.md`](../METHODOLOGY.md), 10.1).

`exp run init` and `exp run add-producer` copy the file whole into `producerSettings` of `run.json`. The run reads its settings from that copy: the summary its channel, model and price list, `attempt make` the prices and the machine rate it costs an attempt by. A later change of the file changes nothing of the run, and a change of what the request carries (any field but `note`, `prices`, `machine` and the operational fields of `extra`: the measured context, the bounds and pauses of a usage window, the time bound, the pause between two questions for a batch, the working directory) stops `attempt make` on that run: a changed request is a new key.

| Case | What it takes |
|---|---|
| a new model, or new settings, of a protocol that exists | one file `producers/<key>.json` in the form of [`examples/`](examples/) or of a file above. `attempt make <run> --producer <key> --dry-run` checks it and sends nothing |
| a method a person or another tool operates (a frontend, a client no driver serves) | one file with `"protocol": "manual"` and the operator's rules in `note`; the attempts go through a package ([`PACKAGE.md`](../PACKAGE.md)). Its rows are marked `unverified context` |
| a model another person brings, in a chat, with a command-line client or over an API | no file beforehand: an open package ([`PACKAGE.md`](../PACKAGE.md), *The open package*). The file is written when the package comes back, for a chat in the form of `chatgpt-web.json` and for a client in that of `gpt-6-2-sol-subscription-xhigh.json`, with the model its form names, for an API from the returned `model.json` with the key, the price list and the training cutoff; then `exp run add-producer` and `exp package import --producer <key>` |
| a new protocol a driver serves | a channel class in [`drivers/Attempt/Channels`](../drivers/Attempt/Channels) (`IChannel`: settings check, preparation, one attempt), its name in `MakeCommand`, its fields in this README and in `drivers/Attempt/README.md`, tests against a stub in `Attempt.Tests`, and an example file. A protocol that cannot carry the driver's tools serves no `tools`, and `ProducerFile.ToolsProtocols` of `exp` does not name it |

## Fields of every protocol

| Field | Meaning |
|---|---|
| `key` | the key of the producer. Equal to the file name |
| `kind` | `model` or `tool` |
| `channel` | `api`, `api-batch`, `local`, `subscription`, `web` or `tool`. Written into the ledger |
| `protocol` | `openai`, `anthropic`, `anthropic-batch`, `client`, `orm-convertor-http`, or `manual` for attempts a person makes |
| `note` | free text, read by no program. In a file of `manual` it holds the operator's rules, which a package shows |
| `model` | exact identifier of the model. The ledger records the identifier the channel reports |
| `version` | version or date of the model. For the tool: its released version |
| `trainingCutoff` | the training cutoff of the model as its vendor states it: a month `2026-06` or a day `2026-06-30`. Left out where none is stated. `exp run init` copies it into `trainingCutoffs` of `run.json`, and the summary splits correctness by it (METHODOLOGY 3.4) |
| `maxPromptCharacters` | the longest rendered prompt the producer takes, in characters. `exp run init` and `exp run add-producer` give it no row of a cell whose prompt is longer and list the cell in `excludedCells` of `run.json` (METHODOLOGY 3.3) |
| `servesTools` | `false`: the vendor gives the model no tool calls over the protocol, so the producer gets no cell of `tools`. Default `true` |
| `check` | `true`: a build that is no released version. `exp run init` and `exp run add-producer` take the producer into a rehearsal alone |
| `prices` | `date`, `source`, `usdPerMillionIn`, `usdPerMillionOut`, and optionally `above`: `{ "inputTokens", "usdPerMillionIn", "usdPerMillionOut" }`, the prices of a request whose input tokens are above `inputTokens`, applied to that request as a whole. An attempt of `tools` prices each of its requests on its own |
| `machine` | `watts`, `usdPerKwh`: power draw of the site's machine and its price of electricity |
| `extra` | settings of the protocol, below |

## `openai`

| Field | Meaning |
|---|---|
| `url` | base address of the endpoint, up to and without `/chat/completions`: `https://…/v1`, `http://127.0.0.1:8080/v1` |
| `apiKeyVariable` | environment variable with the key. Left out for a local server without one |
| `temperature`, `maxTokens`, `seed`, `effort` | sent as `temperature`, `max_tokens`, `seed`, `reasoning_effort` where set |
| `extra.outputCapField` | the field that carries `maxTokens`: `max_tokens` (default) or `max_completion_tokens` |
| `prices` | channel `api`: the cost is tokens × prices |
| `machine` | channel `local`: the cost is machine time × machine rate |
| `extra.<field>` | any other field is merged into the request body: `"cache_prompt": false` |
| `extra.reasoningTokensInOutput` | `false` where the endpoint reports reasoning tokens outside its output tokens. Default `true` |
| `extra.timeoutSeconds` | per request. Default 3600 |
| `extra.headers` | further request headers. No credentials |
| `extra.maxToolCalls` | the bound of tool calls of one attempt of the variant `tools`, 0 to 1000. Default 10. Not sent |
| `extra.reasoningField` | `reasoning` or `reasoning_content`: the field of an assistant message in which the reasoning of a turn goes back in the next request of a loop of `tools`. Left out: not sent back. Not sent as a field of its own |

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

## `anthropic-batch`

The fields of `anthropic`, with these differences:

| Field | Meaning |
|---|---|
| `prices` | the vendor's price list for batches |
| `extra.pollSeconds` | the pause between two questions whether a batch has ended. Default 60. Not sent |
| `extra.timeoutSeconds`, `extra.speed` | refused: the vendor ends a batch after 24 hours, and a batch has no fast mode |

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
| `extra.stopAfterAttempts`, `extra.pauseSecondsBetweenAttempts`, `extra.stopAtUtilization`, `extra.stopAtUtilizationOf` | bounds for a usage window: the most attempts of a call, the pause between two, the share at which a call stops, and that share for a window by its name. Without the last two only the limit of the vendor ends a call: the request that meets it is `failed`, and `--retry-failed` makes it again after the reset. `claude-fable-5-2-subscription` states neither |

`measuredContext` holds for one version of the client at one site. A new version of the client is measured again. A client does not serve the variant `tools`: the call stops before it sends anything.

## `orm-convertor-http`

| Field | Meaning |
|---|---|
| `url` | instance for the variants `schema`, `few-shot`, `tools`, `docs` and `caution` (the tool takes a cell of the last four as one of `schema`), with the path base: `http://localhost:5072/orm` |
| `version` | released version of the tool. The driver refuses an instance that reports another |
| `machine` | the cost of a conversion is its time × the machine rate |
| `extra.urlNoSchema` | instance for the variant `no-schema`, started without a catalog connection |
| `extra.catalogConnection` | ADO.NET connection string of the database the first instance reads its catalog from. It names the database. The driver drops and creates tables in it. The driver refuses a string with a password |
| `extra.catalogConnectionVariable` | instead: the environment variable that holds the connection string, for a server that needs a password |
| `extra.catalogSchema` | default `exp`. A plain identifier that no input uses as a schema name |
| `extra.wholeFiles` | `true` asks the tool for every query of C# or Java as a whole source file, with its namespace or package, its imports and a type around the method. The interface has the field from the release `2.5.1`; left out, it is not sent, as in the runs of `2.5.0` |
| `extra.warmRepeats` | default: until at least 3 requests and 1 s |
| `extra.stopCommand`, `extra.startCommand`, `extra.readyUrl` | for `--cold`, instance of `url` |
| `extra.stopCommandNoSchema`, `extra.startCommandNoSchema`, `extra.readyUrlNoSchema` | for `--cold`, instance of `urlNoSchema` |
| `extra.commandTimeoutSeconds` | for `--cold`: the longest a stop command may run. Default 120 |
| `extra.readyTimeoutSeconds` | for `--cold`: the longest the instance may take after its start command to answer the ready address. Default 120 |
| `extra.timeoutSeconds` | per request. Default 600 |

**The build of the instances.** The two instances are containers of one image, which [`../tool/compose.yml`](../tool/compose.yml) builds from the release commit of the public repository, by the Dockerfile that commit ships: nothing of the working tree goes into it. `EXPERIMENTS_TOOL_COMMIT` names the commit in full and has no default, `EXPERIMENTS_TOOL_VERSION` the release (default `2.5.1`); the pair of `2.5.0` is in the head of the file. The tool reports in `toolVersion` its version number alone (`2.5.1`), so the build, not a check at run time, ties the instances to the release. Before the first attempt the operator:

1. starts the SQL Server of the judges and creates the catalog database ([`../README.md`](../README.md), *Setting up a machine*);
2. builds and starts the instances: `export EXPERIMENTS_TOOL_COMMIT=$(git rev-parse 2.5.1^0)`, once the tag is in the public repository, then `docker compose -f tool/compose.yml up -d --build --wait`. `tool-schema` reads its catalog from `ExperimentsCatalog` over the network of the judges' server, `tool-no-schema` has no catalog connection;
3. writes into `sites` of `run.json` the commit of the build and the id of the image (`docker image inspect -f {{.Id}} experiments-tool:2.5.1`).

The driver restarts a container with `docker stop` and `docker start` for `--cold` (the commands of the producer file). An instance started from the working tree, or with `dotnet run`, is no measured version, whatever it reports. To see before a release what a change of the tool moves, [`../tool/check.compose.yml`](../tool/check.compose.yml) builds the working tree under names and ports of its own (5082 and 5083), and the producer `orm-convertor-check-tool` attempts it in a rehearsal alone. It writes into the same catalog schema as the producers of the releases, so one of them runs at a time. The runs of protocol version 1 timed instances published on the host from a checkout of the tag, with the catalog on SQL Server LocalDB; their `run.json` says so.

