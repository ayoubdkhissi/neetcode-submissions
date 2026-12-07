public class Solution
{
	public List<int> FindClosestElements(int[] arr, int k, int x)
	{
		var n = arr.Length;
		var window = new Queue<int>(arr[..k]);

		for(int i = 1; i <= n-k; i++)
		{
			if (Math.Abs(arr[i + k - 1] - x) < Math.Abs(arr[i - 1] - x)
				|| arr[i + k - 1] == arr[i - 1])
			{
				window.Dequeue();
				window.Enqueue(arr[i + k - 1]);
			}
			else
				return window.ToList();
		}


		return window.ToList();
	}
}