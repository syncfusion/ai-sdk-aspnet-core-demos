# Syncfusion AI SDK Demos for ASP.NET Core

A sample browser that shows the Syncfusion AI SDK for .NET running in an ASP.NET Core app. Every sample runs against a real AI provider that you connect. There is no demo mode and no scripted model.

> **Upcoming release:** the Syncfusion AI SDK NuGet packages (`Syncfusion.AI.*`) come with the upcoming public release. Until they are published on nuget.org, restoring this project fails with a "package not found" (404) error. After the release, `dotnet restore` works with no extra setup.

## Samples

| Sample | What it shows |
| --- | --- |
| All functionalities | A banking app (Home, Send, Receive, Contacts, History) and an assistant for it: guardrails, intent router, agents, tools, approval cards, result cards, execution summary and run timeline. |
| Generation and streaming | Streaming a response, stopping it, run versus streaming run. |
| Tool calling, authorization, and approval | Tool authorization by the signed-in identity, and human approval before a tool runs. |
| Providers, model switching, and fallback | Primary and fallback providers, retry and routing. |
| Structured output | Schema-validated results streamed as partial, element and complete updates. |
| Observability and evaluation | Run timeline, tokens, cost and evaluation scorers. |

Each sample has Demo, Code, API and Settings tabs. The Code tab shows the real source of the sample.

## Prerequisites

- .NET SDK 8, 10 or 11 (pick the project that matches the SDK you have installed).
- An API key for an AI provider: Azure OpenAI, OpenAI, Anthropic, Google Gemini, AWS Bedrock, Mistral or Ollama.
- Optional: a Syncfusion license key (see [License](#license)).

## Run the demo

The repository has one project per .NET version: `EJ2CoreSampleBrowser_NET8`, `EJ2CoreSampleBrowser_NET10` and `EJ2CoreSampleBrowser_NET11`. Each has a `.csproj` and a `.sln`. The examples use NET10.

```sh
# Restore and build
dotnet build EJ2CoreSampleBrowser_NET10.sln

# Run the app (prints the local address to open in your browser)
dotnet run --project EJ2CoreSampleBrowser_NET10.csproj

# Publish a release build
dotnet publish EJ2CoreSampleBrowser_NET10.csproj -c Release -o publish
```

You can also open a `.sln` file in Visual Studio and press Ctrl+F5.

## Provide your AI provider key

Press **Connect AI provider** in the app, choose a provider, enter the credentials and press **Connect**. The server checks them with a test call and keeps them in memory only. They are never written to disk, logged or sent back to the browser.

You can instead set the credentials on the server as environment variables. [`.env.example`](.env.example) lists every name with an empty value. ASP.NET Core does not read `.env` files by itself, so set the variables in your shell or in user secrets. Connected servers show up as "(this server)" entries in the dialog.

| Provider | Variables |
| --- | --- |
| Azure OpenAI | `AZURE_OPENAI_API_KEY`, `AZURE_OPENAI_ENDPOINT`, `AZURE_OPENAI_DEPLOYMENT` |
| OpenAI | `OPENAI_API_KEY`, `OPENAI_MODEL` |
| Anthropic | `ANTHROPIC_API_KEY`, `ANTHROPIC_MODEL`, optional `ANTHROPIC_ENDPOINT` (for an Azure AI Foundry resource, `https://<resource>.services.ai.azure.com`; `/anthropic` is added) |
| Google Gemini | `GEMINI_API_KEY`, `GEMINI_MODEL`, optional `GEMINI_ENDPOINT` |
| AWS Bedrock | `BEDROCK_ACCESS_KEY_ID`, `BEDROCK_SECRET_ACCESS_KEY`, `BEDROCK_REGION`, `BEDROCK_MODEL` |
| Mistral | `MISTRAL_API_KEY`, `MISTRAL_MODEL` |
| Ollama | `OLLAMA_ENDPOINT`, `OLLAMA_MODEL` |

Keys stay on the server. Never commit them. Requests to a provider may incur charges.

## License

Syncfusion components need a valid license. Get a key from your Syncfusion account, or start a free trial, and paste it into `SyncfusionLicense.txt` in the project root. The file is empty in this repository and is ignored by git, so your key is not committed. Without a key the app still runs and shows a license notice.
