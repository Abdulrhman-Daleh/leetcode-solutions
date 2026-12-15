// 217. Contains Duplicate - https://leetcode.com/problems/contains-duplicate/description/
// Time O(n), Space O(n)
public class Solution
{
    public bool ContainsDuplicate(int[] nums)
    {
        HashSet<int> seen = new HashSet<int>();
        int n = nums.Length;

        for (int i = 0; i < n; i++)
        {
            if (seen.Contains(nums[i]))
                return true;
            else
                seen.Add(nums[i]);
        }

        return false;
    }
}