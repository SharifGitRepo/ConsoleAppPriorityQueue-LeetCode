What is Backtracking works, how it is different from Recursion?

Great question — these two are closely related but distinct concepts. Let me break it down clearly.

Recursion — The Foundation
Recursion is a technique where a function calls itself to solve a smaller version of the same problem.
csharp// Simple Recursion — Factorial
int Factorial(int n)
{
    if (n == 0) return 1;        // Base case
    return n * Factorial(n - 1); // Recursive call
}
Key Characteristics

Breaks problem into smaller subproblems
Has a base case to stop
Goes one direction — doesn't undo decisions
Every call trusts the smaller problem is solved correctly
No concept of undoing a step

BACKTRACKING — RECURSION WITH A DECISION + UNDO
Backtracking is a specific pattern built on top of recursion where you:

Make a choice
Explore that path recursively
If it fails or leads to dead end → undo the choice (backtrack)
Try the next option

csharp// Backtracking — Find all subsets
void FindSubsets(int[] nums, int index, List<int> current, List<List<int>> result)
{
    result.Add(new List<int>(current));  // Record current state

    for (int i = index; i < nums.Length; i++)
    {
        current.Add(nums[i]);                          // CHOOSE
        FindSubsets(nums, i + 1, current, result);     // EXPLORE
        current.RemoveAt(current.Count - 1);           // UNCHOOSE (backtrack)
    }
}

The Core Difference — One Analogy
Think of a maze:

Recursion — keeps walking forward, trusting each turn is correct
Backtracking — walks forward, hits a wall, comes back, tries a different turn


//Pruning: last valid start = n - (k - current.Count) + 1 , what is pruning ?

            int end = n - (k - current.Count) + 1;
            for(int i = start; i <= end;i++)
            {
                current.Add(i); //choose
                Backtrack(i+1, n, k, current, result); //
                current.RemoveAt(current.Count - 1); //undo
            }


What is Pruning?
Pruning means cutting off a branch of recursion early when you already know it cannot lead to a valid solution — without exploring it further.
Just like pruning a tree — you cut dead branches so the tree doesn't waste energy on them.