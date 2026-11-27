
using System;

// Enum declaration
enum Genre
{
    Fiction,
    NonFiction,
    Science
}

// Book class
class Book
{
    // Question 1: Private field
    private string password = "secret";

    // Question 2: Internal field
    internal int copiesInStock = 5;

    // Question 3: Public property
    public string Title { get; set; }

    // Question 4: Genre property
    public Genre Genre { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Book book = new Book();

        // Question 1: Private field
        // Console.WriteLine(book.password);
        // This causes an error because password is private.

        // Question 2: Internal field
        Console.WriteLine("Copies in Stock: " + book.copiesInStock);

        // Question 3: Public property
        book.Title = "C# Programming";
        Console.WriteLine("Book Title: " + book.Title);

        // Question 4: Assign and print Genre
        book.Genre = Genre.Science;
        Console.WriteLine("Book Genre: " + book.Genre);

        // Question 5: Print underlying integer values
        Console.WriteLine("Fiction: " + (int)Genre.Fiction);
        Console.WriteLine("NonFiction: " + (int)Genre.NonFiction);
        Console.WriteLine("Science: " + (int)Genre.Science);

        // Question 6: Convert integer to Genre
        int genreNumber = 1;
        Genre convertedGenre = (Genre)genreNumber;
        Console.WriteLine("Converted Genre: " + convertedGenre);

        // Question 7: Convert Genre to string
        Genre genre = Genre.Fiction;
        string genreString = genre.ToString();
        Console.WriteLine("Genre String: " + genreString);

        // Question 8: Convert string to Genre using Enum.Parse
        string genreText = "Science";
        Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine("Parsed Genre: " + parsedGenre);

        // Question 9: Convert string using Enum.TryParse
        string unknownGenreText = "Mystery";

        if (Enum.TryParse<Genre>(unknownGenreText, out Genre result))
        {
            Console.WriteLine("Genre: " + result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
