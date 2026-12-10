// 169. Majority Element - https://leetcode.com/problems/majority-element/description/
// Time O(n), Space O(1)
public class Solution
{
    public int MajorityElement(int[] nums)
    {
        int result = nums[0];
        int count = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] == result)
            {
                count++;
            }
            else
            {
                if (count == 0)
                {
                    result = nums[i];
                    count = 1;
                }

                count--;
            }
        }

        return result;
    }
}