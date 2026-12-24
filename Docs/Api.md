# Cozmos.Api

A small web server that lets other programs control Cozmo with web calls. It keeps the one connection
to him, remembers what happened, and also contains the MCP for LLMs, which has [its own page](Mcp.md).

It uses [Cozmos.Library](Library.md) for everything Cozmo does.

## Starting it

1. Switch Cozmo on, and join the PC to his Wi-Fi network.
2. Close the Windows app, or press Disconnect there. Only one program can control him.
3. Run:

```powershell
dotnet run --project Cozmos.Api
```

It is at `http://localhost:5560`. It connects by itself, and keeps trying until he answers. Only programs on
this PC can reach it. Press Ctrl+C to stop it.

To try the calls, open `Cozmos.Api/Cozmos.Api.http` in Visual Studio, or use PowerShell:

```powershell
Invoke-RestMethod http://localhost:5560/status
```

```powershell
Invoke-RestMethod http://localhost:5560/say -Method Post -ContentType application/json -Body '{"text":"Hello"}'
```

## Settings

They are under `Cozmo` in `Cozmos.Api/appsettings.json`. Restart the API after a change.

| Setting | Now | What it does |
|---|---|---|
| `Port` | 5560 | The number in the address. |
| `ConnectAtStart` | true | Connects by itself. |
| `HoldToTalk` | true | Hold the **right Ctrl** key in any window to talk to him. |
| `MaxVolumePercent` | 5 | Nobody can make him louder than this through the API or the MCP. |

## Senses

| Call | What it returns |
|---|---|
| `GET /status` | How he is right now: connection, dangers, position, head, arm, battery, emotion and running jobs. |
| `GET /photo` | A JPEG file. The headers `Cozmo-Heading-Degrees` and `Cozmo-Head-Degrees` say where he looked. In the dark, his infrared light comes on by itself, and he only sees what is close. |
| `GET /photo?ruler=true` | The same with a scale: the numbers on top are degrees to turn, and the yellow lines show how far away the floor is. |
| `GET /events?after=0&kind=Heard` | What happened since an event id, oldest first. Both parts are optional. |
| `GET /jobs/{id}` | Whether a background job is done, and what happened. |

Events have one of these kinds:

| Kind | Meaning |
|---|---|
| `Started` | Something began: "not connected", "edge detected", "picked up", "falling", "on his charger" or "battery low". |
| `Ended` | It is over. |
| `Heard` | Somebody talked to him. The text has the words. |
| `Finished` | A background job is done. |

The last 500 events are kept until the API stops.

## Moves

| Call | JSON | Limits |
|---|---|---|
| `POST /drive` | `{ "distanceMm": 100, "speed": "Fast" }` | -100 to 500. Negative is backward. |
| `POST /turn` | `{ "degrees": 90, "speed": "Fast" }` | -360 to 360. Positive is left. |
| `POST /scan/sides` | | Photos to the left, ahead and to the right, as one JPEG file with rulers. Then he turns back. |
| `POST /scan/circle` | | The same in a full circle, with 8 photos. Much slower. |
| `POST /find-visitor` | `{ "visitor": "Cat" }`, or `{}` for anybody | Turns until he recognizes a person, cat or dog, faces them, and looks up at their face. |
| `POST /wait-for-visitor` | `{ "seconds": 60, "greet": true }` | 1 to 600 seconds. Sits still until a person, cat or dog comes into view. With `greet` he turns to them and greets them. `isComplete` is false if nobody came. |
| `POST /find-cube` | `{ "cube": "Lamp" }`, or `{}` for any | Turns until he recognizes a cube, and faces it. The message says how far away it is. |
| `POST /pick-up-cube` | `{ "cube": "Lamp" }`, or `{}` for any | Finds a cube, picks it up, and checks that he has it. |
| `POST /put-down-cube` | nothing | Lowers the cube, and backs away 60 mm. |
| `POST /head` | `{ "degrees": 20 }` | -25 to 44.5 |
| `POST /arm` | `{ "heightMm": 60 }` | 32 (down) to 92 (up) |
| `POST /react` | `{ "reaction": "Greet" }` | See the lists in [Library.md](Library.md). |
| `POST /stop` | nothing | Always works. It does not interrupt speech. |

## Expressions

| Call | JSON |
|---|---|
| `POST /emotion` | `{ "emotion": "Happy" }` |
| `POST /say` | `{ "text": "Hello" }`, up to 500 characters |
| `POST /chirp` | `{ "chirp": "Yes" }` |
| `POST /volume` | `{ "percent": 5 }` |
| `POST /show/text` | `{ "text": "Hi", "seconds": 5 }` |
| `POST /show/icon` | `{ "icon": "Heart", "seconds": 5 }` |
| `POST /show/picture?seconds=5` | The picture file itself: PNG, JPEG, GIF or BMP |
| `POST /show/eyes` | nothing |
| `POST /lights/back` | `{ "front": "Red", "middle": "#00FF00", "back": "Blue", "effect": "Pulse" }`. Only `front` is required. |
| `POST /lights/side` | `{ "left": true, "right": true, "effect": "Steady" }` |

## Connection

| Call | What it does |
|---|---|
| `POST /disconnect` | Lets go of Cozmo, so that the Windows app can use him. |
| `POST /connect` | Takes him back. |

## What an action answers

```json
{
  "job": { "id": 7, "name": "Drive 500 mm", "isRunning": false, "isComplete": false,
           "message": "Moved 320 mm, then stopped: edge detected" },
  "status": { "isConnected": true, "headingDegrees": 87, "...": "..." }
}
```

`isComplete` is false if something ended it early, and `message` says what.

**Speed:** `Slow`, `Normal` or `Fast`. `Normal` if left out.

**Background:** `/drive`, `/turn`, `/react`, `/wait-for-visitor`, `/say` and `/chirp` also take `"background": true`. Then the answer
comes at once, and an event of the kind `Finished` follows. `GET /jobs/{id}` works too.

**Leaving early:** if a program goes away while it waits for a move, Cozmo stops. A background move
runs to its end, unless `/stop` is called. If the API itself crashes, he keeps going for about 5 seconds.

## Errors

Every error is `{ "error": "..." }`, with a text that says what to do.

| Code | Meaning |
|---|---|
| 400 | The request is wrong: a value outside its limits, a missing or misspelled field, or an unknown name. |
| 404 | There is no such job. |
| 409 | Cozmo cannot do it now: he is not connected, or busy with another move. |

## For other programs

`GET /openapi/v1.json` describes every call, limit and name in the OpenAPI format, which many tools can read.

## How the code is laid out

| Where | What |
|---|---|
| `CozmoActions.cs` | Everything he can be asked to do, with the limits. The web calls and the MCP both use it. |
| `Controllers/` | One small method for each web call. |
| `Requests/`, `Replies/` | The JSON that goes in and out. |
| `Jobs/` | Runs actions, also in the background, and stops them. |
| `Events/` | Remembers what happened. |
| `RobotConnector.cs` | Makes the first connection, and `/connect` and `/disconnect`. |
| `TalkKey.cs` | Hold to talk. |
| `Mcp/` | The [MCP](Mcp.md). |
