namespace es_19._15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            int number;
            do
            {
                Console.WriteLine("inserire un numero o 0 per terminare");
                
                while (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.WriteLine("input non valido, riprova");
                }
                if (number != 0)
                {
                    numbers.Add(number);
                }
            }while(number != 0);
            int sommaPari = 0;
            int sommaDispari = 0;
            for (int i = 0;i < numbers.Count; i++)
            {
                if(numbers[i] % 2 == 0)
                {
                    sommaPari += numbers[i];
                }
                else
                {
                    sommaDispari += numbers[i];
                }
            }
            Console.WriteLine($"la somma dei numeri pari è {sommaPari}, la somma dei numeri dispari è {sommaDispari}");
        }
    }
}
