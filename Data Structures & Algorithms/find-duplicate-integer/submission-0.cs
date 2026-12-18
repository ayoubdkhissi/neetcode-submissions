public class Solution
{
	public int FindDuplicate(int[] nums)
	{
		var set = new HashSet<int>();
		foreach (var x in nums)
		{
			if (set.Contains(x))
				return x;
			set.Add(x);
		}
		return 0;
	}
}