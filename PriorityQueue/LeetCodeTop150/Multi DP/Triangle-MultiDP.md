from 2 3 in 2nd row can it choose -3 or it was not allowed only adjacent 
value from 3rd row for 2 from second row either - or -1 need to choose?

Exactly right — you've got the rule correctly. Let's nail down the indices precisely:

row 0:        -1)          index 0
row 1:      2     3)        index 0    index 1
row 2:   1    -1    -3)     index 0   index 1   index 2

From 2 (row 1, index 0): you can only move to row 2's index 0 (1) or index 1 (-1). You cannot reach index 2 (-3) — that's not adjacent to index 0.
From 3 (row 1, index 1): you can move to row 2's index 1 (-1) or index 2 (-3). This is the only path that can reach -3.



how the minimum total is -1

The path isn't -1 → 3 → -1 (that sums to 1, not -1) — it's:
      -1
     2   3
   1  -1  -3

Path: -1 → 3 → -3, giving -1 + 3 + (-3) = -1. ✅



Trace through an example
triangle = [[-1],
           [2, 3],
          [1,-1,-3]]
Start: dp = [1, -1, -3] (copy of the last row)
Row i=1 (values 2, 3):

j=0: dp[0] = 2 + min(dp[0], dp[1]) = 2 + min(1, -1) = 2 + (-1) = 1
j=1: dp[1] = 3 + min(dp[1], dp[2]) = 3 + min(-1, -3) = 3 + (-3) = 0
dp is now [1, 0, -3]

Row i=0 (value -1):

j=0: dp[0] = -1 + min(dp[0], dp[1]) = -1 + min(1, 0) = -1 + 0 = -1
dp is now [-1, 0, -3]

return dp[0] → -1, which matches the expected output. The path behind that answer is -1 → 3 → -1.


