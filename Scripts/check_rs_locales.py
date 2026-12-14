# <copyright file="check_rs_locales.py" company="River-Mochi">
# Copyright (c) 2026 River-Mochi. All rights reserved.
# Licensed under the GNU General Public License v3.0 or later,
# with the Cities: Skylines II Linking Exception.
# See LICENSE and LICENSE-EXCEPTION in the project root.
# ================= </copyright> ======================
#
# Checks the array localization used by Realistic Signature.
# Run from the repository root: py Scripts/check_rs_locales.py

from __future__ import annotations

import json
import re
import sys
from pathlib import Path

from check_locales import (
    dictionary_body,
    dictionary_entries,
    literal_text,
    marker_issues,
    normalize_key,
    placeholders,
    split_entry,
)

ROOT = Path(__file__).resolve().parents[1]
LOCALES = ROOT / "Code" / "Localization"
ENTRY = re.compile(r'^\s*("(?:\\.|[^"\\])*"),\s*//\s*(\d+)\s*$')
INDEX = re.compile(r'^t\[(\d+)\]$')
HIGHLIGHT = re.compile(r'<([^<>\n]+)>')
NUM_ENTRIES = 94

# Index 16 held the retired "Follow city-wide setting" option.
# Keep its slot reserved. Comparison reports and hourly sampling are Debug-only.
RETIRED_ENTRIES = {16}
DEBUG_ONLY_ENTRIES = {60, 61, 92, 93}


def normalize_source_key(expression: str) -> str:
    key = normalize_key(expression)
    return key[len("LocaleEN."):] if key.startswith("LocaleEN.") else key


def select_build(text: str, debug: bool) -> str:
    """Select the C# locale source for Release or Debug.

    Support DEBUG, !DEBUG, #else and nested blocks. Fail on unsupported
    conditionals rather than silently validating the wrong configuration.
    """
    out: list[str] = []
    active = True
    stack: list[tuple[bool, bool, bool]] = []
    for number, line in enumerate(text.splitlines(keepends=True), 1):
        directive = line.split("//", 1)[0].strip()
        if directive.startswith("#if"):
            condition = directive[3:].strip()
            if condition not in ("DEBUG", "!DEBUG"):
                raise ValueError(f"line {number}: unsupported #if {condition}")
            include = debug if condition == "DEBUG" else not debug
            stack.append((active, include, False))
            active = active and include
        elif directive == "#else":
            if not stack or stack[-1][2]:
                raise ValueError(f"line {number}: unexpected #else")
            parent, include, _ = stack.pop()
            stack.append((parent, include, True))
            active = parent and not include
        elif directive == "#endif":
            if not stack:
                raise ValueError(f"line {number}: unexpected #endif")
            active, _, _ = stack.pop()
        elif directive.startswith("#elif"):
            raise ValueError(f"line {number}: unsupported #elif")
        elif active:
            out.append(line)
    if stack:
        raise ValueError("unclosed #if block")
    return "".join(out)


def load_dictionary(path: Path, debug: bool) -> list[tuple[str, str]]:
    text = select_build(path.read_text(encoding="utf-8-sig"), debug)
    result = []
    for entry in dictionary_entries(dictionary_body(text)):
        key, value = split_entry(entry)
        result.append((normalize_source_key(key), value.strip()))
    return result


def load_array(path: Path) -> list[str]:
    rows: list[tuple[int, str]] = []
    for line in path.read_text(encoding="utf-8-sig").splitlines():
        match = ENTRY.fullmatch(line)
        if match:
            rows.append((int(match.group(2)), json.loads(match.group(1))))

    indexes = [i for i, _ in rows]
    if indexes != list(range(NUM_ENTRIES)):
        raise ValueError(
            f"expected numbered entries 0-{NUM_ENTRIES - 1} in order; "
            f"found {len(indexes)} entries with indexes {indexes}"
        )
    return [value for _, value in rows]


def check_mapping(
    en_path: Path,
    mapper_path: Path,
    debug: bool,
    errors: list[str],
) -> tuple[dict[str, str], list[tuple[str, int]]]:
    build = "Debug" if debug else "Release"
    english = load_dictionary(en_path, debug)
    mapped = load_dictionary(mapper_path, debug)

    mapper_text = select_build(mapper_path.read_text(encoding="utf-8-sig"), debug)
    length_guard = re.search(r"t\.Length\s*!=\s*(\d+)", mapper_text)
    if not length_guard or int(length_guard.group(1)) != NUM_ENTRIES:
        errors.append(f"{build}: LocaleTranslatedSource length guard differs from NUM_ENTRIES")

    english_keys = [key for key, _ in english]
    mapped_keys = [key for key, _ in mapped]
    if english_keys != mapped_keys:
        missing = sorted(set(english_keys) - set(mapped_keys))
        extra = sorted(set(mapped_keys) - set(english_keys))
        errors.append(
            f"{build}: LocaleTranslatedSource key order differs from English; "
            f"missing={missing}, extra={extra}"
        )
    if len(english_keys) != len(set(english_keys)):
        errors.append(f"{build}: LocaleEN has duplicate localization keys")
    if len(mapped_keys) != len(set(mapped_keys)):
        errors.append(f"{build}: LocaleTranslatedSource has duplicate localization keys")

    mapping: list[tuple[str, int]] = []
    for key, expression in mapped:
        match = INDEX.fullmatch(expression)
        if not match:
            errors.append(f"{build}: mapper key {key} does not refer to a numbered t[index]")
            continue
        index = int(match.group(1))
        if not 0 <= index < NUM_ENTRIES:
            errors.append(f"{build}: mapper key {key} has out-of-range index {index}")
            continue
        mapping.append((key, index))

    indexes = [index for _, index in mapping]
    inactive = RETIRED_ENTRIES if debug else RETIRED_ENTRIES | DEBUG_ONLY_ENTRIES
    expected_indexes = set(range(NUM_ENTRIES)) - inactive
    if len(indexes) != len(set(indexes)):
        errors.append(f"{build}: mapper reuses a translation index")
    if set(indexes) != expected_indexes:
        unmapped = sorted(expected_indexes - set(indexes))
        unexpected = sorted(set(indexes) - expected_indexes)
        errors.append(
            f"{build}: mapper indexes differ; unmapped={unmapped}, unexpected={unexpected}"
        )

    return {key: literal_text(value) for key, value in english}, mapping


def check() -> int:
    en_path = LOCALES / "LocaleEN.cs"
    mapper_path = LOCALES / "LocaleTranslatedSource.cs"
    errors: list[str] = []
    release_english, release_mapping = check_mapping(en_path, mapper_path, False, errors)
    debug_english, debug_mapping = check_mapping(en_path, mapper_path, True, errors)

    # A shared key must use the same translation slot in both builds.
    debug_by_key = dict(debug_mapping)
    for key, index in release_mapping:
        if debug_by_key.get(key) != index:
            errors.append(f"Debug: shared key {key} maps to a different index")
    debug_extra_keys = set(debug_by_key) - set(dict(release_mapping))
    if {debug_by_key[key] for key in debug_extra_keys} != DEBUG_ONLY_ENTRIES:
        errors.append("Debug: extra keys do not map exactly to DEBUG_ONLY_ENTRIES")

    languages = sorted(
        path for path in LOCALES.glob("Locale*.cs")
        if path.name not in ("LocaleEN.cs", "LocaleTranslatedSource.cs")
    )

    for path in languages:
        try:
            translations = load_array(path)
        except (ValueError, json.JSONDecodeError) as error:
            errors.append(f"{path.name}: {error}")
            continue

        for index, value in enumerate(translations):
            if not value.strip():
                errors.append(f"{path.name}: empty translation #{index}")
            for warning in marker_issues(value):
                errors.append(f"{path.name} #{index}: {warning}")

        # Green-highlighted dropdown names must match the locale's actual
        # visible choices, not an older translation or literal English.
        for tooltip, choices in (
            (10, (11, 12, 13)),
            (15, (17, 18, 19)),
            (21, (22, 23, 24)),
            (67, (11, 12, 13)),
            (69, (11, 12, 13)),
            (71, (11, 12, 13)),
            (73, (11, 12, 13)),
            (75, (11, 12, 13, 29)),
            (77, (17, 18, 19)),
        ):
            # Only bullet lines describe dropdown choices. A separate green
            # note describes the building's original bonus text.
            actual = HIGHLIGHT.findall("\n".join(
                line for line in translations[tooltip].splitlines()
                if line.startswith("• ")
            ))
            expected = [translations[i] for i in choices]
            if actual != expected:
                errors.append(
                    f"{path.name} #{tooltip}: green option names don't match "
                    f"dropdown choices: {actual!r} vs {expected!r}"
                )

        for tooltip in (10, 15, 67, 69, 71, 73):
            notes = [line for line in translations[tooltip].splitlines()
                     if not line.startswith("• ") and HIGHLIGHT.search(line)]
            if len(notes) != 1:
                errors.append(f"{path.name} #{tooltip}: missing or extra green note")

        for build, english_by_key, mapping in (
            ("Release", release_english, release_mapping),
            ("Debug", debug_english, debug_mapping),
        ):
            for key, index in mapping:
                en_value = english_by_key.get(key, "")
                translated = translations[index]
                if en_value and placeholders(en_value) != placeholders(translated):
                    errors.append(
                        f"{build}: {path.name} #{index} ({key}): placeholders differ "
                        f"from English"
                    )

        # These three statuses must not accidentally reuse bonus mode text.
        if "<Anarchy>" not in translations[42]:
            errors.append(
                f"{path.name} #42: redundant-mod tooltip must mention Anarchy"
            )
        if translations[48] == translations[50]:
            errors.append(
                f"{path.name}: 'Unlimited copies still active' and "
                "'Mixed rules' need different translations"
            )

        print(f"{path.name}: {NUM_ENTRIES} entries checked")

    if len(languages) != 14:
        errors.append(f"Expected 14 translated languages, found {len(languages)}")

    if errors:
        print("\nLocale check FAILED:")
        for error in errors:
            print("  - " + error)
        return 1

    print(
        f"All locale checks GOOD. {len(languages)} languages, "
        f"{NUM_ENTRIES} entries each, "
        f"Release: {len(release_english)} keys, Debug: {len(debug_english)} keys."
    )
    return 0


if __name__ == "__main__":
    try:
        sys.exit(check())
    except (FileNotFoundError, ValueError) as error:
        print(f"Locale check FAILED: {error}", file=sys.stderr)
        sys.exit(1)
