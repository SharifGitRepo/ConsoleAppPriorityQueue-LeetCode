using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    internal class MejorityElement
    {
        /* 169. Majority Element
         *    given an array nums of size n, return the majority element.
         *    The majority element is the element that appears more than [n/2] times. You may assume that the majority element always exists
         *    in the array
         *    
         *    Example 1:

              Input: nums = [3,2,3]
              Output: 3
              Example 2:

              Input: nums = [2,2,1,1,1,2,2]
              Output: 2
         */
        static int MajorityElement(int[] nums)
        {
            int count = 0;
            int candidate = 0;

            foreach(int num in nums)
            {
                if(count == 0)
                {
                    candidate=num;
                }

                count += (num == candidate) ? 1 : -1;
            }
            return candidate;
        }
        public static void Main(String[] args)
        {
            int[] nums = { 2, 2, 1, 1, 1, 2, 2 };
            MajorityElement(nums);
        }
    }
}
