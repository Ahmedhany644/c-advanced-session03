namespace AdvancedOop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region exercise_1
            // Exercise 1: Student Grade Manager
            // Create a program that manages student grades using One Of Collections
            // 1. Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65
            // 2. Print the collection, Count, first and last grade
            // 3. Sort the grades ascending, then print
            // 4. Get the first grade above 90
            // 5. Get all grades below 75 (failing grades)
            // 6. Remove all failing grades (below 75)
            // 7. Check if any grade equals 100
            // 8. Create a List<string> where each grade becomes "Grade: X"

            //SOLUTION

            //// List<int>: a resizable collection that keeps insertion order and supports Sort, Find, RemoveAll...
            //List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            //
            //// 2. Print the collection, Count, first and last
            //Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            //Console.WriteLine($"Count: {grades.Count}");                  // 8
            //Console.WriteLine($"First: {grades[0]}");                      // 85
            //Console.WriteLine($"Last: {grades[^1]}");                      // 65
            //
            //// 3. Sort ascending
            //grades.Sort();
            //Console.WriteLine($"Sorted: {string.Join(", ", grades)}");     // 65, 70, 78, 85, 88, 92, 95, 100
            //
            //// 4. First grade above 90 (Find returns the first match, or 0 if none)
            //int firstAbove90 = grades.Find(g => g > 90);
            //Console.WriteLine($"First grade above 90: {firstAbove90}");    // 92
            //
            //// 5. All grades below 75
            //List<int> failing = grades.FindAll(g => g < 75);
            //Console.WriteLine($"Failing grades: {string.Join(", ", failing)}");   // 65, 70
            //
            //// 6. Remove all failing grades
            //int removedCount = grades.RemoveAll(g => g < 75);
            //Console.WriteLine($"Removed {removedCount} grades");            // 2
            //Console.WriteLine($"After removing: {string.Join(", ", grades)}");   // 78, 85, 88, 92, 95, 100
            //
            //// 7. Any grade equals 100?
            //bool hasHundred = grades.Contains(100);
            //Console.WriteLine($"Has 100: {hasHundred}");                   // True
            //
            //// 8. Convert each grade to "Grade: X"
            //List<string> gradeLabels = grades.ConvertAll(g => $"Grade: {g}");
            //Console.WriteLine(string.Join(", ", gradeLabels));

            #endregion

            #region exercise_2
            // Exercise 2: Leaderboard
            // Create a leaderboard that automatically sorts players by score.
            // 1. Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona"
            // 2. Print all entries (they should be sorted by score automatically)
            // 3. Access the first key and first value
            // 4. Check if score 500 exists
            // 5. Safely get the player with score 999
            // 6. Remove the player with score 200 and print the updated list

            //SOLUTION

            //// SortedList<TKey, TValue>: keeps the entries sorted by key automatically,
            //// and (unlike SortedDictionary) lets us access items by position: Keys[0], Values[0].
            //SortedList<int, string> leaderboard = new SortedList<int, string>();
            //leaderboard.Add(500, "Ahmed");
            //leaderboard.Add(200, "Sara");
            //leaderboard.Add(800, "Ali");
            //leaderboard.Add(350, "Mona");
            //
            //// 2. Print all entries (sorted by score ascending automatically)
            //foreach (KeyValuePair<int, string> entry in leaderboard)
            //{
            //    Console.WriteLine($"{entry.Key} - {entry.Value}");
            //}
            //// 200 - Sara
            //// 350 - Mona
            //// 500 - Ahmed
            //// 800 - Ali
            //
            //// 3. First key and first value
            //Console.WriteLine($"First key: {leaderboard.Keys[0]}");        // 200
            //Console.WriteLine($"First value: {leaderboard.Values[0]}");    // Sara
            //
            //// 4. Does score 500 exist?
            //Console.WriteLine($"Score 500 exists: {leaderboard.ContainsKey(500)}");   // True
            //
            //// 5. Safely get the player with score 999 (TryGetValue doesn't throw if the key is missing)
            //if (leaderboard.TryGetValue(999, out string player))
            //{
            //    Console.WriteLine($"Player with 999: {player}");
            //}
            //else
            //{
            //    Console.WriteLine("No player with score 999");               // this runs
            //}
            //
            //// 6. Remove score 200 and print the updated list
            //leaderboard.Remove(200);
            //Console.WriteLine("After removing 200:");
            //foreach (KeyValuePair<int, string> entry in leaderboard)
            //{
            //    Console.WriteLine($"{entry.Key} - {entry.Value}");
            //}

            #endregion

            #region exercise_3
            // Exercise 3: Phone Book
            // Build a phone book application.
            // 1. Create a Collection with 4 contacts (name → phone number)
            // 2. Add a new contact using [] syntax (add or update)
            // 3. Try adding a duplicate using .Add() — catch the exception and print the error
            // 4. Try adding a duplicate using .TryAdd() — print whether it succeeded
            // 5. Search for a contact that doesn't exist
            // 6. Get a contact with a fallback of "Not Found"
            // 7. Print all Keys on one line, then all Values on another line

            //SOLUTION

            //// Dictionary<string, string>: fast lookup by key (name -> phone number), keys must be unique
            //Dictionary<string, string> phoneBook = new Dictionary<string, string>
            //{
            //    { "Ahmed", "01011111111" },
            //    { "Sara", "01022222222" },
            //    { "Ali", "01033333333" },
            //    { "Mona", "01044444444" }
            //};
            //
            //// 2. [] syntax: adds the key if it's new, updates the value if it already exists
            //phoneBook["Omar"] = "01055555555";   // add
            //phoneBook["Sara"] = "01099999999";   // update (no exception)
            //
            //// 3. .Add() with a duplicate key throws ArgumentException
            //try
            //{
            //    phoneBook.Add("Ahmed", "01000000000");
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}
            //
            //// 4. .TryAdd() returns false instead of throwing
            //bool added = phoneBook.TryAdd("Ahmed", "01000000000");
            //Console.WriteLine($"TryAdd succeeded: {added}");   // False
            //
            //// 5. Search for a contact that doesn't exist
            //if (phoneBook.TryGetValue("Khaled", out string phone))
            //{
            //    Console.WriteLine($"Khaled: {phone}");
            //}
            //else
            //{
            //    Console.WriteLine("Khaled not found");          // this runs
            //}
            //
            //// 6. Fallback value
            //Console.WriteLine(phoneBook.GetValueOrDefault("Khaled", "Not Found"));   // Not Found
            //
            //// 7. Keys on one line, Values on another
            //Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
            //Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");

            #endregion

            #region exercise_4
            // Exercise 4: Unique Email Validator
            // Use Collection to manage unique email addresses.
            // 1. Create a HashSet<string> with a case-insensitive comparer:
            //    new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            // 2. Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
            // 3. Print Count — how many are actually stored? Explain why.
            // 4. Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
            // 5. Print the result of: UnionWith, IntersectWith, ExceptWith
            // 6. Use IsSubsetOf to check if {1,2} is a subset of Set A

            //SOLUTION

            //HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com");   // ignored: duplicate when case is ignored
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.Com");    // ignored: duplicate when case is ignored
            //
            //Console.WriteLine($"Count: {emails.Count}");   // 2
            //
            //// WHY 2: a HashSet stores only unique items, and with StringComparer.OrdinalIgnoreCase
            //// "ahmed@test.com" and "AHMED@test.com" are considered EQUAL, same for the Sara emails.
            //// Add() returns false for the duplicates and they are not stored.
            //
            //// Set operations: UnionWith / IntersectWith / ExceptWith MODIFY the set they are called on,
            //// so we create a fresh copy of Set A for each operation.
            //HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };
            //
            //HashSet<int> union = new HashSet<int> { 1, 2, 3, 4, 5 };
            //union.UnionWith(setB);
            //Console.WriteLine($"Union: {string.Join(", ", union)}");           // 1, 2, 3, 4, 5, 6, 7, 8
            //
            //HashSet<int> intersect = new HashSet<int> { 1, 2, 3, 4, 5 };
            //intersect.IntersectWith(setB);
            //Console.WriteLine($"Intersect: {string.Join(", ", intersect)}");   // 4, 5
            //
            //HashSet<int> except = new HashSet<int> { 1, 2, 3, 4, 5 };
            //except.ExceptWith(setB);
            //Console.WriteLine($"Except: {string.Join(", ", except)}");         // 1, 2, 3
            //
            //// 6. Is {1,2} a subset of Set A?
            //HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            //HashSet<int> small = new HashSet<int> { 1, 2 };
            //Console.WriteLine($"{{1,2}} is subset of A: {small.IsSubsetOf(setA)}");   // True

            #endregion

            #region exercise_5
            // Exercise 5: Print Queue Simulator
            // Simulate a printer queue
            // Create a Queue<string> and enqueue 5 documents: "Report.pdf", "Invoice.pdf", "Letter.docx",
            // "Resume.pdf", "Photo.jpg"
            // 1. Print the queue contents and Count
            // 2. Use Peek to see which document will print next (without removing)
            // 3. Process the queue: Dequeue each document and print "Printing: [name]"
            // 4. Try TryDequeue on the now-empty queue — what happens?

            //SOLUTION

            //// Queue<T>: FIFO (First In, First Out), the first document added is the first one printed
            //Queue<string> printQueue = new Queue<string>();
            //printQueue.Enqueue("Report.pdf");
            //printQueue.Enqueue("Invoice.pdf");
            //printQueue.Enqueue("Letter.docx");
            //printQueue.Enqueue("Resume.pdf");
            //printQueue.Enqueue("Photo.jpg");
            //
            //// 1. Contents and Count
            //Console.WriteLine($"Queue: {string.Join(", ", printQueue)}");
            //Console.WriteLine($"Count: {printQueue.Count}");   // 5
            //
            //// 2. Peek: look at the next item without removing it
            //Console.WriteLine($"Next to print: {printQueue.Peek()}");   // Report.pdf
            //Console.WriteLine($"Count after Peek: {printQueue.Count}");   // still 5
            //
            //// 3. Process the queue
            //while (printQueue.Count > 0)
            //{
            //    string document = printQueue.Dequeue();
            //    Console.WriteLine($"Printing: {document}");
            //}
            //
            //// 4. TryDequeue on an empty queue: no exception, it returns false and the out value is null
            //bool dequeued = printQueue.TryDequeue(out string nextDocument);
            //Console.WriteLine($"TryDequeue succeeded: {dequeued}");   // False
            //Console.WriteLine($"Document: {nextDocument ?? "null"}");   // null
            //// (calling Dequeue() instead would throw InvalidOperationException)

            #endregion

            #region exercise_6
            // Exercise 6: Browser History (Undo)
            // Simulate browser back/forward
            // Create a Stack<string> for browser history
            // 1. Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"
            // 2. Use Peek to see the current page (top of stack)
            // 3. Press "back" 3 times using Pop — print each page you leave
            // 4. Print the current page after going back
            // 5. Try TryPop on an empty stack — what happens?

            //SOLUTION

            //// Stack<T>: LIFO (Last In, First Out), the last page visited is the first one we go back from
            //Stack<string> history = new Stack<string>();
            //history.Push("google.com");
            //history.Push("github.com");
            //history.Push("stackoverflow.com");
            //history.Push("youtube.com");
            //history.Push("claude.ai");
            //
            //// 2. Current page (top of the stack)
            //Console.WriteLine($"Current page: {history.Peek()}");   // claude.ai
            //
            //// 3. Back 3 times
            //for (int i = 0; i < 3; i++)
            //{
            //    string leftPage = history.Pop();
            //    Console.WriteLine($"Leaving: {leftPage}");
            //}
            //// Leaving: claude.ai
            //// Leaving: youtube.com
            //// Leaving: stackoverflow.com
            //
            //// 4. Current page after going back
            //Console.WriteLine($"Current page: {history.Peek()}");   // github.com
            //
            //// 5. Empty the stack first, then TryPop: returns false and the out value is null (no exception)
            //history.Clear();
            //bool popped = history.TryPop(out string lastPage);
            //Console.WriteLine($"TryPop succeeded: {popped}");        // False
            //Console.WriteLine($"Page: {lastPage ?? "null"}");        // null
            //// (calling Pop() instead would throw InvalidOperationException)

            #endregion
        }
    }
}
