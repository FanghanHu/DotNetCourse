"""Research tooling for planning the .NET course curriculum.

Fetches official Microsoft Learn pages, extracts headings and intro
paragraphs, and prints a concise digest so planning sessions can ground
course outlines in current official guidance.

Usage:
    python Tools/research_tools.py               # digest of all preset topics
    python Tools/research_tools.py --url URL     # digest of a single URL
    python Tools/research_tools.py --topic csharp-tour
"""

import argparse
import re
import sys
import urllib.request

USER_AGENT = "DotNetCourse-Research/1.0"

# Preset topics researched for course planning. URLs come from
# https://learn.microsoft.com/en-us/training/dotnet/ and related official docs.
TOPICS = {
    "dotnet-overview": "https://learn.microsoft.com/en-us/training/dotnet/",
    "dotnet-intro": "https://learn.microsoft.com/en-us/dotnet/core/introduction",
    "csharp-tour": "https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/",
    "csharp-tutorials": "https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tutorials/",
    "csharp-14": "https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14",
    "aspnet-web-api": "https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api",
    "efcore-first-app": "https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app",
    "dotnet-test": "https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test",
}


def fetch(url: str, max_chars: int = 200000) -> str:
    request = urllib.request.Request(url, headers={"User-Agent": USER_AGENT})
    with urllib.request.urlopen(request, timeout=30) as response:
        return response.read().decode("utf-8", errors="replace")[:max_chars]


def headings(html: str) -> list[str]:
    """Extract h1/h2/h3 heading text from a Learn page's HTML."""
    found = re.findall(r"<h[123][^>]*>(.*?)</h[123]>", html, flags=re.S)
    result = []
    for heading in found:
        text = re.sub(r"<[^>]+>", "", heading).strip()
        text = re.sub(r"\s+", " ", text)
        if text and len(text) < 120:
            result.append(text)
    # De-duplicate while preserving order.
    seen = set()
    unique = []
    for text in result:
        if text not in seen:
            seen.add(text)
            unique.append(text)
    return unique


def first_paragraphs(html: str, count: int = 3) -> list[str]:
    found = re.findall(r"<p[^>]*>(.*?)</p>", html, flags=re.S)
    result = []
    for paragraph in found:
        text = re.sub(r"<[^>]+>", "", paragraph).strip()
        text = re.sub(r"\s+", " ", text)
        if len(text) > 80:
            result.append(text[:400])
        if len(result) >= count:
            break
    return result


def digest(url: str) -> None:
    print(f"\n{'=' * 70}\nURL: {url}")
    try:
        html = fetch(url)
    except Exception as error:  # noqa: BLE001 - research tool: report any failure
        print(f"  FAILED: {error}")
        return
    print(f"Title: {_title(html)}")
    print("Headings:")
    for heading in headings(html)[:40]:
        print(f"  - {heading}")
    print("Intro:")
    for paragraph in first_paragraphs(html):
        print(f"  {paragraph}")


def _title(html: str) -> str:
    match = re.search(r"<title>(.*?)</title>", html, flags=re.S)
    return match.group(1).strip() if match else "(unknown)"


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--url", help="digest a single URL")
    parser.add_argument("--topic", choices=sorted(TOPICS), help="digest a preset topic")
    args = parser.parse_args()

    if args.url:
        digest(args.url)
    elif args.topic:
        digest(TOPICS[args.topic])
    else:
        for url in TOPICS.values():
            digest(url)
    return 0


if __name__ == "__main__":
    sys.exit(main())