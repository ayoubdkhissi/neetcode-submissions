public class Solution
{
	public Node copyRandomList(Node head)
	{
		if (head is null) return null;

		var handeledNodes = new Dictionary<Node, Node?> ();

		Node newHead = new Node(head.val);
		var tmpNew = newHead;
		var tmpOld = head;
		handeledNodes.Add(head, tmpNew);

		while(tmpOld.next != null)
		{
			tmpNew.next = new Node(tmpOld.next.val);
			handeledNodes.Add(tmpOld.next, tmpNew.next);
			tmpOld = tmpOld.next;
			tmpNew = tmpNew.next;
		}
		tmpNew = newHead;
		tmpOld = head;
		while(tmpOld is not null)
		{
			tmpNew.random = tmpOld.random is null ? null! : handeledNodes[tmpOld.random];
			tmpOld = tmpOld.next;
			tmpNew = tmpNew.next;
		}



		return newHead;
	}
}