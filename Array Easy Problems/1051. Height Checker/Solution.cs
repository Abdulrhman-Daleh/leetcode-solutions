// 1051. Height Checker - https://leetcode.com/problems/height-checker/description/
// Time O(n log n), Space (n)
public class Solution
{
    public int HeightChecker(int[] heights)
    {
        int[] rough = (int[])heights.Clone();

        Array.Sort(rough);

        int count = 0;
        for (int i = 0; i < heights.Length; i++)
        {
            if (rough[i] != heights[i])
            {
                count++;
            }
        }
        return count;
    }
}