# Summary
This repo is a collection of C# and .Net courses. The target audience has no C# or .Net experience, but they do have experience in Javascript and related web frameworks.

## Course structures
The courses are grouped into chapters. Each chapter has a final project, each course in the chapter should teach part of the project. A course should contain an example portion with extensive comments and a readme.md file to guide the student. The course should also provide a quiz section that contains runnable tests that asks the student to fill a section of the code and run the program to verify the answer.

## Course creation
AI agents are responsible for planning and creating the courses in this project. Agents should research the latest standards and practices from the [official .NET training](https://learn.microsoft.com/en-us/training/dotnet/) website before planning or creating courses. Scripts used for researching should be stored inside the `/Tools` folder.

During the planning phase, the agent will create the folder structure for the courses and create the readme.md files without creating actual code. The readme.md file should summarize what the course should teach, and it may be enriched later to add instructions and explanations by another session.

The actual course code will be created in multiple interruptable sessions, to ensure work can be continued after interruption, the agent should log their progress in the `course_creation_log.log` file.

## IDE
Visual Studio Code will be the designated IDE for this project, C# Dev Kit Extension will be installed.

## Environment & tooling
- Target framework: **.NET 10** (`net10.0`). Verify the installed SDK with `dotnet --version` before building; if no SDK is present, install it first (see https://aka.ms/dotnet/download).
- Scaffold console examples with `dotnet new console`, quiz projects with `dotnet new xunit`.
- Build: `dotnet build` from the project directory.
- Run an example: `dotnet run`.
- Run quiz tests: `dotnet test` (all tests must pass before a course is marked complete).
- To run a single test: `dotnet test --filter "FullyQualifiedName~<TestName>"`.
- Research and utility scripts live in `/Tools` and should be kept runnable standalone.

## Code style and teaching conventions
- Use file-scoped namespaces and modern C# (top-level statements for small console examples).
- Prefer clarity over brevity: explicit types when they aid a beginner, `var` when the type is obvious from the right-hand side.
- PascalCase for public members and types, camelCase for locals and parameters.
- The "example" portion of every course must contain extensive `//` comments explaining each concept as it appears.
- The audience knows JavaScript: when introducing a C# concept, note the closest JS equivalent where helpful (e.g., "like `const` in JavaScript, but...") and avoid unexplained jargon.
- Examples must be runnable end-to-end with no external services, API keys, or network access.
- Quiz stubs must leave the answer non-trivial: the student fills in code; do not leave the solution visible in comments.

## Verification before finishing
1. Every project in a course builds: `dotnet build`.
2. Every quiz test project passes: `dotnet test`.
3. Every example runs: `dotnet run` produces the expected output described in its readme.md.
4. Record the verification result in the course creation log.

## Progress logging
Log progress in `Tools/course_creation_log.log` so work can resume after interruptions. Append one entry per work session using this format:

```
[YYYY-MM-DD] <course-or-chapter path> — <session summary>
  Done: <what was completed>
  Next: <what remains, most important first>
```

Always read the most recent entries for the course you are working on before starting, and update the entry when the session ends.

## Git and version control
Agents should develop and test courses in feature branches, then create pull requests when a course is ready. Only reusable tools should be tracked and committed; temporary tools are not tracked.

- Branch naming: `course/chapter<N>-course<M>-<short-slug>` (e.g., `course/chapter1-course2-variables`)
- PR title format: `[Chapter N] <Course title>`
- Run `dotnet build` and `dotnet test` for every project touched before opening or updating a PR
- Never commit `bin/`, `obj/`, `.vs/`, or other build artifacts (use a .NET `.gitignore`, e.g., generated via `dotnet new gitignore`)

## Folder structure
Use these exact naming conventions (note consistent `Readme.md` casing):

- Root
    - Courses
        - Chapter 1 - Chapter title
            - Readme.md
            - Course 1 - Course title
                - Readme.md
                - Example
                    - Readme.md
                    - `console project`
                - Quiz
                    - Readme.md
                    - `xunit test project`
            - Course 2 - Course title
                - `same as above`
            - Final Project
                - Readme.md
        - Chapter 2
            - `same as above`
    - Tools
        - research_tools.py
        - course_creation_log.log