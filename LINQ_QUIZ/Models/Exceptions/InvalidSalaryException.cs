namespace LINQ_QUIZ.Models.Exceptions
{
    public class InvalidSalaryException : Exception
    {
        public InvalidSalaryException(string message) : base(message)
        {
        }
    }
}
