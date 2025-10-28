
I spent approximately 6 hours on this task.
If I had more time, I would implement a service that can access the device GPS to determine the current city
automatically, so the system would fetch environmental data without requiring the user to manually enter the
city name.

My favorite programming language is C#. The most useful thing I recently learned is how to consume an API from
an external service. I learned this while working on this task, understanding what steps were necessary and
implementing it.

For example:

private readonly HttpClient _httpClient;
private readonly string _apiKey;

public OpenWeatherService(HttpClient httpClient, IConfiguration config)
{
    _httpClient = httpClient;
    _apiKey = config["OpenWeather:ApiKey"] ?? throw new Exception("OpenWeather:ApiKey");
}

I haven’t had direct experience troubleshooting production performance issues yet.
I think one of the factors that can lead to performance issues is not following Clean Code principles.
Clean Code helps ensure that the program's logic is not duplicated and that unnecessary complexity is avoided,
which in turn prevents performance degradation.

I read the book *“Clean Code”* by Robert C. Martin (Persian translation).
From it, I learned the importance of writing simple, readable, and maintainable code.I tried to apply these
ideas while working on this task by structuring the project with Clean Architecture and focusing on writing
cleaner code.

At first, I thought the task would be simple. However, when I reached the Infrastructure layer, I realized I had
no idea how to proceed. After researching and learning what to do, I discovered that although the task seems
simple at first glance, it is actually full of important details and challenges. This test pushed me to think
carefully about architecture, dependency management, API integration, and testing. Overall, it was a very
valuable experience that helped me learn a lot and improve my understanding of Clean Architecture and
real-world application design.

{
  "name": "Mohammad Reza",
  "role": "Junior Backend Developer",
  "experience": "Three Months",
  "skills": {
    "C#",
    "ASP.NET Core",
    "Entity Framework (EF) Core",
    "Entity Framework",
    "Microsoft SQL Server",
    "Clean Architecture",
    "CQRS",
    "Object-Oriented Programming (OOP)",
    "SOLID Principles",
    "Clean Code",
    "Git"
  }
}
