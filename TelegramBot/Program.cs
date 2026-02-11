using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;


namespace SteelBot;

class Program
{
    static async Task Main()
    {
        var botClient = new TelegramBotClient("Your Telegram Bot Key");

        using var cts = new CancellationTokenSource();

        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>()
        };

        botClient.StartReceiving(
            Commands.HandleUpdateAsync,
            Commands.HandleErrorAsync,
            receiverOptions,
            cancellationToken: cts.Token
        );

        var me = await botClient.GetMe();
        Console.WriteLine($"Бот запущен: @{me.Username}");

        Console.ReadLine();
        cts.Cancel();
    }
}