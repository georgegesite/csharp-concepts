// A queue is first in, first out. Enqueue adds to the back and Dequeue removes the oldest item,
// which is 1 here.

Queue<int> queue = new Queue<int>();
queue.Enqueue(1);
queue.Enqueue(2);
queue.Enqueue(3);
Console.WriteLine($"Queue Dequeue: {queue.Dequeue()}"); // 1 (FIFO)

// A stack is last in, first out. Push adds to the top and Pop removes the most recent item, which
// is 3 here. On either collection, Peek reads the next item without removing it.
Stack<int> stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
stack.Push(3);
Console.WriteLine($"Stack Pop: {stack.Pop()}"); // 3 (LIFO)
