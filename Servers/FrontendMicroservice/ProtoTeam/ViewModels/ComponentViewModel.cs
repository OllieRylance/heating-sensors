using System.ComponentModel;
using System.Runtime.CompilerServices;
using ProtoTeam.Core;
using Component = ProtoTeam.Core.Models.Component;

namespace ProtoTeam.ViewModels
{
    public class ComponentViewModel(Component component, IRoomService roomService) : INotifyPropertyChanged
    {
        private bool _status = component.Status;
        public string Id { get; set; } = component.Id;
        public string ComponentType { get; set; } = component.Type;

        public bool Status
        {
            get => _status;
            set
            {
                if (_status == value) { return; }

                if (ComponentType.Contains("out")) { TogglePower(); }
                
                _status = value;
                component.Status = _status;

                OnPropertyChanged();
            }
        }

        public void TogglePower()
        {
            roomService.ToggleLight(component);
        }

        public void TurnOn()
        {
            roomService.TurnOnLight(component);
        }

        public void TurnOff()
        {
            roomService.TurnOffLight(component);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
