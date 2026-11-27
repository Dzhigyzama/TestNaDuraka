using System;
using System.Runtime.Serialization;

namespace Dzhigyzama_iron_programer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ввод данных пользователя
            Console.Write("Введите имя пользователя: ");
            string username = Console.ReadLine();
            #endregion

            #region Выполнение повторного теста (при желании пользователя)
            string suggestionRetakeTest = "Да";
            while (suggestionRetakeTest == "Да" || suggestionRetakeTest == "да" || suggestionRetakeTest == "ДА")
            {
                int countOfTrueAnswer = PassingTest();
                OutputDiagnozise(username, countOfTrueAnswer);
                Console.Write("Если хотите перепройти тест, то введите в поле \"Да\", если не хотите - \"Нет\": ");
                suggestionRetakeTest = Console.ReadLine();
                Console.WriteLine();
            }
            #endregion

        }
        static int PassingTest()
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
            int countOfTrueAnswer = 0;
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
            return countOfTrueAnswer;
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

        static void OutputDiagnozise(string username, int countOfTrueAnswer)
        {
            #region Вывод диагноза
            Console.Write($"{username}, у вас {countOfTrueAnswer} ");
            if (countOfTrueAnswer == 1)
            {
                Console.Write("правильный ответ: ");
            }
            else if (countOfTrueAnswer == 5)
            {
                Console.Write("правильных ответов: ");
            }
            else
            {
                Console.Write("правильных ответа: ");
            }
            if (countOfTrueAnswer == 0)
            {
                Console.WriteLine("Идиот");
            }
            else if (countOfTrueAnswer == 1)
            {
                Console.WriteLine("Кретин");
            }
            else if (countOfTrueAnswer == 2)
            {
                Console.WriteLine("Дурак");
            }
            else if (countOfTrueAnswer == 3)
            {
                Console.WriteLine("Нормальный");
            }
            else if (countOfTrueAnswer == 4)
            {
                Console.WriteLine("Талант!");
            }
            else
            {
                Console.WriteLine("Гений!");
            }
            #endregion
        }
    }
}
