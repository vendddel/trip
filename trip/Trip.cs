using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trip
{
    public class Trip
    {
        public List<Participant> participants { get; set; }
        public string destination { get; set; }
        public int maxCapacity { get; set; }
        public int pricePerPerson { get; set; }

        public Trip(List<Participant> participants,string destination, int maxCapacity, int pricePerPerson)
        {
            this.participants = participants;
            this.destination = destination;
            this.maxCapacity = maxCapacity;
            this.pricePerPerson = pricePerPerson;
        }

        public Trip(string[] data)
            {
            this.participants = new List<Participant>();
            this.destination = data[0];
            this.maxCapacity = int.Parse(data[1]);
            this.pricePerPerson = int.Parse(data[2]);
        }

        public void AddParticipant(Participant participant)
        {
            if (participants.Count < maxCapacity)
            {
                participants.Add(participant);
            }
            else
            {
                Console.WriteLine("Nincs hely, maxon vagyunk");
            }
        }


        //+RemoveParticipant(name: string): bool




        public int countParticipants()
        {
            return participants.Count;
        }



        int studentCount = 0;
        public int countStudents()
        {
            foreach (Participant participant in participants)
            {
                if (participant.role == "diák")
                {
                    studentCount++;
                }
            }
            return studentCount;
        }


        int teacherCount = 0;
        public int countTeachers()
        {
            foreach (Participant participant in participants)
            {
                if (participant.role == "tanár")
                {
                    teacherCount++;
                }
            }
            return teacherCount;
        }
        
        
        public List<Participant> GetUnpaidParticipants()
        {
            List<Participant> unpaidParticipants = new List<Participant>();
            foreach (Participant participant in participants)
            {
                if (!participant.paid)
                {
                    unpaidParticipants.Add(participant);
                }
            }
            return unpaidParticipants;
        }



        public int getTotalIncome()
        {
            int totalIncome = 0;
            foreach (Participant participant in participants)
            {
                if (participant.paid)
                {
                    totalIncome += participant.price;
                }
            }
            return totalIncome;

        }


        public bool IsFull()
        {
            return participants.Count >= maxCapacity;
        }



    }
}
