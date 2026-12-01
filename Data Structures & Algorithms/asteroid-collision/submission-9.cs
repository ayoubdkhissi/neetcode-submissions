public class Solution
{
	public int[] AsteroidCollision(int[] asteroids)
	{
		var stack = new Stack<int>();
		stack.Push(asteroids[0]);

		for(int i=1; i<asteroids.Length; i++)
		{
			var top = stack.Count > 0 ? stack.Peek() : 0;
			if(top == 0 || top * asteroids[i] > 0 || (top < 0 && asteroids[i] > 0))
			{
				stack.Push(asteroids[i]);
				continue;
			}

			var shouldPush = false;
			while (stack.Count > 0 && top * asteroids[i] < 0)
			{
				top = stack.Peek();
				if (Math.Abs(asteroids[i]) > Math.Abs(top) && !areSameSign(asteroids[i], top))
				{
					stack.Pop();
					shouldPush = true;
					continue;
				}
				else if(Math.Abs(asteroids[i]) < Math.Abs(top) && !areSameSign(asteroids[i], top))
				{
					shouldPush = false;
					break;
				}
				else if (asteroids[i] == -top)
				{
					shouldPush = false;
					stack.Pop();
					break;
				}
				else if (asteroids[i] == top)
				{
					shouldPush = true;
					break;
				}
			}
			if(shouldPush)
				stack.Push(asteroids[i]);

		}

		return [.. stack.Reverse()];

	}

	private bool areSameSign(int x, int y)
	{
		return x * y > 0;
	}
}
