// 1752. Check if Array Is Sorted and Rotated - https://leetcode.com/problems/check-if-array-is-sorted-and-rotated/description/
// Time O(n), space O(1)
public class Solution
{
    public bool Check(int[] nums)
    {
        int inversions = 0;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] > nums[i + 1])
                inversions++;
        }

        if (nums[nums.Length - 1] > nums[0])
        {
            inversions++;
        }

        return inversions <= 1;
    }
}