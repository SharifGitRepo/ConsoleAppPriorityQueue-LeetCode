              
class TrieNode
{
public TrieNode[] children = new TrieNode[26];
// 26 letters a - z
//each slot equal to one letter
//null = letter not present

public bool IsEnd = false
//marks the end of the complete word

}

What is a Trie?
Trie is a TREE data structure
used to store STRINGS efficiently

Name comes from re"TRIE"val
Pronounced as "TRY" ✅

Each node represents ONE CHARACTER
Root node is always EMPTY

Real World Analogy
Think of a DICTIONARY:

You search word "CAT":
→ Open at letter C
→ Go to CA section
→ Find CAT ✅

Trie works EXACTLY like this:
→ Each level = one character
→ Follow characters one by one
→ Reach end = word found ✅

Visual Structure
Words stored: CAT, CAR, CARD, CARE, DOG

   ROOT
 /     \
C       D
|       |
A       O
/ \     |
T   R   G*
*  / \
  D   E
  *   *

* = end of word ✅

CAT  → ROOT → C → A → T* ✅
CAR  → ROOT → C → A → R* ✅
CARD → ROOT → C → A → R → D* ✅
CARE → ROOT → C → A → R → E* ✅
DOG  → ROOT → D → O → G* ✅
