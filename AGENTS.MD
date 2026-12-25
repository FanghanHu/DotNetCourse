# Summary
This repo is a collection of C# and .Net courses. The target audience has no C# or .Net experience, but they do have experience in Javascript and related web frameworks.

## Course structures
The courses are grouped into chapters. Each chapter has a final project, each course in the chapter should teach part of the project. A course should contain an example portion with extensive comments and a readme.md file to guide the student. The course should also provide a quiz section that contains runnable tests that asks the student to fill a section of the code and run the program to verify the answer.

## Course creation
AI agents are responsible for planning and creating the course in this project. Agents should research the latest standards and practices from [offical training](https://learn.microsoft.com/en-us/training/dotnet/) website before planning or creating courses. scripts used for researching should be stored inside the `/Tools` folder.

During the planning phase, the agent will create the folder structure for the courses and create the readme.MD files without creating actual code. The readme.MD file should summarize what the course should teach, and it may be enriched later to add instructions and explainations by another session.

The actual course code will be created in multiple interruptable sessions, to ensure work can be continued after interruption, the agent should log their progress in the `course_creation_log.log` file.

## IDE
Visual Studio Code will be the designated IDE for this project, C# Dev Kit Extension will be installed.

## Git and version control
Agent should develope and test courses in feature branches, then create pull requests when a course is ready. Only reusable tools should be tracked and committed, temporary tools are not tracked.

## folder structure
- Root
    - Courses
        - Chapter 1 - Chapter title
            - Readme.MD
            - Course 1 - Course title
                - Readme.MD
                - Course
                    - Readme.MD
                - Quiz
                    - Readme.MD
            - Course 2 - Course title
                - ...same as above...
            - Final Project
                - Readme.MD
        - Chapter 2
            - ...same as above...
    - Tools
        - research_tools.py
        - course_creation_log.log