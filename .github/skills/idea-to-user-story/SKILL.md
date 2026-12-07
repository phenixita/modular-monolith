---
name: idea-to-user-story
description:  Skill that converts an idea into user stories with a specific format, helping teams capture and manage user needs effectively. Use when you need to write GitHub Issues in the form of user stories.
---

# Idea to User Story Skill

The goal of this skill is to help you transform an idea into well-structured user stories that can be used to create GitHub Issues, ensuring that all user needs and requirements are clearly captured and understood.

## Workflow

1. Interview: challenge me on every part of this idea until we have a mutual, concrete understanding. Follow each decision path step by step, and untangle any dependencies in sequence. Ask one question at a time using the tool to ask question, and include your recommended answer with each question. If a question can be resolved by inspecting the codebase, use explore the codebase instead of asking me. Do not move on to phase 2, Design, until the plan is fully clarified and there are no unresolved questions.
2. Design: once the idea is fully understood, write it down as a well-structured user story using the provided template, ensuring that all relevant details, context, and acceptance criteria are included.

## Template

```text
As a [type of user], I want [goal] so that [reason].

Description
<provide a detailed description of the user story, details, and context here>

Acceptance Criteria
<provide the acceptance criteria for the user story here in Gherkin format>
```

## Example

```text
As a user, I want to be able to reset my password so that I can regain access to my account if I forget it.

Description
The user should be able to request a password reset by providing their registered email address. They will receive an email with a link to reset their password.

Acceptance Criteria
Given the user is on the login page
When they click on "Forgot Password"
And enter their registered email address
Then they should receive an email with a password reset link
```