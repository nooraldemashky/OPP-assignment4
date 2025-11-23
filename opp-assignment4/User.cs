using System.Numerics;
using System.Xml.Linq;

namespace opp_assignment4
{
    public class User
    {
        private static int counter = 1000;
        public int Id { get; set; }

        private string name;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Invalid email");
                }
                else
                {
                    name = value;

                }

            }
        }

        private string email;
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (value.Contains("@") && value.Contains("."))
                {
                    email = value;
                }
                else
                {
                    throw new Exception("Invalid email");

                }

            }
        }
        private string phonenumber;
        public string PhoneNumber
        {
            get
            {
                return phonenumber;
            }
            set
            {
                if (value.Length == 10)
                {
                    email = value;
                }
                else
                {
                    throw new Exception("Invalid number");
                   

                }

            }
        }
        public List<Permissions> list { get; set; }

        public User(string name,string phone,string email)
        {
            Id = counter++;
            list = new List<Permissions>();

             
        }


      

    }
}
