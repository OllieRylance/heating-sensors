using Microsoft.AspNetCore.Components;
using ProtoTeam.ViewModels;

namespace ProtoTeam.Components.Pages
{
    /// <summary>
    /// Currently not used - but setup and ready to use if we wanted to display them on separate pages
    /// </summary>
    public partial class RoomDetail
    {
        //[Parameter]
        //public string Id { get; set; }

        //public RoomViewModel Room { get; set; } = new RoomViewModel();

        //public  IEnumerable<RoomViewModel> Rooms { get; set; }
        //private IEnumerable<ComponentViewModel>? _components;

        //protected override Task OnInitializedAsync()
        //{
        //    InitialiseComponents();
        //    InitialiseRooms();

        //    Room = Rooms.FirstOrDefault(x => x.Id.Equals(Id));

        //    return base.OnInitializedAsync();
        //}

        //private void InitialiseRooms()
        //{
        //    Rooms = new List<RoomViewModel>
        //    {
        //        new RoomViewModel { Id = "1", Name = "Living Room", Components = _components },
        //        new RoomViewModel { Id = "2", Name = "Bedroom", Components = _components },
        //        new RoomViewModel { Id = "3", Name = "Bathroom", Components = _components },
        //        new RoomViewModel { Id = "4", Name = "Kitchen", Components = _components },
        //    };
        //}

        //private void InitialiseComponents()
        //{
        //    _components = new List<ComponentViewModel>
        //    {
        //        new ComponentViewModel{ Id = "1", ComponentType = "sensor", Status = false },
        //        new ComponentViewModel{ Id = "2", ComponentType = "sensor", Status = true },
        //        new ComponentViewModel{ Id = "3", ComponentType = "light", Status = false },
        //        new ComponentViewModel{ Id = "4", ComponentType = "light", Status = true },
        //        new ComponentViewModel{ Id = "5", ComponentType = "light", Status = true },
        //    };
        //}
    }
}
