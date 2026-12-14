// 485. Max Consecutive Ones - https://leetcode.com/problems/max-consecutive-ones/description/
// Time O(n), Space O(1)
public class Solution
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        int temp = 0;
        int max = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 1)
                temp++;
            else
            {
                if (temp > max)
                    max = temp;

                temp = 0;
            }
        }

        if (temp > max)
            return temp;

        return max;
    }
}