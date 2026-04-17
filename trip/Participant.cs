using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trip
{
    public class Participant
    {
        public string name { get; set; }
        public int age { get; set; }
        public string role { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public bool paid { get; set; }
        public int price { get; set; }

        public Participant(string name, int age, string role, string email, string phone, bool paid, int price)
        {
            this.name = name;
            this.age = age;
            this.role = role;
            this.email = email;
            this.phone = phone;
            this.paid = paid;
            this.price = price;
        }

        public Participant(string[] data)
        {  
            this.name = data[0];
            this.age = int.Parse(data[1]);
            this.role = data[2];
            this.email = data[3];
            this.phone = data[4];
            this.paid = bool.Parse(data[5]);
            this.price = int.Parse(data[6]);
        }

        public override string ToString()
        {
            return $"Name: {name}, Age: {age}, Role: {role}, Email: {email}, Phone: {phone}, Paid: {paid}, Price: {price}";
        }

    }
}
