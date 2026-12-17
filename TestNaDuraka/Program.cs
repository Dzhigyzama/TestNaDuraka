using System.Collections.Generic;
namespace TestNaDuraka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ввод данных пользователя
            Console.Write("Введите имя пользователя (не более 15 символов): ");
            string username = Console.ReadLine(); // имя пользователя
            while (username.Length > 15)
            {
                Console.Write("Неверно, попробуйте снова: ");
                username = Console.ReadLine();
            }
            #endregion

            #region Меню теста
            while (true)
            {
                Console.WriteLine("Введите в поле...");
                Console.WriteLine("1, чтобь пройти тест");
                Console.WriteLine("2, чтобь посмотреть таблицу результатов пользователей");
                Console.WriteLine("3, чтобы добавить вопрос и ответ на него");
                Console.WriteLine("4, чтобы выйти");
                Console.WriteLine();

                string userInput = Console.ReadLine();
                Console.WriteLine();
                if (userInput == "1")
                {
                    ExecutionTest(username);
                }
                else if (userInput == "2")
                {
                    PrintTable();
                }
                else if (userInput == "3")
                {
                    PasteNewQuestion();
                }
                else if (userInput == "4")
                {
                    break;
                }
            }
            #endregion

            #region Выполнение теста
            static void ExecutionTest(string username)
            {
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

            }
            #endregion

            #region Определитель диагноза
            static double DeterminantСalculation()
            {
                string[] questions = File.ReadAllLines(@"..\..\..\" + "Вопросы.txt");
                string[] answers = File.ReadAllLines(@"..\..\..\" + "Ответы.txt");

                List<int> usingRandomNumbers = new List<int>();
                // список использованных случайных чисел, которые нужны, для того чтобы выводить впорос, который не повториться ни с одним из предыдущих

                int countOfTrueAnswer = 0; // кол-во правильных ответов
                int countOfAllQuestions = questions.Length; // кол-во вопросов

                var rand = new Random(); // само случайное число
                for (int i = 0; i < questions.Length; i++) // цикл, в котором программа высчитывает кол-во правильных ответов, на неповторяющиеся вопросы
                {
                    int item = rand.Next(questions.Length); // индекс, присваивающий значение случайного числа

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

            #region Подсчёт кол-ва правильных ответов
            static int InputAndCheckingAnswer(int countOfTrueAnswer, int item, string[] questions, string[] answers)
            {
                Console.Write(questions[item] + " : "); // вывод вопроса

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

            #region Проверки на наличие нецифры 
            static bool CheckDurak(string answer)
            {
                bool result = true; // пусть нецифра существует в строке
                if (answer[0] != '0')
                {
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
                }
                return result;
            }
            #endregion

            #region Проверка согласия на положительный ответ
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

            #region Вывод диагноза
            static void OutputDiagnozise(string username, double determinantOfDiagnozise)
            {
                Console.WriteLine();
                double resultPercent = Math.Round(determinantOfDiagnozise * 100, 2, MidpointRounding.AwayFromZero); // перевод определителя в проценты, округлённые до сотых

                Console.Write($"{username}, у вас {resultPercent}% правильных ответов: ");
                string diagnosis;
                if (determinantOfDiagnozise >= 0 && determinantOfDiagnozise < 0.2)
                {
                    diagnosis = "Идиот";
                }
                else if (determinantOfDiagnozise >= 0.2 && determinantOfDiagnozise < 0.4)
                {
                    diagnosis = "Кретин";
                }
                else if (determinantOfDiagnozise >= 0.4 && determinantOfDiagnozise < 0.6)
                {
                    diagnosis = "Дурак";
                }
                else if (determinantOfDiagnozise >= 0.6 && determinantOfDiagnozise < 0.8)
                {
                    diagnosis = "Нормальный";
                }
                else if (determinantOfDiagnozise >= 0.8 && determinantOfDiagnozise < 1)
                {
                    diagnosis = "Талант!";
                }
                else
                {
                    diagnosis = "Гений!";
                }
                Console.WriteLine($"Вы - {diagnosis}");

                PasteInTable(username, resultPercent, diagnosis);
            }
            #endregion

            #region Сохранение результатов в таблицу
            static void PasteInTable(string username, double resultPercent, string diagnosis)
            {
                string input = "+-------------------+------------+----------+";
                string[] array = input.Split("+");
                string line = "";
                string[] category =
                {
                $"{username}",
                $"{resultPercent}",
                $"{diagnosis}"
            };
                for (int i = 0; i < category.Length; i++)
                {
                    line += BuildingTable(array[i + 1], category[i]);
                }
                line += "|";
                line += "\n+-------------------+------------+----------+";

                File.AppendAllText(@"..\..\..\" + "Сохранённые диагнозы.txt", $"\n{line}");
            }
            static string BuildingTable(string kolona, string name)
            {
                string table = "|";
                int dif = kolona.Length - name.Length;
                if (dif % 2 == 0)
                {
                    for (int i = 0; i < dif / 2; i++)
                    {
                        table += ' ';
                    }
                    table += name;
                    for (int i = 0; i < dif / 2; i++)
                    {
                        table += ' ';
                    }
                }
                else
                {
                    for (int i = 0; i < Math.Ceiling((double)dif / 2); i++)
                    {
                        table += ' ';
                    }
                    table += name;
                    for (int i = 0; i < dif / 2; i++)
                    {
                        table += ' ';
                    }
                }
                return table;
            }
            #endregion

            #region Вывод таблицы
            static void PrintTable()
            {
                string path = @"..\..\..\" + "Сохранённые диагнозы.txt";
                string[] linesOfTable = File.ReadAllLines(path);

                foreach (string line in linesOfTable)
                {
                    Console.WriteLine(line);
                }
                Console.WriteLine();
            }
            #endregion

            #region Добавление пользователем вопроса и ответа на него
            static void PasteNewQuestion()
            {
                Console.Write("Введите вопрос: ");
                string inputQuestion = Console.ReadLine();
                Console.Write("Введите ответ на него: ");
                string inputAnswer = Console.ReadLine();

                File.AppendAllText(@"..\..\..\" + "Вопросы.txt", Environment.NewLine + inputQuestion);
                File.AppendAllText(@"..\..\..\" + "Ответы.txt", Environment.NewLine + inputAnswer);

                Console.WriteLine();
            }
            #endregion
        }
    }
}
