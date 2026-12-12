<p align="center"><picture>
  <source media="(prefers-color-scheme: dark)" srcset="./docs/banner-dark.png">
  <img src="./docs/banner.png" height=140 width=700 alt="CONreference wide logo">
</picture></p>

## About CONreference

CONreference is an attempt at a conference poster and timetable generator, developed in ASP.NET and PostgreSQL, as a part of a home assignment at MCAST.

## Features

- [x] CRUD conferences and their timetables
- [ ] Generate PDFs of events in 3 styles: Professional, Minimal, and Conference
- [ ] Generate PDFs of event programmes/timetables in a single layout
- [ ] Allow users to download generated PDFs directly, or access later through a direct link
- [x] Change generated document storage though project configuration
- [x] Everything is implemented using abstraction, expandable classes and interfaces

## Setup
```bash
git clone https://github.com/baltimoore/MCAST-enterprise_programming.git ./CONreference
cd CONreference

# update the ConReference connection string within `Frontend/appsettings.json`
# IT EXPECTS A POSTGRES CONNECTION

dotnet restore
dotnet ef database update
dotnet run
```

## License

ASP.NET is licensed under the MIT license. All used plugins within this project have their own licenses.
Custom code developed specifically for this project is licensed under the Unlicense.

AKA, do whatever the hell you want with it.

