# users app

registration, sign in and a table to block, unblock and delete users

- app: https://itransition-task5-users.onrender.com
- video: https://github.com/anxchywl/itransition-task5-users/releases/download/v1.0/demo.mp4

## how it works

- email is unique thanks to the index `IX_Accounts_Email`, the code only catches its error
- blocked and deleted users lose access on the next request
- confirmation and password reset links are sent by email in the background

## run

```
docker compose up -d
dotnet run
```

local app: http://localhost:5016
test mailbox: http://localhost:8025

## stack

ASP.NET Core Razor Pages, EF Core, PostgreSQL, MailKit, Bootstrap
