# heating-sensors

A smart home system that turns a room's heating off when a door or window opens.

**Status:** partly finished, and I'm not continuing it. A team project. I tested the Python part with a pretend hub in December 2026. The web page wasn't tested.

## What it does

Each room has a sensor that knows if a door or window is open, and a smart plug. We used lamps on the plugs to stand in for heaters and air conditioners.

1. Something opens, and the sensor tells the IKEA hub.
2. The web page notices and switches that room's plug off.
3. When it closes, the plug goes back on.

You can also switch the plugs yourself on the web page.

## How it's built

There are two programs that talk to each other:

| Part | What it does |
|---|---|
| `Servers/IkeaHubMicroservice/` | A small Python program. It's the only part that talks to the IKEA hub. It uses `dirigera` for the hub and `Flask` to take requests. |
| `Servers/FrontendMicroservice/` | The web page, written in C# with Blazor. It asks the Python program for the sensors five times a second. |
| `Notebooks/` | Early tests of talking to the hub |

Inside the web page part:

| Folder or file | What it does |
|---|---|
| `ProtoTeam/Components/Pages/HouseOverview` | Four big buttons, one for each room |
| `ProtoTeam/Components/Pages/Rooms` | A list of every sensor and plug |
| `ProtoTeam.Services/RoomService.cs` | Sends requests to the Python program |
| `ProtoTeam.Services/PollingService.cs` | Keeps checking the sensors |
| `ProtoTeam.Core/` | What a room and a device look like in code |

## How to run it

You need an IKEA Dirigera hub, with a sensor and a plug in each room. You also need Python and .NET 8.

1. In `Servers/IkeaHubMicroservice`, run `pip install -r requirements.txt`.
2. On the same network as the hub, make a token with `generate-token` and the hub's IP address.
3. Put them in `ikea_hub_microservice.py`, in place of `YOUR_HUB_TOKEN` and `YOUR_HUB_IP`. Don't upload the real ones.
4. Run `python ikea_hub_microservice.py`.
5. In `Servers/FrontendMicroservice/ProtoTeam`, run `dotnet run`.
6. Open the web address it prints, go to Overview, and press "Connect to hub".

## Notes to self

- Overview only works if the rooms are called Bathroom, Bedroom, Kitchen and Living room.
- Turning a plug off replies "Light turned on". It does turn off, the message is just wrong.

## Credits

- Made by a team called the prototeam. This isn't all my work.
