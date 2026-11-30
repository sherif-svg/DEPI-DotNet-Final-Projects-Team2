# SocialMediaManager — Domain Layer (`SocialMediaManager.Domain`)

**Author / Domain Owner (Developer 2):** Ali Ibrahim Ali (على ابراهيم على)  
**GitHub:** https://github.com/aliibrahim1232  
**LinkedIn:** https://www.linkedin.com/in/ali-ibrahim-a58780396

---

## Overview

This repository contains the core **Domain Layer** implementation for the **SocialMediaManager** project, built as **Developer 2 (Domain Owner)** in alignment with the team's parallel development contract. The layer encapsulates the business entities, enumerations, relationships, and domain invariants required by the rest of the system.

---

## Domain Structure

* **Base Entity (`EntityBase`):**
  * Tracks `CreatedAt` and `UpdatedAt` timestamps across domain models.
* **Enums (`SocialMediaManager.Domain.Enums`):**
  * `CampaignStatus`
  * `PlatformType`
  * `ContentTone`
* **Entities (`SocialMediaManager.Domain.Entities`):**
  * `Campaign`
  * `Post`
  * `SocialPlatform`
  * `PostMetric`

---

## Domain Invariants & Design Choices

* **Encapsulation:** Properties use `private set` (or `protected set` where inherited/appropriate) so state mutations go through explicit domain methods rather than arbitrary external assignment.
* **Constructor Validation:** Required fields and business rules are validated at construction time (e.g., non-empty names/content and non-negative metric values).
* **Read-Only Collections:** Navigation collections (`Posts`, `Metrics`, etc.) are exposed via read-only wrappers backed by private lists to protect internal state.
* **Nullable Reference Handling:** Non-nullable reference properties populated by constructors or ORM/EF Core conventions are explicitly initialized or annotated (`= null!`) to keep nullable warnings clean.

---

## Environment & Build Note (`global.json`)

If building on a machine where the `.NET SDK` version specified in `global.json` is not installed, check installed SDKs using:

```bash
dotnet --info