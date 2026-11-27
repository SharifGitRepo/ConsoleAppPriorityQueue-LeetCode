
<!--Core Concepts of Graph BFS
<root>

Concept 1 — Queue (FIFO)
Queue ensures we visit
NEAREST nodes first

Add to BACK
Remove from FRONT

FRONT           BACK
[1, 2, 3, 4, 5]
↑                ↑
remove here      add here

Visit 1 first (added first)
Visit 5 last  (added last) ✅

Concept 2 — Visited Set
Prevents visiting same node twice
Prevents infinite loops

visited = {1, 2, 3, 4}

When we see node 2 again:
Is 2 in visited? YES → SKIP ✅
No infinite loop ✅

Concept 3 — Adjacency List
Stores connections of each node

Graph:
1 - 2
|   |
3 - 4

Adjacency List:
1 → [2, 3]    ← 1 connects to 2 and 3
2 → [1, 4]    ← 2 connects to 1 and 4
3 → [1, 4]    ← 3 connects to 1 and 4
4 → [2, 3]    ← 4 connects to 2 and 3



BFS Concept Visualized
Graph:
1 -  2 -  5
|    |
3 -  4

Start at 1:

Round 1 (Distance 0):
Visit 1 ✅
[1]

Round 2 (Distance 1):
Visit neighbors of 1
[2, 3]

Round 3 (Distance 2):
Visit neighbors of 2,3
[4, 5]   (1 already visited → skip)

Final order → 1, 2, 3, 4, 5


Step 1 → Pick a START node
Put in Queue
Mark as Visited

Step 2 → Take node from FRONT of Queue
Process it

Step 3 → Look at ALL neighbors
Is neighbor visited? → SKIP
Not visited?
→ Mark visited
→ Add to BACK of Queue

Step 4 → Repeat Step 2-3
Until Queue is EMPTY

Step 5 → Done! ✅
All reachable nodes visited

</root> -->