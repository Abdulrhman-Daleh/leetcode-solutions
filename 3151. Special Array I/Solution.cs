// 3151. Special Array I — https://leetcode.com/problems/special-array-i/description/
// Time O(n), Space (1)
public class Solution
{
    public bool IsArraySpecial(int[] nums)
    {
        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] % 2 == nums[i + 1] % 2)
                return false;
        }

        return true;
    }
}