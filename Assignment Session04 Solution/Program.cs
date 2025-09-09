using System.Collections;

namespace Assignment_Session04_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1- Given an array of integers, count the frequency of each element using a hash table

            //int[] arr = { 1, 2, 3, 2, 4, 1, 5, 3, 2 };

            //Hashtable freqTable = new Hashtable();

            //foreach (int num in arr)
            //{
            //    if (freqTable.ContainsKey(num))
            //        freqTable[num] = (int)freqTable[num] + 1;
            //    else
            //        freqTable[num] = 1;
            //}

            //Console.WriteLine("Element frequencies:");
            //foreach (DictionaryEntry entry in freqTable)
            //{
            //    Console.WriteLine($"{entry.Key} → {entry.Value}");
            //}

            #endregion

            #region Q2- You have a hashtable where its values are integers, find the key associated with the highest value.

            //Hashtable table = new Hashtable();
            //table["A"] = 30;
            //table["B"] = 25;
            //table["C"] = 7;
            //table["D"] = 25;

            //string maxKey = null;
            //int maxValue = int.MinValue;

            //foreach (DictionaryEntry entry in table)
            //{
            //    int value = (int)entry.Value;
            //    if (value > maxValue)
            //    {
            //        maxValue = value;
            //        maxKey = entry.Key.ToString();
            //    }
            //}

            //Console.WriteLine($"Key with highest value: {maxKey}, Value = {maxValue}");

            #endregion

            #region Q3- You have a hashtable , the  user will enter targetValue find all keys that associated with a specific targetValue Note: if the targetValue not found print(“Key not found”)

            //Hashtable table = new Hashtable();
            //table["key1"] = "apple";
            //table["key2"] = "banana";
            //table["key3"] = "apple";
            //table["key4"] = "orange";

            //Console.WriteLine("Available values:");
            //foreach (DictionaryEntry entry in table)
            //{
            //    Console.WriteLine($"{entry.Key} → {entry.Value}");
            //}

            //Console.Write("\nEnter target value: ");
            //string targetValue = Console.ReadLine();

            //bool found = false;

            //foreach (DictionaryEntry entry in table)
            //{
            //    if (entry.Value.ToString() == targetValue)
            //    {
            //        Console.WriteLine(entry.Key);
            //        found = true;
            //    }
            //}

            //if (!found)
            //{
            //    Console.WriteLine("Key not found");
            //}

            #endregion

            #region Q4- Given an array of strings, group anagrams together.

            //string[] words = { "from", "salt", "earn", "last", "near", "form" };

            //Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();

            //foreach (string word in words)
            //{

            //    string key = String.Concat(word.OrderBy(c => c));

            //    if (!groups.ContainsKey(key))
            //        groups[key] = new List<string>();

            //    groups[key].Add(word);
            //}

            //Console.WriteLine("Grouped Anagrams:");
            //foreach (var group in groups.Values)
            //{
            //    Console.WriteLine($"[{string.Join(", ", group)}]");
            //}


            #endregion

            #region Q5- Given an array of integers, check if the array contains any duplicates.

            //int[] arr = { 1, 2, 3, 4, 5, 1 };
            //HashSet<int> seen = new HashSet<int>();
            //bool hasDuplicates = false;
            //foreach (int num in arr)
            //{
            //    if (seen.Contains(num))
            //    {
            //        hasDuplicates = true;
            //        break;
            //    }
            //    seen.Add(num);
            //}
            //if (hasDuplicates)
            //    Console.WriteLine("Array contains duplicates.");
            //else
            //    Console.WriteLine("Array does not contain duplicates.");



            #endregion

            #region Q6- Implement a SortedDictionary that stores student IDs (int) and their names (string). Perform operations like adding, removing, and retrieving student names.

            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();

            //// Adding students
            //students.Add(101, "Abdo");
            //students.Add(102, "Gaber");
            //students.Add(103, "Mohamed");
            //students.Add(104, "Omar");
            //students.Add(105, "Salma");

            //Console.WriteLine("Students list after adding:");
            //foreach (var s in students)
            //{
            //    Console.WriteLine($"ID: {s.Key}, Name: {s.Value}");
            //}

            //// Retrieve a student
            //Console.WriteLine("\nEnter student ID to retrieve name:");
            //int idToRetrieve = int.Parse(Console.ReadLine());

            //if (students.TryGetValue(idToRetrieve, out string name))
            //    Console.WriteLine($"Student with ID {idToRetrieve} is {name}");
            //else
            //    Console.WriteLine("Student not found.");

            //// Remove a student
            //Console.WriteLine("\nEnter student ID to remove:");
            //int idToRemove = int.Parse(Console.ReadLine());

            //if (students.Remove(idToRemove))
            //    Console.WriteLine($"Student with ID {idToRemove} removed successfully.");
            //else
            //    Console.WriteLine("Student not found.");

            //// Final list
            //Console.WriteLine("\nFinal Students list:");
            //foreach (var s in students)
            //{
            //    Console.WriteLine($"ID: {s.Key}, Name: {s.Value}");
            //}




            #endregion

            #region Q7- Create an employee directory where employee IDs (int) are keys and employee names (string) are values. Use a SortedList to manage and retrieve employees in order of their IDs.

            //SortedList<int, string> employees = new SortedList<int, string>();

            //// Adding employees
            //employees.Add(101, "Abdo");
            //employees.Add(102, "Omar");
            //employees.Add(103, "Salma");
            //employees.Add(104, "Mona");

            //Console.WriteLine("Employees directory:");
            //foreach (var emp in employees)
            //{
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            //}

            //// Retrieve an employee by ID
            //Console.WriteLine("\nEnter employee ID to retrieve name:");
            //int idToRetrieve = int.Parse(Console.ReadLine());

            //if (employees.TryGetValue(idToRetrieve, out string name))
            //    Console.WriteLine($"Employee with ID {idToRetrieve} is {name}");
            //else
            //    Console.WriteLine("Employee not found.");

            //// Remove an employee
            //Console.WriteLine("\nEnter employee ID to remove:");
            //int idToRemove = int.Parse(Console.ReadLine());

            //if (employees.Remove(idToRemove))
            //    Console.WriteLine($"Employee with ID {idToRemove} removed successfully.");
            //else
            //    Console.WriteLine("Employee not found.");

            //// Final directory
            //Console.WriteLine("\nFinal Employees directory:");
            //foreach (var emp in employees)
            //{
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            //}

            #endregion

            #region Q8- Given an array of integers from 1 to N with some numbers missing, find the missing numbers.

            //int N = 10;
            //int[] arr = { 1, 2, 4, 6, 7, 10 };

            //HashSet<int> numbers = new HashSet<int>(arr);

            //Console.WriteLine($"Array elements: {string.Join(", ", arr)}");
            //Console.WriteLine("Missing numbers:");

            //for (int i = 1; i <= N; i++)
            //{
            //    if (!numbers.Contains(i))
            //        Console.WriteLine(i);
            //}



            #endregion

            #region Q9- You  have a list of integers with possible duplicates, create a HashSet that contains only unique values.

            //List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5, 6, 1 };

            //Console.WriteLine("Original list: " + string.Join(", ", numbers));

            //HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

            //Console.WriteLine("Unique values: " + string.Join(", ", uniqueNumbers));


            #endregion

            #region Q10- You have a hashtable with unique values, create a new hashtable where the keys and values are swapped.

            //Hashtable original = new Hashtable()
            //{
            //    ["A"] = 1,
            //    ["B"] = 2,
            //    ["C"] = 3
            //};

            //Console.WriteLine("Original Hashtable:");
            //foreach (DictionaryEntry entry in original)
            //    Console.WriteLine($"{entry.Key} → {entry.Value}");

            //// Create new hashtable 
            //Hashtable swapped = new Hashtable();

            //foreach (DictionaryEntry entry in original)
            //{
            //    swapped[entry.Value] = entry.Key;  // swap key and value
            //}

            //Console.WriteLine("\nSwapped Hashtable:");
            //foreach (DictionaryEntry entry in swapped)
            //    Console.WriteLine($"{entry.Key} → {entry.Value}");




            #endregion

            #region Q11- Find the union of two sets, returning the unique elements from both sets.

            //HashSet<int> set1 = new HashSet<int>() { 1, 2, 3, 4 };
            //HashSet<int> set2 = new HashSet<int>() { 3, 4, 5, 6 };

            //Console.WriteLine("Set 1: " + string.Join(", ", set1));
            //Console.WriteLine("Set 2: " + string.Join(", ", set2));

            //// create union set
            //HashSet<int> union = new HashSet<int>(set1);
            //union.UnionWith(set2);  // union operation

            //Console.WriteLine("\nUnion of Set1 and Set2:");
            //Console.WriteLine(string.Join(", ", union));


            #endregion

            #region Q12- You have a dictionary with string keys, the user will enter targetChar , count how many keys start with this targetChar.

            //Dictionary<string, int> dict = new Dictionary<string, int>()
            //{
            //     { "apple", 1 },
            //     { "animal", 2 },
            //     { "airport", 3 },
            //     { "banana", 4 },
            //     { "ball", 5 },
            //     { "cat", 6 },
            //     { "car", 7 },
            //     { "dog", 8 },
            //     { "doll", 9 },
            //     { "elephant", 10 }
            // };

            //Console.Write("Enter target character: ");
            //char targetChar = Console.ReadLine()[0]; // Take first character of input

            //int count = 0;
            //foreach (var key in dict.Keys)
            //{
            //    if (key.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase))
            //    {
            //        count++;
            //    }
            //}

            //Console.WriteLine($"\nNumber of keys starting with '{targetChar}': {count}");



            #endregion

            #region Q13- You have a sorted set , the user will enter an integer target, find all elements that are greater than target and add them in the list.

            //SortedSet<int> numbers = new SortedSet<int>() { 2, 5, 8, 10, 12, 15, 20 };

            //Console.WriteLine("Available elements in the SortedSet:");
            //foreach (var num in numbers)
            //{
            //    Console.Write(num + " ");
            //}

            //Console.Write("\n\nEnter target number: ");
            //int target = int.Parse(Console.ReadLine());

            //List<int> greaterThanTarget = new List<int>();

            //foreach (var num in numbers)
            //{
            //    if (num > target)
            //    {
            //        greaterThanTarget.Add(num);
            //    }
            //}

            //Console.WriteLine($"\nElements greater than {target}:");
            //if (greaterThanTarget.Count > 0)
            //    Console.WriteLine(string.Join(", ", greaterThanTarget));
            //else
            //    Console.WriteLine("No elements greater than target.");



            #endregion

            #region Q14- You have a sorted list with integer values, find all the keys associated with even values.

            SortedList<int, int> sortedList = new SortedList<int, int>()
            {
                {1, 11},
                {2, 20},
                {3, 33},
                {4, 42},
                {5, 55},
                {6, 60}
            };

            Console.WriteLine("Available key-value pairs:");
            foreach (var kvp in sortedList)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }

            Console.WriteLine("\nKeys with even values:");
            foreach (var kvp in sortedList)
            {
                if (kvp.Value % 2 == 0)
                {
                    Console.WriteLine(kvp.Key);
                }
            }


            #endregion


        }
    }
}
