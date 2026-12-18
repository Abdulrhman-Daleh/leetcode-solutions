// 929. Unique Email Addresses - https://leetcode.com/problems/unique-email-addresses/description/
// Time O(n + L) Space O(n + L)
public class Solution
{

    public string GetCorrectLocalName(string currentLocalName)
    {
        StringBuilder localName = new StringBuilder();

        for (int i = 0; i < currentLocalName.Length; i++)
        {
            if (currentLocalName[i] == '+')
                break;

            if (currentLocalName[i] != '.')
                localName.Append(currentLocalName[i]);
        }

        return localName.ToString();
    }

    public int NumUniqueEmails(string[] emails)
    {
        string[] emailParts = new string[2];
        HashSet<string> validEmails = new HashSet<string>();
        int n = emails.Length;

        for (int i = 0; i < n; i++)
        {
            emailParts = emails[i].Split('@');

            validEmails.Add($"{GetCorrectLocalName(emailParts[0])}@{emailParts[1]}");
        }

        return validEmails.Count;
    }
}