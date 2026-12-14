// 1929. Concatenation of Array — https://leetcode.com/problems/concatenation-of-array/description/
// Time O(n), space O(n)
public class Solution
{
    public int[] GetConcatenation(int[] nums)
    {
        int[] ins = new int[nums.Length * 2];
        int n = nums.Length - 1;

        for (int i = 0; i <= n; i++)
        {
            ins[i] = nums[i];
            ins[i + nums.Length] = nums[i];
        }

        return ins;
    }
}
