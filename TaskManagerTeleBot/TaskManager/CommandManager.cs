using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskManager;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;


namespace TaskManager;

public class CommandManager
{
    // Класс для представления задачи
    //private static readonly TaskManager _taskManager = new TaskManager();

    public static string СurrentTaskCreateStatus;
    /// <summary>
    /// Метод для обработки команды /all
    /// </summary>
    /// <param name="botClient">TG Bot API клиента.</param>
    /// <param name="chatId">Идентификатор чата.</param>
    /// <param name="cancellationToken">Прерывание запроса.</param>
    public static async Task TakeAllTasksCommand(ITelegramBotClient botClient, long chatId, CancellationToken cancellationToken, List <WorkTask> tasks)
    {
        //var tasks = _taskManager.GetAllTasks();

        if (!tasks.Any())
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "Задач нет",
                cancellationToken: cancellationToken
            );
            return;
        }
        foreach (var task in tasks)
        {
            string message = $"ID: {task.Id}\nЗаголовок: {task.Name}\nОписание: {task.Description}";            
            var keyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(new[]{
        new[]
        {
            InlineKeyboardButton.WithCallbackData("Комментировать", $"comment_{task.Id}"),
            InlineKeyboardButton.WithCallbackData("Подробнее", $"info_{task.Id}")
        },
        new [] 
        {
            InlineKeyboardButton.WithCallbackData("✏️ Изменить статус", $"edit_{task.Id}"),
            //InlineKeyboardButton.WithCallbackData("❌ Удалить", $"remove_{task.Id}")
        }
        });
            await botClient.SendMessage(
                chatId: chatId,
                text: message,
                replyMarkup: keyboard,
                cancellationToken: cancellationToken
            );
        }
    }
    /// <summary>
    /// Обрабатывает команду /create, отправляет запрос пользователю.
    /// </summary>
    /// <param name="botClient">Идентификатор чата.</param>
    /// <param name="update"></param>
    /// <returns></returns>
    public static async Task RequestTaskDescriptionAsync(ITelegramBotClient botClient, Update update)
    {
        var newChatId = update.Message.Chat.Id;
        var message = update.Message;
        string text = update.Message.Text;
        bool createTask = true;
        if (createTask == true)
        {
            if (СurrentTaskCreateStatus == "Id")
            {
                text = "Введите данные задачи. Введите Id задачи, затем команду /newstatus";
                СurrentTaskCreateStatus = "name";
            }
            else if (СurrentTaskCreateStatus == "name")
            {
                text = "Введите наименование задачи, затем команду /newstatus";
                СurrentTaskCreateStatus = "description";
            }
            else if (СurrentTaskCreateStatus == "description")
            {
                text = "Введите описание задачи, затем команду /newstatus";
                СurrentTaskCreateStatus = "priority";
            }
            else
            {
                text = "Введите приоритет задачи, затем команду /stopcreate";
                СurrentTaskCreateStatus = "Id";
                createTask = false;

            }
            await botClient.SendMessage(
                chatId: newChatId,
                text: text);
        }
    
        
        
    }

    /// <summary>
    /// Обрабатывает команду /create,распарсивает ввод пользователя, вызывает метод создания задачи. 
    /// </summary>
    /// <param name="botClient">Идентификатор чата.</param>
    /// <param name="update"></param>
    /// <returns></returns>
    public static async Task CreateTaskAsync(ITelegramBotClient botClient, Update update)
    {
        var newChatId = update.Message.Chat.Id;
        var message = update.Message;
        try
        {
            string taskTitle;
            string taskDiscription;
            string userText = message.Text.ToString();
            string[] taskText = userText.Split(";");
            string[] title = taskText[0].Split(":");
            string[] description = taskText[1].Split(":");
            if ((title[0] == "Заголовок") && (description[0] == " Описание"))
            {
                taskTitle = title[1];
                taskDiscription = description[1];
                Console.WriteLine(taskTitle);
                Console.WriteLine(taskDiscription);
                UpdateHandler.taskData.Add("title", taskTitle);
                UpdateHandler.taskData.Add("description", taskDiscription);

                /*TaskManager.CreateTask(taskTitle,taskDiscription);*/
            }
            else
            {
                await botClient.SendMessage(
                chatId: newChatId,
                text: "Неверный формат данных");
            }
        }
        catch (IndexOutOfRangeException)
        {
            await botClient.SendMessage(
            chatId: newChatId,
            text: "Неверный формат данных");
        }
    }
}

