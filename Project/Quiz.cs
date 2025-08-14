namespace Project
{
    class Quiz
    {
        private List<Question> questions = new List<Question>();
        private int totalScore = 0;
        private int total = 0;

        public void AddQuestion()
        {
            Console.WriteLine("How many questions do you want to add?\r");
            int numberOfQuiestions = Convert.ToInt32(Console.ReadLine());


            for (int i = 0; i < numberOfQuiestions; i++)
            {
                Console.WriteLine("\nSelect question type: \n1.True Or False Quiestion\n2.One Choice Quiestion \n3.Multiple Choice Quiestion \n4.Essay Quiestion\nChoose Between Numbers (1/2/3/4) ");
                int questiontype = Convert.ToInt32(Console.ReadLine());

                Question question;

                switch (questiontype)
                {
                    case 1:
                        question = new TrueFalseQuiestion();
                        question.MakeQuestion();
                        questions.Add(question);

                        break;

                    case 2:
                        question = new MCQ();
                        question.MakeQuestion();

                        questions.Add(question);
                        break;
                    case 3:

                        question = new MultiplChoice();
                        question.MakeQuestion();

                        questions.Add(question);
                        break;
                    case 4:
                        question = new Essay();
                        question.MakeQuestion();
                        questions.Add(question);

                        break;
                    default:
                        Console.WriteLine("Error");

                        break;
                }
            }
        }
        public void PrintQuestion()
        {
            foreach (Question question in questions)
            {
                if (question.PrintQuestion() == true)
                    totalScore += question.QuestionMark;

                total += question.QuestionMark;
            }

            Console.WriteLine($"\nYour Mark = {totalScore} of {total} well done");

            string repet = string.Empty;
            Console.WriteLine("\nDo You Want Restart The Quiz (YES/NO) ...");
            repet = Console.ReadLine().ToLower();
            if (repet == "yes" )
            {
                PrintQuestion();
            }
            
            
            
        }

       

    }

}










