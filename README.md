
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

## 4. Tools & Technologies

### 4.1 IDEs & Editors
![Visual Studio Code](https://img.shields.io/badge/Visual%20Studio%20Code-007ACC?style=for-the-badge&logo=visualstudiocode&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)
![PyCharm](https://img.shields.io/badge/PyCharm-000000?style=for-the-badge&logo=pycharm&logoColor=white)
![Jupyter Notebook](https://img.shields.io/badge/Jupyter-F37626?style=for-the-badge&logo=jupyter&logoColor=white)

### 4.2 Frontend
![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)
![CSS3](https://img.shields.io/badge/CSS3-1572B6?style=for-the-badge&logo=css3&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)
![React](https://img.shields.io/badge/React-20232A?style=for-the-badge&logo=react&logoColor=61DAFB)
![TailwindCSS](https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=for-the-badge&logo=tailwind-css&logoColor=white)
![Zustand](https://img.shields.io/badge/Zustand-443E38?style=for-the-badge&logo=react&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white)
<!-- ![Material UI](https://img.shields.io/badge/Material--UI-0081CB?style=for-the-badge&logo=material-ui&logoColor=white) -->
<!-- ![Redux](https://img.shields.io/badge/Redux-593D88?style=for-the-badge&logo=redux&logoColor=white) -->
<!-- ![Recharts](https://img.shields.io/badge/Recharts-22B5BF?style=for-the-badge&logo=react&logoColor=white) -->
<!-- ![Bootstrap](https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white) -->

### 4.3 Backend
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET Core Web APIs](https://img.shields.io/badge/ASP.NET%20Core%20Web%20API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Hangfire](https://img.shields.io/badge/Hangfire-005596?style=for-the-badge&logo=dotnet&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-DC382D?style=for-the-badge&logo=redis&logoColor=white)
<!-- ![Quartz.NET](https://img.shields.io/badge/Quartz.NET-21759B?style=for-the-badge&logo=dotnet&logoColor=white) -->

### 4.4 AI & Data Layer
![Python](https://img.shields.io/badge/Python-3776AB?style=for-the-badge&logo=python&logoColor=white)
![FastAPI](https://img.shields.io/badge/FastAPI-009688?style=for-the-badge&logo=fastapi&logoColor=white)
![Flask](https://img.shields.io/badge/Flask-000000?style=for-the-badge&logo=flask&logoColor=white)
![Pandas](https://img.shields.io/badge/Pandas-150458?style=for-the-badge&logo=pandas&logoColor=white)
![NumPy](https://img.shields.io/badge/NumPy-013243?style=for-the-badge&logo=numpy&logoColor=white)
![Scikit-Learn](https://img.shields.io/badge/scikit--learn-F7931E?style=for-the-badge&logo=scikitlearn&logoColor=white)
![RAG / LLMs](https://img.shields.io/badge/RAG%20%2F%20LLMs-412991?style=for-the-badge&logo=openai&logoColor=white)

### 4.5 Database
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)
<!-- ![Azure SQL](https://img.shields.io/badge/Azure%20SQL-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white) -->

### 4.6 APIs, Version Control & Project Management
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![Git](https://img.shields.io/badge/Git-F05032?style=for-the-badge&logo=git&logoColor=white)
![GitHub](https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white)
![Trello](https://img.shields.io/badge/Trello-0052CC?style=for-the-badge&logo=trello&logoColor=white)
![MS Office](https://img.shields.io/badge/MS%20Office-D83B01?style=for-the-badge&logo=microsoftoffice&logoColor=white)
<!-- ![Postman](https://img.shields.io/badge/Postman-FF6C37?style=for-the-badge&logo=postman&logoColor=white) -->
<!-- ![Jira](https://img.shields.io/badge/Jira-0052CC?style=for-the-badge&logo=jira&logoColor=white) -->
<!-- ![MS Project](https://img.shields.io/badge/MS%20Project-217346?style=for-the-badge&logo=microsoft&logoColor=white) -->

### 4.7 Design & System Architecture
![Figma](https://img.shields.io/badge/Figma-F24E1E?style=for-the-badge&logo=figma&logoColor=white)
![Adobe XD](https://img.shields.io/badge/Adobe%20XD-FF61F6?style=for-the-badge&logo=adobexd&logoColor=white)
![Draw.io](https://img.shields.io/badge/Draw.io-F08705?style=for-the-badge&logo=diagramsdotnet&logoColor=white)
![PlantUML](https://img.shields.io/badge/PlantUML-77A832?style=for-the-badge&logo=uml&logoColor=white)
![ERD Plus](https://img.shields.io/badge/ERD%20Plus-2B579A?style=for-the-badge&logo=databricks&logoColor=white)

## 5. Project's Association

We're working in this project as our FYP which is associated with [University of the Punjab, Lahore](https://pu.edu.pk/). We're final year students of Bachelor's of Science in Computer Science (BSCS). We're very motivated, excited and ambitious to complete this project with all skills and efforts we can put on it. We're aiming to get recognized as one of top FYP groups in [Govt. Graduate College of Science, Wahdat Road, Lahore](https://sites.google.com/gcslahore.edu.pk/ggcs/) which is affiliated with University of the Punjab.

## 6. Our Team

| Name | Roles | Profiles |
|-|-|-|
| **Talha Ahmad** | *Founder & Team Lead, Backend Engineer, Documentation Writer* | [Email](mailto:talha.ahmad.tech@gmail.com), [GitHub](https://github.com/TalhaAhmad-Codes), [LinkedIn](https://www.linkedin.com/in/talha-ahmad-tech/), [Instagram](https://www.instagram.com/talhaahmadtech/), [Facebook](https://www.facebook.com/profile.php?id=61585650534820) |
| **Hafiz Muhammad Raza** | *Frontend Developer, QA Testing* | [Email](mailto:hafizraza2911@gmail.com), [GitHub](https://github.com/Raza2911-rd), [LinkedIn](https://www.linkedin.com/in/raza-humayun-tech/), [Instagram](#), [Facebook](#) |
| **Furqan Moin** | *Frontend Developer, Design Engineer, Asst. Database Designer* | [Email](mailto:furqanmoin213@gmail.com), [GitHub](https://github.com/furqanmoein), [LinkedIn](https://www.linkedin.com/in/furqan-moin-737a2828b/), [Instagram](#), [Facebook](#) |
| **Areeb Siddiqui** | *AI/ML Engineer, QA Testing* | [Email](mailto:we.entertain.you2@gmail.com), [GitHub](https://github.com/Areeb-code), [LinkedIn](#), [Instagram](https://www.linkedin.com/in/areeb-siddiqui-ar-code/), [Facebook](#) |
