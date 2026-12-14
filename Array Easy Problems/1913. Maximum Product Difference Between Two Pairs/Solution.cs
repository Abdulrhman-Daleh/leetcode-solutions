// 1913. Maximum Product Difference Between Two Pairs - https://leetcode.com/problems/maximum-product-difference-between-two-pairs/description/
// Time O(n), Space O(1)
public class Solution
{
    public int MaxProductDifference(int[] nums)
    {
        int Pair1N1 = 0;
        int Pair1N2 = 0;
        int Pair2N1 = 0;
        int Pair2N2 = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > Pair1N1)
            {
                Pair1N2 = Pair1N1;
                Pair1N1 = nums[i];
            }
            else if (nums[i] > Pair1N2)
                Pair1N2 = nums[i];
        }

        Pair2N1 = Pair1N1;
        Pair2N2 = Pair1N2;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] < Pair2N1)
            {
                Pair2N2 = Pair2N1;
                Pair2N1 = nums[i];
            }
            else if (nums[i] < Pair2N2)
                Pair2N2 = nums[i];
        }

        return (Pair1N1 * Pair1N2) - (Pair2N1 * Pair2N2);
    }
}