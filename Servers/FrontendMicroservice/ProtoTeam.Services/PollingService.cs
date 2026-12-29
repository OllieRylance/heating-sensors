using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProtoTeam.Core;

namespace ProtoTeam.Services
{
    public class PollingService(IServiceProvider services, RoomStateService roomState) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = services.CreateScope();
                var roomService = scope.ServiceProvider.GetRequiredService<IRoomService>();

                var sensors = await roomService.GetSensors();
                roomState.UpdateSensorStates(sensors);

                await Task.Delay(TimeSpan.FromSeconds(0.2), stoppingToken);
            }
        }
    }


}
