// See https://aka.ms/new-console-template for more information

//Input
//Password


//Process
//Confirm Password

//Output
//Login Screen


Console.Write("Enter your password: ");
int password = Convert.ToInt32(Console.ReadLine());
Console.Write("Confirm password : ");
int confirmPassword = Convert.ToInt32(Console.ReadLine());

switch (confirmPassword)
{
   case 1:
       confirmPassword = password;
       Console.WriteLine("Password confirmed");
        break;
   default:
       Console.WriteLine("Password not found");
       break;
}