// 3105. Longest Strictly Increasing or Strictly Decreasing Subarray - https://leetcode.com/problems/longest-strictly-increasing-or-strictly-decreasing-subarray/description/
// Time O(n), Space O(1)
public class Solution
{

    public bool IsIncreasing(int nextNumber, int currentNumber) => nextNumber > currentNumber;

    public bool IsDecreasing(int nextNumber, int currentNumber) => nextNumber < currentNumber;

    public int GetMaxNumber(int incLength, int decLength)
    {
        return incLength > decLength ? incLength : decLength;
    }

    public int LongestMonotonicSubarray(int[] nums)
    {
        int maxLength = 1;
        int inc = 1;
        int dec = 1;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (IsIncreasing(nums[i + 1], nums[i]))
            {
                inc++;
                dec = 1;
                maxLength = Math.Max(maxLength, GetMaxNumber(inc, dec));
            }
            else if (IsDecreasing(nums[i + 1], nums[i]))
            {
                dec++;
                inc = 1;
                maxLength = Math.Max(maxLength, GetMaxNumber(inc, dec));
            }
            else
            {
                inc = 1;
                dec = 1;
            }
        }

        return maxLength;
    }
}