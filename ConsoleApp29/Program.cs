#region Q1

List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

// Print all grades
foreach (var g in grades)
    Console.WriteLine(g);

// Count + first + last
Console.WriteLine("Count: " + grades.Count);
Console.WriteLine("First: " + grades.First());
Console.WriteLine("Last: " + grades.Last());

// Sort ascending
grades.Sort();
Console.WriteLine("Sorted:");
grades.ForEach(g => Console.WriteLine(g));

// First grade above 90
var above90 = grades.FirstOrDefault(g => g > 90);
Console.WriteLine("First > 90: " + above90);

// Grades below 75
var failing = grades.Where(g => g < 75).ToList();
Console.WriteLine("Failing:");
failing.ForEach(g => Console.WriteLine(g));

// Remove failing grades
grades.RemoveAll(g => g < 75);

// Check if any = 100
Console.WriteLine("Has 100: " + grades.Contains(100));

// Convert to string list
var gradeStrings = grades.Select(g => "Grade: " + g).ToList();

#endregion
#region Q2

SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();

leaderboard.Add(500, "Ahmed");
leaderboard.Add(200, "Sara");
leaderboard.Add(800, "Ali");
leaderboard.Add(350, "Mona");

// Print (auto sorted)
foreach (var item in leaderboard)
    Console.WriteLine(item.Key + " = " + item.Value);

// First key + value
Console.WriteLine("First Key: " + leaderboard.First().Key);
Console.WriteLine("First Value: " + leaderboard.First().Value);

// Check if 500 exists
Console.WriteLine("Has 500: " + leaderboard.ContainsKey(500));

// Safe get 999
if (leaderboard.TryGetValue(999, out string player))
    Console.WriteLine(player);
else
    Console.WriteLine("Not Found");

// Remove score 200
leaderboard.Remove(200);

#endregion
#region Q3

Dictionary<string, string> phoneBook = new Dictionary<string, string>()
{
    {"Ahmed", "111"},
    {"Sara", "222"},
    {"Ali", "333"},
    {"Mona", "444"}
};

// Add or update
phoneBook["Omar"] = "555";

// Add duplicate using Add()
try
{
    phoneBook.Add("Ahmed", "999");
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}

// TryAdd
bool added = phoneBook.TryAdd("Ahmed", "999");
Console.WriteLine("TryAdd success: " + added);

// Search not exist
Console.WriteLine(phoneBook.ContainsKey("Yara"));

// Get with fallback
string result = phoneBook.GetValueOrDefault("Yara", "Not Found");
Console.WriteLine(result);

// Print keys
Console.WriteLine(string.Join(", ", phoneBook.Keys));

// Print values
Console.WriteLine(string.Join(", ", phoneBook.Values));

#endregion
#region Q4

HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

emails.Add("ahmed@test.com");
emails.Add("AHMED@test.com");
emails.Add("sara@test.com");
emails.Add("Sara@Test.Com");

// Count
Console.WriteLine("Count: " + emails.Count);
// Explanation: duplicates ignored (case-insensitive)

// Sets
HashSet<int> A = new HashSet<int> { 1, 2, 3, 4, 5 };
HashSet<int> B = new HashSet<int> { 4, 5, 6, 7, 8 };

// Union
var union = new HashSet<int>(A);
union.UnionWith(B);

// Intersect
var intersect = new HashSet<int>(A);
intersect.IntersectWith(B);

// Except
var except = new HashSet<int>(A);
except.ExceptWith(B);

// Subset
Console.WriteLine(new HashSet<int> { 1, 2 }.IsSubsetOf(A));

#endregion
#region Q5

Queue<string> queue = new Queue<string>();

queue.Enqueue("Report.pdf");
queue.Enqueue("Invoice.pdf");
queue.Enqueue("Letter.docx");
queue.Enqueue("Resume.pdf");
queue.Enqueue("Photo.jpg");

// Print + count
Console.WriteLine("Count: " + queue.Count);
foreach (var doc in queue)
    Console.WriteLine(doc);

// Peek
Console.WriteLine("Next: " + queue.Peek());

// Process queue
while (queue.Count > 0)
{
    Console.WriteLine("Printing: " + queue.Dequeue());
}

// TryDequeue
if (queue.TryDequeue(out string doc2))
    Console.WriteLine(doc2);
else
    Console.WriteLine("Queue empty");

#endregion
#region Q6

Stack<string> history = new Stack<string>();

history.Push("google.com");
history.Push("github.com");
history.Push("stackoverflow.com");
history.Push("youtube.com");
history.Push("claude.ai");

// Current page
Console.WriteLine("Current: " + history.Peek());

// Back 3 times
for (int i = 0; i < 3; i++)
{
    Console.WriteLine("Leaving: " + history.Pop());
}

// Current after back
Console.WriteLine("Now at: " + history.Peek());

// TryPop
if (history.TryPop(out string page))
    Console.WriteLine(page);
else
    Console.WriteLine("Stack empty");

#endregion