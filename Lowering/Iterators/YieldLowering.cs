using System.Collections;

namespace Lowering.Iterators;

public class YieldLowering
{
    public IEnumerable<int> Code1()
    {
        Console.WriteLine("Before yield");
        yield return 1;
        Console.WriteLine("After yield 1");
        yield return 2;
        Console.WriteLine("After yield 2");
    }
    public IEnumerable<int> Lowering1()
    {
        var sm = new EnumeratorCode1();
        return sm;
    }
    
    private class EnumeratorCode1 : IEnumerator<int>, IEnumerable<int>
    {
        const int Finished = -2;
        const int NotStarted = -1;
        const int AfterYield1 = 0;
        const int AfterYield2 = 1;

        private int _state = NotStarted;
        private int _current;

        public bool MoveNext()
        {
            switch (_state)
            {
                case NotStarted:
                    _state = Finished; // if code below throw exception, enumerator remain finished
                    Console.WriteLine("Before yield");
                    _current = 1;
                    _state = AfterYield1;
                    return true;

                case AfterYield1:
                    _state = Finished;
                    Console.WriteLine("After yield 1");
                    _current = 2;
                    _state = AfterYield2;
                    return true;

                case AfterYield2:
                    _state = Finished;
                    Console.WriteLine("After yield 2");
                    return false; 

                default:
                    return false;
            }
        }

        public int Current => _current;
        object IEnumerator.Current => _current;

        public void Reset() => _state = NotStarted;
        public void Dispose() => _state = Finished;
        
        public IEnumerator<int> GetEnumerator() => new EnumeratorCode1();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
    
    
    public IEnumerable<int> Code2(int start, int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return start + i;
        }
    }

    public IEnumerable<int> Lowering2(int start, int count)
    {
        var sm = new EnumeratorCode2(start, count);
        
        return sm;
    }

    private class EnumeratorCode2 : IEnumerator<int>, IEnumerable<int>
    {
        public EnumeratorCode2(int start, int count)
        {
            _start = start;
            _count = count;
            _index = NotStarted;
        }

        const int Finished = -2;
        const int NotStarted = -1;
        
        private int _index;
        private int _start, _count;
        private int _current;

        public bool MoveNext()
        {
            if (_index == Finished) return false;
            
            _index++;
            
            if (_index >= _count)
            {
                _index = Finished;
                return false;
            }

            
            _current = _start + _index;

            return true;
        }

        public void Reset()
        {
            _index = NotStarted;
            _current = _start;
        }

        int IEnumerator<int>.Current => _current;

        object? IEnumerator.Current => _current;

        public void Dispose()
        {
            _index = Finished;
        }

        public IEnumerator<int> GetEnumerator()
        {
            return new EnumeratorCode2(_start, _count); // Because IEnumerable and IEnumerator in one class
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }


    public IEnumerable<int> Code3(bool stop)
    {
        Console.WriteLine("Before yield");

        yield return 1;
        Console.WriteLine("After yield 1");

        if (stop)
        {
            yield break;
        } 
        
        Console.WriteLine("After break");
        
        yield return 2;
        Console.WriteLine("After yield 2");
    }

    public IEnumerable<int> Lowering3(bool stop)
    {
        var sm = new EnumeratorCode3(stop);
        return sm;
    }

    private class EnumeratorCode3 : IEnumerable<int>, IEnumerator<int>
    {
        public EnumeratorCode3(bool stop)
        {
            _state = NotStarted;
            _stop = stop;
        } 
        
        const int Finished = -2;
        const int NotStarted = -1;
        const int AfterYield1 = 1;
        const int AfterYield2 = 2;

        private bool _stop;
        
        private int _state = NotStarted;
        private int _current;

        public bool MoveNext()
        {
            switch (_state)
            {
                case NotStarted:
                    _state = Finished;
                    Console.WriteLine("Before yield");
                    _current = 1;
                    _state = AfterYield1;
                    return true;

                case AfterYield1:
                    _state = Finished;
                    
                    Console.WriteLine("After yield 1");
                    if (_stop)
                    {
                        return false;
                    }
                    Console.WriteLine("After break");
                    
                    _current = 2;
                    _state = AfterYield2;
                    return true;

                case AfterYield2:
                    _state = Finished;
                    Console.WriteLine("After yield 2");
                    return false; 

                default:
                    return false;
            }
        }

        public int Current => _current;
        object IEnumerator.Current => _current;

        public void Reset() => _state = NotStarted;
        public void Dispose() => _state = Finished;
        
        public IEnumerator<int> GetEnumerator() => new EnumeratorCode3(_stop);
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}