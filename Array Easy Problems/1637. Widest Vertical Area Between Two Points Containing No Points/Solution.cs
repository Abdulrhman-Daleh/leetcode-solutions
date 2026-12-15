// 1637. Widest Vertical Area Between Two Points Containing No Points - https://leetcode.com/problems/widest-vertical-area-between-two-points-containing-no-points/description/
// Time O(n log n), Space O(n)
public class Solution
{
    public int MaxWidthOfVerticalArea(int[][] points)
    {
        List<int> xCoordinates = new List<int>();
        for (int i = 0; i < points.Length; i++)
        {
            xCoordinates.Add(points[i][0]);
        }

        xCoordinates.Sort();

        int diff = 0;

        for (int i = 0; i < xCoordinates.Count - 1; i++)
        {
            diff = Math.Max(diff, xCoordinates[i + 1] - xCoordinates[i]);
        }

        return diff;
    }
}