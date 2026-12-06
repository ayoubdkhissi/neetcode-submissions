public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        if (s1.Length > s2.Length)
            return false;

        var count_1 = new int[26];
        var count_2 = new int[26];

        foreach(var c in s1)
        {
            count_1[c - 'a']++;
        }

        var n = s1.Length;
        for (int i = 0; i < n; i++)
        {
            count_2[s2[i] - 'a']++;
        }



        for(int i=1; i<=s2.Length - n; i++)
        {
            if (arrEqual(count_1, count_2))
                return true;
            count_2[s2[i - 1] - 'a']--;
            count_2[s2[i + n - 1] - 'a']++;

        }

        if (arrEqual(count_1, count_2))
            return true;
        return false;
    }

    private bool arrEqual(int[] arr1, int[] arr2)
    {
        for(int i = 0; i<arr1.Length; i++)
        {
            if (arr1[i] != arr2[i])
                return false;
        }

        return true;
    }
}
