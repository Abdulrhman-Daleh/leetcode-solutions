// 228. Summary Ranges - https://leetcode.com/problems/summary-ranges/description/
// Time O(n), Space O(1)
public class Solution
{

    public void HandleAddToListFormat(List<string> rngs, long startRange, long endRange)
    {
        if (startRange == long.MinValue && endRange == long.MinValue)
            return;

        if (startRange != endRange)
            rngs.Add($"{startRange}->{endRange}");
        else
            rngs.Add($"{startRange}");

    }
    public IList<string> SummaryRanges(int[] nums)
    {
        List<string> rngs = new List<string>();
        int n = nums.Length;

        long startRange = n == 0 ? long.MinValue : (long)nums[0];
        long endRange = n == 0 ? long.MinValue : (long)nums[0];

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if ((nums[i + 1] - nums[i]) == 1)
                endRange = (long)nums[i + 1];
            else
            {
                HandleAddToListFormat(rngs, startRange, endRange);

                startRange = (long)nums[i + 1];
                endRange = (long)nums[i + 1];
            }
        }

        HandleAddToListFormat(rngs, startRange, endRange);
        return rngs;
    }
}