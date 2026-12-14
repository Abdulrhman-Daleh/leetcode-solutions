// 1299. Replace Elements with Greatest Element on Right Side - https://leetcode.com/problems/replace-elements-with-greatest-element-on-right-side/description/
// Time O(n), Space O(1)
public class Solution
{
    public int[] ReplaceElements(int[] arr)
    {
        int currentL = arr[arr.Length - 1];

        for (int i = arr.Length - 1; i > 0; i--)
        {
            if (currentL > arr[i - 1])
            {
                arr[i - 1] = currentL;
            }
            else
            {
                int temp = arr[i - 1];
                arr[i - 1] = currentL;
                currentL = temp;
            }
        }

        arr[arr.Length - 1] = -1;

        return arr;
    }
}