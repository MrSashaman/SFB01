using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace SteelBot;

public static class Commands
{
    private static HashSet<long> users = new();



    public static async Task HandleUpdateAsync(
        ITelegramBotClient bot,
        Update update,
        CancellationToken cancellationToken)
    {
        if (update.Message is not { Text: { } messageText })
            return;

        var chatId = update.Message.Chat.Id;
        var user = update.Message.From;
        string username = user?.Username ?? "Без username";

        Console.WriteLine($"Сообщ от {username}: {messageText}");


        switch (messageText)
        {
            
 
            
            case "/start":
                await bot.SendMessage(
                        chatId, 
                    $"🗽Добро пожаловать, {username}!\n" +
                    "--------------------------------------------------------------------------------------------\n" +
                    "🎩Автор: mrSashaman",
                    cancellationToken: cancellationToken);
                break;

            case "/info":
                await bot.SendMessage(
                    chatId,
                    "💥ИНФОРМАЦИЯ💥\n" +
                    "● YouTube - https://www.youtube.com/@SteelFoxGames_offical\n" +
                    "● Discord - https://discord.gg/yGTx67pfZX\n" +
                    "➰Команды➰\n" +
                    "/gif - отправить гифку в чат!\n" +
                    "/count - количество активных пользователей!\n" +
                    "/info - информация" ,




                    cancellationToken: cancellationToken);
                break;

            case "/count":

                users.Add(chatId);

                await bot.SendMessage(
                    chatId,
                    $"👤Всего пользователей: {users.Count}",
                    cancellationToken: cancellationToken);
                break;

            case "Привет" or "Hi" or "Hello" or "Прив":
                await bot.SendMessage(
                    chatId,
                    "Привет!",
                    cancellationToken: cancellationToken);
                break;

            case "/gif":

                await using (var fileStream = new FileStream("gif1.gif", FileMode.Open))
                {
                    await bot.SendAnimation(
                        chatId: chatId,
                        animation: InputFile.FromStream(fileStream, "animation.gif"),
                        cancellationToken: cancellationToken
                    );
                }
                break;
            
            case "/me":
                await bot.SendMessage(
                    chatId,
                    $"👤 Username: @{user?.Username}\n" +
                    $"🆔 ID: {user?.Id}",
                    cancellationToken: cancellationToken
                    );   
                break;
            
            


        }
        
        if (messageText.ToLower().Contains("бот"))
        {
            await bot.SendMessage(
                chatId,
                "Я не бот!",
                cancellationToken: cancellationToken);
        }
        
    }
    
    
    

    public static Task HandleErrorAsync(
        ITelegramBotClient bot,
        Exception exception,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"Ошибка: {exception.Message}");
        return Task.CompletedTask;
    }
}
