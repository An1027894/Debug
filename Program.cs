// Debug This! 
// Your job: find and fix the bugs and add defensive programming

// Even though we are writing top-level code, we still need two "using" statements; enter them below

Console.WriteLine("Welcome to the Debugging Challenge!");//add a period after console
Console.Write("Enter your name? ");
string name = Console.ReadLine();

Console.WriteLine($"Hello {name} ! Let's do some math."); // add a $ before the "" and delete the extra "" and delete the two + also added {} before and after name
Console.Write("Enter a number: ");
int number = Convert.ToInt32(Console.ReadLine()); // chang Parse to Convert.ToInt32

int result = number / 100; //switch number and 100
Console.WriteLine($"Your number divided by 100 is : {result}"); // add a $ before the "" and delete the extra "" and delete the two + also added {} before and after result


int remainder = number % 100; //switch number and 100 also switch / to %
Console.WriteLine($"The remainder of number divided by 100 is:  {remainder}"); // add a $ before the "" and delete the extra "" and delete the two + also added {} before and after name


if (number == 10) // added another equal sign
{
    Console.WriteLine("You entered ten!");
}
else // fix else
{
    Console.WriteLine("You didn’t enter ten.");
}

int counter = 0;
while (counter < number)
{
    Console.WriteLine($"Counting up: {counter}");// add a $ before the "" and delete the extra "" and delete the two + also added {} before and after counter
    counter++; // change -- to ++
}
Console.WriteLine("Done counting!");

string again;
do // change the while to do
{
    Console.WriteLine("Do you want to see your number squared? (yes/no)");
    again = Console.ReadLine();

    if (again.ToLower() == "yes")
{
        Console.WriteLine($"Your number squared is: {number * number}"); 
        break;
    // add a $ before the "" and delete the extra "" and delete the + also added {} before and after numbers
    // also added a if statement to check if the user said yes
    // if yes it will square the number again
}

}
while /* change do to while and also change == to != */(again == "yes");


for (int i = 5; i >= 0; i--) // change the ++ to --
{
    Console.WriteLine("Countdown: " + i);
}

int[] scores = new int[5];
scores[4] = 100; // change the 5 inside the [] to 4 because arrays actaully start at 0 so 1-4 is actually 5
Console.WriteLine($"First score: {scores[0]}"); // add a $ before the "" and delete the extra "" and delete + also added {} before and after 
Console.WriteLine($"Last score: {scores[4]}");  // add a $ before the "" and delete + also added {} and pur scores[4] inside of the {}

List<string> fruits = new List<string>() { "Apple", "Banana", "Cherry" };
fruits.Remove("Cherry"); //change it to som,ething that is actually in the list
fruits.Add("orange"); // change it to something that is not already in the list

foreach (string fruit in fruits)
{
    Console.WriteLine(fruit.ToUpper());
}

Console.Write("Pick a number between 1 and 3: ");
int choice = int.Parse(Console.ReadLine());

switch (choice) // fxi the sppelling of switch 
{
    case 1:
        Console.WriteLine("You picked one!");
        break; // added break
    case 2:
        Console.WriteLine("You picked two!");
        break; // added break
    case 3:
        Console.WriteLine("You picked three!");
        break; // added break
    default:
        Console.WriteLine("That’s not between 1 and 3!");
        break; // added break
}

Console.WriteLine("Thanks for debugging, " + name + "!");
Console.WriteLine("Press Enter to exit.");
Console.ReadLine();
