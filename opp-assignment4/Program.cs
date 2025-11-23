using opp_assignment4;
using static opp_assignment4.UserPerson;
try
{
    UserPerson person = new UserPerson
(
"Noor",
                    "07777708949",
                    "noor@test.com",
                    new DateTime(2002, 1, 1),
                   status:UserPerson.Status.Single

);

    UserCompany company = new UserCompany
    (
           "Tech",
                        "0777708969",
                        "company@test.com",
                        "U-12345",
                        DateTime.Now.AddYears(1)
    );


    var p1 = new Permissions { Name = "View" };
    var p2 = new Permissions { Name = "Edit" };
    var p3 = new Permissions { Name = "Delete" };
    var p4 = new Permissions { Name = "Export" };
    var permissionsList = new List<Permissions> { p1, p2, p3, p4 };


    var p5 = new Permissions { Name = "Import" };


    person.AddPermission(p1);
    person.AddPermission(p2);
    person.AddPermission(p3);


    company.AddPermission(p4);
    company.AddPermission(p5);


    Console.WriteLine(" Search PersonUser for 'View'");
    var searchPerson = person.search("View", false);
    foreach (var perm in searchPerson)
        perm.ShowInfo();

    Console.WriteLine(" Search CompanyUser for 'Import'");
    var searchCompany = company.search("Import", false);
    foreach (var perm in searchCompany)
        perm.ShowInfo();


    person.HoldPermission(p1.Id);
    company.HoldPermission(p4.Id);


    Console.WriteLine(" Search PersonUser for Hold Permissions");
    var holdPerson = person.search("", true);
    foreach (var perm in holdPerson)
        perm.ShowInfo();

    Console.WriteLine(" Search CompanyUser for Hold Permissions");
    var holdCompany = company.search("", true);
    foreach (var perm in holdCompany)
        perm.ShowInfo();


    person.RemovePermission(p2.Id);
    company.RemovePermission(p5.Id);

    Console.WriteLine(" Person User Info ");
    person.ShowInfo();

    Console.WriteLine("Company User Info");
    company.ShowInfo();
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}













