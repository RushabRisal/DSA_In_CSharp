/*
    Stack.StackProgram:
        Overview:
            - Demonstrate how stacks Work in deep level
            - Provides deep understanding of how push, pop, peek works
            - Clarifies the concept of resizing.
*/
namespace Stack;
class StackProgram
{
    private int[] Num;
    public StackProgram()
    {
        Num = [];
    }
    public void Push(int number)
    {
        int[] newNum = new int[Num.Length + 1];
        Array.Copy(Num,newNum,Num.Length);
        newNum[^1] = number;
        Num = newNum;
    }
    public int Pop()
    {
        if(Num.Length == 0) return 0;
        int retValue = Num[^1];
        int[] newNum = new int[Num.Length - 1];
        Array.Copy(Num,newNum,newNum.Length);
        Num = newNum;
        return retValue;
    }
    public int Peek()
    {
        if(Num.Length == 0)return 0;
        return Num[^1];
    }
    public void Display()
    {
        foreach(int num in Num)
        {
            Console.WriteLine(num);
        }
    }

    public static void Main()
    {
        StackProgram stackNumber = new();
        stackNumber.Display();
        stackNumber.Push(2);
        stackNumber.Push(1);
        stackNumber.Push(3);
        stackNumber.Push(4);
        Console.WriteLine("--------");
        Console.WriteLine(stackNumber.Peek());
        Console.WriteLine("---------");
        stackNumber.Display();
        Console.WriteLine("---------");
        Console.WriteLine(stackNumber.Pop());
        Console.WriteLine(stackNumber.Pop());
        Console.WriteLine(stackNumber.Pop());
        Console.WriteLine(stackNumber.Pop());
        Console.WriteLine("---------");
        stackNumber.Display();
        Console.WriteLine("---------");
        
    }
}
