using System;
using System.Collections.Generic;

namespace Project
{
    class Program
    {
        static void Main(string[] args)
        {

            Quiz quiz = new Quiz();
            quiz.AddQuestion();
            Console.WriteLine("\t--------------[START QUIZ]-------------- ");
            quiz.PrintQuestion();

        }


    }
}
    
   









