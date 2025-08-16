using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types;
using Telegram.Bot;
using System.Text.Json;
using Telegram.Bot.Types.ReplyMarkups;
using TaskManager;
using Telegram.BotAPI.AvailableTypes;
using InlineKeyboardButton = Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton;
using Microsoft.Build.Utilities;
using Task = System.Threading.Tasks.Task;


namespace TaskManager
{
    /// <summary>
    /// Обработчик входящих обновлений от Telegram.
    /// </summary>
    internal class UpdateHandler : IUpdateHandler
    {
        #region Поля и свойства
        /// <summary>
        /// Создание клиента для работы с Телеграм ботом.
        /// </summary>
        private readonly ITelegramBotClient _botClient;

        /// <summary>
        /// Настройка сериализации JSON.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// Проверяет была ли запущена команда /create
        /// </summary>
        public static bool create;

        /// <summary>
        /// Ассоциативный массив для передачи данных о задаче
        /// </summary>
        public static Dictionary<string, string> taskData = new Dictionary<string, string>();

        WorkTaskManager newTaskManager = new WorkTaskManager();
        #endregion

        #region Методы
        /// <summary>
        /// Отправка текстового сообщения.
        /// </summary>
        /// <param name="chatId">Id пользователя.</param>
        /// <param name="text">Техт пользователя.</param>
        /// <param name="cancellationToken">Токен для отмены операции.</param>
        private async Task SendTextMessageAsync(long chatId, string text, CancellationToken cancellationToken)
        {
            await _botClient.SendMessage(chatId: chatId, text: text, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Логирование входящих обновлений от Telegram.
        /// </summary>
        /// <param name="update">Обновления от Телеграм.</param>
        private void LogUpdate(Update update)
        {
            try
            {
                var json = JsonSerializer.Serialize(update, JsonOptions);
                //Console.WriteLine($"Обновление получено: {json}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сериализации: {ex.Message}");
            }
        }
        #endregion

        #region <IUpdateHandler>
        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            LogUpdate(update);
            try
            {
                switch (update.Type)
                {
                    case Telegram.Bot.Types.Enums.UpdateType.Message:
                        {
                            if (update.Message is not Telegram.Bot.Types.Message message) return;

                            var chatId = message.Chat.Id;

                            var text = message.Text;

                            if (message.Type == MessageType.Text && !string.IsNullOrEmpty(text))
                            {
                                if (text == BotChatCommands.Start)
                                {
                                    
                                    await SendTextMessageAsync(chatId, $"🙌🏿 Добро пожаловать!{CurrentUser.Name}\n\n" +
                                      "Я бот для работы с твоими задачами 😉\n" +
                                      "Благодаря мне ты можешь:\n" +
                                      " * Просматривать свои задачи\n" +
                                      " * Комментировать свои задачи\n" +
                                      " * Редактировать статус задач\n"
                                      , cancellationToken);
                                    var keyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(new[]{
                                    new[]
                                        {
                                            InlineKeyboardButton.WithCallbackData("Мои задачи", "taskList"),
                                            InlineKeyboardButton.WithCallbackData("Свободные задачи", "freeTask")
                                        },
                                    new[]
                                        {
                                            InlineKeyboardButton.WithCallbackData("Показать информацию о задаче", "taskInfo"),
                                            InlineKeyboardButton.WithCallbackData("Выйти", "aut")
                                        }
                                    }
                                    ); 
                                    
                                    await botClient.SendMessage(
                                      chatId: chatId,
                                      text: $"Вот список команд для моей работы:\n\n",
                                      /*$"{BotChatCommands.Start} - это начало нашей работы 🐝\n" +
                                      $"{BotChatCommands.All} - это вывод всех твоих задач 🦅\n" +
                                      $"{BotChatCommands.Create} - это добавление новой задачи 🐙\n",*/
                                      replyMarkup: keyboard,
                                      cancellationToken: cancellationToken
                                    );
                                    return;
                                }
                                else if (text == BotChatCommands.All)
                                {
                                    /*int Id = Int32.Parse(chatId.ToString());*/
                                    var user = UserManager.Search(2);

                                    List<WorkTask> tasks = newTaskManager.ListCreate(user);
                                    await CommandManager.TakeAllTasksCommand(botClient, chatId, cancellationToken, tasks);
                                }

                                else if (text == BotChatCommands.Create)
                                {
                                    create = true;
                                    CommandManager.СurrentTaskCreateStatus = "Id";
                                    CommandManager.RequestTaskDescriptionAsync(botClient, update);

                                }
                                else if ((text == BotChatCommands.NewStatus) && (create == true))
                                {
                                    CommandManager.RequestTaskDescriptionAsync(botClient, update);
                                    //CommandManager.CreateTaskAsync(botClient, update);
                                    //int taskId = newTaskManager.UsersTasks.Count() + 1;
                                    DateTime createDate = DateTime.Now;
                                    int userId = 2;//Int32.Parse(chatId.ToString());

                                    //newTaskManager.Add();
                                    //
                                }else if (text == BotChatCommands.StopCreate)
                                {
                                    create = false;
                                }
                                /*else
                                {
                                    await botClient.SendMessage(
                                      chatId: chatId,
                                      text: $"Вот список команд для моей работы:\n\n" +
                                      $"{BotChatCommands.Start} - это начало мой работы 🐝\n" +
                                      $"{BotChatCommands.All} - это вывод всех твоих задач 🦅\n" +
                                      $"{BotChatCommands.Create} - это добавление новой задачи 🐙\n",
                                      cancellationToken: cancellationToken
                                    );
                                }*/
                            }
                        }
                        return;

                    case Telegram.Bot.Types.Enums.UpdateType.CallbackQuery:
                        {
                            var callbackQuery = update.CallbackQuery;
                            var user = callbackQuery.From;
                            var chat = callbackQuery.Message.Chat;

                            //int IdTask = Int32.Parse(callbackQuery.Data);
                            var tryBotton = callbackQuery.Data;
                            var parse = tryBotton.Split('_');

                            var IdTask = Int32.Parse(parse[0]);
                            var action = parse[1];

                            switch (action)
                            {
                                case "start":
                                    Console.WriteLine("start");
                                    break;

                                case "stop":
                                    Console.WriteLine("stop");
                                    break;

                                case "edit":
                                    Console.WriteLine("edit");
                                    WorkTask userTask = newTaskManager.Search(IdTask);
                                    //newTaskManager.Update(userTask);
                                    break;

                                case "remove":
                                    Console.WriteLine("remove");
                                    //newTaskManager.Delete(IdTask);
                                    break;
                            }

                            Console.WriteLine(IdTask);
                            Console.WriteLine(action);

                            await botClient.AnswerCallbackQuery(callbackQuery.Id);

                        }
                        return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка при обработке сообщения: {ex.Message}");
            }
        }

        public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Конструкторы
        public UpdateHandler(ITelegramBotClient botClient)
        {
            _botClient = botClient;
        }
        #endregion
    }
}
