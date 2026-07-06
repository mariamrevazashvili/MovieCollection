# MovieCollection

ეს არის ვებ-აპლიკაცია ფილმების კოლექციის სამართავად. პროექტი აგებულია **.NET 10** ეკოსისტემაში და შედგება ორი დამოუკიდებელი ნაწილისგან:  ბექენდ API და ფრონტენდ MVC კლიენტი.

---

##  გამოყენებული ტექნოლოგიები (Tech Stack)

* **Backend:** ASP.NET Core Web API, Entity Framework Core, SQL Server (LocalDB).
* **Frontend:** ASP.NET Core MVC, Razor Views, Bootstrap.
* **Security & Auth:** JWT (JSON Web Tokens) ავტორიზაცია, Session-based Token Management (სესიებში ტოკენების უსაფრთხო შენახვა).

---

# 🔒 წვდომის ლოგიკა და უფლებები (Access Control)

* **სტუმარი (Anonymous User):** აპლიკაციაში შესვლის გარეშე მომხმარებელს შეუძლია მხოლოდ მთავარ გვერდზე ფილმების სიის დათვალიერება (Read-Only access).
* **ავტორიზებული მომხმარებელი (Logged-in User):** სისტემაში შესვლის შემდეგ მომხმარებელს ეხსნება სრული წვდომა (CRUD) ფილმების მართვაზე — ახლის დამატება (Create), არსებულის რედაქტირება (Edit) და წაშლა (Delete). ასევე, ნავიგაციის პანელი (Navbar) დინამიურად იცვლება და მალავს Login/Register ლინკებს.

---

# 🔑 სატესტო მომხმარებლების მონაცემები ჟიურისთვის (Test Credentials)

პროექტის მარტივად და სწრაფად შესამოწმებლად, შეგიძლიათ გამოიყენოთ ბაზაში უკვე არსებული სატესტო მომხმარებლები:

| მომხმარებელი (Username) | პაროლი (Password) | წვდომის დონე |

| **admin** | `1234` | სრული CRUD წვდომა |
| **test1** | `12345` | სრული CRUD წვდომა |

> 💡 **შენიშვნა:** აპლიკაციაში სრულყოფილად მუშაობს რეგისტრაციის ფუნქციონალიც (**📝 Register**). ჟიურის წევრებს ნებისმიერ დროს შეგიძლიათ წამებში შექმნათ ახალი მომხმარებელი, შეხვიდეთ სისტემაში და ისე გამოსცადოთ ფილმების დამატება/რედაქტირება/წაშლა.

---

# 🚀 როგორ გავუშვათ პროექტი (How to Run)

1. გახსენით სოლუშენი Visual Studio-ში.
2. დარწმუნდით, რომ ჩართულია **Multiple Startup Projects** (Solution-ზე მარჯვენა წკაპი -> Properties -> Startup Project -> მონიშნეთ *Multiple startup projects* და ორივე პროექტს, `API`-ს და `MVC`-ს, გასწვრივ აურჩიეთ *Start*).
3. დააჭირეთ მწვანე **Start** ღილაკს.
4. ბექენდის (API) ჩაიტვირთვისთვის უნდა მივუთითონ /Swagger-ით, ხოლო ფრონტენდი (MVC) ავტომატურად გაიხსნება ბრაუზერის მთავარ გვერდზე.

---

# ფილმების სია

ბაზაში არსებული ფილმები:

№1
{
  "title": "The Shawshank Redemption",
  "year": 1994,
  "rating": 9.3,
  "durationMinutes": 142,
  "directorId": 1,
  "genreId": 1
}
DirectorId: 1 → Frank Darabont
GenreId: 1 → Drama
________________________________________
№2
{
  "title": "The Godfather",
  "year": 1972,
  "rating": 9.2,
  "durationMinutes": 175,
  "directorId": 2,
  "genreId": 2
}
DirectorId: 2 → Francis Ford Coppola
GenreId: 2 → Crime
________________________________________
№3
{
  "title": "The Dark Knight",
  "year": 2008,
  "rating": 9.1,
  "durationMinutes": 152,
  "directorId": 3,
  "genreId": 3
}
DirectorId: 3 → Christopher Nolan
GenreId: 3 → Action
________________________________________
№4
{
  "title": "The Godfather Part II",
  "year": 1974,
  "rating": 9.0,
  "durationMinutes": 202,
  "directorId": 2,
  "genreId": 2
}
DirectorId: 2 → Francis Ford Coppola
GenreId: 2 → Crime
________________________________________
№5
{
  "title": "12 Angry Men",
  "year": 1957,
  "rating": 9.0,
  "durationMinutes": 96,
  "directorId": 4,
  "genreId": 1
}
DirectorId: 4 → Sidney Lumet
GenreId: 1 → Drama
________________________________________
№6
{
  "title": "The Lord of the Rings: The Return of the King",
  "year": 2003,
  "rating": 9.0,
  "durationMinutes": 201,
  "directorId": 5,
  "genreId": 7
}
DirectorId: 5 → Peter Jackson
GenreId: 7 → Adventure
________________________________________
№7
{
  "title": "Schindler's List",
  "year": 1993,
  "rating": 9.0,
  "durationMinutes": 195,
  "directorId": 6,
  "genreId": 1
}
DirectorId: 6 → Steven Spielberg
GenreId: 1 → Drama
________________________________________
№8
{
  "title": "The Lord of the Rings: The Fellowship of the Ring",
  "year": 2001,
  "rating": 8.9,
  "durationMinutes": 178,
  "directorId": 5,
  "genreId": 7
}
DirectorId: 5 → Peter Jackson
GenreId: 7 → Adventure
________________________________________
№9
{
  "title": "Pulp Fiction",
  "year": 1994,
  "rating": 8.8,
  "durationMinutes": 154,
  "directorId": 7,
  "genreId": 2
}
DirectorId: 7 → Quentin Tarantino
GenreId: 2 → Crime
________________________________________
№10
{
  "title": "The Good, the Bad and the Ugly",
  "year": 1966,
  "rating": 8.8,
  "durationMinutes": 178,
  "directorId": 8,
  "genreId": 6
}
DirectorId: 8 → Sergio Leone
GenreId: 6 → Western
________________________________________


სურვილის შეთხვევაში შეგიძლიათ დაამატოთ:

№11
{
  "title": "The Lord of the Rings: The Two Towers",
  "year": 2002,
  "rating": 8.8,
  "durationMinutes": 179,
  "directorId": 5,
  "genreId": 7
}
DirectorId: 5 → Peter Jackson
GenreId: 7 → Adventure
________________________________________
№12
{
  "title": "Forrest Gump",
  "year": 1994,
  "rating": 8.8,
  "durationMinutes": 142,
  "directorId": 9,
  "genreId": 1
}
DirectorId: 9 → Robert Zemeckis
GenreId: 1 → Drama
________________________________________
№13
{
  "title": "Fight Club",
  "year": 1999,
  "rating": 8.8,
  "durationMinutes": 139,
  "directorId": 10,
  "genreId": 1
}
DirectorId: 10 → David Fincher
GenreId: 1 → Drama
________________________________________
№14
{
  "title": "Inception",
  "year": 2010,
  "rating": 8.8,
  "durationMinutes": 148,
  "directorId": 3,
  "genreId": 5
}
DirectorId: 3 → Christopher Nolan
GenreId: 5 → Sci-Fi
________________________________________
№15
{
  "title": "Star Wars: Episode V - The Empire Strikes Back",
  "year": 1980,
  "rating": 8.7,
  "durationMinutes": 124,
  "directorId": 11,
  "genreId": 4
}
DirectorId: 11 → Irvin Kershner
GenreId: 4 → Fantasy
________________________________________
№16
{
  "title": "The Matrix",
  "year": 1999,
  "rating": 8.7,
  "durationMinutes": 136,
  "directorId": 12,
  "genreId": 5
}
DirectorId: 12 → Lana Wachowski
GenreId: 5 → Sci-Fi
________________________________________
№17
{
  "title": "Interstellar",
  "year": 2014,
  "rating": 8.7,
  "durationMinutes": 169,
  "directorId": 3,
  "genreId": 5
}
DirectorId: 3 → Christopher Nolan
GenreId: 5 → Sci-Fi
________________________________________
№18
{
  "title": "GoodFellas",
  "year": 1990,
  "rating": 8.7,
  "durationMinutes": 145,
  "directorId": 13,
  "genreId": 2
}
DirectorId: 13 → Martin Scorsese
GenreId: 2 → Crime
________________________________________
№19
{
  "title": "One Flew Over the Cuckoo's Nest",
  "year": 1975,
  "rating": 8.6,
  "durationMinutes": 133,
  "directorId": 14,
  "genreId": 1
}
DirectorId: 14 → Milos Forman
GenreId: 1 → Drama
________________________________________
№20
{
  "title": "Seven",
  "year": 1995,
  "rating": 8.6,
  "durationMinutes": 127,
  "directorId": 10,
  "genreId": 2
}
DirectorId: 10 → David Fincher
GenreId: 2 → Crime
