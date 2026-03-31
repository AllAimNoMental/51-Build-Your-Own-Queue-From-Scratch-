
using Queue1;
public class Program
{
    static void Main()
    {
        Queue queue = new Queue();
        queue.Enqueue("Knight");
        queue.Enqueue("Mage");
        queue.Enqueue("Archer");
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
    
}
}