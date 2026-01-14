namespace CouplesNexus.Services
{
    public class QuestionModel
    {
        public int Id { get; set; }
        // Добавляем = string.Empty, чтобы компилятор был спокоен
        public string TextA { get; set; } = string.Empty;
        public string ValueA { get; set; } = string.Empty;
        public string TextB { get; set; } = string.Empty;
        public string ValueB { get; set; } = string.Empty;
    }

    public static class QuestionsService
    {
        // Словарь ключей: 
        // Words, Time, Gifts, Acts, Touch

        public static List<QuestionModel> GetQuestions()
        {
            return new List<QuestionModel>
            {
                new QuestionModel { Id=1,
                    TextA = "Мне нравится получать записки с признаниями.", ValueA = "Words",
                    TextB = "Мне нравится, когда меня обнимают.", ValueB = "Touch" },

                new QuestionModel { Id=2,
                    TextA = "Я люблю проводить время наедине с партнером.", ValueA = "Time",
                    TextB = "Я ценю, когда партнер помогает мне с делами.", ValueB = "Acts" },

                new QuestionModel { Id=3,
                    TextA = "Мне приятно получать подарки.", ValueA = "Gifts",
                    TextB = "Мне приятно проводить долгие беседы.", ValueB = "Time" },

                new QuestionModel { Id=4,
                    TextA = "Я чувствую любовь, когда мне помогают.", ValueA = "Acts",
                    TextB = "Я чувствую любовь, когда меня касаются.", ValueB = "Touch" },

                new QuestionModel { Id=5,
                    TextA = "Я люблю, когда меня хвалят.", ValueA = "Words",
                    TextB = "Я люблю получать сюрпризы.", ValueB = "Gifts" },

                // Можете добавить больше вопросов по аналогии
            };
        }
    }
}