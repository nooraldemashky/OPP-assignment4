using System.Xml.Linq;

namespace opp_assignment4
{
    public class UserPerson : User
    {


        public DateTime Birthdate { get; set; }
        public Status Userstatus { get; set; }
        public int age;
        public int Age
        {
            get

            {
                int currentyear = DateTime.Now.Year;
                int birthdyear = Birthdate.Year;
                age = currentyear - birthdyear;
                return age;
            }

        }
        public enum Status
        {

            Married, Single

        }



        public UserPerson(string name, string phone, string email, DateTime birthdate, Status status)
        : base(name, phone, email)
        {
            Birthdate = birthdate;
            Userstatus =Status.Single;
        }
        public void AddPermission(Permissions p)
        {

            list.Add(p);

        }

        public void RemovePermission(int permissionId)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == permissionId)
                {
                    list.RemoveAt(i);

                }
            }


        }
     

        public void HoldPermission(int permissionId)
        {

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == permissionId)
                {
                    list[i].IsHold=true;

                }
                else
                {
                    throw new Exception("Permission not found");
                }
            }

        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Birthdate: {Birthdate}");
            Console.WriteLine($"Status: {Userstatus}");
        }
        public List<Permissions> search(string name, bool hold)
        {
            List<Permissions> result = new List<Permissions>();
            name = name.ToLower().Trim();

            if (string.IsNullOrEmpty(name))
            {

                throw new Exception("No results found");
            }
            foreach (var item in list)
            {


                if (item.Name.ToLower().Trim().Contains(name) || (item.IsHold == (hold)))
                {
                    result.Add(item);

                }



            }
            if (result.Count==0)
            {

                throw new Exception("No results found");
            }

            return result;

            
        
    }


}







}

