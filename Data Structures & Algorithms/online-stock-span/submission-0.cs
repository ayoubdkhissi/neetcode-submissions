public class StockSpanner
{
	private readonly Stack<(int price, int span)> _stack;
	public StockSpanner()
	{
		_stack = new Stack<(int price, int span)> ();
	}

	public int Next(int price)
	{
		var span = 1;
		while (_stack.Count > 0 && _stack.Peek().price <= price)
		{
			span += _stack.Pop().span;
		}
		_stack.Push((price, span));
		return span;
	}
}