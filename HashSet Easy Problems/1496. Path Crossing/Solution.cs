// 1496. Path Crossing - https://leetcode.com/problems/path-crossing/description/
// Time O(n), Space O(n)
public class Solution
{

    public void UpdatePointCoordinate(char direction, ref int currentX, ref int currentY)
    {
        if (direction == 'N' || direction == 'S')
        {
            currentY = direction == 'N' ? currentY + 1 : currentY - 1;
        }
        else
        {
            currentX = direction == 'E' ? currentX + 1 : currentX - 1;
        }
    }

    public bool IsPathCrossing(string path)
    {
        HashSet<(int x, int y)> coordinate = new HashSet<(int x, int y)>();
        int currentX = 0;
        int currentY = 0;
        coordinate.Add((0, 0));

        int n = path.Count();
        for (int i = 0; i < n; i++)
        {
            UpdatePointCoordinate(path[i], ref currentX, ref currentY);

            if (coordinate.Contains((currentX, currentY)))
                return true;
            else
                coordinate.Add((currentX, currentY));
        }
        return false;
    }
}