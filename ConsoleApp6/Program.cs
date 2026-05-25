using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Переводчик оценок");

            Dictionary<int, string> scoreTranslator = new Dictionary<int, string>
{
              { 5, "отлично" },
              { 4, "хорошо" },
              { 3, "удовлетворительно" },
               { 2, "неудовлетворительно" }
};

            Console.WriteLine("Введите оценки через пробел: ");
            string input = Console.ReadLine();

            //через пробел
            string[] score = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string grade in score)
            {
                //преобразовываем строку в число
                if (int.TryParse(grade, out int scores))
                {
                    if (scoreTranslator.TryGetValue(scores, out string description))
                    {
                        Console.WriteLine($"{scores} -> {description}");
                    }
                    else
                    {
                        Console.WriteLine($"{scores} -> нет такой оценки");
                    }
                }
            }
        }
    }
}




