# Cozmos.Chat

A Windows app to chat with Cozmo, and to let him do things: "find a cube and pick it up". It talks
straight to your own model server and to Cozmo, so it needs no web API and no MCP.

Agent mode, for tasks that go on until you stop them, comes in the next step.

## Quick start

1. Start `Cozmos.Chat`.
2. Click **Settings...**, and type the address of your vLLM server, for example `http://192.168.1.50:8000`.
   Add the API key if the server has one.
3. Click **Find models**, choose one, and click **OK**.
4. Join Cozmo's Wi-Fi network and click **Connect**. Close the API and the other app first, because only
   one program can control him. Without Cozmo you can still chat.
5. Type a message. Enter sends it, and Shift+Enter starts a new line.

The model has to support tools. To see through his camera, it also has to accept images.

## Good to know

- **STOP** stops Cozmo at once, and then the model. What he already said and did is kept. If there was
  nothing yet, you get your message back.
- **Tools:** each one he uses is a line in the chat. Click it to see what it told him.
- **Photos:** the model only gets the newest 3 again, because they take a lot of room. You keep them all.
- **Safety:** his reflexes and speed limits are in the library, so they work here too. After 50 tools in a
  row he stops and waits for you. The model can't change his volume.
- **Personalities** are the system prompts: who he is and how he behaves. Each chat remembers its own.
  A change works from the next message on.
- **Thinking** is slower. His thoughts are saved with the chat, but not sent back to the model.
- **HTML** that the model writes is shown as plain text. Links open in your own browser.
- **Your data** is in `%LOCALAPPDATA%\Cozmos.Chat\Cozmo.db`, an SQLite file. The API key in it is
  encrypted for your Windows user. Start the app with a folder name to keep the file somewhere else.

## Settings

They are saved in the `Setting` table of the database.

| Name | Default | What it does |
|---|---|---|
| `EnableThinking` | no | Lets the model think before it answers |
| `ReasoningEffort` | empty | How hard it thinks. Only sent while thinking is on. The model decides which words it knows |
| `ContextLength` | 60,000 | How many tokens a chat can take, including the next reply |
| `MaxNewTokens` | 8,000 | How many tokens it can write in one reply, including its thoughts |
| `CompactionTarget` | 50,000 | When a turn ends with more tokens than this, the older part is summarized |

**Compaction:** the newest messages, about 8,000 tokens, stay word for word, and the model gets a summary of
the rest. You still see the whole chat. If it fails, it is tried again with your next message. The prompt for
it is in the settings window, and is saved in the `UtilityPrompt` table.

It only happens between turns. A single turn that uses many tools can still fill the last 10,000 tokens, and
then he says that the chat is full.

## How the code is divided

| Part | What it does |
|---|---|
| `Cozmos.Agent/Model/ModelServer.cs` | Sends a conversation to the server, and returns the reply piece by piece |
| `Cozmos.Agent/Model/ReplyReader.cs` | Reads one piece, including the oddities of vLLM |
| `Cozmos.Agent/Storage/CozmoDatabase.cs` | All the SQL, and the tables |
| `Cozmos.Agent/Conversation.cs` | One open chat: sends, uses tools until there is an answer, and saves |
| `Cozmos.Agent/Compactor.cs` | Summarizes the older part of a long chat |
| `Cozmos.Agent/Tools/CozmoTools.cs` | What the model can do with Cozmo |
| `Cozmos.Agent/Tools/ToolBox.cs` | Turns those methods into tools for the model, and runs them |
| `Cozmos.Chat/ChatForm.cs` | The window |
| `Cozmos.Chat/ChatPage.cs`, `ChatPage.html` | Shows the messages, and redraws only the last one while it is written |

To change a table later, add a step to `Update` in `CozmoDatabase.cs`. Don't change the older steps,
because existing files have already done them.

To add a tool, add a public method to `CozmoTools.cs` that returns a `Task<ToolResult>`, with a
`[Description]` that tells the model when to use it. `ToolBox` finds it by itself: `PickUpCube` becomes
`pick_up_cube`.
