
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Dantzig_Lab1_Variant8
{
    internal class Program
    {
        private const double Eps = 1e-9;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Практична робота № 1 (part B)");
                Console.WriteLine("Розв'язання задачі лінійного програмування методом Дж. Данцига");
                Console.WriteLine("Варіант 8");
                Console.WriteLine(new string('-', 70));
                Console.WriteLine("1 - Показати постановку задачі");
                Console.WriteLine("2 - Розв'язати варіант 8 з повним протоколом");
                Console.WriteLine("3 - Ввести власну задачу (<=, b >= 0, x >= 0)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowVariant8();
                        Pause();
                        break;
                    case "2":
                        SolveVariant8();
                        Pause();
                        break;
                    case "3":
                        SolveCustom();
                        Pause();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        Pause();
                        break;
                }
            }
        }

        private static void ShowVariant8()
        {
            Console.WriteLine("Постановка задачі (варіант 8):");
            Console.WriteLine("Z = -x4 - 2x5 -> min");
            Console.WriteLine("при обмеженнях:");
            Console.WriteLine("2x1 + 2x2 + x3 + 2x4 + x5 <= 4");
            Console.WriteLine("2x1 + x2 + 3x3 + 2x5 <= 4");
            Console.WriteLine("3x1 + x3 + 2x4 + 5x5 <= 9");
            Console.WriteLine("xj >= 0, j = 1..5");
            Console.WriteLine();
            Console.WriteLine("Для застосування симплекс-методу Дж. Данцига переходимо до задачі максимуму:");
            Console.WriteLine("Z' = x4 + 2x5 -> max");
            Console.WriteLine("і додаємо змінні запасу y1, y2, y3.");
        }

        private static void SolveVariant8()
        {
            var problem = LinearProblem.CreateVariant8();
            SolveAndPrint(problem, "Варіант 8");
        }

        private static void SolveCustom()
        {
            Console.WriteLine("Власна задача. Обмеження мають бути у вигляді A*x <= b, b >= 0, x >= 0.");
            int m = ReadInt("Кількість обмежень m: ", 1, 20);
            int n = ReadInt("Кількість змінних n: ", 1, 20);

            Console.Write("Тип задачі (max/min): ");
            string? sense = Console.ReadLine()?.Trim().ToLowerInvariant();//Зчитує напрямок оптимізації. Користувач має ввести "max" або "min".
            bool isMin = sense == "min";//Створює логічну змінну:

            Console.WriteLine("Введіть коефіцієнти цільової функції через пробіл:");
            double[] c = ReadVector(n, "c");//Викликає метод ReadVector для зчитування коефіцієнтів цільової функції

            Console.WriteLine("Введіть матрицю A (по одному рядку):");
            double[,] A = new double[m, n];//Ініціалізує двовимірний масив (матрицю), де будуть зберігатися коефіцієнти лівих частин обмежень.
            for (int i = 0; i < m; i++)//Проходить по кожному рядку обмежень
            {
                double[] row = ReadVector(n, $"A[{i + 1}]");//зчитує коефіцієнти для поточного рядка.
                for (int j = 0; j < n; j++) A[i, j] = row[j];//записує ці значення у відповідні комірки матриці A
            }

            Console.WriteLine("Введіть вектор b:");
            double[] b = ReadVector(m, "b");

           //if (b.Any(x => x < 0))//Перевірка умови, програма зупиняє роботу, якщо хоча б один елемент b від’ємний
           //{
               // Console.WriteLine("У цій версії програми підтримуються лише задачі з b >= 0.");
               // return;
          // }

            var problem = new LinearProblem(A, b, c, isMin, "Власна задача");
            SolveAndPrint(problem, "Власна задача");
        }

        private static void SolveAndPrint(LinearProblem problem, string title)
        {
            Console.WriteLine(title);
            Console.WriteLine(new string('=', 70));
            Console.WriteLine(problem.GetStatement());//Виводить математичний запис задачі
            Console.WriteLine();

            if (problem.IsMin)
            {
                Console.WriteLine("Переходимо від мінімізації до максимізації:");
                Console.WriteLine(problem.GetConvertedObjective());
                Console.WriteLine();
            }

            var solver = new SimplexSolver(problem);//Створює екземпляр класу-обчислювача (SimplexSolver), куди передаються всі дані задачі.
            SimplexResult result = solver.Solve();//Запускає основний ітераційний процес симплекс-методу. Усі результати (таблиці, кроки, фінальні значення) зберігаються в об'єкті result.

            Console.WriteLine("Вихідна симплекс-таблиця:");
            Console.WriteLine(result.InitialTableauText);
            Console.WriteLine();

            Console.WriteLine("Опорний розв'язок:");
            Console.WriteLine(result.BasicFeasibleSolutionText);
            Console.WriteLine();

            Console.WriteLine("Протокол пошуку оптимального розв'язку:");
            foreach (string block in result.ProtocolBlocks)//Проходить циклом по кожному кроку симплекс-методу
            {
                Console.WriteLine(block);
                Console.WriteLine(new string('-', 70));
            }

            Console.WriteLine("Оптимальний розв'язок:");
            for (int i = 0; i < result.X.Length; i++) //Виводить значення кожної змінної x1, x2, у точці оптимуму
                Console.WriteLine($"x{i + 1} = {Fmt(result.X[i])}");

            Console.WriteLine();
            if (problem.IsMin)
            {
                Console.WriteLine($"max(Z') = {Fmt(result.MaxValue)}");
                Console.WriteLine($"min(Z) = {Fmt(result.OriginalObjectiveValue)}");
            }
            else
            {
                Console.WriteLine($"max(Z) = {Fmt(result.OriginalObjectiveValue)}");
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? s = Console.ReadLine();
                if (int.TryParse(s, out int value) && value >= min && value <= max)//Перевіряє, чи входить отримане число в межі від min до max
                    return value;
                Console.WriteLine($"Введіть ціле число у межах [{min}; {max}].");
            }
        }

        private static double[] ReadVector(int n, string name)
        {
            while (true)
            {
                Console.Write($"{name}: ");
                string? line = Console.ReadLine();
                if (line == null) continue;

                string[] parts = line.Split(new[] { ' ', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != n)
                {
                    Console.WriteLine($"Потрібно ввести рівно {n} чисел.");
                    continue;
                }

                double[] values = new double[n];
                bool ok = true;
                for (int i = 0; i < n; i++)//Проходить по кожному текстовому шматочку (parts[i]) і намагається перетворити його на число
                {
                    if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]))
                    {
                        ok = false;
                        break;
                    }
                }

                if (!ok)
                {
                    Console.WriteLine("Некоректні числа. Використовуйте крапку для дробових значень.");
                    continue;
                }

                return values;
            }
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.Write("Натисніть Enter для продовження...");
            Console.ReadLine();
        }

        public static string Fmt(double value)
        {
            if (Math.Abs(value) < 1e-9) value = 0;
            if (Math.Abs(value - Math.Round(value)) < 1e-9)//Ця логіка перевіряє, чи є число фактично цілим.
                return Math.Round(value).ToString(CultureInfo.InvariantCulture);//Якщо число визнано цілим, воно виводиться без жодних знаків після коми
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private sealed class LinearProblem
        {
            public double[,] A { get; } //Матриця коефіцієнтів при змінних у системі обмежень (ліва частина нерівностей).
            public double[] B { get; } //Вектор вільних членів (праві частини обмежень).
            public double[] C { get; } //Вектор коефіцієнтів цільової функції
            public bool IsMin { get; } //Прапорець, який вказує напрямок оптимізації: true для мінімізації (min), false для максимізації (max).
            public string Name { get; }

            public int M => A.GetLength(0); //Автоматично повертає кількість рядків у матриці $A$, що відповідає кількості обмежень.
            public int N => A.GetLength(1); //Автоматично повертає кількість стовпців у матриці $A$, що відповідає кількості основних змінних

            public LinearProblem(double[,] a, double[] b, double[] c, bool isMin, string name) //метод, який викликається при створенні об'єкта.
            {
                A = a;
                B = b;
                C = c;
                IsMin = isMin;
                Name = name;
            }

            public static LinearProblem CreateVariant8()
            {
                double[,] A =
                {
                    { 2, 2, 1, 2, 1 },
                    { 2, 1, 3, 0, 2 },
                    { 3, 0, 1, 2, 5 }
                };

                double[] b = { 4, 4, 9 };
                double[] c = { 0, 0, 0, -1, -2 }; // original min
                return new LinearProblem(A, b, c, true, "Варіант 8");
            }

            public double[] GetMaxObjectiveCoefficients() //Підготовка до алгоритму
            {
                double[] result = new double[C.Length];
                if (IsMin) // метод множить усі коефіцієнти c на -1
                {
                    for (int i = 0; i < C.Length; i++) result[i] = -C[i];
                }
                else
                {
                    for (int i = 0; i < C.Length; i++) result[i] = C[i];
                }
                return result;
            }

            public string GetStatement() //Збирає повний опис задачі у вигляді тексту: «Z = ... -> min», перелік усіх обмежень зі знаками <=, та умову невід'ємності
            {
                var sb = new StringBuilder();
                sb.AppendLine("Постановка задачі:");
                sb.AppendLine($"Z = {ObjectiveToString(C)} -> {(IsMin ? "min" : "max")}");
                sb.AppendLine("при обмеженнях:");
                for (int i = 0; i < M; i++)
                {
                    sb.AppendLine($"{ConstraintToString(i)} <= {Fmt(B[i])}");
                }
                sb.AppendLine($"xj >= 0, j = 1..{N}");
                return sb.ToString();
            }

            public string GetConvertedObjective()//Показує користувачеві, як саме виглядає функція після переходу до максимізації (Z').
            {
                double[] cm = GetMaxObjectiveCoefficients();
                return $"Z' = {ObjectiveToString(cm)} -> max";
            }

            private string ConstraintToString(int row)
            {
                var parts = new List<string>();
                for (int j = 0; j < N; j++) //Проходить по кожному стовпцю $j$ у заданому рядку row. $N$ — це кількість основних змінних задачі.
                {
                    double a = A[row, j]; //Витягує коефіцієнт, який стоїть при змінній x_{j+1} у поточному обмеженні.
                    if (Math.Abs(a) < Eps) continue; //якщо коефіцієнт дорівнює нулю програма ігнорує цю змінну
                    string term = VariableTerm(a, j + 1, parts.Count == 0); //Викликає допоміжний метод для формування тексту одного доданка.
                    parts.Add(term);
                }
                return string.Join(" ", parts);
            }

            private string ObjectiveToString(double[] coeffs)
            {
                var parts = new List<string>();
                for (int j = 0; j < coeffs.Length; j++) //Метод перебирає всі коефіцієнти, передані в масиві coeffs. Довжина масиву відповідає кількості змінних у задачі.
                {
                    double a = coeffs[j]; //Отримується поточне значення коефіцієнта для змінної x_{j+1}.
                    if (Math.Abs(a) < Eps) continue;//Якщо коефіцієнт дорівнює нулю змінна просто пропускається
                    parts.Add(VariableTerm(a, j + 1, parts.Count == 0));//Формується текстовий запис конкретного доданка.
                }
                return parts.Count == 0 ? "0" : string.Join(" ", parts);
            }

            private static string VariableTerm(double coeff, int index, bool isFirst)
            {
                string sign = coeff >= 0 ? "+" : "-"; //Визначає знак операції, який буде стояти перед змінною
                double abs = Math.Abs(coeff); //Бере абсолютне значення (модуль) числа для подальшої обробки тексту.
                string coeffText = Math.Abs(abs - 1.0) < Eps ? "" : Program.Fmt(abs); // якщо коефіцієнт дорівнює $1$ (або $-1$), то саме число писати не потрібно.
                string term = $"{coeffText}x{index}".Trim();//З’єднує число (якщо воно є) з назвою змінної та її індексом. Trim() прибирає зайві пробіли, якщо коефіцієнт був порожнім (у випадку одиниці).

                if (isFirst) //Якщо це найперший елемент у рівнянні, і він додатний, знак + не ставиться (пишемо x1, а не + x1).
                    return coeff < 0 ? $"-{term}" : term;
                return $"{sign} {term}";
            }
        }

        private sealed class SimplexResult
        {
            public string InitialTableauText { get; set; } = ""; //берігає текстове представлення найпершої симплекс-таблиці
            public string BasicFeasibleSolutionText { get; set; } = "";//Містить опис початкового опорного розв'язку
            public List<string> ProtocolBlocks { get; set; } = new(); //Сюди записується стан таблиці після кожного перерахунку, інформація про те, яка змінна увійшла в базис, а яка його покинула.
            public double[] X { get; set; } = Array.Empty<double>();//Масив, що містить фінальні значення змінних x_1, x_2,... x_n
            public double MaxValue { get; set; } //Значення допоміжної функції максимізації (Z') на останньому кроці.
            public double OriginalObjectiveValue { get; set; }//Це кінцева відповідь для початкової задачі.
        }

        private sealed class SimplexSolver
        {
            private readonly LinearProblem _problem;//Посилання на об'єкт задачі, яку ми розібрали раніше
            private readonly int _m; //Локальні копії кількості обмежень та основних змінних. Це робиться для того, щоб не звертатися щоразу до об'єкта problem.
            private readonly int _n;
            private readonly int _totalVars; //Загальна кількість змінних у таблиці.
            private readonly string[] _columnNames; //Масив рядків, який зберігає заголовки для таблиці

            public SimplexSolver(LinearProblem problem)
            {
                _problem = problem;
                _m = problem.M;
                _n = problem.N;
                _totalVars = _n + _m;
                _columnNames = BuildColumnNames();
            }

            public SimplexResult Solve()
            {
                double[] cMax = _problem.GetMaxObjectiveCoefficients();// Отримує коефіцієнти функції Z, адаптовані під пошук максимуму.
                double[,] tableau = BuildInitialTableau(cMax);// Будує першу таблицю, додаючи змінні запасу y.
                string[] basis = Enumerable.Range(1, _m).Select(i => $"y{i}").ToArray();//Формує початковий базис.

                var result = new SimplexResult
                {
                    InitialTableauText = TableauToString(tableau, basis),
                    BasicFeasibleSolutionText = BuildBasicFeasibleSolution(tableau, basis)
                };

                int step = 0;
                while (true)
                {
                    int enter = ChooseEnteringColumn(tableau);
                    if (enter == -1) break; //Шукає від'ємний коефіцієнт у рядку $Z$. Якщо його немає — рішення оптимальне, виходимо з циклу через break.

                    int leave = ChooseLeavingRow(tableau, enter, out double minRatio); //Вибирає рядок для виходу з базису за правилом мінімального відношення
                    if (leave == -1)
                        throw new InvalidOperationException("Цільова функція необмежена зверху.");

                    double pivot = tableau[leave, enter];//Перераховує всю таблицю методом Жордана-Гаусса навколо розв'язувального елемента.

                    var sb = new StringBuilder();
                    step++;
                    sb.AppendLine($"Крок {step}");
                    sb.AppendLine($"Розв'язувальний стовпець: {_columnNames[enter]}");
                    sb.AppendLine("Перевірка відношень bi / a_is:");
                    for (int i = 0; i < _m; i++)
                    {
                        double a = tableau[i, enter];//Бере коефіцієнт у розв’язувальному стовпці для кожного рядка.
                        if (a > Eps) //Перевіряє, чи є коефіцієнт додатним
                            sb.AppendLine($"рядок {i + 1}: {Program.Fmt(tableau[i, _totalVars])} / {Program.Fmt(a)} = {Program.Fmt(tableau[i, _totalVars] / a)}"); //Записує сам процес ділення.
                        else
                            sb.AppendLine($"рядок {i + 1}: a_is = {Program.Fmt(a)} (не розглядається)"); //Якщо коефіцієнт <= 0, програма зазначає, що цей рядок не може бути розв’язувальним.
                    }
                    sb.AppendLine($"Розв'язувальний рядок: {leave + 1} ({basis[leave]} виходить з базису)");
                    sb.AppendLine($"Розв'язувальний елемент: {Program.Fmt(pivot)}");

                    Pivot(tableau, leave, enter);//перераховує всі числа в таблиці
                    basis[leave] = _columnNames[enter];//замінює стару змінну на нову в списку базису.

                    sb.AppendLine("Нова симплекс-таблиця:");
                    sb.Append(TableauToString(tableau, basis));
                    result.ProtocolBlocks.Add(sb.ToString());
                }

                double[] x = new double[_n];
                for (int i = 0; i < _m; i++) //Проходить по кожному рядку фінальної таблиці
                {
                    if (basis[i].StartsWith("x")) // Перевіряє, чи є змінна в лівому стовпчику («Базис») основною змінною x. 
                    {
                        int index = int.Parse(basis[i].Substring(1)) - 1;//Якщо в базисі стоїть, наприклад, "x2", програма відрізає букву, бере цифру 2, віднімає 1 (бо в масиві індекси з нуля) і отримує індекс 1.
                        x[index] = tableau[i, _totalVars];//Бере значення з останнього стовпця (стовпець $b$) і записує його як значення відповідної змінної $x$.
                    }
                }

                result.X = x;
                result.MaxValue = tableau[_m, _totalVars];
                result.OriginalObjectiveValue = _problem.IsMin ? -result.MaxValue : result.MaxValue;
                return result;
            }

            private double[,] BuildInitialTableau(double[] cMax)
            {
                double[,] t = new double[_m + 1, _totalVars + 1];

                for (int i = 0; i < _m; i++)
                {
                    // Перевіряємо, чи вільний член b від'ємний
                    bool isNegativeB = _problem.B[i] < 0;
                    double multiplier = isNegativeB ? -1.0 : 1.0;

                    // Копіюємо коефіцієнти A, множачи на -1, якщо b < 0
                    for (int j = 0; j < _n; j++)
                        t[i, j] = _problem.A[i, j] * multiplier;

                    // Формуємо одиничну матрицю для змінних запасу y
                    // Важливо: якщо ми інвертували рядок, коефіцієнт при y теж стане -1
                    for (int j = 0; j < _m; j++)
                        t[i, _n + j] = (i == j) ? (1.0 * multiplier) : 0.0;

                    // Записуємо b (він стане додатним, якщо був від'ємним)
                    t[i, _totalVars] = _problem.B[i] * multiplier;
                }

                // Індикаторний рядок Z (залишається як був)
                for (int j = 0; j < _n; j++)
                    t[_m, j] = -cMax[j];

                return t;
            }

            private int ChooseEnteringColumn(double[,] tableau)
            {
                int enter = -1;
                double mostNegative = -Eps; //шукаємо найбільш від'ємне число
                for (int j = 0; j < _totalVars; j++)//Програма переглядає останній рядок таблиці (рядок $, індекс якого _m) від першої до останньої змінної.
                {
                    if (tableau[_m, j] < mostNegative)//Це реалізація правила Данціга: ми вибираємо той стовпець, де коефіцієнт найменший (найбільш від'ємний)
                    {
                        mostNegative = tableau[_m, j];
                        enter = j;
                    }
                }
                return enter;
            }

            private int ChooseLeavingRow(double[,] tableau, int enter, out double minRatio)
            {
                minRatio = double.PositiveInfinity;
                int leave = -1; //Індекс рядка, який покине базис. Якщо він залишиться -1, це означає, що жодне обмеження не зупиняє ріст функції (задача необмежена)
                for (int i = 0; i < _m; i++)//перевіряє кожен рядок (кожне обмеження)
                {
                    double a = tableau[i, enter];
                    if (a > Eps)//розглядаємо лише додатні коефіцієнти.
                    {
                        double ratio = tableau[i, _totalVars] / a;//Обчислюємо відношення вільний член (b_i) розділити на коефіцієнт (a_{is}). Це показує "відстань" до межі даного обмеження.
                        if (ratio < minRatio - Eps)//Якщо поточне відношення менше за всі попередні, ми запам'ятовуємо його як нове minRatio і фіксуємо індекс рядка leave.
                        {
                            minRatio = ratio;
                            leave = i;
                        }
                    }
                }
                return leave;
            }

            private void Pivot(double[,] tableau, int pivotRow, int pivotCol)
            {
                double pivot = tableau[pivotRow, pivotCol];//беремо число, що стоїть на перетині обраного рядка і стовпця
                int cols = tableau.GetLength(1);

                for (int j = 0; j < cols; j++)//Весь рядок ділиться на цей pivot.
                    tableau[pivotRow, j] /= pivot;

                for (int i = 0; i < tableau.GetLength(0); i++)
                {
                    if (i == pivotRow) continue;//ропускаємо вже оброблений розв'язувальний рядок.
                    double factor = tableau[i, pivotCol];//беремо коефіцієнт, який хочемо обнулити.
                    if (Math.Abs(factor) < Eps) continue;

                    for (int j = 0; j < cols; j++)
                        tableau[i, j] -= factor * tableau[pivotRow, j];//Від кожного елемента поточного рядка ми віднімаємо відповідний елемент розв'язувального рядка, помножений на цей factor.
                }

                Cleanup(tableau);
            }

            private static void Cleanup(double[,] tableau)
            {
                for (int i = 0; i < tableau.GetLength(0); i++)//Метод проходить крізь кожну комірку симплекс-таблиці (всі рядки та всі стовпці).
                {
                    for (int j = 0; j < tableau.GetLength(1); j++)
                    {
                        if (Math.Abs(tableau[i, j]) < 1e-10)//Програма порівнює абсолютне значення числа (модуль) із дуже маленькою константою
                            tableau[i, j] = 0.0;
                    }
                }
            }

            private string[] BuildColumnNames()
            {
                var names = new List<string>();
                for (int i = 1; i <= _n; i++) names.Add($"x{i}");//створює назви для змінних, які були в початковій задачі (наприклад, x_1, x_2, ). Їх кількість визначається параметром _n
                for (int i = 1; i <= _m; i++) names.Add($"y{i}");//додає назви для додаткових змінних, які програма створила автоматично для кожного обмеження (рівняння). Їх кількість дорівнює _m (кількості рядків/обмежень).
                return names.ToArray();
            }

            private string BuildBasicFeasibleSolution(double[,] tableau, string[] basis)
            {
                var x = new double[_n];// Створюється масив, де за замовчуванням усі x_j = 0.
                for (int i = 0; i < _m; i++)
                {
                    if (basis[i].StartsWith("x"))
                    {
                        int index = int.Parse(basis[i].Substring(1)) - 1;
                        x[index] = tableau[i, _totalVars];
                    }
                }

                var sb = new StringBuilder();
                sb.Append("X = (");//Починає рядок із символу відкриття вектора
                for (int i = 0; i < x.Length; i++)//Проходить по всіх основних змінних задачі.
                {
                    if (i > 0) sb.Append("; ");//Додає роздільник між компонентами вектора, але тільки починаючи з другого елемента
                    sb.Append(Program.Fmt(x[i]));//Викликає  метод форматування, щоб числа виглядали охайно
                }
                sb.Append(")");
                sb.AppendLine();
                sb.Append($"Z' = {Program.Fmt(tableau[_m, _totalVars])}");
                if (_problem.IsMin)
                    sb.Append($"  =>  Z = {Program.Fmt(-tableau[_m, _totalVars])}");
                return sb.ToString();
            }

            private string TableauToString(double[,] tableau, string[] basis)
            {
                int rows = tableau.GetLength(0);
                int cols = tableau.GetLength(1);
                
                int width = 10;
                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        width = Math.Max(width, Program.Fmt(tableau[i, j]).Length + 2);

                var sb = new StringBuilder();
                sb.Append("Базис".PadRight(8));
                for (int j = 0; j < _totalVars; j++)
                {
                    if (_columnNames[j].StartsWith("y")) continue; // ПРОПУСКАЄМО y
                    sb.Append(_columnNames[j].PadLeft(width));
                }
                sb.Append("".PadLeft(width));
                sb.AppendLine("b".PadLeft(3));

                for (int i = 0; i < _m; i++)
                {
                    sb.Append(basis[i].PadRight(8));
                    for (int j = 0; j < _totalVars; j++)
                    {
                        if (_columnNames[j].StartsWith("y")) continue; // ПРОПУСКАЄМО y
                        sb.Append(Program.Fmt(tableau[i, j]).PadLeft(width));
                    }
                    sb.AppendLine(Program.Fmt(tableau[i, cols - 1]).PadLeft(width));
                }

                sb.Append("Z".PadRight(8));
                for (int j = 0; j < _totalVars; j++)
                {
                    if (_columnNames[j].StartsWith("y")) continue; // ПРОПУСКАЄМО y
                    sb.Append(Program.Fmt(tableau[_m, j]).PadLeft(width));
                }
                sb.AppendLine(Program.Fmt(tableau[_m, cols - 1]).PadLeft(width));

                return sb.ToString();
            }
        }
    }
}
