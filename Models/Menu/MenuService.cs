namespace FossTech.Models.Menu
{
    public class MenuService
    {
        public int Id { get; set; }

        public Menu Menu { get; set; }
        public int MenuId { get; set; }

        public Service Service { get; set; }

        public int ServiceId { get; set; }
    }
}
