// 448. Find All Numbers Disappeared in an Array - https://leetcode.com/problems/find-all-numbers-disappeared-in-an-array/description/
// Time O(n), Space O(n)
public class Solution
{
    public IList<int> FindDisappearedNumbers(int[] nums)
    {
        int n = nums.Length;
        HashSet<int> result = new HashSet<int>();

        for (int i = 1; i <= n; i++)
            result.Add(i);


        for (int i = 0; i < n; i++)
        {
            result.Remove(nums[i]);
        }

        return result.ToList();
    }
}