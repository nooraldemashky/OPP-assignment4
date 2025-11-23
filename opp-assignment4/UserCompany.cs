

using static opp_assignment4.User;

namespace opp_assignment4
{
    public class UserCompany : User
    {

        public string UnifiedNumber { get; set; }

        public bool IsExpired {
            get
            {
                return ExpirDate < DateTime.Today;
            }
        } 
        public DateTime ExpirDate { get; set; }

        public UserCompany(
       string name,
       string phone,
       string email,
       string unifiedNumber,
       DateTime expireDate
   )
       : base(name, phone, email)
        {
            UnifiedNumber = unifiedNumber;
            ExpirDate = expireDate;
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
                    list[i].IsHold = true;

                }
                else
                {
                    throw new Exception("Permission not found");
                }
            }

        }

        public void ShowInfo()
        {
            Console.WriteLine("------ Company User Info ------");
            Console.WriteLine($"Id: {Id}, Name: {Name}, Unified#: {UnifiedNumber}");
            Console.WriteLine($"Expire: {ExpirDate}, IsExpired: {IsExpired}");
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
            if (result.Count == 0)
            {

                throw new Exception("No results found");
            }

            return result;



        }





    }
}
