public class Solution
{
	public string DecodeString(string s)
	{
		var stack = new Stack<string>();

		foreach(char c in s)
		{
			if(c == ']')
			{
				var str = string.Empty;
				var num = string.Empty;
				while (stack.Count > 0 && stack.Peek() != "[")
				{
					str = $"{stack.Pop()}{str}";
				}
				stack.Pop();
				while(stack.Count > 0 && int.TryParse(stack.Peek(), out _))
				{
					num = $"{stack.Pop()}{num}";
				}
				stack.Push(string.Join("",Enumerable.Repeat(str, int.Parse(num))));
			}

			else
				stack.Push(c.ToString());
		}

		return string.Join("", stack.Reverse());
	}
}