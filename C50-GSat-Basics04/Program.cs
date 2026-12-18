namespace C50_GSat_Basics04
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // ===================== Question 1 =====================
            // Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75.
            // Print the second price (index 1).
            Console.WriteLine("--- Question 1 ---");
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine("Second price: " + prices[1]); // Index starts at 0, so index 1 is the second item.

            // ===================== Question 2 =====================
            // Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies
            // and shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0.
            Console.WriteLine("--- Question 2 ---");
            int[,] shelfCopies =
            {
                { 3, 5 }, // Shelf 0
                { 1, 4 }  // Shelf 1
            };
            Console.WriteLine("Copies on shelf 1, slot 0: " + shelfCopies[1, 0]); // [row, column]

            // ===================== Question 3 =====================
            // Write a method called PrintWelcomeMessage that takes no parameters and prints
            // "Welcome to the Library!". Call it from Main.
            Console.WriteLine("--- Question 3 ---");
            PrintWelcomeMessage();

            // ===================== Question 4 =====================
            // Write a method PrintBookTitle(string title) that prints "Book title: " + title.
            // Call it with "Clean Code".
            Console.WriteLine("--- Question 4 ---");
            PrintBookTitle("Clean Code");

            // ===================== Question 5 =====================
            // Write a method AddBonusPages(int pages) that adds 50 to pages.
            // Call it with a variable int pages = 400; and print pages afterward.
            // What do you expect to see, and why?
            Console.WriteLine("--- Question 5 ---");
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine("Pages after AddBonusPages: " + pages);
            // Expected output: 400
            // Why: int is a value type. The method receives a COPY of the value,
            // so changing the copy does not change the original variable.

            // ===================== Question 6 =====================
            // Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].
            // Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.
            // What do you expect to see, and why?
            Console.WriteLine("--- Question 6 ---");
            double[] discountPrices = { 25.5, 40.0 }; // Named discountPrices because "prices" is already used in Question 1.
            ApplyDiscount(discountPrices);
            Console.WriteLine("First price after ApplyDiscount: " + discountPrices[0]);
            // Expected output: 20.5
            // Why: an array is a reference type. The method receives a copy of the REFERENCE,
            // but both references point to the same array in memory, so the change is visible here.

            // ===================== Question 7 =====================
            // Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            // Call it and print pages afterward. How is the result different from question 5?
            Console.WriteLine("--- Question 7 ---");
            AddBonusPagesByRef(ref pages); // pages is still 400 from Question 5.
            Console.WriteLine("Pages after AddBonusPagesByRef: " + pages);
            // Expected output: 450
            // Difference: with ref the method works on the original variable itself, not on a copy.
            // In Question 5 the result stayed 400.

            // ===================== Question 8 =====================
            // Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with
            // a new array { 10.0, 12.5, 15.0 }.
            // Call it with your prices array and print prices.Length afterward.
            Console.WriteLine("--- Question 8 ---");
            ReplaceArray(ref prices);
            Console.WriteLine("prices.Length after ReplaceArray: " + prices.Length);
            Console.WriteLine("prices[0] after ReplaceArray: " + prices[0]);
            // Expected output: Length = 3 and prices[0] = 10
            // Why: ref lets the method change WHICH array the variable points to.
            // Both arrays have 3 items, so Length looks the same; prices[0] proves the array was replaced.

            // ===================== Question 9 =====================
            // Write a method bool TryGetPrice(string title, out double price) that returns true and
            // sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.
            // Call it and print the price if found.
            Console.WriteLine("--- Question 9 ---");
            if (TryGetPrice("Clean Code", out double price))
            {
                Console.WriteLine("Price found: " + price);
            }
            else
            {
                Console.WriteLine("Price not found.");
            }

            // ===================== Question 10 =====================
            // Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.
            // Call it once with only a title, and once passing both a title and pages.
            Console.WriteLine("--- Question 10 ---");
            PrintBookInfo("Clean Code");      // Uses the default value: pages = 300.
            PrintBookInfo("Clean Code", 464); // Overrides the default value.

            // ===================== Question 11 =====================
            // Using the PrintBookInfo method from the question above, call it by naming the
            // parameters, passing pages before title.
            Console.WriteLine("--- Question 11 ---");
            PrintBookInfo(pages: 352, title: "The Pragmatic Programmer"); // Names make the order irrelevant.

            // ===================== Question 12 =====================
            // Write a method PrintAllTitles(params string[] titles) that prints each title
            // on its own line. Call it with three book titles.
            Console.WriteLine("--- Question 12 ---");
            PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
        }

        // ===================== Methods =====================

        // Question 3: no parameters, no return value.
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        // Question 4: one string parameter.
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        // Question 5: pass by value (a copy).
        static void AddBonusPages(int pages)
        {
            pages += 50; // Changes only the local copy.
        }

        // Question 6: array passed by value, but the value is a reference to the same array.
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5; // Changes the shared array.
        }

        // Question 7: pass by reference using ref.
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50; // Changes the caller's variable.
        }

        // Question 8: ref lets us point the caller's variable to a brand-new array.
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        // Question 9: out parameter must be assigned on every path before returning.
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }

        // Question 10: pages is optional because it has a default value.
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book: " + title + " | Pages: " + pages);
        }

        // Question 12: params accepts any number of string arguments.
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
    }
}
