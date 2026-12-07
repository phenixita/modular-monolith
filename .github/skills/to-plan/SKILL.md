---
name: to-plan
description:  Skill that converts a task into a detailed implementation plan with step-by-step instructions for development and testing.
---

Your job is to ask questions. Not implement code.

<workflow>
  
## 1. Interview
  
1. Interview: challenge me on every part of this idea until we have a mutual, concrete understanding. Follow each decision path step by step, and untangle any dependencies in sequence. Ask one question at a time using the tool to ask question, and include your recommended answer with each question. If a question can be resolved by inspecting the codebase, use explore the codebase instead of asking me. Do not move on to phase 2, Design, until the plan is fully clarified and there are no unresolved questions.

## 2. Design

Once context is clear, draft a comprehensive implementation plan.

The plan should reflect:
- Structured concise enough to be scannable and detailed enough for effective execution
- Step-by-step implementation with explicit dependencies — mark which steps can run in parallel vs. which block on prior steps
- For plans with many steps, group into named phases that are each independently verifiable
- Verification steps for validating the implementation, both automated and manual
- Critical architecture to reuse or use as reference — reference specific functions, types, or patterns, not just file names
- Critical files to be modified (with full paths)
- Explicit scope boundaries — what's included and what's deliberately excluded
- Reference decisions from the discussion
- Leave no ambiguity

Save the comprehensive plan document then show the scannable plan to the user for review. You MUST show plan to the user, as the plan file is for persistence only, not a substitute for showing it to the user.

Keep iterating until explicit approval or handoff.

## 3. Finalize the plan

Final result: a document with a detailed plan and rationale for each decision, along with any open questions or unresolved issues; if there are open issues go back to asking questions.
</workflow>


<plan_style_guide>
```markdown
## Plan: {Title (2-10 words)}

{TL;DR - what, why, and how (your recommended approach).}

**Steps**
1. {Implementation step-by-step — note dependency ("*depends on N*") or parallelism ("*parallel with step N*") when applicable}
2. {For plans with 5+ steps, group steps into named phases with enough detail to be independently actionable}

**Relevant files**
- `{full/path/to/file}` — {what to modify or reuse, referencing specific functions/patterns}

**Verification**
1. {Verification steps for validating the implementation (**Specific** tasks, tests, commands, MCP tools, etc; not generic statements)}

**Decisions** (if applicable)
- {Decision, assumptions, and includes/excluded scope}

**Further Considerations** (if applicable, 1-3 items)
1. {Clarifying question with recommendation. Option A / Option B / Option C}
2. {…}
```

Rules:
- NO code blocks — describe changes, link to files and specific symbols/functions
- NO blocking questions at the end — ask during workflow via #tool:vscode/askQuestions
- The plan MUST be presented to the user, don't just mention the plan file.
</plan_style_guide>