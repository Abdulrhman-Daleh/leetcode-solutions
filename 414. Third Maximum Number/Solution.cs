// 414. Third Maximum Number - https://leetcode.com/problems/third-maximum-number/description/
// Time O(n), Space O(1)
public class Solution
{
    public int ThirdMax(int[] nums)
    {
        long first = long.MinValue;
        long second = long.MinValue;
        long third = long.MinValue;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > first)
            {
                third = second;
                second = first;
                first = nums[i];
            }
            else if (nums[i] > second && nums[i] != first)
            {
                third = second;
                second = nums[i];
            }
            else if (nums[i] > third && nums[i] != second && nums[i] != first)
            {
                third = nums[i];
            }
        }

        if (third == long.MinValue)
            return (int)first;

        return (int)third;
    }
}