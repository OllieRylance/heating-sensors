using ProtoTeam.Core;
using ProtoTeam.Core.Models;

namespace ProtoTeam.ViewModels
{
    public class RoomViewModel
    {
        private readonly IRoomService _roomService;

        public string Id { get; set; }
        public string Name { get; set; }
        public IEnumerable<ComponentViewModel> Components;

        public RoomViewModel(Room room, IRoomService roomService)
        {
            _roomService = roomService;
            Id = room.Id;
            Name = room.Name;
            Components = room.Components.Select(c => new ComponentViewModel(c, _roomService)).ToList();
        }
    }
}
