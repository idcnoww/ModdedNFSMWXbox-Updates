# Signing and publishing updates

The app pins the Ed25519 public key with key ID `xuen-update-2026`. The matching private key is an offline release secret and must never be committed to this repository or embedded in the APK.

## Release procedure

1. Prepare data-only payload files. Do not include APKs, DEX/JAR code, native libraries, scripts that execute code, credentials, proprietary tools, or game assets without distribution rights.
2. Create a GitHub Release in this repository and upload every asset referenced by the catalog. The app resolves asset names from the latest release, so each new latest release must retain the complete set of assets referenced by the current catalog, not just newly changed files.
3. Prepare the catalog JSON. Every component must have a supported ID/kind/target, semantic version, safe relative file paths, exact byte sizes, and SHA-256 digests.
4. Ensure the catalog has a signature block with `algorithm: "Ed25519"`, `keyId: "xuen-update-2026"`, and an empty or previous `value`.
5. Sign and verify offline with the included helper:

   ```sh
   python tools/sign_catalog.py catalog/catalog.json \
     --key /path/to/xuen-update-private.pem \
     --public-key /path/to/xuen-update-public.pem
   ```

   The helper removes the signature block from the signing payload, sorts object keys, preserves array order, emits compact UTF-8 JSON, signs with OpenSSL, and writes the Base64 signature into the catalog.
6. Verify the updated catalog and payload hashes before publishing.
7. Commit the signed `catalog/catalog.json` only after all referenced release assets exist and have been checked.

## Important operational rules

- Keep the private key offline, encrypted, and backed up securely. Anyone with it can publish trusted update catalogs.
- Never rotate the key silently. A key rotation requires an app update that pins the replacement public key.
- Do not add automatic publishing workflows. Any future workflow must be `workflow_dispatch` only and must not run without explicit authorization.
- The initial catalog is intentionally empty. No component release is currently advertised.
