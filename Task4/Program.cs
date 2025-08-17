namespace Task4
{
    class Program
    {
        class Question
        {
            public string Type { get; set; }
            public string Level { get; set; }
            public string Text { get; set; }
            public string CorrectAnswer { get; set; }
            public string[] Options { get; set; }
            public float Mark { get; set; }
        }
        static Question[] TeacherMode()
        {
            Console.WriteLine("how many question you want?");
            int qCount = int.Parse(Console.ReadLine());

            Question[] questions = new Question[qCount];

            for (int i = 0; i < qCount; i++)
            {
                Console.WriteLine("type of Question you want?");
                Console.WriteLine("1. true or false Question");
                Console.WriteLine("2. Choose One Question");
                Console.WriteLine("3. MultipleChoice Question");
                Console.Write("choose between numbers (1-2-3): ");
                string typeChoice = Console.ReadLine();

                string type = typeChoice switch
                {
                    "1" => "True/false",
                    "2" => "Choose One",
                    "3" => "Multiple Choice",
                    _ => "Unknown"
                };

                Console.Write("Enter the Question level: ");
                string level = Console.ReadLine();

                Console.Write("Enter the Question: ");
                string text = Console.ReadLine();

                Console.Write("Question Mark?: ");
                int mark = int.Parse(Console.ReadLine());

                string[] options;
                string correct;

                if (type == "True/false")
                {
                    options = new string[] { "True", "False" };
                    Console.Write("Correct Answer (True/False): ");
                    correct = Console.ReadLine();
                }
                else
                {
                    Console.Write("Enter number of options: ");
                    int optCount = int.Parse(Console.ReadLine());
                    options = new string[optCount];
                    for (int j = 0; j < optCount; j++)
                    {
                        Console.Write($"Option {j + 1}: ");
                        options[j] = Console.ReadLine();
                    }
                    Console.Write("Correct Answer: ");
                    correct = Console.ReadLine();
                }

                questions[i] = new Question
                {
                    Type = type,
                    Level = level,
                    Text = text,
                    Mark = mark,
                    Options = options,
                    CorrectAnswer = correct
                };
            }

            return questions;
        }

        static void StudentMode(Question[] questions)
        {
            Console.Clear();
            Console.WriteLine("===== start exam =====");
            Console.WriteLine($"\ntime of the exam: {DateTime.UtcNow}");
            Console.WriteLine($"number of question: {questions.Length}");

            float score = 0;

            foreach (var q in questions)
            {
                Console.WriteLine($"\ntype of question: ({q.Type}), QLevel: {q.Level}, QMark: {q.Mark}");
                Console.WriteLine($"Q: {q.Text}");

                if (q.Type == "True/false")
                    Console.Write("choose: [True/False] ");
                else
                    Console.WriteLine("choose: " + string.Join("/", q.Options));

                string answer = Console.ReadLine();

                if (string.Equals(answer.Trim(), q.CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase))
                    score += q.Mark;
            }

            Console.WriteLine("\n===== exam finished =====");
            Console.WriteLine($"Your score: {score} / {questions.Length}");
        }




        static void Main(string[] args)
        {
            Question[] examQuestions = TeacherMode();

            StudentMode(examQuestions);

        }
    }
}
