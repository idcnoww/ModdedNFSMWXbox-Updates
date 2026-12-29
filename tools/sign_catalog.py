#!/usr/bin/env python3
"""Canonicalize and Ed25519-sign a schema-2 Update Center catalog with OpenSSL."""

import argparse
import base64
import json
import subprocess
import tempfile
from pathlib import Path


def reject_float_values(value):
    if isinstance(value, float):
        raise ValueError("Catalog numeric values must be integers.")
    if isinstance(value, dict):
        for child in value.values():
            reject_float_values(child)
    elif isinstance(value, list):
        for child in value:
            reject_float_values(child)


def canonical_payload(document):
    unsigned = dict(document)
    reject_float_values(unsigned)
    unsigned.pop("signature", None)
    encoded = json.dumps(
        unsigned,
        ensure_ascii=False,
        sort_keys=True,
        separators=(",", ":"),
        allow_nan=False,
    )
    return encoded.encode("utf-8")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("catalog", type=Path, help="catalog JSON file to sign in place")
    parser.add_argument("--key", required=True, type=Path, help="offline Ed25519 private PEM")
    parser.add_argument("--public-key", type=Path, help="optional public PEM for immediate verification")
    args = parser.parse_args()

    document = json.loads(args.catalog.read_text(encoding="utf-8"))
    if document.get("schema") != 2:
        raise SystemExit("Refusing to sign: catalog schema must be 2.")
    signature = document.get("signature")
    if not isinstance(signature, dict):
        raise SystemExit("Refusing to sign: signature metadata block is required.")
    if signature.get("algorithm") != "Ed25519" or signature.get("keyId") != "xuen-update-2026":
        raise SystemExit("Refusing to sign: algorithm/keyId does not match the app's pinned key.")

    payload = canonical_payload(document)
    with tempfile.TemporaryDirectory(prefix="xuen-catalog-sign-") as temporary:
        temp = Path(temporary)
        payload_file = temp / "catalog.payload.json"
        signature_file = temp / "catalog.sig"
        payload_file.write_bytes(payload)

        subprocess.run(
            ["openssl", "pkeyutl", "-sign", "-inkey", str(args.key),
             "-rawin", "-in", str(payload_file), "-out", str(signature_file)],
            check=True,
        )
        signature_bytes = signature_file.read_bytes()
        if len(signature_bytes) != 64:
            raise SystemExit("Unexpected Ed25519 signature length.")
        if args.public_key:
            subprocess.run(
                ["openssl", "pkeyutl", "-verify", "-pubin", "-inkey", str(args.public_key),
                 "-rawin", "-in", str(payload_file), "-sigfile", str(signature_file)],
                check=True,
            )

    signature["value"] = base64.b64encode(signature_bytes).decode("ascii")
    args.catalog.write_text(
        json.dumps(document, ensure_ascii=False, indent=2) + "\n",
        encoding="utf-8",
    )
    print("Signed catalog written:", args.catalog)


if __name__ == "__main__":
    main()
