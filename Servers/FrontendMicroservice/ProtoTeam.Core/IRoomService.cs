using ProtoTeam.Core.Models;

namespace ProtoTeam.Core
{
    public interface IRoomService
    {
        Task<List<Room>> GetRoomsAsync();

        Task<List<Component>> GetComponentsAsync(string roomId);

        Task ToggleLight(Component c);

        Task TurnOnLight(Component c);

        Task TurnOffLight(Component c);

        Task<List<Component>> GetSensors();
    }
}
