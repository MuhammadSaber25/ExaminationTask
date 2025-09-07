using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IO.Pipes;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EraaSoft
{
    public class Question
    {
        public string Header { get; set; }
        public int MarksMarks { get; set; }
        public enum Level { Easy, Medium, Hard };
        public Level Qlevel { get; set; }
        public int marks { get; set; }
        public int result {  get; set; } = 0;
        public List<string> Choices { get; set; } = new List<string>();
        public List<int> answers { get; set; } = new List<int>();

        public virtual void SetAnswer()
        {
            
        }
        public void Display(List<string> selectedChoices)
        {
            int choiceNum = 1;
            foreach (var choice in Choices)
            {
                Console.WriteLine($"{choiceNum}. {choice}");
                choiceNum++;
            }
            Console.WriteLine();
        }
        public virtual void CheckAnswer()
        {
                   

        }

    }

    public class TrueFalseQuestion : Question
    {
        public override void SetAnswer()
        {
            Choices = new List<string> { "True", "False" };
            Console.Write("Enter answer -> 1)True , 0)False : ");
            int x = int.Parse(Console.ReadLine());
            answers.Add(x);           
        }

        public override void CheckAnswer()
        {
            result = 0;
            Console.Write("Choose the answer : ");
            int OptionNumber = int.Parse(Console.ReadLine());

            if (OptionNumber == answers[0])
            {
                result = marks;
            }
            else
            {
                Console.WriteLine($"The Correct Answer : {Choices[answers[0]]}");
            }
        }
   
    }

    public class MultipleChoiceQuestion : Question
    {
        private string[] inputs;

        private bool AreEqual(List<int> list1, List<int> list2)
        {
            if (list1.Count != list2.Count)
                return false;

            for (int i = 0; i < list1.Count; i++)
            {
                if (!list2.Contains(list1[i]))
                    return false;
            }

            return true;
        } 

        public override void SetAnswer()
        {
            Console.WriteLine("Enter 4 choices");

            for (int i = 0; i < 4; i++)
            {
                    Console.Write($"Choice No {i + 1} :");
                    Choices.Add(Console.ReadLine());             
            }

            Console.Write("Enter the correct answer numbers (1-4, separated by comma) : ");
            inputs = Console.ReadLine().Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var input in inputs)
            {
                if (int.TryParse(input, out int choiceNum) && choiceNum >= 1 && choiceNum <= 4)
                {
                    answers.Add(choiceNum); 
                }
            }
            
        }
        
        public override void CheckAnswer()
        {
            result = 0;
            List<int> SelectedAnswers = new List<int>();

            Console.Write("Enter the correct answer numbers (1-4, separated by comma) : ");
            inputs = Console.ReadLine().Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var input in inputs)
            {
                if (int.TryParse(input, out int choiceNum) && choiceNum >= 1 && choiceNum <= 4)
                {
                    SelectedAnswers.Add(choiceNum);
                }
            }
            if(AreEqual(SelectedAnswers, answers))
            {
                result= marks;
            }
            else
            {
                foreach (int i in answers)
                {
                    Console.WriteLine($"The correct answer : {Choices[i]}");
                }
            }
        }
    }

    public class ChooseOneQuestion : Question

    {
        public override void SetAnswer()
        {
            Console.WriteLine("Enter 4 choices ");

            for (int i = 0; i < 4; i++)
            {
                Console.Write($"Choice No {i + 1} :");
                Choices.Add(Console.ReadLine());
            }

            Console.Write("Enter the correct answer numbers : ");
            answers.Add(int.Parse(Console.ReadLine()));

        }

        public override void CheckAnswer()
        {
            result = 0;
            Console.Write("Choose the answer : ");
            int OptionNumber = int.Parse(Console.ReadLine());

            if (OptionNumber == answers[0])
            {
                result = marks;
            }
            else
            {
                Console.WriteLine($"The Correct Answer : {Choices[answers[0]]}");
            }
        }
    }
    
    public class ExaminationSystem
    {
        private static void ShowMenu()
        {
            Console.WriteLine("--------------------------------------------------------------------------\r\n" +
                              "1. Doctor Mode\r\n" +
                              "2. Student Mode\r\n" +
                              "3. Exit\r\n" +
                              "--------------------------------------------------------------------------\r\n");

        }

        static int GetOption()
        {
            int optionNumber;
            while (true)
            {
                string input = Console.ReadLine();

                if (int.TryParse(input, out optionNumber))
                {
                    return optionNumber; 
                }
                else
                {
                    Console.WriteLine("❌ Invalid input. Please enter a valid number.");
                }
            }
        }

        public static void Start()
        {
            List<Question> questions = new List<Question>();

            int NumberOfQuestions,Type, level;
            int x = 1;

            do
            {
                ShowMenu();
                Console.Write("Enter your choice:");
                int OptionNumber = GetOption();
                int Allmarks = 0;
                int id = 0;

                switch (OptionNumber)
                {
                    case 1:
                        Console.Write("Choose number of questions to add : ");

                        NumberOfQuestions = GetOption();

                        for (int i = 0;i< NumberOfQuestions; i++)
                        {
                            //Select type
                            Console.Write("Select type (1.True/ False 2.Choose One 3. Multiple Choice) : ");
                            Type = GetOption();

                            switch (Type)
                            {                               
                                case 1:
                                    questions.Add(new TrueFalseQuestion());                                   
                                    break;
                                case 2:
                                    questions.Add(new ChooseOneQuestion());                                  
                                    break;
                                case 3:
                                    questions.Add(new MultipleChoiceQuestion());
                                    break;
                                default:
                                    Console.WriteLine("Unknown selection, please try again");
                                    i--;
                                    continue;
                            }

                            
                            do
                            {
                                //Enter level
                                Console.Write("Select level (1.Easy 2.Medium 3.Hard) : ");
                                level = GetOption();
                                if (Enum.IsDefined(typeof(Question.Level), level-1))
                                {
                                    questions[questions.Count - 1].Qlevel = (Question.Level)level-1;
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid choice.");
                                }
                            }
                            while (true);

                            // Enter question header
                            Console.Write("Enter question header : ");
                            questions[questions.Count - 1].Header = Console.ReadLine();

                            //Enter Marks
                            Console.Write("Enter marks : ");
                            questions[questions.Count - 1].marks = GetOption();

                            //Enter Answers
                            questions[questions.Count - 1].SetAnswer();


                        }

                        break;
                    case 2:
                        Console.Write("Choose exam type (1.Final 2.Practical) : ");
                        Type = GetOption();

                        Console.Write("Choose level (1.Easy 2.Medium 3.Hard) : ");
                        level = GetOption();

                        int count = 0; foreach (var q in questions) if (q.Qlevel == (Question.Level)level-1) count++;

                        List<Question> selectedQuestions = new List<Question>();

                        foreach (var q in questions)
                        {
                            if (q.Qlevel == (Question.Level)level - 1)
                            {
                                selectedQuestions.Add(q);
                            }
                        }

                        if (selectedQuestions.Count > 0)
                        {
                            for (int i =0; i < (int)Math.Ceiling((double)selectedQuestions.Count/Type);i++)
                            {
                                Console.WriteLine($"{selectedQuestions[i].Header} (Marks: {selectedQuestions[i].marks})");
                                selectedQuestions[i].Display(selectedQuestions[i].Choices);
                                selectedQuestions[i].CheckAnswer();
                                Allmarks += selectedQuestions[i].marks;
                            }
                            
                        }
                        else
                        {
                            Console.WriteLine("No questions found for this level.");
                        }

                        int studentResult = 0;
                        
                        foreach (var q in questions)
                        {
                            studentResult += q.result;
                        }

                        Console.WriteLine($"Your Result : {studentResult}/{Allmarks}");
                        break;
                    case 3:
                        x = 0;
                        break;
                    default:
                        Console.WriteLine("Unknown selection, please try again");
                        break;
                }


            }
            while (x == 1);

            //foreach (var q in questions)
            //{
            //    Console.WriteLine($"{q.marks} Marks - {q.Header}");

            //    // Show choices line by line
            //    int choiceNum = 1;
            //    foreach (var choice in q.Choices)
            //    {
            //        Console.WriteLine($"   {choiceNum}. {choice}");
            //        choiceNum++;
            //    }

            //    // Show the correct answer(s)
            //    Console.WriteLine($"Answer: {string.Join(", ", q.answers)}");
            //    Console.WriteLine(); // blank line
            //}
        }

    }

}
