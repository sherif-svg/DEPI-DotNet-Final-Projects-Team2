# SocialMediaManager.AI Layer

## Overview
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;

This layer implements the AI capabilities for the **Social Media Marketing Campaign Manager** using **Microsoft Semantic Kernel**connected to an OpenAI-compatible inference endpoint (**Groq API**).

## Architecture & Boundaries
- **Depends only on:** `SocialMediaManager.Application` (via `IAIService` and AI DTOs).
- **Strict Isolation:**No direct dependency on `Infrastructure`, `DbContext`, or social publishing adapters.
- **Human-in-the-Loop:**All generated posts are returned as drafts (`RequiresUserApproval = true`) and are never published automatically.
- **Data Honesty:**Performance analysis strictly evaluates provided metrics and returns `HasSufficientData = false` when metrics are missing instead of fabricating statistics.

## Structure
- `Configuration/GroqAISettings.cs`: Configuration options for endpoint, model ID, tokens, retries, and mock toggle.
- `Plugins/MarketingPlugins.cs`: Semantic Kernel plugins (`ContentGenerationPlugin`, `HashtagPlugin`, `SchedulingInsightPlugin`, `PerformanceAnalysisPlugin`).
- `Services/SemanticKernelAIService.cs`: Production implementation with JSON validation, platform constraints, and exponential backoff retry logic.
- `Services/MockAIService.cs`: Deterministic mock service for parallel development and offline testing.
- `DependencyInjection.cs`: Registers Kernel, plugins, and `IAIService` via `AddAIServices()`.

## Setup
Configure the `AI` section in `appsettings.json` and store your API key via User Secrets:
```bash
dotnet user - secrets set "AI:ApiKey" "<YOUR_GROQ_API_KEY>" --project src/SocialMediaManager.Web/SocialMediaManager.Web.csproj