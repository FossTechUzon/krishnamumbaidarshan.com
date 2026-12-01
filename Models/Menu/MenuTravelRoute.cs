namespace FossTech.Models.Menu
{
    public class MenuTravelRoute
    {
        public int Id { get; set; }

        public Menu Menu { get; set; }
        public int MenuId { get; set; }

        public TravelRoute TravelRoute { get; set; }

        public int TravelRouteId { get; set; }
    }
}
