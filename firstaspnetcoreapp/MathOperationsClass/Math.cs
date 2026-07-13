using Microsoft.Extensions.Primitives;

namespace firstaspnetcoreapp.MathOperationsClass
{
    public class Math
    {
        private readonly Dictionary<string, Func<int, int, int>> operations = new Dictionary<string, Func<int, int, int>>
        {
            {"add",  (firstNumber, secondNumber) => firstNumber + secondNumber },
            {"subtract",  (firstNumber, secondNumber) => firstNumber - secondNumber },
            {"multiply",  (firstNumber, secondNumber) => firstNumber * secondNumber },
            {"divide",  (firstNumber, secondNumber) => firstNumber / secondNumber },
            {"modula",  (firstNumber, secondNumber) => firstNumber % secondNumber },

        };
        public ResultWithSatusCode Operation(int firstNumber, int secondNumber,  string operation)
        {
            var result = operations[operation](firstNumber, secondNumber);



            return new ResultWithSatusCode(result.ToString(), 200);
        }

        internal ResultWithSatusCode Operation(StringValues firstInput, StringValues secondInput, StringValues operation)
        {
            var IsFirstNumberValid = int.TryParse(firstInput, out int firstNumber);
            var IsSecondNumberValid = int.TryParse(secondInput, out int secondNumber);
            if(operations.ContainsKey(operation!) && IsFirstNumberValid && IsSecondNumberValid)
            {
                return Operation(firstNumber, secondNumber, operation);
            }
            else if(operations.ContainsKey(operation!) && !IsFirstNumberValid)
            {
                return new ResultWithSatusCode("Invalid input for 'firstNumber'", 400);
            }
            else if (operations.ContainsKey(operation!) && !IsSecondNumberValid)
            {
                return new ResultWithSatusCode("Invalid input for 'firstNumber'", 400);
            }
            return new ResultWithSatusCode("Invalid input for 'operation'", 400);

        }
    }

    public class ResultWithSatusCode
    {
        public readonly string Result;
        public readonly int StatusCode;
        
        public ResultWithSatusCode(string result, int statusCode)
        {
            Result = result; 
            StatusCode = statusCode;
            
        }
    }
}
