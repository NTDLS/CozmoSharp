# Cozmos.Chat

A Windows app to chat with Cozmo, and to let him do things: "find a cube and pick it up". It talks
straight to Cozmo, and to any AI service or server with an OpenAI-compatible API.

In agent mode he goes on until you stop him: "guard my desk from the cat".

## Quick start

1. Start `Cozmos.Chat`.
2. Click **Settings...**, and type the address of your AI service or server, for example `https://api.openai.com/v1`, or
   `http://192.168.1.50:8000` for your own. Add the API key if it needs one.
3. Click **Find models**, choose one, and click **OK**.
4. Join Cozmo's Wi-Fi network and click **Connect**. Close Cozmos.Cockpit first, because only
   one program can control him. Without Cozmo you can still chat.
5. Click **New chat**, and choose his personality.
6. Type a message. Enter sends it, and Shift+Enter starts a new line. To speak instead, hold the microphone button in
   the toolbar while you talk. Your words are added to the message box, and you send them yourself.

The model has to support tools. To see through his camera, it also has to accept images.

## Agent mode

Check **Agent mode**, type a task, and press Enter. He works on it until you press **STOP**.

- **Waiting:** when there is nothing to do, he uses the tool `wait_for_event`. The model rests until something
  moves in front of his camera, he is picked up or put down, his battery gets low, you write to him, or the time
  is up. When something moves, he gets a photo and decides if it matters.
- **Between events** he looks around and fidgets, with pauses of mostly 10 to 40 seconds. That comes from the
  agent prompt. For a calmer or a busier Cozmo, change "Living, not waiting" in it.
- **What wakes him by mistake:** a TV, a monitor, or a light that goes on. Point him away from it, or tell him
  to ignore movement. He can only notice movement while he sits still, and only in front of him.
- **Changing the task:** just type while he works, and press Enter. He reads it after the step he is on, or at
  once if he is waiting. This also works without agent mode.
- **If he only talks** and does nothing, the program tells him to go on. You see that as a gray line. Each time
  in a row it waits longer, so that he doesn't keep the server busy for nothing.
- **If the server is gone** for a moment, he tries again for about 8 minutes. If it doesn't work right from the
  start, or the server refuses the request itself, he stops and you see why.
- **If he gets stuck:** exactly the same step more than 5 times in a row is refused, except for waiting.
- **In an emergency** he can end it himself with the tool `emergency_stop`: if going on is dangerous, or something is
  broken that he can't fix. All motors stop, and `EMERGENCY STOP` with his reason is shown at the bottom of the
  window. He does nothing more until you write to him again. This also works without agent mode.
- **Unexpected errors** in a tool don't end his work. He reads what went wrong, and decides what to do.
- **The PC stays awake** while he is busy, but the screen can turn off.
- **He can't find his charger yet.** With a low battery he should stop driving, say it, and wait for you.

## Good to know

- **STOP** stops Cozmo at once, and then the model. What he already said and did is kept. If there was
  nothing yet, you get your message back.
- **Old messages:** the window shows the newest 300. All of them, with their photos, stay in the database until
  you delete the chat, so a long agent run can make that file large.
- **Tools:** each one he uses is a line in the chat. Click it to see what it told him. It only tells what belongs to that tool:
  a move tells where he is now, and a photo from where it was taken. His battery is in `get_status`, and is only
  mentioned after a move if it is low.
- **Guard and greet:** he recognizes people, cats and dogs by himself while he waits, and the model is told who came
  and in which direction. Use agent mode: "guard my desk from the cat", or "greet everybody who comes in". With
  `find_visitor` he looks around for somebody. He can't tell one person from another, and whoever stays only counts
  as new again after a minute out of view.
- **In the dark** his infrared headlight comes on by itself, so he can also guard at night. You can't see it. He only
  sees what is close, and colors are wrong.
- **Photos:** the model only gets the newest one, unless you raise `MaxPhotos`. You keep them all.
- **Safety:** his reflexes and speed limits are in the library, so they work here too. Without agent
  mode, he stops after 50 steps in a row and waits for you. The model can't change his volume.
- **Volume:** click it in the toolbar. It starts at 5%, works right away, also while he is busy, and is
  remembered for the next time.
- **Personalities** are the system prompts: who he is and how he behaves. `Cozmo` is the lively default.
  There are also `Grumpy Pirate`, `Marvin` (a gloomy genius) and `Curious Android`, and `Generic` has no character
  of its own. **Add** copies the one that is open, so you can start
  from either. You choose one when you start a new chat, and the chat keeps it. If you change its text, that works
  from the next message on.
- **Long chats:** a chat opens with its newest messages, about 300. Scroll up, and the older ones appear by themselves.
- **Thinking** is slower. His thoughts are saved with the chat, but not sent back to the model.
- **HTML** that the model writes is shown as plain text. Links open in your own browser.
- **Your data** is in `%LOCALAPPDATA%\Cozmos.Chat\Cozmo.db`, an SQLite file. The API key in it is
  encrypted for your Windows user. Start the app with a folder name to keep the file somewhere else.

## Settings

**Local Models** is the folder for the models that run on this PC. They turn your speech into text, and recognize
people, cats and dogs. They are downloaded there if they are missing. If you change the folder while a model is already
in use, the old one stays in use until you restart the app.

They are saved in the `Setting` table of the database. So is what the app itself remembers, such as the volume.
To let it remember something else, add it to `AppSettings.cs`.

| Name | Default | What it does |
|---|---|---|
| `EnableThinking` | no | Lets the model think before it answers. Only some servers, such as vLLM, can switch this. With others the model decides |
| `ReasoningEffort` | empty | How hard it thinks. Only sent while thinking is on. The model decides which words it knows |
| `Temperature` | empty | How much the model varies its words, from 0 to 2. Empty leaves it to the server. Also used for summaries |
| `ContextLength` | 60,000 | How many tokens a chat can take, including the next reply |
| `MaxNewTokens` | 8,000 | How many tokens it can write in one reply, including its thoughts |
| `CompactionTarget` | 50,000 | When a turn ends with more tokens than this, the older part is summarized |
| `MaxPhotos` | 1 | How many of the newest photos the model gets each time. 0 is for a model that can't see |

If the server says "At most 1 image(s) may be provided", `MaxPhotos` is higher than it allows. To allow more,
start vLLM with, for example, `--limit-mm-per-prompt '{"image": 3}'`.

**Compaction:** the newest messages, about 8,000 tokens, stay word for word, and the model gets a summary of
the rest. What you wrote yourself also stays word for word, up to 4,000 characters, so that he never forgets his
task. If it fails, it is tried again with your next message.

In a chat it only happens between turns, so a single turn with many tools can still fill the last 10,000 tokens,
and then he says that the chat is full. In agent mode it happens between two steps.

**Prompts:** these are in the settings window too, and saved in the `UtilityPrompt` table. You never have to touch
them. The first texts are in `FirstPrompts.cs`, and an update never overwrites one that you changed.

- `Agent mode`: added after the personality while he works by himself.
- `Compaction`: how to summarize a long chat.

## How the code is divided

| Part | What it does |
|---|---|
| `Cozmos.Agent/Model/ModelServer.cs` | Sends a conversation to the server, and returns the reply piece by piece |
| `Cozmos.Agent/Model/ReplyReader.cs` | Reads one piece, including the oddities of vLLM |
| `Cozmos.Agent/Storage/CozmoDatabase.cs` | All the SQL, and the tables |
| `Cozmos.Agent/Conversation.cs` | One open chat: sends, uses tools until there is an answer, and saves |
| `Cozmos.Agent/Compactor.cs` | Summarizes the older part of a long chat |
| `Cozmos.Agent/Inbox.cs` | What you write while he is busy |
| `Cozmos.Agent/Tools/EventWatcher.cs` | Waits until something happens |
| `Cozmos.Library/Vision/VisitorFinder.cs` | Recognizes people, cats and dogs in a photo |
| `Cozmos.Library/Vision/MovementDetector.cs` | Compares photos to notice movement |
| `Cozmos.Agent/Tools/CozmoTools.cs` | What the model can do with Cozmo |
| `Cozmos.Agent/Tools/ToolBox.cs` | Turns those methods into tools for the model, and runs them |
| `Cozmos.Chat/ChatForm.cs` | The window |
| `Cozmos.Chat/ChatPage.cs`, `ChatPage.html` | Shows the messages, and redraws only the last one while it is written |

To change a table later, add a step to `Update` in `CozmoDatabase.cs`. Don't change the older steps,
because existing files have already done them.

To add a tool, add a public method to `CozmoTools.cs` that returns a `Task<ToolResult>`, with a
`[Description]` that tells the model when to use it. `ToolBox` finds it by itself: `PickUpCube` becomes
`pick_up_cube`.
