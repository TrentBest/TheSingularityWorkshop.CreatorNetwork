#!/usr/bin/env python3
"""Validate local Pages routes and in-document anchors without network access."""
from __future__ import annotations

import sys
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import unquote, urlsplit


class PageParser(HTMLParser):
    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.identifiers: set[str] = set()
        self.references: list[tuple[str, str]] = []

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        values = dict(attrs)
        identifier = values.get("id")
        if identifier:
            self.identifiers.add(identifier)
        if tag == "a" and values.get("name"):
            self.identifiers.add(values["name"] or "")
        for attribute in ("href", "src", "poster"):
            value = values.get(attribute)
            if value:
                self.references.append((attribute, value))


def parse(path: Path) -> PageParser:
    parser = PageParser()
    parser.feed(path.read_text(encoding="utf-8"))
    parser.close()
    return parser


def main() -> int:
    root = Path(sys.argv[1] if len(sys.argv) > 1 else "_site").resolve()
    if not root.is_dir():
        print(f"Pages root does not exist: {root}", file=sys.stderr)
        return 2

    pages = sorted(root.rglob("*.html"))
    parsed = {page: parse(page) for page in pages}
    errors: list[str] = []

    for source, parser in parsed.items():
        for attribute, reference in parser.references:
            parts = urlsplit(reference.strip())
            if parts.scheme or parts.netloc or not parts.path and not parts.fragment:
                continue
            if parts.scheme or reference.startswith("//"):
                continue

            decoded_path = unquote(parts.path)
            if decoded_path.startswith("/"):
                target = root / decoded_path.lstrip("/")
            elif decoded_path:
                target = source.parent / decoded_path
            else:
                target = source

            target = target.resolve()
            if not target.is_relative_to(root):
                errors.append(f"{source.relative_to(root)}: {attribute} escapes Pages root: {reference}")
                continue

            if target.is_dir():
                target = target / "index.html"
            elif not target.exists() and not target.suffix:
                directory_index = target / "index.html"
                if directory_index.is_file():
                    target = directory_index

            if not target.is_file():
                errors.append(f"{source.relative_to(root)}: missing local {attribute}: {reference}")
                continue

            if parts.fragment and target.suffix.lower() in {".html", ".htm"}:
                target_parser = parsed.get(target)
                if target_parser is None:
                    target_parser = parse(target)
                    parsed[target] = target_parser
                fragment = unquote(parts.fragment)
                if fragment not in target_parser.identifiers:
                    errors.append(
                        f"{source.relative_to(root)}: missing anchor #{fragment} in "
                        f"{target.relative_to(root)} (from {reference})"
                    )

    if errors:
        print("Local Pages route validation failed:")
        for error in errors:
            print(f" - {error}")
        return 1

    print(f"Validated {len(pages)} HTML pages and all local href/src/poster routes and anchors.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
