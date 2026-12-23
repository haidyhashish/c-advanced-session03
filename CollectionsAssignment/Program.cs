
using System;
using System.Collections.Generic;
using System.Linq;

// ==========================================
// Exercise 1: Student Grade Manager
// ==========================================

Console.WriteLine("========== Exercise 1 ==========");

List<int> grades = new List<int> { 85, 60, 95, 70, 100, 45, 88 };

Console.WriteLine("All Grades:");
foreach (int grade in grades)
{
    Console.WriteLine(grade);
}

Console.WriteLine("Count: " + grades.Count);
Console.WriteLine("First Grade: " + grades.First());
Console.WriteLine("Last Grade: " + grades.Last());

grades.Sort();

Console.WriteLine("\nSorted Grades:");
foreach (int grade in grades)
{
    Console.WriteLine(grade);
}

int firstAbove90 = grades.Find(g => g > 90);
Console.WriteLine("First Grade Above 90: " + firstAbove90);

List<int> below75 = grades.FindAll(g => g < 75);

Console.WriteLine("Grades Below 75:");
foreach (int grade in below75)
{
    Console.WriteLine(grade);
}

grades.RemoveAll(g => g < 75);

Console.WriteLine("Grades After Removing Failing Grades:");
foreach (int grade in grades)
{
    Console.WriteLine(grade);
}

bool has100 = grades.Any(g => g == 100);
Console.WriteLine("Has Grade 100? " + has100);

List<string> gradeMessages = grades.Select(g => "Grade: " + g).ToList();

Console.WriteLine("Grade Messages:");
foreach (string message in gradeMessages)
{
    Console.WriteLine(message);
}


// ==========================================
// Exercise 2: Leaderboard
// ==========================================

Console.WriteLine("\n========== Exercise 2 ==========");

SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();

leaderboard.Add(500, "Ahmed");
leaderboard.Add(200, "Sara");
leaderboard.Add(800, "Ali");
leaderboard.Add(350, "Mona");

Console.WriteLine("Leaderboard:");
foreach (var player in leaderboard)
{
    Console.WriteLine(player.Key + " - " + player.Value);
}

var firstPlayer = leaderboard.First();

Console.WriteLine("First Score: " + firstPlayer.Key);
Console.WriteLine("First Player: " + firstPlayer.Value);

Console.WriteLine("Contains Score 500? " + leaderboard.ContainsKey(500));

if (leaderboard.TryGetValue(999, out string? playerName))
{
    Console.WriteLine("Player: " + playerName);
}
else
{
    Console.WriteLine("Score 999 was not found.");
}

leaderboard.Remove(200);

Console.WriteLine("After Removing Score 200:");
foreach (var player in leaderboard)
{
    Console.WriteLine(player.Key + " - " + player.Value);
}


// ==========================================
// Exercise 3: Phone Book
// ==========================================

Console.WriteLine("\n========== Exercise 3 ==========");

Dictionary<string, string> phoneBook = new Dictionary<string, string>();

phoneBook["Ahmed"] = "01011111111";
phoneBook["Sara"] = "01022222222";

// Adding a new contact using indexer
phoneBook["Mona"] = "01033333333";

// Updating an existing contact
phoneBook["Ahmed"] = "01099999999";

Console.WriteLine("Ahmed's Number: " + phoneBook["Ahmed"]);

// Add throws an exception if the key already exists
try
{
    phoneBook.Add("Sara", "01044444444");
}
catch (ArgumentException)
{
    Console.WriteLine("Sara already exists in the phone book.");
}

// TryAdd does not throw an exception for duplicate keys
bool added = phoneBook.TryAdd("Sara", "01055555555");
Console.WriteLine("Was Sara Added? " + added);

// Search for a missing contact
if (phoneBook.TryGetValue("Omar", out string? phoneNumber))
{
    Console.WriteLine("Omar's Number: " + phoneNumber);
}
else
{
    Console.WriteLine("Omar: Not Found");
}

// Print all names
Console.WriteLine("Contact Names:");
foreach (string name in phoneBook.Keys)
{
    Console.WriteLine(name);
}

// Print all phone numbers
Console.WriteLine("Phone Numbers:");
foreach (string phone in phoneBook.Values)
{
    Console.WriteLine(phone);
}


// ==========================================
// Exercise 4: Unique Email Validator
// ==========================================

Console.WriteLine("\n========== Exercise 4 ==========");

HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

emails.Add("test@gmail.com");
emails.Add("admin@gmail.com");
emails.Add("TEST@gmail.com");
emails.Add("Admin@gmail.com");

Console.WriteLine("Unique Emails Count: " + emails.Count);

Console.WriteLine("Emails:");
foreach (string email in emails)
{
    Console.WriteLine(email);
}

// Set operations
HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

// Union
HashSet<int> union = new HashSet<int>(setA);
union.UnionWith(setB);

Console.WriteLine("Union:");
foreach (int unionNumber in union)
{
    Console.Write(unionNumber + " ");
}
Console.WriteLine();

// Intersection
HashSet<int> intersection = new HashSet<int>(setA);
intersection.IntersectWith(setB);

Console.WriteLine("Intersection:");
foreach (int intersectionNumber in intersection)
{
    Console.Write(intersectionNumber + " ");
}
Console.WriteLine();

// Difference
HashSet<int> difference = new HashSet<int>(setA);
difference.ExceptWith(setB);

Console.WriteLine("Difference:");
foreach (int differenceNumber in difference)
{
    Console.Write(differenceNumber + " ");
}
Console.WriteLine();

// Subset
HashSet<int> smallSet = new HashSet<int> { 1, 2 };

Console.WriteLine("Is Subset? " + smallSet.IsSubsetOf(setA));


// ==========================================
// Exercise 5: Print Queue
// ==========================================

Console.WriteLine("\n========== Exercise 5 ==========");

Queue<string> printQueue = new Queue<string>();

printQueue.Enqueue("Document1.pdf");
printQueue.Enqueue("Document2.pdf");
printQueue.Enqueue("Document3.pdf");
printQueue.Enqueue("Document4.pdf");
printQueue.Enqueue("Document5.pdf");

Console.WriteLine("Print Queue:");

foreach (string document in printQueue)
{
    Console.WriteLine(document);
}

Console.WriteLine("Queue Count: " + printQueue.Count);

Console.WriteLine("Next Document: " + printQueue.Peek());

while (printQueue.TryDequeue(out string? document))
{
    Console.WriteLine("Printing: " + document);
}

Console.WriteLine("Queue Count After Printing: " + printQueue.Count);

bool dequeued = printQueue.TryDequeue(out string? remainingDocument);

Console.WriteLine("TryDequeue on Empty Queue: " + dequeued);


// ==========================================
// Exercise 6: Browser History
// ==========================================

Console.WriteLine("\n========== Exercise 6 ==========");

Stack<string> browserHistory = new Stack<string>();

browserHistory.Push("google.com");
browserHistory.Push("facebook.com");
browserHistory.Push("stackoverflow.com");
browserHistory.Push("youtube.com");
browserHistory.Push("claude.ai");

Console.WriteLine("Current Page: " + browserHistory.Peek());

// Go back three pages
Console.WriteLine("Going Back:");

for (int i = 0; i < 3; i++)
{
    Console.WriteLine("Back From: " + browserHistory.Pop());
}

Console.WriteLine("Current Page After Going Back: " + browserHistory.Peek());

// Empty the remaining history
browserHistory.Pop();
browserHistory.Pop();

// TryPop on an empty stack
bool popped = browserHistory.TryPop(out string? lastPage);

Console.WriteLine("TryPop on Empty Stack: " + popped);
