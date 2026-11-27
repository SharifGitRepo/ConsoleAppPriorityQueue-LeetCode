using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Trie
{
    internal class Trie_Prefix_Tree
    {
        public class Trie
        {
            private bool _isEnd;
            private Trie[] _children;

            public Trie()
            {
                _isEnd = false;
                _children = new Trie[26];
            }
            public void Insert(string word)
            {
                Trie node=this; //need to understand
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
            private Trie Traverse(string word)
            {
                Trie node = this;
                foreach(char c in word)
                {
                    int i = c - 'a';
                    if (node._children[i] == null)
                        return null;

                    node=node._children[i];
                }
                return node;
            }
        }
        public static void Main(string[] args)
        {
            Trie trie = new Trie();

            // Insert words
            trie.Insert("apple");
            trie.Insert("app");
            trie.Insert("apply");
            trie.Insert("bat");
            trie.Insert("ball");

            Console.WriteLine("=== Search ===");
            Console.WriteLine($"Search(\"apple\")  → {trie.Search("apple")}");   // True
            Console.WriteLine($"Search(\"app\")    → {trie.Search("app")}");     // True
            Console.WriteLine($"Search(\"appl\")   → {trie.Search("appl")}");    // False
            Console.WriteLine($"Search(\"apply\")  → {trie.Search("apply")}");   // True
            Console.WriteLine($"Search(\"bat\")    → {trie.Search("bat")}");     // True
            Console.WriteLine($"Search(\"ba\")     → {trie.Search("ba")}");      // False
            Console.WriteLine($"Search(\"ball\")   → {trie.Search("ball")}");    // True
            Console.WriteLine($"Search(\"xyz\")    → {trie.Search("xyz")}");     // False

            Console.WriteLine("\n=== StartsWith ===");
            Console.WriteLine($"StartsWith(\"app\")  → {trie.StartsWith("app")}");  // True
            Console.WriteLine($"StartsWith(\"appl\") → {trie.StartsWith("appl")}"); // True
            Console.WriteLine($"StartsWith(\"bal\")  → {trie.StartsWith("bal")}");  // True
            Console.WriteLine($"StartsWith(\"bat\")  → {trie.StartsWith("bat")}");  // True
            Console.WriteLine($"StartsWith(\"xyz\")  → {trie.StartsWith("xyz")}");  // False
            Console.WriteLine($"StartsWith(\"z\")    → {trie.StartsWith("z")}");    // False
            Console.ReadLine();
        }
    }
}

