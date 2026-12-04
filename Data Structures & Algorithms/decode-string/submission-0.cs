public class Solution
{
	public string DecodeString(string s)
	{
		var stack = new Stack<string>();

		foreach(char c in s)
		{
			if(c == ']')
			{
				var sb = new StringBuilder();
				while (stack.Count > 0 && stack.Peek() != "[")
				{
					sb.Insert(0, stack.Pop());
				}
				stack.Pop();
				var num = string.Empty;
				while(stack.Count > 0 && int.TryParse(stack.Peek(), out _))
				{
					num = $"{stack.Pop()}{num}";
				}
				stack.Push(string.Join("",Enumerable.Repeat<string>(sb.ToString(), int.Parse(num))));
			}

			else
				stack.Push(c.ToString());
		}

		return string.Join("", stack.Reverse());
	}
}