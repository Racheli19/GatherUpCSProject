using GatherUp.core.DO;

namespace GatherUp.Infrastructure.Data
{
    public static class EventHostData
    {
        public static List<EventHost> Hosts { get; } = new()
        {
            new EventHost
            {
                Id = 1,
                Name = "Tzipi Cohen",
                Email = "tzipi9313@gmail.com"
            }
        };
    }
}
