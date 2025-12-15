using System;
using System.Collections.Generic;

// delegate that points to acknowledge() method of MovieCollection
public delegate void MovieOperationDelegate(string message);

public class Movie
{
    private static int IdSeed = 1;

    public int movieID { get; }
    public string title { get; set; }
    public string actor { get; set; }
    public string actress { get; set; }
    public string releaseYear { get; set; }

    public Movie(string title, string actor, string actress, string releaseYear)
    {
        movieID = IdSeed++;
        this.title = title;
        this.actor = actor;
        this.actress = actress;
        this.releaseYear = releaseYear;
    }
}

public class MovieCollection : Dictionary<int, Movie>
{
    // delegate reference
    public MovieOperationDelegate notifyUser;
    public string Language { get; set; }

    // method order changed
    public bool DisplayMovies()
    {
        if (this.Count == 0)
        {
            Console.WriteLine($"No {Language} movies available");
            return false;
        }

        Console.WriteLine($"\n====== {Language} ========");
        foreach (var entry in this)
        {
            Movie m = entry.Value;
            Console.WriteLine(
                $"ID: {m.movieID}, Title: {m.title}, Actor: {m.actor}, Actress: {m.actress}, Year: {m.releaseYear}"
            );
        }
        return true;
    }

    public void AddMovie(Movie movie)
    {
        this.Add(movie.movieID, movie);
        notifyUser.Invoke($"\n{movie.title} added successfully");
    }

    public void RemoveMovie(int movieId)
    {
        if (this.ContainsKey(movieId))
        {
            string removedTitle = this[movieId].title;
            this.Remove(movieId);
            notifyUser.Invoke($"\n{removedTitle} removed successfully");
        }
        else
        {
            notifyUser.Invoke($"Movie ID: {movieId} not found");
        }
    }

    public void MovieCount()
    {
        notifyUser.Invoke($"Total {Language} movies = {this.Count}");
    }
}

public class MovieManager
{
    public void ShowAcknowledgement(string message)
    {
      
        Console.WriteLine(message);
       
    }
}

public class Program
{
    static void Main()
    {
        MovieManager uiManager = new MovieManager();

        MovieCollection hindiStore = new MovieCollection { Language = "Hindi" };
        MovieCollection teluguStore = new MovieCollection { Language = "Telugu" };
        MovieCollection englishStore = new MovieCollection { Language = "English" };

        // delegate assignments
        hindiStore.notifyUser = uiManager.ShowAcknowledgement;
        teluguStore.notifyUser = uiManager.ShowAcknowledgement;
        englishStore.notifyUser = uiManager.ShowAcknowledgement;

        while (true)
        {
            Console.WriteLine("\n =============== MOVIE MANAGEMENT SYSTEM =============== ");
            Console.WriteLine("1. Add Movie");
            Console.WriteLine("2. Remove Movie");
            Console.WriteLine("3. Get Movie Count");
            Console.WriteLine("4. Display Movies");
            Console.WriteLine("5. Exit");

            Console.Write("Enter an option number: ");

            int menuChoice;
            try
            {
                menuChoice = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (menuChoice == 5)
                break;

            Console.WriteLine("\nSelect Language:");
            Console.WriteLine("1. Hindi");
            Console.WriteLine("2. Telugu");
            Console.WriteLine("3. English");

            Console.Write("Enter an option number: ");

            int languageOption;
            try
            {
                languageOption = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Please enter a valid language option.");
                continue;
            }

            MovieCollection activeCollection;

            switch (languageOption)
            {
                case 1:
                    activeCollection = hindiStore;
                    break;
                case 2:
                    activeCollection = teluguStore;
                    break;
                case 3:
                    activeCollection = englishStore;
                    break;
                default:
                    Console.WriteLine("Invalid option selected");
                    continue;
            }

            switch (menuChoice)
            {
                case 1:
                    Console.Write("Title: ");
                    string movieTitle = Console.ReadLine();

                    Console.Write("Actor: ");
                    string leadActor = Console.ReadLine();

                    Console.Write("Actress: ");
                    string leadActress = Console.ReadLine();

                    Console.Write("Release Year: ");
                    string year = Console.ReadLine();

                    Movie newMovie = new Movie(movieTitle, leadActor, leadActress, year);
                    activeCollection.AddMovie(newMovie);
                    break;

                case 2:
                    if (!activeCollection.DisplayMovies())
                        continue;

                    Console.Write("\nEnter Movie ID to remove: ");

                    int removeId;
                    try
                    {
                        removeId = int.Parse(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("Invalid Movie ID.");
                        continue;
                    }

                    activeCollection.RemoveMovie(removeId);
                    break;

                case 3:
                    activeCollection.MovieCount();
                    break;

                case 4:
                    activeCollection.DisplayMovies();
                    break;

                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
        }
    }
}
