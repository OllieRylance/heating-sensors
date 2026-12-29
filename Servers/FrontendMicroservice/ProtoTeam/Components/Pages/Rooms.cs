using ProtoTeam.Core.Models;
using ProtoTeam.ViewModels;

namespace ProtoTeam.Components.Pages
{
    public partial class Rooms : IDisposable
    {
        public List<RoomViewModel> HouseRooms = [];

        protected override void OnInitialized()
        {
            RoomState.OnChange += ToggleSensor;
        }

        public void Dispose()
        {
            RoomState.OnChange -= ToggleSensor;
        }

        private void ToggleSensor()
        {
            foreach (var r in HouseRooms)
            {
                var sensorViewModel = r.Components.First(x => x.ComponentType.Contains("open"));
                var outletViewModel = r.Components.First(x => x.ComponentType.Contains("out"));
                var updatedStatusComponent = RoomState.SensorStates.First(x => x.Id.Equals(sensorViewModel.Id));

                if (sensorViewModel.Status != updatedStatusComponent.Status)
                {
                    outletViewModel.Status = !updatedStatusComponent.Status;
                    sensorViewModel.Status = updatedStatusComponent.Status;

                    InvokeAsync(StateHasChanged);
                }
            }
        }

        private void ToggleAll(RoomViewModel r)
        {
            var statusToSet = !r.Components.First().Status;

            foreach (var component in r.Components)
            {
                component.Status = statusToSet;
            }
        }

        public async Task LoadData()
        {
            var rooms = await RoomService.GetRoomsAsync();
            HouseRooms = rooms.Select(r => new RoomViewModel(r, RoomService)).ToList();            
        }
    }
}
