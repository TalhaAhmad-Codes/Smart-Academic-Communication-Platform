
---

# Smart Academic Communication Platform

**Status:** 🚧 *Under-development*

## 1. Overview

This a platform for educational institutions such as colleges and universities to smartly organize their communication workflows in a centralized system and automate repetitive workflows as well. It provides spam filtering, student queries evaluator and prioritization, message summarizer, and FAQs chatbot for students.

## 2. Problem Statement

Educational institutions mostly rely on 3rd party applications for communication such as WhatsApp and Discord. These applications are for general usage and don't provide special features for academic communication workflows to make them efficient and reliable. There're several problems we addressed, faced by these institutions:
- There're group chats and channels authorities have to manually create and organize there chats which are partially organized due to public chats and spam clutter of students.
- Faculty might miss important student queries in this clutter.
- Faculty also got tired answering frequently asked questions of students.
- Students receive too much notifications on daily basis, so they might also miss important updates e.g, events, exams, fee etc.
- There're no reminders in traditional applications.
- Admin and faculty rewrite same message again and again to send it more than once within a timeframe.
- Students also get irrelevant information and the right one could burry under them.
- Users often don't read long messages and might miss some important highlights form these messages.
- Typical messaging apps don't have academic related data to target the audience precisely, send personalized alerts, and organize institutional communication workflows automatically.

## 3. Components in our Application

We're aiming to provide a complete solution to all these problems in communication inside educational institutions. Our application will provide following components:
1. **Authentication and Authorization**
    - User login and secure authentication.
    - Role based access (RBA) control via authorization.
2. **Two-Factor Authentication (2FA)**
    - Provides 2FA feature to make users’ accounts more secure from hackers/attackers.
    - It also triggers once in a single session when admin or faculty try to perform sensitive
tasks in the application.
3. **In-app Messages, Notifications and Email Service**
    - Provides in-app messaging support for quick notifications, short conversations
between faculty and student, and campaigns.
    - It also provides email support for sending OTP and some targeted campaigns.
4. **Academic Data Management**
    - Stores academic records to make workflows better and effective.
    - Handles specific SIS data for making the application personalized and support
targeted campaigns.
5. **Template Management System**
    - Creation of different templates for sending repeated and large number of messages.
    - Provides dynamic placeholders for personalized communication.
6. **Campaign Management System**
    - Provides campaign creation and scheduling workflows.
    - Selecting the target audience easily based on records in the database.
7. **Automation Rule Engine**
    - Works alongside campaigns and provides a system to automate them based on
defined rules by the user.
    - Provides user-friendly interface for managing and monitoring automated workflows.
8. **Analytics and Reporting**
    - Provides a dashboard for administrators and faculty members to track and visualize communication metrics and statistics of campaigns, automation rules, and other important data insights.
9. **Real-Time Communication Module**
    - Provides one-to-one chat functionality for student queries.
    - Making the feedback communication centralized inside the platform.
10. **Message Classification and Prioritization System**
    - Provides a system which uses machine learning classifier model to filter out
important and spam emails.
    - Prioritizing critical academic messages for better attention and response,
especially on student queries.
11. **FAQ Chatbot**
    - Provides a chatbot for students to give answers to frequently asked questions.
    - It helps faculty to fee-up from FAQs and give them time to focus on their primary duties.
12. **AI-Assisted Message Composition and Summarization**
    - Provides an AI assistant to help both faculties and students summarize large messages to highlight important points.
13. **AI-Based Query Evaluator**
    - Provides an intelligent model that evaluates student queries and automatically routes them to the appropriate staff or faculty member.
    - It also checks for FAQs and route such queries to the chatbot.
14. **Calendar Integration**
    - Provides calendar integration to manage different events throughout the application.
    - It helps faculty members and students to know about important events and receive reminders.
15. **File and Document Sharing Module**
    - Provides support for attachments in messages.
    - Enable document sharing among users.

![system-components-diagram](/docs/diagrams/Smart%20Academic%20Communication%20Platform%20Diagram.png)

## 4. Tools & Technologies Used

### 4.1 Development Tools:
The following IDEs provide strong support for specific development goals:
- Visual Studio Code / Visual Studio
- Pycharm

The following tools provide user-friendly platform for API testing:
- Swagger / Postman

The following tools provide strong support for version control to handle different conflicts while building the project:
- Git / GitHub

The following tools will be used for project management, designing and documentation writing:
- Jira / Trello / MS Project
- MS Office
- Draw.io, PlantUML, ERD Plus
- Figma / Adobe XD

### 4.2 Technologies:

The technology will be used for frontend development, which provides responsive and interactive user interfaces, is:
- React
- TailwindCSS / Bootstrap / Material UI
- Redux / Zustand
- Charts.js / Recharts

The technologies will be used for creating scalable and large backend system and ML models, are:
- Backend
    - C#
    - ASP.NET Core Web APIs
    - Entity Framework
    - Hangfire / Quartz.NET
    - SignalR
    - Redis
- AI Layer
    - Python
    - FastAPI / Flask
    - Pandas / Numpy
    - Sci-kit Learn
    - RAG / LLMs
    - Jupyter Notebook

The database management system that will be used in this project is:
- PostgreSQL / Azure SQL

## 5. Project's Association

We're working in this project as our FYP which is associated with University of the Punjab, Lahore. We're final year students of Bachelor's of Science in Computer Science (BSCS). We're very motivated, excited and ambitious to complete this project with all skills and efforts we can put on it. We'll hope to get recognized as one of top FYP groups in our college (Govt. Graduate College of Science, Wahdat Road, Lahore) which is affiliated with University of the Punjab.

## 6. Our Team

| Name | Roles | Profiles |
|-|-|-|
| **Talha Ahmad** | *Founder & Team Lead, Backend Engineer, Documentation Writer* | [Email](mailto:talha.ahmad.tech@gmail.com), [GitHub](https://github.com/TalhaAhmad-Codes), [LinkedIn](https://www.linkedin.com/in/talha-ahmad-tech/), [Instagram](https://www.instagram.com/talhaahmadtech/), [Facebook](https://www.facebook.com/profile.php?id=61585650534820) |
| **Hafiz Muhammad Raza** | *Frontend Developer, QA Testing* | [Email](mailto:), [GitHub](#), [LinkedIn](#), [Instagram](#), [Facebook](#) |
| **Furqan Moin** | *Frontend Developer, Design Engineer, Asst. Database Designer* | [Email](mailto:), [GitHub](#), [LinkedIn](#), [Instagram](#), [Facebook](#) |
| **Areeb Siddiqui** | *AI/ML Engineer, QA Testing* | [Email](mailto:), [GitHub](#), [LinkedIn](#), [Instagram](#), [Facebook](#) |
