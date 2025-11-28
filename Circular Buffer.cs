public class CircularBuffer<T>
{
    private readonly T[] _buffer;
    private int _head; 
    private int _tail; 
    private int _count; 
    private readonly int _capacity;

    public CircularBuffer(int capacity)
    {
        if (capacity <= 0) throw new ArgumentException("Capacity must be greater than 0");
        
        _capacity = capacity;
        _buffer = new T[capacity];
        _head = 0;
        _tail = 0;
        _count = 0;
    }

    public T Read()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Cannot read from an empty buffer.");
        }

        T element = _buffer[_tail];
        
        _tail = (_tail + 1) % _capacity;
        _count--;

        return element;
    }

    public void Write(T value)
    {
        if (_count == _capacity)
        {
            throw new InvalidOperationException("Buffer is full. Use Overwrite() to force write.");
        }

        _buffer[_head] = value;
        
        _head = (_head + 1) % _capacity;
        _count++;
    }

    public void Overwrite(T value)
    {
        if (_count != _capacity)
        {
            Write(value);
            return;
        }

        _buffer[_head] = value;

        _head = (_head + 1) % _capacity;

        _tail = (_tail + 1) % _capacity;
        
    }

    public void Clear()
    {
        _head = 0;
        _tail = 0;
        _count = 0;
    }
    
    public void PrintDebug() 
    {
         Console.Write($"Count: {_count}, Buffer: [");
         for(int i = 0; i < _capacity; i++)
         {
             bool hasData = false;
             if (_count > 0) {
                 if (_tail < _head) hasData = (i >= _tail && i < _head);
                 else hasData = (i >= _tail || i < _head);
             }
             
             Console.Write(hasData ? _buffer[i].ToString() : " ");
             if(i < _capacity - 1) Console.Write("][");
         }
         Console.WriteLine("]");
    }
}