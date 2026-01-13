namespace MovieRental.Movie;

public interface IMovieFeatures
{
	Movie Save(Movie movie);
	List<Movie> GetAll(int page = 0, int pageSize = 10);
}