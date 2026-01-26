Queue<int> queue = new Queue<int>();
queue.Enqueue(1);
queue.Enqueue(2);
queue.Enqueue(3);
Console.WriteLine($"Queue Dequeue: {queue.Dequeue()}"); // 1 (FIFO)

Stack<int> stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
stack.Push(3);
Console.WriteLine($"Stack Pop: {stack.Pop()}"); // 3 (LIFO)
