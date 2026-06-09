#!/usr/bin/env bash
set -euo pipefail

# ---------------------------------------------------------------------------
# review-pr.sh — Run a Copilot code review against a PR diff
#
# Usage:
#   review-pr.sh --model <model> --diff <path-to-diff> --output <report-path>
#
# Required env:
#   COPILOT_GITHUB_TOKEN   GitHub token with Copilot access
# ---------------------------------------------------------------------------

MODEL=""
DIFF_FILE=""
OUTPUT_FILE=""

while [[ $# -gt 0 ]]; do
  case "$1" in
    --model)  MODEL="$2";       shift 2 ;;
    --diff)   DIFF_FILE="$2";   shift 2 ;;
    --output) OUTPUT_FILE="$2"; shift 2 ;;
    *) echo "Unknown argument: $1" >&2; exit 1 ;;
  esac
done

if [[ -z "$MODEL" || -z "$DIFF_FILE" || -z "$OUTPUT_FILE" ]]; then
  echo "Usage: $0 --model <model> --diff <diff-file> --output <output-file>" >&2
  exit 1
fi

if [[ -z "${COPILOT_GITHUB_TOKEN:-}" ]]; then
  echo "COPILOT_GITHUB_TOKEN is not set." >&2
  exit 1
fi

if [[ ! -f "$DIFF_FILE" ]]; then
  echo "Diff file not found: $DIFF_FILE" >&2
  exit 1
fi

DIFF_CONTENT=$(cat "$DIFF_FILE")

if [[ -z "$DIFF_CONTENT" ]]; then
  echo "# Code Review" > "$OUTPUT_FILE"
  echo "" >> "$OUTPUT_FILE"
  echo "No changes detected in this pull request." >> "$OUTPUT_FILE"
  echo "No diff found — skipping review."
  exit 0
fi

PROMPT="You are an expert code reviewer. Review the following pull request diff and provide:
1. A brief summary of what the changes do.
2. Any bugs, security issues, or correctness problems found.
3. Code quality observations (readability, naming, structure).
4. Positive highlights worth noting.

Keep feedback concise and actionable. Format the output as Markdown.

---

$(cat "$DIFF_FILE")"

echo "Running Copilot code review with model: $MODEL"

copilot -p "$PROMPT" | tee "$OUTPUT_FILE"

echo "Review written to: $OUTPUT_FILE"
