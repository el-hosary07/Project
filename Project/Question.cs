namespace Project
{

    internal abstract class Question
    {
        protected Question()
        {
        }

        protected Question(string text, string correctAnswer, int questionMark)
        {
            Text = text;
            CorrectAnswer = correctAnswer;
            QuestionMark = questionMark;

        }





        public string Text { get; set; }

        public string CorrectAnswer { get; set; }
        public int QuestionMark { get; set; }



        public abstract void MakeQuestion();
        public abstract bool PrintQuestion();




    }
    internal class MCQ : Question
    {


        public MCQ() { }


        public MCQ(string text, List<string> choices, string correctAnswer, int questionMark) : base(text, correctAnswer, questionMark)
        {

            Choices = choices;

        }
        public List<string> Choices { get; set; }


        public override void MakeQuestion()
        {


            Console.WriteLine("Enter the question ");
            Text = Console.ReadLine();

            Choices = new List<string>();

            Console.WriteLine("Enter the answer A");
            string choicesA = Console.ReadLine();
            Choices.Add("A) " + choicesA);

            Console.WriteLine("Enter the answer B");
            string choicesB = Console.ReadLine();
            Choices.Add("B) " + choicesB);

            Console.WriteLine("Enter the answer C");
            string choicesC = Console.ReadLine();
            Choices.Add("C) " + choicesC);

            Console.WriteLine("Enter the answer D");
            string choicesD = Console.ReadLine();
            Choices.Add("D) " + choicesD);

            Console.WriteLine("the answeris (A/B/C/D): ");

           
            CorrectAnswer = Console.ReadLine().ToUpper();

            Console.WriteLine("Give him the grade");
            QuestionMark = Convert.ToInt32(Console.ReadLine());



        }

        public override bool PrintQuestion()
        {
            Console.WriteLine($"\nQuestion: {Text}");
            foreach (var choice in Choices)
                Console.WriteLine(choice);

            Console.Write("Your answer (A/B/C/D): ");
            string userAnswer = Console.ReadLine().ToUpper();

            if (CorrectAnswer == userAnswer)
            {
                Console.WriteLine("Correct ");
                return true;
            }
            else
            {
                Console.WriteLine($"Wrong ");
                return false;
            }
        }


    }

    internal class MultiplChoice : MCQ
    {
        public MultiplChoice()
        {
        }

        public MultiplChoice(string text, List<string> choices, string correctAnswer, int questionMark,string correctAnswer2) : base(text, choices, correctAnswer, questionMark)
        {
            CorrectAnswer2 = correctAnswer2;
        }
        public string CorrectAnswer2 { get; set; }

        public override void MakeQuestion()
        {

            Console.WriteLine("Enter the question");
            Text = Console.ReadLine();

            Choices = new List<string>();
            Console.WriteLine("Enter the answer A");
            string choicesA = Console.ReadLine();
            Choices.Add("A) " + choicesA);

            Console.WriteLine("Enter the answer B");
            string choicesB = Console.ReadLine();
            Choices.Add("B) " + choicesB);

            Console.WriteLine("Enter the answer C");
            string choicesC = Console.ReadLine();
            Choices.Add("C) " + choicesC);

            Console.WriteLine("Enter the answer D");
            string choicesD = Console.ReadLine();
            Choices.Add("D) " + choicesD);

            Console.WriteLine("Enter the answer E");
            string choicesE = Console.ReadLine();
            Choices.Add("E) " + choicesE);

            Console.WriteLine("the answertow choies is (A/B/C/D/E) : ");
            
            CorrectAnswer = Console.ReadLine().ToUpper();
            CorrectAnswer2=(Console.ReadLine().ToUpper());

            Console.WriteLine("Give him the grade");
            this.QuestionMark = Convert.ToInt32(Console.ReadLine());



        }
        public override bool PrintQuestion()
        {
            Console.WriteLine($"\nQuestion: {Text}");
            foreach (var choice in Choices)
                Console.WriteLine(choice);

            Console.WriteLine("Enter TWO answers separated by Enter: ");
            string answer1 = Console.ReadLine().ToUpper();
            string answer2 = Console.ReadLine().ToUpper();

            if (CorrectAnswer==answer1 && CorrectAnswer2==answer2 || CorrectAnswer == answer2 && CorrectAnswer2 == answer1)
            {
                Console.WriteLine("Correct ");
                return true;
            }
            else
            {

                Console.WriteLine($"Wrong ");
                return false;
            }
        }

    }
    internal class TrueFalseQuiestion : Question
    {
        public TrueFalseQuiestion()
        {
        }

        public TrueFalseQuiestion(string text, string correctAnswer, int questionMark) : base(text, correctAnswer, questionMark)
        {
        }

        public override void MakeQuestion()
        {


            Console.WriteLine("Enter the question ");
            this.Text = Console.ReadLine();

            Console.WriteLine("True or False : ");
           
            CorrectAnswer=Console.ReadLine().Trim().ToUpper();


            Console.WriteLine("Give him the grade");
            this.QuestionMark = Convert.ToInt32(Console.ReadLine());


        }
        public override bool PrintQuestion()
        {
            Console.WriteLine($"Question: {Text}");
            Console.Write("Your answer (True/False): ");
            string userAnswer = Console.ReadLine().Trim().ToUpper();

            if (CorrectAnswer==userAnswer)
            {
                Console.WriteLine("Correct ");
                return true;
            }
            else
            {
                Console.WriteLine($"Wrong ");
                return false;
            }
        }

    }

    internal class Essay : Question
    {
        
        public Essay()
        {
        }

        public Essay(string text, string correctAnswer, int questionMark) : base(text, correctAnswer, questionMark)
        {
            
        }

        public override void MakeQuestion()
        {


            Console.WriteLine("Enter the question ");
            this.Text = Console.ReadLine();

            Console.WriteLine("Solution key  ");
            CorrectAnswer = Console.ReadLine().ToLower();

            Console.WriteLine("Give him the grade");
            this.QuestionMark = Convert.ToInt32(Console.ReadLine());

        }
        public override bool PrintQuestion()
        {
            Console.WriteLine($"Question: {Text}");
            Console.Write("Your answer : ");
            string userAnswer = Console.ReadLine().ToLower();

            if (userAnswer.Contains(CorrectAnswer))
            {
                Console.WriteLine("Correct");
                return true;
            }
            else
            {
                Console.WriteLine($"Wrong ");
                return false;
            }

            
        }

        

    }
}
