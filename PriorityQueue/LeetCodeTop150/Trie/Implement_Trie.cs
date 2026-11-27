using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Trie
{
    internal class Implement_Trie
    {
        public class Trie
        {
            private bool _isEnd;
            private Trie[] _children;
            public Trie()
            {
                _isEnd=false;
                _children=new Trie[26];
            }
            public void Insert(string word)
            {
                Trie node=this;
                foreach(char c in word)
                {
                   int i = c - 'a';
                    if (node._children[i] == null)
                        node._children[i] = new Trie();
                    node=node._children[i];
                }
                node._isEnd = true;
            }
            public bool Search(string word)
            {
                Trie node = Traverse(word);
                return node != null && node._isEnd;
            }
            public bool StartsWith(string prefix)
            {
                return Traverse(prefix) != null;
            }

            private Trie Traverse(string s)
            {
                Trie node=this;
                foreach(char c in  s)
                {
                    int i = c - 'a';
                    if (node._children[i] == null)
                        return null;

                    node = node._children[i];
                }
                return node;
            }
        }
        // ── Main ────────────────────────────────────────────
        public static void Main(string[] args)
        {
            Trie trie = new Trie();

            // Insert words
            trie.Insert("apple");
            trie.Insert("app");
            trie.Insert("apply");
            trie.Insert("bat");
            trie.Insert("ball");

            Console.WriteLine("=== LeetCode Example ===");
            // From LeetCode example
            Trie lc = new Trie();
            lc.Insert("apple");
            Console.WriteLine($"insert(apple)       → inserted");
            Console.WriteLine($"search(apple)       → {lc.Search("apple")}");      // true
            Console.WriteLine($"search(app)         → {lc.Search("app")}");        // false
            Console.WriteLine($"startsWith(app)     → {lc.StartsWith("app")}");    // true
            lc.Insert("app");
            Console.WriteLine($"insert(app)         → inserted");
            Console.WriteLine($"search(app)         → {lc.Search("app")}");        // true

            Console.WriteLine("\n=== Search Tests ===");
            Console.WriteLine($"search(apple)       → {trie.Search("apple")}");    // true
            Console.WriteLine($"search(app)         → {trie.Search("app")}");      // true
            Console.WriteLine($"search(apply)       → {trie.Search("apply")}");    // true
            Console.WriteLine($"search(appl)        → {trie.Search("appl")}");     // false
            Console.WriteLine($"search(bat)         → {trie.Search("bat")}");      // true
            Console.WriteLine($"search(ball)        → {trie.Search("ball")}");     // true
            Console.WriteLine($"search(xyz)         → {trie.Search("xyz")}");      // false
            Console.WriteLine($"search(ba)          → {trie.Search("ba")}");       // false

            Console.WriteLine("\n=== StartsWith Tests ===");
            Console.WriteLine($"startsWith(app)     → {trie.StartsWith("app")}");  // true
            Console.WriteLine($"startsWith(appl)    → {trie.StartsWith("appl")}"); // true
            Console.WriteLine($"startsWith(bal)     → {trie.StartsWith("bal")}");  // true
            Console.WriteLine($"startsWith(ba)      → {trie.StartsWith("ba")}");   // true
            Console.WriteLine($"startsWith(xyz)     → {trie.StartsWith("xyz")}");  // false
            Console.WriteLine($"startsWith(z)       → {trie.StartsWith("z")}");    // false

            Console.WriteLine("\n=== Edge Cases ===");
            Console.WriteLine($"search empty (\"\")   → {trie.Search("")}");        // false
            Console.WriteLine($"startsWith (\"\")     → {trie.StartsWith("")}");    // true

            Console.ReadLine();
        }
    }
}
