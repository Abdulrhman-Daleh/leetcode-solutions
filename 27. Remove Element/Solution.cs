// 27. Remove Element — https://leetcode.com/problems/remove-element/description/
// Time O(n), space O(1)
public class Solution
{
    public int RemoveElement(int[] nums, int val)
    {
        int k = 0;
        int length = nums.Length;

        for (int i = 0; i < length; i++)
        {
            if (nums[i] != val)
            {
                nums[k] = nums[i];
                k++;
            }
        }

        return k;
    }
}
