static void Print<T>(IEnumerable<T> list) => Console.WriteLine(string.Join(", ", list));

#region Exercise 1: Student Grade Manager
// Create a program that manages student grades using One Of Collections
// Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65
var grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

// Print the collection, Count, first and last grade
Print(grades);
Console.WriteLine(grades.Count);
Console.WriteLine(grades.First());
Console.WriteLine(grades.Last());

// Sort the grades ascending, then print
grades.Sort();
Print(grades);

// Get the first grade above 90
Console.WriteLine(grades.Find(grade => grade > 90));

// Get all grades below 75 (failing grades)
var failingGrades = grades.FindAll(grade => grade < 75);
Print(failingGrades);

// Remove all failing grades (below 75)
grades.RemoveAll(grade => grade < 75);

// Check if any grade equals 100
Console.WriteLine(grades.Contains(100));

// Create a List<string> where each grade becomes "Grade: X"
var gradesString = grades.ConvertAll(grade => $"Grade: {grade}");
Print(gradesString);
#endregion

#region Exercise 2: Leaderboard
// Create a leaderboard that automatically sorts players by score.
// Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona"
var leaderboard = new SortedList<int, string>
{
    [500] = "Ahmed",
    [200] = "Sara",
    [800] = "Ali",
    [350] = "Mona",
};

// Print all entries (they should be sorted by score automatically)
Print(leaderboard);

// Access the first key and first value
Console.WriteLine(leaderboard.First());

// Check if score 500 exists
Console.WriteLine(leaderboard.ContainsKey(500));

// Safely get the player with score 999
if (leaderboard.TryGetValue(999, out string? player))
{
    Console.WriteLine(player);
}

// Remove the player with score 200 and print the updated list
leaderboard.Remove(200);
Print(leaderboard);
#endregion

#region Exercise 3: Phone Book
// Build a phone book application.
// Create a Collection  with 4 contacts (name → phone number)
var contacts = new Dictionary<string, string>
{
    ["Ahmed"] = "0123456789",
    ["Sara"] = "0113456789",
    ["Ali"] = "0122256789",
    ["Mona"] = "0123356789",
};

// Add a new contact using [] syntax (add or update)
contacts["Omar"] = "0103456789";

// Try adding a duplicate using .Add() — catch the exception and print the error
try
{
    contacts.Add("Ahmed", "0111123456");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

// Try adding a duplicate using .TryAdd() — print whether it succeeded
Console.WriteLine(contacts.TryAdd("Ahmed", "0111123456"));

// Search for a contact that doesn’t exist
contacts.TryGetValue("Sami", out string? number);

// Get a contact with a fallback of "Not Found"
string tryNumber = contacts.GetValueOrDefault("Sami", "Not Found");
Console.WriteLine(tryNumber);

// Print all Keys on one line, then all Values on another line
Print(contacts.Keys);
Print(contacts.Values);
#endregion

#region Exercise 4: Unique Email Validator
// Use Collection to manage unique email addresses.
// Create a HashSet<string> with a case-insensitive comparer: new HashSet<string>(StringComparer.OrdinalIgnoreCase)
var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

// Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
emails.UnionWith(
    new HashSet<string> { "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com" }
);

// Print Count — how many are actually stored? Explain why.
// Because HashSet store only one of the duplicates
// and with case-insensitive comparer, it compares the emails ignoring the case.
Console.WriteLine(emails.Count); // only 2

// Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
var A = new HashSet<int> { 1, 2, 3, 4, 5 };
var B = new HashSet<int> { 4, 5, 6, 7, 8 };

// Print the result of: UnionWith, IntersectWith, ExceptWith
var union = new HashSet<int>(A);
union.UnionWith(B);
Print(union);

var intersect = new HashSet<int>(A);
intersect.IntersectWith(B);
Print(intersect);

var except = new HashSet<int>(A);
except.ExceptWith(B);
Print(except);

// Use IsSubsetOf to check if {1,2} is a subset of Set A
Console.WriteLine(new HashSet<int> { 1, 2 }.IsSubsetOf(A));
#endregion

#region Exercise 5: Print Queue Simulator
// Simulate a printer queue
// Create a Queue<string> and enqueue 5 documents: "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg"
var printQueue = new Queue<string>();
printQueue.Enqueue("Report.pdf");
printQueue.Enqueue("Invoice.pdf");
printQueue.Enqueue("Letter.docx");
printQueue.Enqueue("Resume.pdf");
printQueue.Enqueue("Photo.jpg");

// Print the queue contents and Count
Print(printQueue);
Console.WriteLine(printQueue.Count);

// Use Peek to see which document will print next (without removing)
Console.WriteLine(printQueue.Peek());

// Process the queue: Dequeue each document and print "Printing: [name]"
while (printQueue.TryDequeue(out string? name))
    Console.WriteLine($"Printing: {name}");

// Try TryDequeue on the now-empty queue — what happens?
if (printQueue.TryDequeue(out string? emptyName))
    Console.WriteLine($"Printing: {emptyName}");
#endregion

#region Exercise 6: Browser History (Undo)
// Simulate browser back/forward
// Create a Stack<string> for browser history
var browserHistory = new Stack<string>();

// Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"
browserHistory.Push("google.com");
browserHistory.Push("github.com");
browserHistory.Push("stackoverflow.com");
browserHistory.Push("youtube.com");
browserHistory.Push("claude.ai");

// Use Peek to see the current page (top of stack)
Console.WriteLine(browserHistory.Peek());

// Press "back" 3 times using Pop — print each page you leave
for (int i = 0; i < 3; i++)
{
    Console.WriteLine(browserHistory.Pop());
}

// Print the current page after going back
Console.WriteLine(browserHistory.Peek());

// Try TryPop on an empty stack — what happens?
var emptyStack = new Stack<string>();
if (emptyStack.TryPop(out string? emptyPage))
    Console.WriteLine($"Current page: {emptyPage}");
#endregion
