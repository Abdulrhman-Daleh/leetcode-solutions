// 2418. Sort the People - https://leetcode.com/problems/sort-the-people/description/
// Time O(n log n), Space O(n)
public class Solution
{
    public string[] SortPeople(string[] names, int[] heights)
    {
        List<(int height, string name)> people = new List<(int height, string name)>();

        for (int i = 0; i < names.Length; i++)
        {
            people.Add((heights[i], names[i]));
        }

        people.Sort((firstP, secondP) => secondP.height.CompareTo(firstP.height));

        string[] outputNames = new string[names.Length];
        for (int i = 0; i < names.Length; i++)
            outputNames[i] = people[i].name;

        return outputNames;
    }
}