using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue
{

    class prefisSum
    {
        public static int PrefiXSum(int[] nums, int target)
        {
            int n = nums.Length;
            int[] prefix = new int[n + 1];

            // Build prefix sum
            for (int i = 1; i <= n; i++)
            {
                prefix[i] = prefix[i - 1] + nums[i - 1];
            }

            int minLen = int.MaxValue;

            for (int i = 0; i < n; i++)
            {
                int required = target + prefix[i];
                // Binary search for the smallest j where prefix[j] >= required
                int left = i + 1, right = n, ans = -1;
                while (left <= right)
                {
                    int mid = (left + right) / 2;
                    if (prefix[mid] >= required)
                    {
                        ans = mid;
                        right = mid - 1;
                    }
                    else
                    {
                        left = mid + 1;
                    }
                }

                if (ans != -1)
                {
                    minLen = Math.Min(minLen, ans - i);
                }
            }

            return minLen == int.MaxValue ? 0 : minLen;
        }
        public static void Main(string[] args)
        {
            //leetcode: 209. Minimum Size Subarray Sum
            //Given an array of positive integers nums and a positive integer target, return the minimal length of a subarray whose sum is greater
            //than or equal to target. If there is no such subarray, return 0 instead.
            //int[] arr = { 2,3,1,2,4,3};
            //int target = 7;
            //int[] arr = { 1, 4, 4 };
            //int target = 4;
            int[] arr = { 1, 1, 1, 1, 1, 1, 1, 1 };
            int target = 11;
            int result = PrefiXSum(arr, target);
        }
    }
}
}
