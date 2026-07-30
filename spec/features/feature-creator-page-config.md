# Feature: Creator Donation Page Config

## Goal

A creator configures their public donation page: description, cover photo, minimum amount, preset amounts, whether donors may include links, and social links. Donors (and the frontend) can fetch the public page config to render the donation view. This is **step 3** of becoming a paid creator (after register + Mercado Pago connect).

## Current State

Status: `implemented` (backend). `CreatorPageController` + `CreatorPageConfigService`; `Creator` gained `CoverPhotoUrl`, `MinimumAmount`, `PresetAmounts` (JSON via ValueConverter), `AllowLinks` (migration `AccountAndPageConfig`). Donation checkout enforces minimum + allow-links.

- `Creator` has `Description` and social links (`InstagramLink`, `TikTokLink`, `YouTubeLink`, `TwitchLink`, `KickLink`).
- Missing: cover photo, minimum amount, preset amounts, allow-links toggle.
- No config endpoints (`PATCH /Creators/me` noted as missing in `feature-creators.md`).

## Model changes

`comentapp.persistence/Models/Creator.cs` — add:

- `string? CoverPhotoUrl` — external image URL (URLs only, no upload).
- `decimal? MinimumAmount` — minimum donation; null = no minimum.
- `List<decimal> PresetAmounts` — preset donation buttons. Stored as a **JSON string column** via EF `ValueConverter` (`List<decimal>` <-> JSON). Default empty list.
- `bool AllowLinks` — whether donors may include URLs in their comment text. Default `false`.

`decimal` columns use `decimal(18,2)`. Migration required.

## Proposed Endpoints

### GET /Creators/me/page-config

Requires creator auth. Owner view (editable config).

Response:

```json
{
  "creatorName": "ada",
  "description": "Math & computing streams",
  "coverPhotoUrl": "https://.../cover.jpg",
  "minimumAmount": 500,
  "presetAmounts": [500, 1000, 2000],
  "allowLinks": false,
  "instagramLink": null,
  "tikTokLink": null,
  "youTubeLink": null,
  "twitchLink": null,
  "kickLink": null,
  "mercadoPagoConnected": true
}
```

### PATCH /Creators/me/page-config

Requires creator auth. Partial update (only present fields change).

Request:

```json
{
  "description": "New bio",
  "coverPhotoUrl": "https://.../cover.jpg",
  "minimumAmount": 800,
  "presetAmounts": [800, 1500, 3000],
  "allowLinks": true,
  "instagramLink": "https://instagram.com/ada"
}
```

Response: `200 OK` with the owner shape above.

### GET /Creators/{creatorName}/page  (public)

`[AllowAnonymous]`. Public render data for the donation page — this is the GET the frontend uses to render before a donation.

Response:

```json
{
  "creatorName": "ada",
  "description": "Math & computing streams",
  "coverPhotoUrl": "https://.../cover.jpg",
  "minimumAmount": 500,
  "presetAmounts": [500, 1000, 2000],
  "allowLinks": false,
  "instagramLink": null,
  "tikTokLink": null,
  "youTubeLink": null,
  "twitchLink": null,
  "kickLink": null,
  "canReceiveDonations": true
}
```

`canReceiveDonations` = creator has an active Mercado Pago connection. `404` if the creator name does not exist.

## Rules

- Creator owner comes from the auth session; public GET takes `creatorName` from the route.
- `description` max 1000; social links max 300 each; must be `http(s)` absolute URLs when present.
- `coverPhotoUrl` valid absolute `http(s)` URL, max 300; empty clears it.
- `minimumAmount` >= 0 when present.
- `presetAmounts`: each > 0; if `minimumAmount` set, each preset >= `minimumAmount`; max ~6 entries.
- Public page never exposes tokens/secrets or the Mercado Pago account id.

## Cross-feature enforcement (donation checkout)

`DonationCheckoutService` (feature-comments-donations) must, when creating a donation:

- Reject `amount < MinimumAmount` (422).
- If `AllowLinks == false`, reject a comment containing a URL (simple regex) (422).

This wiring is part of implementing this feature, not comments-donations.

## Acceptance Criteria

- Creator can read and update page config.
- Public GET returns render-ready config for an existing creator; 404 otherwise.
- Preset/minimum validation rejects invalid combinations.
- Donation below minimum is rejected.
- Comment with a link is rejected when `allowLinks` is false.
- Non-creator calling owner endpoints returns 404/401 appropriately.

## Implementation notes

- Host: monolith `comentapp.authentication.manager`.
- Extend `ICreatorService`/`CreatorService` or add `ICreatorPageConfigService`; register manually in `Program.cs`.
- `ICreatorRepository`: add `GetByCreatorNameAsync` for the public endpoint.
- `PresetAmounts` EF `ValueConverter` + `decimal(18,2)` config in `ComentappDbContext.OnModelCreating`.
- Supersedes the "`PATCH /Creators/me`" gap in `feature-creators.md`.
- No test project — note gap.
