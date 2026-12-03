namespace CinemaGo.Domain;

public class Movie
{
    public string MovieId { get; }
    public string Title { get; private set; }
    public string Genre { get; private set; }
    public int DurationMinutes { get; private set; }
    public string AgeRating { get; private set; }

    public Movie(string movieId, string title, string genre, int durationMinutes, string ageRating)
    {
        MovieId = Validation.NotEmpty(movieId, "Movie ID");
        Title = Validation.NotEmpty(title, "Title");
        Genre = Validation.NotEmpty(genre, "Genre");
        DurationMinutes = Validation.Positive(durationMinutes, "Duration");
        AgeRating = Validation.NotEmpty(ageRating, "Age rating");
    }

    public void Update(string title, string genre, int durationMinutes, string ageRating)
    {
        Title = Validation.NotEmpty(title, "Title");
        Genre = Validation.NotEmpty(genre, "Genre");
        DurationMinutes = Validation.Positive(durationMinutes, "Duration");
        AgeRating = Validation.NotEmpty(ageRating, "Age rating");
    }
}
