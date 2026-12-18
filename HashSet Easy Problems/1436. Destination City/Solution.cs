// 1436. Destination City - https://leetcode.com/problems/destination-city/description/
// Time O(n), Space O(n)
public class Solution
{
    public string DestCity(IList<IList<string>> paths)
    {
        HashSet<string> destinationCities = new HashSet<string>();
        int n = paths.Count;

        string city = "";
        for (int i = 0; i < n; i++)
        {
            city = paths[i][1];
            destinationCities.Add(city);
        }

        city = "";
        for (int i = 0; i < paths.Count; i++)
        {
            city = paths[i][0];
            destinationCities.Remove(city);
        }

        return destinationCities.ElementAt(0);
    }
}