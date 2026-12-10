using System.Collections.Generic;
namespace TestNaDuraka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ввод данных пользователя
            Console.Write("Введите имя пользователя: ");
            string username = Console.ReadLine(); // имя пользователя
            #endregion

            #region Выполнение повторного теста (при желании пользователя)

            string suggestionRetakeTest = "Да"; // согласие
            bool yesFlag = true;
            while (yesFlag)
            {
                double determinantOfDiagnozise = DeterminantСalculation(); // определитель диагноза
                /*
                [0; 0,2) -Идиот
                [0, 2; 0,4) -Кретин
                [0, 4; 0,6) -Дурак
                [0, 6; 0,8) -Нормальный
                [0, 8; 1) -Талант
                1 - Гений
                */
                OutputDiagnozise(username, determinantOfDiagnozise); // вывод диагноза
                Console.Write("Если хотите перепройти тест, то введите в поле своё согласие: ");
                suggestionRetakeTest = Console.ReadLine(); // ввод согласия
                yesFlag = CheckingYesSuggestion(suggestionRetakeTest);
                Console.WriteLine();
            }
            #endregion

        }
        #region функция, возвращающая определитель диагноза
        static double DeterminantСalculation()
        {
            #region Банк вопросов и ответов
            var questions = new List<string>
            {
                "Сколько будет 2 + 2 * 2?",
                "Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?",
                "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
                "Укол делают каждые полчаса. Сколько нужно минут для трёх уколов?",
                "5 свечей горело, 2 потухли. Сколько свечей осталось?"
            }; // вопросы
            var answers = new List<string>
            {
                "6",
                "9",
                "25",
                "60",
                "2"
            }; // ответы
            #endregion

            List<int> usingRandomNumbers = new List<int>();
            // список использованных случайных чисел, которые нужны, для того чтобы выводить впорос, который не повториться ни с одним из предыдущих

            int countOfTrueAnswer = 0; // кол-во правильных ответов
            int countOfAllQuestions = questions.Count; // кол-во вопросов

            var rand = new Random(); // само случайное число
            for (int i = 0; i < questions.Count; i++) // цикл, в котором программа высчитывает кол-во правильных ответов, на неповторяющиеся вопросы
            {
                int item = rand.Next(questions.Count); // индекс, присваивающий значение случайного числа

                if (usingRandomNumbers.Contains(item) == false) // фильтр наличия индекса в списке usingRandomNumbers, если его нет, то выполняется вычисление countOfTrueAnswer, иначе итерация цикла сбрасывается
                {
                    countOfTrueAnswer = InputAndCheckingAnswer(countOfTrueAnswer, item, questions, answers);
                }
                else
                {
                    i--; // сброс итерации
                }

                usingRandomNumbers.Add(item); // добавление использонного индекса вопроса, на который программа получила ответ, в usingRandomNumbers 
            }

            double determinantOfDiagnozise = (double)countOfTrueAnswer / countOfAllQuestions; // определитель диагноза
            return determinantOfDiagnozise;
        }
        #endregion

        #region функция, выводящая вопрос, принимающая ответ, проверяющяя его, возвращающяя кол-во правильных ответов
        static int InputAndCheckingAnswer(int countOfTrueAnswer, int item, List<string> questions, List<string> answers)
        {
            Console.WriteLine(questions[item]); // вывод вопроса

            string answer = Console.ReadLine(); // ввод ответа

            bool flagDurak = CheckDurak(answer); // флаг, проверяющий ответ на наличие нечисел, если их нет то false, иначе - true

            while (flagDurak) // если ответ имеет нецифры, то будет выплняться бесконечный цикл, пока пользователь не введёт число
            {
                Console.Write("Введите верное значение (число): ");
                answer = Console.ReadLine();
                flagDurak = CheckDurak(answer); // проверка на нецифры
                if (flagDurak == false)
                {
                    break;
                }
            }

            if (answer == answers[item]) // фильтр, проверяющий правильность ответа, если правильный, то счётчик увеличивается
            {
                countOfTrueAnswer++;
            }
            return countOfTrueAnswer;
        }
        #endregion

        #region функция проверки на наличие нецифры 
        static bool CheckDurak(string answer)
        {
            bool result = true; // пусть нецифра существует в строке
            foreach (char item in answer) // цикл, перебирающий сиволы в строке
            {
                if (item >= '0' && item <= '9') // фильтр, который проверяет: является ли символ цифрой
                {
                    result = false; // нецифры нет 
                }
                else
                {
                    result = true; // нецифра есть
                    break;
                }
            }
            return result;
        }
        #endregion

        #region функция проверки согласия на положительный ответ
        static bool CheckingYesSuggestion(string strInput)
        {
            #region банк согласий
            string[] agreementVariants =
            {
                "да", "Да", "ДА",
                "ага", "Ага", "АГА",
                "угу", "Угу", "УГУ",
                "ок", "Ок", "ОК",
                "окей", "Окей", "ОКЕЙ",
                "хорошо", "Хорошо", "ХОРОШО",
                "ладно", "Ладно", "ЛАДНО",
                "согласен", "Согласен", "СОГЛАСЕН",
                "согласна", "Согласна", "СОГЛАСНА",
                "конечно", "Конечно", "КОНЕЧНО",
                "безусловно", "Безусловно", "БЕЗУСЛОВНО",
                "точно", "Точно", "ТОЧНО",
                "верно", "Верно", "ВЕРНО",
                "правильно", "Правильно", "ПРАВИЛЬНО",
                "именно", "Именно", "ИМЕННО",
                "договорились", "Договорились", "ДОГОВОРИЛИСЬ",
                "по рукам", "По рукам", "ПО РУКАМ",
                "идёт", "Идёт", "ИДЁТ",
                "принято", "Принято", "ПРИНЯТО",
                "сделаю", "Сделаю", "СДЕЛАЮ",
                "будет сделано", "Будет сделано", "БУДЕТ СДЕЛАНО",
                "без проблем", "Без проблем", "БЕЗ ПРОБЛЕМ",
                "легко", "Легко", "ЛЕГКО",
                "давай", "Давай", "ДАВАЙ",
                "погнали", "Погнали", "ПОГНАЛИ",
                "заметано", "Заметано", "ЗАМЕТАНО",
                "агась", "Агась", "АГАСЬ",
                "ну да", "Ну да", "НУ ДА",
                "ну ок", "Ну ок", "НУ ОК",
                "сойдёт", "Сойдёт", "СОЙДЁТ",
                "пойдёт", "Пойдёт", "ПОЙДЁТ",
                "норм", "Норм", "НОРМ",
                "нормально", "Нормально", "НОРМАЛЬНО",
                "годна", "Годна", "ГОДНА",
                "топ", "Топ", "ТОП",
                "ясненько", "Ясненько", "ЯСНЕНЬКО",
                "понял", "Понял", "ПОНЯЛ",
                "поняла", "Поняла", "ПОНЯЛА",
                "въехал", "Въехал", "ВЪЕХАЛ",
                "врубился", "Врубился", "ВРУБИЛСЯ",
                "да, конечно", "Да, конечно", "ДА, КОНЕЧНО",
                "с удовольствием", "С удовольствием", "С УДОВОЛЬСТВИЕМ",
                "поддерживаю", "Поддерживаю", "ПОДДЕРЖИВАЮ",
                "одобряю", "Одобряю", "ОДОБРЯЮ",
                "согласую", "Согласую", "СОГЛАСУЮ",
                "подтверждаю", "Подтверждаю", "ПОДТВЕРЖДАЮ",
                "разумеется", "Разумеется", "РАЗУМЕЕТСЯ",
                "естественно", "Естественно", "ЕСТЕСТВЕННО",
                "не возражаю", "Не возражаю", "НЕ ВОЗРАЖАЮ",
                "полностью согласен", "Полностью согласен", "ПОЛНОСТЬЮ СОГЛАСЕН",
                "полностью согласна", "Полностью согласна", "ПОЛНОСТЬЮ СОГЛАСНА"
            };
            #endregion
            if (agreementVariants.Contains(strInput))
            {
                return true;
            }
            return false;
        }
        #endregion

        #region функция вывода диагноза
        static void OutputDiagnozise(string username, double determinantOfDiagnozise)
        {
            double resultPercent = Math.Round(determinantOfDiagnozise * 100, 2, MidpointRounding.AwayFromZero); // перевод определителя в проценты, округлённые до сотых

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
        }
        #endregion
    }
}
