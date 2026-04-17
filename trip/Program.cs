namespace trip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            List<Participant> participants = FileManager.ReadFile("trip_data.txt");
            Trip trip = new Trip(participants, "adasdasdas", 100, 13000);
            //2
            foreach (Participant participant in participants)
            {
                Console.WriteLine(participant.ToString());
            }
            Console.WriteLine("--------------------------------------------------------------------------");

            //3

            Console.WriteLine($"osszletszam: {trip.countParticipants()}");

            Console.WriteLine($"diakok szama: {trip.countStudents()}");

            Console.WriteLine($"tanarok szama: {trip.countTeachers()}");

            Console.WriteLine($"teljes bevetel: {trip.getTotalIncome()}");
            //nem fizetők listája
            Console.WriteLine(String.Join(';', trip.GetUnpaidParticipants()));



            Console.WriteLine("--------------------------------------------------------------------------");

            //4
            Participant oldestParticipant = participants[0];
            foreach (Participant participant in participants)
            {
                if (participant.age > oldestParticipant.age)
                {
                    oldestParticipant = participant;
                }
            }
            Console.WriteLine($"legidosebb resztvevo: {oldestParticipant.name}, {oldestParticipant.age} eves");
            Console.WriteLine("--------------------------------------------------------------------------");

            //5
            int sumAge = 0;
            foreach (Participant participant in participants)
            {
                sumAge += participant.age;
            }
            double averageAge = (double)sumAge / participants.Count;
            Console.WriteLine($"atlag eletkor: {averageAge}");
            Console.WriteLine("--------------------------------------------------------------------------");

            //6


            if (trip.countTeachers() >= 1)
            {
                Console.WriteLine("Van legalább egy tanár a résztvevők között.");
            }
            else
            {
                Console.WriteLine("Nincs tanár a résztvevők között.");
            }

            if (trip.IsFull())
            {
                Console.WriteLine("A busz tele van.");
            }
            else
            {
                Console.WriteLine("A busz nincs tele.");

            }
            Console.WriteLine("--------------------------------------------------------------------------");

            //7
            List<Participant> teachers = new List<Participant>();
            List<Participant> students = new List<Participant>();
            foreach (Participant participant in participants)
            {
                if (participant.role == "teacher")
                {
                    teachers.Add(participant);
                }
                else if (participant.role == "student")
                {
                    students.Add(participant);
                }


            }
            //8
            Console.WriteLine("Kérem adjon meg egy email címet:");
            string email = Console.ReadLine();
            foreach (Participant participant in participants)
            {
                if (participant.email == email)
                {
                    Console.WriteLine($"a megadott emailhez tartozo nev: {participant.name}");
                }

            }
        }
    }
}
            