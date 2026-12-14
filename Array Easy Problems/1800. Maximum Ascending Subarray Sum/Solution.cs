// 1800. Maximum Ascending Subarray Sum - https://leetcode.com/problems/maximum-ascending-subarray-sum/description/
// Time O(n), Space (1) 
public class Solution
{
    public int MaxAscendingSum(int[] nums)
    {
        int temp = 0;
        int max = 0;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] < nums[i + 1])
            {
                temp += nums[i];
            }
            else
            {
                temp += nums[i];

                if (temp > max)
                {
                    max = temp;
                }

                temp = 0;
            }
        }
        temp += nums[nums.Length - 1];

        if (temp > max)
        {
            return temp;
        }

        return max;
    }
}