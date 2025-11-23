

using static opp_assignment4.User;

namespace opp_assignment4
{
    public class Permissions
    {
        private int counter = 1000;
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

       public bool IsHold { get; set; } = false;



        public Permissions()
        {
           
        }

      

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($": {IsHold}");
           
        }


    }
}
