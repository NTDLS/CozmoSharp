# CozmoSharp

Bring your Anki Cozmo back to life with a Windows PC. You don't need the old phone app or an Anki account.

There are two programs:

| | What it is for |
|---|---|
| **Cozmos.Cockpit** | **You** are in control. Drive him around, and try everything he can do. |
| **Cozmos.Chat** | **He** gets a mind of his own. Talk with him by typing, or give him a job and let him get on with it. |

![The ten moods he can show with his eyes](Pictures/emotions.png)

## What Cozmo can do

- **Move:** drive, turn, and move his head and arm.
- **See:** show you what his camera sees, and take photos. In the dark, his invisible infrared light comes on by
  itself, and he can see things that are close.
- **Recognize:** his three cubes, even if their batteries are empty, and people, cats and dogs.
- **Fetch:** find a cube, pick it up and put it down again.
- **Express himself:** ten moods, sixteen little performances such as a sneeze or a happy wiggle, and chirps, lights,
  text, symbols and pictures on his face.
- **Talk:** say whatever you type. He starts very quietly, at 5% volume.
- **Look after himself:** he stops at the edge of a table and when he is picked up, warns you when his
  battery is low, and reconnects by himself.

### What he can't do

- Notice things in his way, or an edge **behind** him. Keep an eye on him on a table.
- Find his way back to his charger, or stack cubes.
- Tell one person from another.
- Light up his cubes or notice when you tap them.

## What you need

- A Cozmo and his charger.
- A PC with Windows 10 or 11, and [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Wi-Fi in that PC. Cozmo has his own Wi-Fi network, so the PC loses its normal one while it is connected to
  him. To keep the internet as well, use a network cable or a second Wi-Fi adapter.
- For **Cozmos.Chat** also an AI model for the conversation. See [The AI models](#the-ai-models).

## Connecting to Cozmo

1. Put him on his charger, so that he wakes up.
2. Raise and lower his arm by hand. His face shows the name of his Wi-Fi network and the password.
3. Join that network on your PC. Its name starts with `Cozmo_`.
4. Start one of the programs, and click **Connect**.

Only one program can use him at a time, so click **Disconnect** in the other one first.

## Cozmos.Cockpit

A remote control with a button for everything. It works without any AI model, except for listening to you.

- **Drive** with the W, A, S and D keys or the buttons. **Space** stops him.
- **Exact moves:** drive a number of millimeters, or turn a number of degrees, at three speeds.
- **Head and arm:** move them with two sliders.
- **Live picture** from his camera. **Save photo** puts it in the folder `Cozmo` in your Pictures.
- **Say:** type something, and he says it out loud.
- **Moods and performances:** choose how he looks, or click one of the sixteen performances.
- **His face:** show text, a symbol or your own picture.
- **Chirps and lights:** choose a sound, or a color for the lights on his back.
- **Listen:** talk into your PC's microphone, and see your words as text. Cozmo has no microphone himself. This is only
  a try-out: he doesn't do what you say.
- **Sensors:** see everything he feels, live.

## Cozmos.Chat

Type to Cozmo as you would to a friend. An AI model does the thinking, and Cozmo is its body: it sees through his camera,
moves him and speaks with his voice.

**There are two modes:**

- **Chat:** he answers you, and does what you ask. *"Find a cube and pick it up."* *"What do you see?"*
- **Agent:** give him a job, and he keeps going by himself until you stop him. *"Guard my desk from the cat."*
  *"Greet everybody who comes in."* You can still write to him while he works.

**What else it does:**

- **Personalities:** the lively Cozmo, a grumpy pirate, the gloomy genius Marvin, a curious android, or none at all. You can
  change them and write your own.
- **Keeps your chats,** with the photos he took, so you can go on later.
- **Shows what he does:** every step he takes is a line in the chat.
- **Live picture and sensors** beside the chat.
- **STOP** ends whatever he is doing, right away.

**The first time:**

1. Click **Settings**, and type the address of your model server.
2. Click **Find models**, and choose one.
3. **Local Models** is the folder for the model that recognizes people, cats and dogs. Change it if you don't want to
   use `C:\AIModels`.
4. Click **OK**, connect to Cozmo, and start a **New Chat**.

[Docs/Chat.md](Docs/Chat.md) explains everything in detail.

## The AI models

| Model | Used by | What it is for | Size |
|---|---|---|---|
| Whisper | Cozmos.Cockpit | Turns what you say into text | 148 MB |
| D-FINE | Cozmos.Chat | Recognizes people, cats and dogs | 42 MB |
| One that you choose | Cozmos.Chat | The conversation | Depends on the model |

**The first two run on your PC,** and no sound or picture is sent anywhere for them. They are downloaded by themselves the first time
they are needed. That needs the internet, so if your PC loses it while it is connected to Cozmo, download them
before. Open PowerShell, and paste these commands.

Whisper:

```powershell
curl.exe -L --fail --create-dirs -o "C:\AIModels\ggerganov\whisper.cpp\ggml-base.en.bin" "https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-base.en.bin"
```

D-FINE:

```powershell
curl.exe -L --fail --create-dirs -o "C:\AIModels\onnx-community\dfine_s_obj2coco-ONNX\onnx\model.onnx" "https://huggingface.co/onnx-community/dfine_s_obj2coco-ONNX/resolve/main/onnx/model.onnx"
```

If you chose another **Local Models** folder in Cozmos.Chat, replace `C:\AIModels` in the D-FINE command with it, and
keep the rest of the path. Cozmos.Cockpit always uses `C:\AIModels`.

**The model for the conversation** runs on a model server, which can be on this PC or another one. We use
[vLLM](https://docs.vllm.ai). The model has to be able to use tools. To see through Cozmo's camera, it also has to
accept pictures. Your messages and his photos go to that server, and nowhere else.

## Starting the programs

Open `Cozmos.slnx` in Visual Studio, right-click `Cozmos.Cockpit` or `Cozmos.Chat`, choose **Set as Startup Project**, and press F5.
Or use PowerShell in this folder:

```powershell
dotnet run --project Cozmos.Cockpit
```

```powershell
dotnet run --project Cozmos.Chat
```

## For programmers

- [Docs/Library.md](Docs/Library.md): control Cozmo from your own C# program.
- [Docs/Chat.md](Docs/Chat.md): how the chat works inside.
- [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md): the work of others that this is built on.

This project has nothing to do with Anki or its successors.
