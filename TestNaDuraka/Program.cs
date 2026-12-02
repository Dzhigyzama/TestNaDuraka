namespace TestNaDuraka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region Ввод данных пользователя
            Console.Write("Введите имя пользователя: ");
            string username = Console.ReadLine();
            #endregion

            #region Выполнение повторного теста (при желании пользователя)
            string suggestionRetakeTest = "Да";
            while (suggestionRetakeTest == "Да" || suggestionRetakeTest == "да" || suggestionRetakeTest == "ДА")
            {
                double determinantOfDiagnozise = PassingTest(); // определитель диагноза
                //[0; 0,2) - Идиот
                //[0,2; 0,4) - Кретин
                //[0,4; 0,6) - Дурак
                //[0,6; 0,8) - Нормальный
                //[0,8; 1) - Талант
                //1 - Гений
                OutputDiagnozise(username, determinantOfDiagnozise);
                Console.Write("Если хотите перепройти тест, то введите в поле \"Да\", если не хотите - \"Нет\": ");
                suggestionRetakeTest = Console.ReadLine();
                Console.WriteLine();
            }
            #endregion

        }
        static double PassingTest()
        {
            #region Банк вопросов и ответов
            string[] questions =
            {
                "Сколько будет 2 + 2 * 2?",
                "Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?",
                "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
                "Укол делают каждые полчаса. Сколько нужно минут для трёх уколов?",
                "5 свечей горело, 2 потухли. Сколько свечей осталось?"
            };
            string[] answers =
            {
                "6",
                "9",
                "25",
                "60",
                "2"
            };
            #endregion

            #region Вопрос-ответ-подсчёт
            List<int> usingRandomNumbers = new List<int>();

            int countOfTrueAnswer = 0; // кол-во правильных ответов
            int countOfAllQuestions = questions.Length; // кол-во вопросов

            var rand = new Random();
            for (int i = 0; i < questions.Length; i++)
            {
                int item = rand.Next(questions.Length);
                if (usingRandomNumbers.Contains(item) == false)
                {
                    countOfTrueAnswer = InputAndCheckingAnswer(countOfTrueAnswer, item, questions, answers);
                }
                else
                {
                    i--;
                }

                usingRandomNumbers.Add(item);
            }

            double determinantOfDiagnozise = (double)countOfTrueAnswer / countOfAllQuestions;
            return determinantOfDiagnozise;
            #endregion
        }
        static int InputAndCheckingAnswer(int countOfTrueAnswer, int item, string[] questions, string[] answers)
        {
            #region Вывод вопроса - ввод ответа - двойная проверка ответа
            Console.WriteLine(questions[item]);

            string answer = Console.ReadLine();

            bool flagDurak = CheckDurak(answer);

            while (flagDurak)
            {
                Console.Write("Введите верное значение (число): ");
                answer = Console.ReadLine();
                flagDurak = CheckDurak(answer);
                if (flagDurak == false)
                {
                    break;
                }
            }

            if (answer == answers[item])
            {
                countOfTrueAnswer++;
            }
            return countOfTrueAnswer;
            #endregion
        }

        static bool CheckDurak(string answer)
        #region Проверка на дурака (true - дурак, false - нет)
        {
            bool result = true;
            foreach (char item in answer)
            {
                if (item >= '0' && item <= '9')
                {
                    result = false;
                }
                else
                {
                    result = true;
                    break;
                }
            }
            return result;
        }
        #endregion

        static void OutputDiagnozise(string username, double determinantOfDiagnozise)
        {
            #region Вывод диагноза
            double resultPercent = Math.Round(determinantOfDiagnozise * 100, 2, MidpointRounding.AwayFromZero);

            Console.Write($"{username}, у вас {resultPercent}% правильных ответов: ");
            if (determinantOfDiagnozise >= 0 && determinantOfDiagnozise < 0.2)
            {
                Console.WriteLine("Вы - идиот");
            }
            else if (determinantOfDiagnozise >= 0.2 && determinantOfDiagnozise < 0.4)
            {
                Console.WriteLine("Вы - кретин");
            }
            else if (determinantOfDiagnozise >= 0.4 && determinantOfDiagnozise < 0.6)
            {
                Console.WriteLine("Вы - дурак");
            }
            else if (determinantOfDiagnozise >= 0.6 && determinantOfDiagnozise < 0.8)
            {
                Console.WriteLine("Вы - нормальный");
            }
            else if (determinantOfDiagnozise >= 0.8 && determinantOfDiagnozise < 1)
            {
                Console.WriteLine("Вы - талант!");
            }
            else
            {
                Console.WriteLine("Вы - гений!");
            }
            #endregion
        }
    }
}
