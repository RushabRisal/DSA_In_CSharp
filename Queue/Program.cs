/*
    Queue.QueueProgram:
        Overview:
            - This implements the concept of Queue i.e. First In First Out.
            - It has used the concept of List<> Generic Collection.
        Fields:
            - _queue: List<> varaible to hold the queue.
        Properties:
            - QueueCap: Returns the capacity of the Queue Capacity
            - QueueCount: Returns the Number of elements in the Queue;
        Methods:
            - Enqueue: Enques the value into the queue
            - Dequeue: Deques the number that enter at first.
*/

namespace Queue;

public class QueueProgram
{
    private List<int> _queue;
    // private int _count;
    private int Pointer{get;set;} =0;
    public int QueueCap{
        get{
            return _queue.Capacity;
        }

    }
    public int QueueCount
    {
        get{return _queue.Count;}
    }
    public QueueProgram()
    {
        _queue = [];
    }
    public void Enqueue(int value)
    {
        // if(_queue.Count == 0) Pointer = _queue.IndexOf(value);
        _queue.Add(value);
    }
    public int Dequeue()
    {
        if(_queue.Count == 0) return 0;
        int dequeueValue = _queue[Pointer];
        _queue.RemoveAt(Pointer);
        _queue.TrimExcess();
        return dequeueValue;
    }
    public void Display()
    {
        foreach(int value in _queue) Console.Write($"{value}\t");
    }
    public static void Main()
    {
        QueueProgram queue = new();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        queue.Enqueue(4);
        queue.Display();
        Console.WriteLine("\n------after dequeue-------");
        queue.Dequeue();
        queue.Dequeue();
        queue.Dequeue();
        queue.Display();
        Console.WriteLine("\n"+queue._queue.Count);
        Console.WriteLine(queue.QueueCap);
    }
}