using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using ProtoTeam.Core;
using ProtoTeam.Core.Models;

namespace ProtoTeam.Services
{
    public class RoomService(HttpClient http) : IRoomService
    {
        private readonly HttpClient _http = http;

        public async Task<List<Room>> GetRoomsAsync()
        {
            var outletJson = await _http.GetStringAsync("/api/get_all_outlets");
            var sensorJson = await _http.GetStringAsync("/api/get_all_sensors");
            var outletList = JsonSerializer.Deserialize<List<Component>>(outletJson);
            var sensorList = JsonSerializer.Deserialize<List<Component>>(sensorJson);

            if (outletList == null && sensorList == null) { return []; }

            List<Room> rooms = [];

            foreach (var c in outletList.Concat(sensorList))
            {
                var existingRoom = rooms.FirstOrDefault(x => x.Name.Equals(c.RoomName));
                if (existingRoom != null)
                {
                    existingRoom.Components.Add(c);
                }
                else
                {
                    rooms.Add(new Room()
                    {
                        Id = (rooms.Count + 1).ToString(),
                        Name = c.RoomName,
                        Components = [c]
                    });
                }
            }

            return rooms;
        }

        public async Task<List<Component>> GetComponentsAsync(string roomId)
        {
            return await Task.FromResult(new List<Component>
            {
                new Component
                {
                    Id = "1",
                    Type = "Light",
                    Status = false
                },
                new Component
                {
                    Id = "2",
                    Type = "Light",
                    Status = true
                },
                new Component
                {
                    Id = "3",
                    Type = "Heater",
                    Status = true
                },
                new Component
                {
                    Id = "4",
                    Type = "Light",
                    Status = false
                },
                new Component
                {
                    Id = "5",
                    Type = "Light",
                    Status = true
                },
                new Component
                {
                    Id = "6",
                    Type = "Heater",
                    Status = true
                },
            });
        }

        public async Task ToggleLight(Component c)
        {
            if (c.Status)
            {
                await TurnOffLight(c);
            }
            else
            {
                await TurnOnLight(c);
            }
        }

        public async Task TurnOnLight(Component c)
        {
            await _http.PostAsync($"/api/turn_on_light?outlet_id={c.Id}", null);
        }

        public async Task TurnOffLight(Component c)
        {
            await _http.PostAsync($"/api/turn_off_lights?outlet_id={c.Id}", null);
        }

        public async Task<List<Component>> GetSensors()
        {
            var sensorJson = await _http.GetStringAsync("/api/get_all_sensors");
            var sensorList = JsonSerializer.Deserialize<List<Component>>(sensorJson);

            return sensorList ?? [];
        }
    }
}
