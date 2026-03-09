using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dantzig_Lab1_Variant8
{
    public sealed class LinearProblem
    {
        public double[,] A { get; } //Матриця коефіцієнтів при змінних у системі обмежень (ліва частина нерівностей).
        public double[] B { get; } //Вектор вільних членів (праві частини обмежень).
        public double[] C { get; } //Вектор коефіцієнтів цільової функції
        public bool IsMin { get; } //Прапорець, який вказує напрямок оптимізації: true для мінімізації (min), false для максимізації (max).
        public string Name { get; }

        public int M => A.GetLength(0); //Автоматично повертає кількість рядків у матриці $A$, що відповідає кількості обмежень.
        public int N => A.GetLength(1); //Автоматично повертає кількість стовпців у матриці $A$, що відповідає кількості основних змінних

        public double Eps { get; private set; }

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

        private object Fmt(double v)
        {
            throw new NotImplementedException();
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
            string coeffText = Math.Abs(abs - 1.0) < 1e-9 ? "" : Program.Fmt(abs); // якщо коефіцієнт дорівнює $1$ (або $-1$), то саме число писати не потрібно.
            string term = $"{coeffText}x{index}".Trim();//З’єднує число (якщо воно є) з назвою змінної та її індексом. Trim() прибирає зайві пробіли, якщо коефіцієнт був порожнім (у випадку одиниці).

            if (isFirst) //Якщо це найперший елемент у рівнянні, і він додатний, знак + не ставиться (пишемо x1, а не + x1).
                return coeff < 0 ? $"-{term}" : term;
            return $"{sign} {term}";
        }
    }
}
