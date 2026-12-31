# users app

registration, sign in and a table to block, unblock and delete users

- email is unique thanks to the index `IX_Accounts_Email`, the code only catches its error
- blocked and deleted users lose access on the next request
- confirmation and password reset links are sent by email in the background

## run

```
docker compose up -d
dotnet run
```

app: http://localhost:5016
test mailbox: http://localhost:8025

## stack

ASP.NET Core Razor Pages, EF Core, PostgreSQL, MailKit, Bootstrap
