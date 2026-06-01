Here's the complete README file content. Copy this once and paste into `README.md`:



```markdown

\# school management system



a full-stack web application for managing students with role-based access control (teacher and student).



\## project overview



this application allows teachers to perform crud operations (create, read, update, delete) on student records, while students can only view the data. the backend uses asp.net core web api with entity framework core (database first approach), and the frontend is built with react.



\## technology stack



\### backend

\- asp.net core web api (.net 10.0)

\- entity framework core (database first)

\- sql server database

\- jwt authentication

\- xunit for unit testing (14 tests)



\### frontend

\- react 18

\- axios for api calls

\- jest for unit testing (16 tests)



\### database

\- sql server with tables: users, students



\## prerequisites



\- .net 10.0 sdk or later

\- node.js (v16 or later)

\- sql server (express or developer edition)

\- sql server management studio (ssms)



\## complete setup guide



\### step 1: create database



open ssms, connect to your local server, run this query:



```sql

create database schooldb;

go



use schooldb;

go



create table users (

&#x20;   id int identity(1,1) primary key,

&#x20;   name nvarchar(100) not null,

&#x20;   dob date not null,

&#x20;   designation nvarchar(50) not null,

&#x20;   email nvarchar(100) unique not null,

&#x20;   passwordhash nvarchar(256) not null

);



create table students (

&#x20;   id int identity(1,1) primary key,

&#x20;   name nvarchar(100) not null,

&#x20;   age int not null,

&#x20;   course nvarchar(100) not null

);



insert into users (name, dob, designation, email, passwordhash) values 

('nithin teacher', '1985-05-15', 'teacher', 'teacher@school.com', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f'),

('jane student', '2005-08-20', 'student', 'student@school.com', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f');



insert into students (name, age, course) values 

('jane student', 20, 'btech computer science');

```



\### step 2: run backend



open terminal 1:



```bash

cd schoolapi

dotnet restore

dotnet run

```



backend runs at: `http://localhost:5091`



\### step 3: run frontend



open terminal 2:



```bash

cd school-ui

npm install

npm start

```



frontend runs at: `http://localhost:3000`



\## login credentials



\*\*teacher account:\*\*

\- email: teacher@school.com

\- password: password123



\*\*student account:\*\*

\- email: student@school.com

\- password: password123



\## features by role



| role | can do |

|------|--------|

| teacher | view, add, delete, update students |

| student | view students only (read-only) |



\## api endpoints



| method | endpoint | access |

|--------|----------|--------|

| post | /api/auth/login | public |

| post | /api/auth/register | public |

| get | /api/student | authenticated |

| post | /api/student | teacher only |

| delete | /api/student/{id} | teacher only |

| put | /api/student/{id} | teacher only |



\## run unit tests



\*\*backend tests:\*\*

```bash

cd schoolapi.tests

dotnet test

```

expected: 14 tests passing



\*\*frontend tests:\*\*

```bash

cd school-ui

npm test

```

press 'a' to run all, expected: 16 tests passing



\## project structure



```

q3\_phase06/

├── schoolapi/              # backend

│   ├── controllers/       # api endpoints

│   ├── models/           # database models

│   └── program.cs

├── schoolapi.tests/       # backend unit tests

└── school-ui/            # react frontend

&#x20;   ├── src/

&#x20;   │   ├── api/          # axios config

&#x20;   │   ├── app.js        # main component

&#x20;   │   └── app.test.js   # frontend tests

&#x20;   └── package.json

```



\## troubleshooting



| issue | solution |

|-------|----------|

| database connection error | check sql server is running and connection string in appsettings.json |

| port already in use | stop other processes or change port in appsettings.json |

| cors error | ensure backend is running on port 5091 |

| build fails | run `dotnet restore` or `npm install` |



\## github repository



https://github.com/nithinreddy22/entity\_fw\_dbfirst





