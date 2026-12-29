using ProtoTeam.Services;
using ProtoTeam.ViewModels;

namespace ProtoTeam.Components.Pages
{
    public partial class HouseOverview
    {
        public List<RoomViewModel> HouseRooms = [];

        private void ToggleBathroom()
        {
            var bathroom = HouseRooms.First(x => x.Name == "Bathroom");

            var outlet = bathroom.Components.First(x => x.ComponentType.Contains("out"));

            outlet.Status = !outlet.Status;
            BathroomStatus = outlet.Status;
        }

        private void ToggleLivingRoom()
        {
            var bathroom = HouseRooms.First(x => x.Name.Contains("Living"));

            var outlet = bathroom.Components.First(x => x.ComponentType.Contains("out"));

            outlet.Status = !outlet.Status;
            LivingRoomStatus = outlet.Status;
        }

        private void ToggleKitchen()
        {
            var bathroom = HouseRooms.First(x => x.Name == "Kitchen");

            var outlet = bathroom.Components.First(x => x.ComponentType.Contains("out"));

            outlet.Status = !outlet.Status;
            KitchenStatus = outlet.Status;
        }

        private void ToggleBedroom()
        {
            var bathroom = HouseRooms.First(x => x.Name == "Bedroom");

            var outlet = bathroom.Components.First(x => x.ComponentType.Contains("out"));

            outlet.Status = !outlet.Status;
            BedroomStatus = outlet.Status;
        }

        public bool BathroomStatus { get; set; }
        public bool LivingRoomStatus { get; set; }
        public bool BedroomStatus { get; set; }
        public bool KitchenStatus { get; set; }

        public async Task LoadData()
        {
            var rooms = await RoomService.GetRoomsAsync();
            HouseRooms = rooms.Select(r => new RoomViewModel(r, RoomService)).ToList();

            BathroomStatus = HouseRooms.First(x => x.Name == "Bathroom").Components.First(x => x.ComponentType.Contains("out")).Status;
            LivingRoomStatus = HouseRooms.First(x => x.Name == "Living room").Components.First(x => x.ComponentType.Contains("out")).Status;
            BedroomStatus = HouseRooms.First(x => x.Name == "Bedroom").Components.First(x => x.ComponentType.Contains("out")).Status;
            KitchenStatus = HouseRooms.First(x => x.Name == "Kitchen").Components.First(x => x.ComponentType.Contains("out")).Status;
        }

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

                    switch (r.Name)
                    {
                        case "Bathroom":
                            BathroomStatus = outletViewModel.Status;
                            break;
                        case "Living room":
                            LivingRoomStatus = outletViewModel.Status;
                            break;
                        case "Bedroom":
                            BedroomStatus = outletViewModel.Status;
                            break;
                        case "Kitchen":
                            KitchenStatus = outletViewModel.Status;
                            break;
                    }

                    InvokeAsync(StateHasChanged);
                }
            }
        }
    }
}
