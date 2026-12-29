using ProtoTeam.Core.Models;

namespace ProtoTeam.Services
{
    public class RoomStateService
    {
        private readonly object _lock = new();
        private List<Component> _sensorStates = [];

        public event Action? OnChange;

        public IReadOnlyList<Component> SensorStates
        {
            get
            {
                lock (_lock)
                {
                    return new List<Component>(_sensorStates);
                }
            }
        }

        public void UpdateSensorStates(List<Component> sensors)
        {
            lock (_lock)
            {
                _sensorStates = sensors;
            }

            OnChange?.Invoke(); // Notify any listeners
        }
    }

}
