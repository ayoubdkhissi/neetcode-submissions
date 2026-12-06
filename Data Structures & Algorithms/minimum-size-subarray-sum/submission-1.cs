public class Solution
{
    public int MinSubArrayLen(int target, int[] nums)
    {
        if (nums[0] >= target)
            return 1;
        if (nums.Length < 2)
            return 0;

        var best = int.MaxValue;
        var n = nums.Length;
        var i = 0;
        var j = 1;
        var sum = nums[0] + nums[1];
        while (j <= n)
        {
            while (i < n && sum >= target)
            {
                best = Math.Min(j - i + 1, best);
                sum -= nums[i];
                i++;
            }
            j++;
            if(j<n)
                sum += nums[j];
        }

        return best == int.MaxValue ? 0 : best;
    }
}