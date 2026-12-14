// 896. Monotonic Array - https://leetcode.com/problems/monotonic-array/description/
// Time O(n), Space O(1)
public class Solution
{

    public bool IsMonotonic(int[] nums)
    {
        bool inc = true;
        bool dec = true;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] > nums[i + 1])
                inc = false;
            else if (nums[i] < nums[i + 1])
                dec = false;


            if (inc == false && dec == false)
                return false;
        }

        if (inc == false)
            return dec;

        return inc;
    }
}