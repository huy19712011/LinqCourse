using LinqCourse;

var games = new List<Game>
{
    new Game { Title = "The Legend of Zelda", Genre = "Adventure", ReleaseYear = 1986, Rating = 9.5, Price = 60 },
    new Game { Title = "Super Mario Bros.", Genre = "Platformer", ReleaseYear = 1985, Rating = 9.2, Price = 50 },
    new Game { Title = "Elden Ring", Genre = "RPG", ReleaseYear = 2022, Rating = 9.8, Price = 50 },
    new Game { Title = "Stardew Valley", Genre = "Simulation", ReleaseYear = 2016, Rating = 9.0, Price = 15 },
    new Game { Title = "Tetris", Genre = "Puzzle", ReleaseYear = 1984, Rating = 8.9, Price = 10 }
};

// 1.
/*
var allTitlesOfGames = games.Select(game => game.Title);
foreach (var title in allTitlesOfGames)
{
    Console.WriteLine(title);
}
*/

// 2.
/*
var rpgGames = games.Where(game => game.Genre == "RPG");

foreach (var game in rpgGames)
{
    Console.WriteLine(game.Title);
}
*/

// 3.
/*
var modernGamesExist = games.Any(game => game.ReleaseYear >= 2022);
Console.WriteLine($"Are there any modern games? {modernGamesExist}");
*/

// 4.
/*
var sortedByYear = games.OrderBy(g => g.ReleaseYear);
foreach (var game in sortedByYear)
{
    Console.WriteLine($"{game.Title} {game.ReleaseYear}");
}
*/

// 5.
/*
var averagePrice = games.Average(g => g.Price);
Console.WriteLine($"Average Game Price: {averagePrice}");

var highestRating = games.Max(g => g.Rating);
var bestGame = games.First(g => g.Rating == highestRating);
Console.WriteLine($"Best Game: {bestGame.Title} {bestGame.Rating}");
*/

// 6.
/*
var gamesByGroup = games.GroupBy(g => g.Genre);
foreach (var group in gamesByGroup)
{
    Console.WriteLine($"Genre: {group.Key}");

    foreach (var game in group)
    {
        Console.WriteLine(game.Title);
    }
}
*/

// 7.
/*
var budgetAdventureGames = games
    .Where(g => g.Genre == "Adventure" && g.Price <= 60)
    .OrderByDescending(g => g.Rating)
    .Select(g => $"{g.Title} - {g.Price} - {g.Rating}");

foreach (var game in budgetAdventureGames)
    Console.WriteLine(game);
*/

// 8.
/*
var paginatedGames = games.Skip(2).Take(3);
foreach (var game in paginatedGames)
    Console.WriteLine(game.Title);
*/

// 9. Others
/*
var adventureGames = games.Where(g => g.Genre == "Adventure");

var adventureGamesQuery = from g in games
                          where g.Genre == "Adventure"
                          select g;

foreach (var game in adventureGames)
    Console.WriteLine(game.Title);
*/

// 10.
/*
var cheapestGame = games.OrderBy(g => g.Price).First();
Console.WriteLine($"{cheapestGame.Title} - {cheapestGame.Price} - {cheapestGame.Rating}");
*/

// 11.
var genres = games.Select(g => g.Genre).Distinct();
foreach (var genre in genres)
    Console.WriteLine(genre);