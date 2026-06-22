using GatherUp.core.DO;

namespace GatherUp.Infrastructure.Data
{
    public static class ManagerData
    {
        public static List<EventManager> Managers { get; } = new()
        {
            new EventManager
            {
                Id = 1,
                Name = "Rachel Cohen",
                Email = "rachelsalikov@gmail.com"
            }
        };
    }
}
