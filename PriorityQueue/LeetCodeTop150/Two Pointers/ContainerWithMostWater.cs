using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Two_Pointers
{
    internal class ContainerWithMostWater
    {

        public static int MaxArea(int[] height)
        {
            int left = 0;
            int right = height.Length - 1;

            int best = 0;

            while(left < right)
            {
                int h = Math.Min(height[left], height[right]);
                int w = right - left;
                int area = h * w;

                if (area > best)
                    best=area;

                //move the pointer at the shorter line
                if (height[left] < height[right])
                    left++;
                else
                    right--;
            }
            return best;
        }

        public static void Main(string[] args)
        {
            int[] heights = { 1, 8, 6, 2, 5, 4, 8, 3, 7 };
            MaxArea(heights);
        }
    }
}
