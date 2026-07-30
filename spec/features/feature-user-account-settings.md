# Feature: User Account Settings

## Goal

An authenticated user can view and edit their own account settings: display username and profile photo. Backed by the `User` entity.

## Current State

Status: `implemented` (backend). `AccountController` + `AccountService` in the monolith host; `User.ProfilePhotoUrl` added (migration `AccountAndPageConfig`).

- `User` model has `Name`, `Surname`, `UserName` (nullable; for Google users it is `name + random 0001-9999`), `Email`.
- No profile photo field.
- `GET /Authentication/me` hydrates session but is not an editable settings surface.
- No settings endpoints.

## Model changes

`comentapp.persistence/Models/User.cs`:

- Add `string? ProfilePhotoUrl` — external image URL (photos are URLs only, no upload/storage).

Migration required.

## Proposed Endpoints

### GET /Account/me

Requires auth. Hydrates the settings page.

Response:

```json
{
  "name": "Ada",
  "surname": "Lovelace",
  "userName": "ada4821",
  "email": "ada@example.com",
  "profilePhotoUrl": "https://.../avatar.jpg",
  "isCreator": true
}
```

### PATCH /Account/me

Requires auth. Partial update of editable fields.

Request (all optional; only present fields change):

```json
{
  "userName": "ada",
  "profilePhotoUrl": "https://.../new-avatar.jpg"
}
```

Response: `200 OK` with the same shape as `GET /Account/me`. `409 Conflict` if `userName` is taken.

## Rules

- User id comes from the auth session (`ClaimTypes.NameIdentifier`), never from the body.
- `userName` unique across users (case-insensitive). Length 3–50.
- `profilePhotoUrl`, if present, must be a valid absolute `http(s)` URL; max 300 chars. Empty string clears it.
- `email` is NOT editable here (identity comes from the external provider).
- Do not expose `PasswordHash` or other secrets.

## Acceptance Criteria

- User can read their settings.
- User can change username; duplicate returns 409.
- User can set/clear profile photo URL.
- Invalid URL returns validation error.
- Unauthenticated request returns 401.

## Implementation notes

- Host: monolith `comentapp.authentication.manager`.
- `AccountController` (thin) + `IAccountService` (registered manually in `Program.cs`, like `CreatorService`).
- Reuse `IUserRepository`; add `GetByUserNameAsync`/uniqueness check.
- No test project — note gap.
