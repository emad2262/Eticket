namespace Eticket.Models
{
    public class ActorMovies
    {
 
        public int ActorsId { get; set; }
        public int MoviesId { get; set; }

        // Navigation properties
        public Actors Actor { get; set; }
        public Movies Movie { get; set; }

    }
}
