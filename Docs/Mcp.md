# Cozmo's MCP

MCP is a standard way to give an LLM tools. This one lets an LLM be Cozmo's brain: it can look, move,
talk and show feelings.

It is part of [Cozmos.Api](Api.md), so there is one program to run and one connection to Cozmo.

## Setting it up

1. Start the API, and leave it running. The LLM's program does not start it for you.

```powershell
dotnet run --project Cozmos.Api
```

2. Add an MCP server to the LLM's program (such as Einkr), with this URL and the name `cozmo`:

```
http://localhost:5560/mcp
```

3. Ask: "How is Cozmo?" If he is off, the answer is "not connected", which still proves that the link works.

The LLM has to support tools. To see the photos, it needs vision, or a program that describes pictures for it.

## The tools

Anything with a * is required.

### Senses

| Tool | Inputs | What it does |
|---|---|---|
| `get_status` | | How he is right now, and what is new. |
| `get_events` | `count` (20) | Earlier events, such as words he heard. |
| `take_picture` | | A photo from his camera with a ruler: degrees to turn on top, and yellow distance lines on the floor. |
| `scan_sides` | | Photos to the left, ahead and to the right in one picture, with rulers. Then he turns back. |
| `scan_circle` | | The same in a full circle, with 8 photos. Much slower. |
| `find_visitor` | `visitor` (any) | Turns until he recognizes a person, cat or dog, faces them, and looks up at their face. |
| `wait_for_visitor` | `seconds` (60), `greet` (false), `background` | Guards: sits still until a person, cat or dog comes into view. With `greet` he turns to them and greets them. |
| `find_cube` | `cube` (any) | Turns until he recognizes one of his cubes, faces it, and says how far away it is and if his arm can hold it. |
| `pick_up_cube` | `cube` (any) | Finds a cube, picks it up, and checks that he has it. |
| `put_down_cube` | | Lowers the cube, and backs away 60 mm. |

### Moves

| Tool | Inputs | What it does |
|---|---|---|
| `drive` | `distanceMm`* (-100 to 500), `speed` (Normal), `background` | Drives straight. Negative is backward. |
| `turn` | `degrees`* (-360 to 360), `speed` (Normal), `background` | Turns on the spot. Positive is left. |
| `move_head` | `degrees`* (-25 to 44.5) | Tilts his head and camera. |
| `move_arm` | `heightMm`* (32 to 92) | Moves his arm. |
| `react` | `reaction`*, `background` | A short performance, such as Nod or Celebrate. |
| `stop` | | Stops every move. |

### Expressions

| Tool | Inputs | What it does |
|---|---|---|
| `set_emotion` | `emotion`* | Changes his eyes. |
| `say` | `text`, `chirp`, `volumePercent`, `background` | Speaks, chirps, or both. At least one of the first three. |
| `show` | `text` or `icon`, `seconds` (5) | Uses his screen. Without either, his eyes come back. |
| `set_lights` | `front`*, `middle`, `back`, `effect`, `sides` | The lights on his back and sides. |

The names for `reaction`, `emotion`, `chirp`, `icon` and `effect` are in [Library.md](Library.md). The LLM gets them
by itself.

## What the LLM gets back

Every tool answers with a short text, for example:

```
Drive 500 mm: Moved 320 mm, then stopped: edge detected.
Now: heading 87 degrees, position x 320 y 4 mm.
Since the last call:
14:03:12 Started: edge detected
14:03:15 Heard: come back here
```

- **First line:** what really happened.
- **The next line** is only there if it belongs to the tool. After a move it is where he is now, and whether he is on his
  charger or his battery is low. With a photo it is from where he took it. Everything else, such as his battery
  voltage, is only in `get_status`.
- **Since the last call:** news that the LLM has not seen yet. It is told only once, but `get_events` still has it.

A problem starts with `Error:` and says what to do.

## Talking to Cozmo

Hold the **right Ctrl** key on the PC while you talk. The words arrive as `Heard` with the next tool call. They
do not wake the LLM up, so it has to be in a loop, or be sent a message.

## Stopping

- **The LLM** calls `stop`.
- **You** press Stop in the LLM's program. If the program cancels the call, Cozmo stops.
- **A crash** of the LLM's program also stops him. If `Cozmos.Api` itself crashes, he keeps going for about 5 seconds.
- **A background move** runs to its end unless `stop` is called. The longest one takes about half a minute.

## Good to know

- **Use one LLM session at a time.** Two sessions would take each other's news.
- **He cannot sense obstacles**, or an edge behind him. The LLM is told to take a photo before it drives somewhere new.
- **Volume:** the LLM cannot go above `MaxVolumePercent` in the [settings](Api.md#settings).
- **Letting go of him** is not a tool. Use `POST /disconnect` in the [API](Api.md#connection) when you want to use the Windows app.

## Changing the tools

They are in `Cozmos.Api/Mcp/CozmoTools.cs`, one method for each. The descriptions there are what the LLM
reads, so changing them changes how it behaves. The work itself is in `CozmoActions.cs`.

To try the tools without an LLM, use the official test program:

```powershell
npx @modelcontextprotocol/inspector
```

Choose "Streamable HTTP" and enter the URL above.
