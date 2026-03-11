namespace Array
{
    using System; 
    using System.Collections.Generic; 

    class Program
    {
        
        static int MestForekommandeTal(int[] numbers)
        {
           
            Dictionary<int, int> count = new Dictionary<int, int>();

            // For-loop som går igenom hela arrayen
            for (int i = 0; i < numbers.Length; i++)
            {
                int num = numbers[i]; // Hämtar talet på position i

                // Kollar om talet redan finns i dictionaryn
                if (count.ContainsKey(num))
                {
                    // Om det finns: öka räknaren med 1
                    count[num] = count[num] + 1;
                }
                else
                {
                    // Om det inte finns: lägg till talet med värdet 1
                    count.Add(num, 1);
                }
            }

            // Variabel för högsta frekvensen vi hittat
            int maxCount = 0;

            // Variabel för talet som är mest förekommande
            int result = 0;

            // Boolean för att veta första gången vi sätter värdet
            bool first = true;

            // Foreach-loop som går igenom alla element i dictionaryn
            foreach (KeyValuePair<int, int> pair in count)
            {
                int number = pair.Key; // själva talet
                int frequency = pair.Value; // hur många gånger talet förekommer

                // Om:
                // 1. det är första gången
                // 2. frekvensen är större än maxCount
                // 3. frekvensen är lika men talet är mindre
                if (first || frequency > maxCount || (frequency == maxCount && number < result))
                {
                    // Uppdatera maxCount till den nya högsta frekvensen
                    maxCount = frequency;

                    // Spara talet som nu är det bästa resultatet
                    result = number;

                    // Efter första gången sätts first till false
                    first = false;
                }
            }

            // Returnera talet som förekommer mest
            return result;
        }

        static void Main(string[] args)
        {
            // Test-array enligt uppgiften
            int[] input = { 1, 3, 2, 3, 4, 1, 3, 2, 2, 2, 5 };

            // Anropa metoden och spara resultatet
            int result = MestForekommandeTal(input);

            // Skriva ut resultatet i konsolen
            Console.WriteLine("Det mest förekommande talet är: " + result);
        }
    }
}