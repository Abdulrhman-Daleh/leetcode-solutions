// 2215. Find the Difference of Two Arrays - https://leetcode.com/problems/find-the-difference-of-two-arrays/
// Time O(n + m), Space O(n + m)
public class Solution
{
    public IList<IList<int>> FindDifference(int[] nums1, int[] nums2)
    {
        IList<IList<int>> result = new List<IList<int>>();

        HashSet<int> uniqueInFirst = nums1.ToHashSet();
        HashSet<int> uniqueInSecond = nums2.ToHashSet();
        int n = nums1.Length;

        for (int i = 0; i < n; i++)
        {
            int value = nums1[i];
            if (uniqueInFirst.Contains(value) && uniqueInSecond.Contains(value))
            {
                uniqueInFirst.Remove(value);
                uniqueInSecond.Remove(value);
            }
        }

        result.Add(uniqueInFirst.ToList());
        result.Add(uniqueInSecond.ToList());

        return result;
    }
}