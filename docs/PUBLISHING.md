# Publishing data updates

The Android Update Center reads the signed catalog from `catalog/catalog.json` on `main`. When a supported component has an available version, it resolves each referenced raw payload asset from the latest GitHub Release.

## Required secret

Configure `UPDATE_SIGNING_PRIVATE_KEY` in this repository's Actions secrets. It must be the Ed25519 PEM private key matching the public key pinned in the Android app:

```
W4uMVprN8qRg71LOESeVzQVJcdTcUDwsv/WUTPE7wIU=
```

Keep the private key offline or in the protected Actions secret. Never commit it, print it, or upload it as a release asset.

## Payload format

Put every raw file referenced by the catalog in `packages/release-assets/`. A catalog `files[]` entry maps one release asset to one relative path inside the component's fixed destination.

Example for a per-car Unlimiter configuration:

- Release asset: `bmw_m3_gtr.ini`
- Component: `unlimiter.data`
- Fixed destination: `game-overlay/mods/scripts/UnlimiterData`
- Payload path: `BMW_M3_GTR.ini`
- `size`: exact byte count
- `sha256`: lowercase SHA-256 of the raw file

**The installed updater does not extract ZIP archives.** Each release asset is installed as a raw file at its catalog path. Do not upload a ZIP and expect automatic extraction.

## Publish procedure

1. Add the raw payload files under `packages/release-assets/`.
2. Edit `catalog/catalog.json` to list supported components and exact payload sizes and SHA-256 hashes. The workflow replaces the signature value.
3. Commit the unsigned catalog and payload files to `main`.
4. Open **Actions → Publish Data Update Release → Run workflow**.
5. Enter a new catalog version and a never-before-used release tag.
6. The workflow checks component IDs and fixed destinations, validates every payload path, byte count, and SHA-256, confirms the configured signing key matches the pinned public key, signs the catalog, and publishes the release assets.
7. Only after the release assets are present and verified does the workflow commit the signed catalog to `main`.

The workflow is manual-only (`workflow_dispatch`). It does not build or replace the Android APK. If a run is interrupted after creating a release but before committing the catalog, rerunning with the same tag is safe only when the existing release contains the exact same asset names, sizes, and SHA-256 hashes.

## Supported components and limits

- `unlimiter.data` → `game-overlay/mods/scripts/UnlimiterData`
- `assets.textures` → `game-overlay/mods/textures`
- Other component IDs and destinations are rejected by the publishing workflow or remain unsupported by the app.
- The workflow publishes raw files, not archives.
- Never include executable code, DEX/JAR files, APKs, native libraries, credentials, proprietary tools, or copyrighted game assets without distribution rights.
- A data update cannot replace native C++ code in `libmain.so`. Native Unlimiter changes still require a native build until a separately loadable module ABI is implemented and validated on device.
