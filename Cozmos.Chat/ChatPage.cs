using Cozmos.Agent.Storage;
using Markdig;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace Cozmos.Chat
{
    /// <summary>Shows the messages of a conversation in a WebView2, with their markdown formatted.</summary>
    public class ChatPage
    {
        /// <summary>Shows any HTML that the model writes as plain text, instead of using it.</summary>
        private static readonly MarkdownPipeline Pipeline =
            new MarkdownPipelineBuilder().UseAdvancedExtensions().DisableHtml().Build();

        private readonly WebView2 _webView;

        public ChatPage(WebView2 webView)
        {
            _webView = webView;
        }

        /// <summary>The user scrolled up to the oldest message on the page. This is its id. Answer with ShowOlder.</summary>
        public event Action<int>? OlderNeeded;

        /// <summary>Loads the empty page. Do this before anything else.</summary>
        /// <param name="dataFolder">Where the WebView2 keeps its own files.</param>
        public async Task LoadAsync(string dataFolder)
        {
            CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(null, dataFolder);
            await _webView.EnsureCoreWebView2Async(environment);
            _webView.CoreWebView2.Settings.AreDevToolsEnabled = false;
            _webView.CoreWebView2.Settings.IsStatusBarEnabled = false;

            _webView.CoreWebView2.WebMessageReceived += (sender, e) =>
                OlderNeeded?.Invoke(JsonSerializer.Deserialize<int>(e.WebMessageAsJson));

            TaskCompletionSource loaded = new TaskCompletionSource();
            _webView.CoreWebView2.NavigationCompleted += (sender, e) => loaded.TrySetResult();
            _webView.CoreWebView2.NavigateToString(ReadPage());
            await loaded.Task;

            // From here on the page never changes, so a link opens in the user's own browser.
            _webView.CoreWebView2.NavigationStarting += (sender, e) =>
            {
                e.Cancel = true;
                OpenLink(e.Uri, e.IsUserInitiated);
            };
            _webView.CoreWebView2.NewWindowRequested += (sender, e) =>
            {
                e.Handled = true;
                OpenLink(e.Uri, e.IsUserInitiated);
            };
        }

        /// <summary>Replaces everything on the page.</summary>
        public void Show(IEnumerable<ChatMessage> messages)
        {
            Post(new { action = "clear" });
            foreach (ChatMessage message in messages)
            {
                Add(message);
            }
        }

        public void Add(ChatMessage message)
        {
            Post(new { action = "add", message = Describe(message, GetNote(message)) });
        }

        /// <summary>Puts older messages above the others. If there are none, the page stops asking.</summary>
        /// <param name="beforeId">The id that came with OlderNeeded.</param>
        public void ShowOlder(int beforeId, IEnumerable<ChatMessage> messages)
        {
            Post(new
            {
                action = "older",
                beforeId,
                messages = messages.Select(message => Describe(message, GetNote(message)))
            });
        }

        /// <summary>Redraws only the last message. The others stay as they are, so nothing flickers.</summary>
        public void UpdateLast(ChatMessage message, string note)
        {
            Post(new { action = "update", message = Describe(message, note) });
        }

        /// <summary>Turns what somebody said into HTML. What the user typed stays exactly as it was typed.</summary>
        public static string ToHtml(ChatMessage message)
        {
            return message.Role == ChatMessage.User || message.Role == ChatMessage.Automatic
                ? WebUtility.HtmlEncode(message.Text)
                : Markdown.ToHtml(message.Text, Pipeline);
        }

        private static string GetNote(ChatMessage message)
        {
            return message.IsComplete ? "" : "(not finished)";
        }

        /// <summary>What the page needs to draw a message.</summary>
        private static object Describe(ChatMessage message, string note)
        {
            // The use of a tool is one line that opens to show its result. Thoughts are hidden the same way.
            bool isTool = message.Role == ChatMessage.Tool;
            string thoughtsTitle = message.Thinking == "" ? "" : "💡Thoughts";
            return new
            {
                id = message.Id,
                role = message.Role,
                title = isTool ? $"🪄{message.ToolText}" : thoughtsTitle,
                details = isTool ? message.Text : message.Thinking,
                html = isTool ? "" : ToHtml(message),
                photo = message.Photo == null ? "" : "data:image/jpeg;base64," + Convert.ToBase64String(message.Photo),
                note
            };
        }

        private void Post(object data)
        {
            _webView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(data));
        }

        private static void OpenLink(string address, bool isUserInitiated)
        {
            bool isWebPage = address.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || address.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
            if (isUserInitiated && isWebPage)
            {
                Process.Start(new ProcessStartInfo(address) { UseShellExecute = true });
            }
        }

        private static string ReadPage()
        {
            using Stream stream = typeof(ChatPage).Assembly.GetManifestResourceStream("ChatPage.html")!;
            using StreamReader reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
