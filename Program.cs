using System;
using System.Collections;
using System.Collections.Generic;

namespace Program
{
    public class SimpleList : IList
    {
        private object[] _contents = new object[8];
        private int _count;

        public SimpleList()
        {
            _count = 0;
        }

        // IList Members
        public int Add(object value)
        {
            if (_count < _contents.Length)
            {
                _contents[_count] = value;
                _count++;

                return (_count - 1);
            }

            return -1;
        }

        public void Clear()
        {
            _count = 0;
        }

        public bool Contains(object value)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_contents[i] == value)
                {
                    return true;
                }
            }
            return false;
        }

        public int IndexOf(object value)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_contents[i] == value)
                {
                    return i;
                }
            }
            return -1;
        }

        public void Insert(int index, object value)
        {
            if ((_count + 1 <= _contents.Length) && (index < Count) && (index >= 0))
            {
                _count++;

                for (int i = Count - 1; i > index; i--)
                {
                    _contents[i] = _contents[i - 1];
                }
                _contents[index] = value;
            }
        }

        public bool IsFixedSize
        {
            get
            {
                return true;
            }
        }

        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        public void Remove(object value)
        {
            RemoveAt(IndexOf(value));
        }

        public void RemoveAt(int index)
        {
            if ((index >= 0) && (index < Count))
            {
                for (int i = index; i < Count - 1; i++)
                {
                    _contents[i] = _contents[i + 1];
                }
                _count--;
            }
        }

        public object this[int index]
        {
            get
            {
                return _contents[index];
            }
            set
            {
                _contents[index] = value;
            }
        }

        // ICollection members.

        public void CopyTo(Array array, int index)
        {
            for (int i = 0; i < Count; i++)
            {
                array.SetValue(_contents[i], index++);
            }
        }

        public int Count
        {
            get
            {
                return _count;
            }
        }

        public bool IsSynchronized
        {
            get
            {
                return false;
            }
        }

        // Return the current instance since the underlying store is not
        // publicly available.
        public object SyncRoot
        {
            get
            {
                return this;
            }
        }

        // IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            // Refer to the IEnumerator documentation for an example of
            // implementing an enumerator.
            throw new NotImplementedException("The method or operation is not implemented.");
        }

        public void PrintContents()
        {
            Console.WriteLine($"List has a capacity of {_contents.Length} and currently has {_count} elements.");
            Console.Write("List contents:");
            for (int i = 0; i < Count; i++)
            {
                Console.Write($" {_contents[i]}");
            }
            Console.WriteLine();
        }
    }
    public class MyLinkedList<T> : IList<T>, ICloneable, IComparable<MyLinkedList<T>>
    {
        private class Node
        {
            public T Value { get; set; }
            public Node? Next { get; set; }

            public Node(T value)
            {
                Value = value;
                Next = null;
            }
        }

        private Node? head;
        private int cnt = 0;

        public MyLinkedList() { }

        public MyLinkedList(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            foreach (var item in collection)
            {
                Add(item);
            }
        }
        public int CompareTo(MyLinkedList<T>? other)
        {
            if (other == null) return 1;
            return cnt.CompareTo(other.Count);
        }
        public object Clone()
        {
            MyLinkedList<T> clone = new MyLinkedList<T>();
            Node? current = head;

            while (current != null)
            {
                clone.Add(current.Value);
                current = current.Next;
            }

            return clone;
        }
        public void Sort(IComparer<T>? comparer = null)
        {
            if (cnt <= 1) return;
            comparer ??= Comparer<T>.Default;

            T[] array = new T[cnt];
            CopyTo(array, 0);
            Array.Sort(array, comparer);
            Clear();
            foreach (var item in array)
            {
                Add(item);
            }
        }

        public void Add(T item)
        {
            Node? curHead = head;
            var newElement = new Node(item);
            if (curHead == null)
            {
                head = newElement;
                cnt++;
            }
            else
            {
                while (curHead.Next != null)
                {
                    curHead = curHead.Next;
                }
                curHead.Next = newElement;
                cnt++;
            }
        }

        public void CopyTo(T[] array, int index)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (array.Length - index < cnt)
                throw new ArgumentException($"Not enough space available");

            Node? current = head;
            int i = index;
            while (current != null)
            {
                array[i] = current.Value;
                current = current.Next;
                i++;
            }
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= cnt)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return Get(index);
            }
            set
            {
                if (index < 0 || index >= cnt)
                    throw new ArgumentOutOfRangeException(nameof(index));

                GetNode(index).Value = value;
            }
        }

        private Node GetNode(int index)
        {
            Node? curHead = head;
            int i = 0;
            if (curHead == null)
            {
                throw new ArgumentOutOfRangeException("index out of range");
            }
            else
            {
                while (curHead != null)
                {
                    if (i == index)
                    {
                        return curHead;
                    }
                    else
                    {
                        curHead = curHead.Next;
                        i++;
                    }
                }
                throw new ArgumentOutOfRangeException("index out of range");
            }
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > cnt) throw new ArgumentOutOfRangeException(nameof(index));
            var newNode = new Node(item);
            if (index == 0)
            {
                newNode.Next = head;
                head = newNode;
            }
            else
            {
                Node? previous = GetNode(index - 1);
                newNode.Next = previous.Next;
                previous.Next = newNode;
            }
            cnt++;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= cnt) throw new ArgumentOutOfRangeException(nameof(index));
            if (index == 0)
            {
                head = head?.Next;
            }
            else
            {
                Node? previous = GetNode(index - 1);
                previous.Next = previous.Next!.Next;
            }
            cnt--;
        }

        public int IndexOf(T item)
        {
            Node? curHead = head;
            int curIndex = 0;
            if (curHead == null)
            {
                return -1;
            }
            while (curHead != null)
            {
                if (EqualityComparer<T>.Default.Equals(curHead.Value, item))
                {
                    return curIndex;
                }
                curHead = curHead.Next;
                curIndex++;
            }
            return -1;
        }

        public bool Contains(T item)
        {
            Node? curHead = head;
            if (curHead == null)
            {
                return false;
            }
            while (curHead != null)
            {
                if (EqualityComparer<T>.Default.Equals(curHead.Value, item))
                {
                    return true;
                }
                curHead = curHead.Next;
            }
            return false;
        }

        public bool Remove(T item)
        {
            Node? curHead = head;
            Node? prevHead = null;
            if (curHead == null)
            {
                return false;
            }
            while (curHead != null)
            {
                if (EqualityComparer<T>.Default.Equals(curHead.Value, item))
                {
                    if (prevHead == null)
                    {
                        head = curHead.Next;
                        cnt--;
                        return true;
                    }
                    else
                    {
                        prevHead.Next = curHead.Next;
                        cnt--;
                        return true;
                    }
                }
                prevHead = curHead;
                curHead = curHead.Next;
            }

            return false;
        }

        public T Get(int index)
        {
            Node? curHead = head;
            int i = 0;
            if (curHead == null)
            {
                throw new ArgumentOutOfRangeException("index out of range");
            }
            else
            {
                while (curHead != null)
                {
                    if (i == index)
                    {
                        return curHead.Value;
                    }
                    else
                    {
                        curHead = curHead.Next;
                        i++;
                    }
                }
                throw new ArgumentOutOfRangeException("index out of range");
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            Node? current = head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int Count => cnt;
        public bool IsReadOnly => false;

        public void Clear()
        {
            head = null;
            cnt = 0;
        }

        public void PrintContents()
        {
            Console.WriteLine($"List has {cnt} elements.");
            Console.Write("List contents:");
            Node? current = head;
            while (current != null)
            {
                Console.Write($" {current.Value}");
                current = current.Next;
            }
            Console.WriteLine();
        }
    }
    class Program
    {
        public static string Test<T>(IList<T> test) where T : IComparable<T>
        {
            using (var sw = new StringWriter())
            {
                var originalOut = Console.Out;
                Console.SetOut(sw);

                try
                {
                    Console.WriteLine("Populate the List");
                    test.Add((T)Convert.ChangeType("one", typeof(T)));
                    test.Add((T)Convert.ChangeType("two", typeof(T)));
                    test.Add((T)Convert.ChangeType("three", typeof(T)));
                    test.Add((T)Convert.ChangeType("four", typeof(T)));
                    test.Add((T)Convert.ChangeType("five", typeof(T)));
                    test.Add((T)Convert.ChangeType("six", typeof(T)));
                    test.Add((T)Convert.ChangeType("seven", typeof(T)));
                    test.Add((T)Convert.ChangeType("eight", typeof(T)));
                    PrintContents(test);
                    Console.WriteLine();

                    Console.WriteLine("Remove elements from the list");
                    test.Remove((T)Convert.ChangeType("six", typeof(T)));
                    test.Remove((T)Convert.ChangeType("eight", typeof(T)));
                    PrintContents(test);
                    Console.WriteLine();

                    Console.WriteLine("Add an element to the end of the list");
                    test.Add((T)Convert.ChangeType("nine", typeof(T)));
                    PrintContents(test);
                    Console.WriteLine();

                    Console.WriteLine("Insert an element into the middle of the list");
                    test.Insert(4, (T)Convert.ChangeType("number", typeof(T)));
                    PrintContents(test);
                    Console.WriteLine();

                    Console.WriteLine("Check for specific elements in the list");
                    Console.WriteLine($"List contains \"three\": {test.Contains((T)Convert.ChangeType("three", typeof(T)))}");
                    Console.WriteLine($"List contains \"ten\": {test.Contains((T)Convert.ChangeType("ten", typeof(T)))}");

                    //проверка на Clone
                    if (test is MyLinkedList<T> list)
                    {
                        Console.WriteLine("\n=== Check Clone ===");
                        var clone = (MyLinkedList<T>)list.Clone();
                        Console.WriteLine("Original and cloned lists:");
                        PrintContents(list);
                        PrintContents(clone);
                        Console.WriteLine($"copy is correct?: {!ReferenceEquals(list, clone)}");
                    }
                    // проверка на Sort и IComparer
                    Console.WriteLine("\n=== Check Sort and IComparer ===");
                    var sortTest = new MyLinkedList<int> { 3, 1, 4, 2, 5 };
                    Console.WriteLine("Before and after sorting:");
                    PrintContents(sortTest);
                    sortTest.Sort();
                    PrintContents(sortTest);
                    bool sorted = true;
                    for (int i = 0; i < sortTest.Count - 1; i++)
                    {
                        if (sortTest[i] > sortTest[i + 1]) sorted = false;
                    }
                    Console.WriteLine($"sort is correct?: {sorted}");
                }
                finally
                {
                    Console.SetOut(originalOut);
                }

                return sw.ToString();
            }
        }

        private static void PrintContents<T>(IList<T> list)
        {
            Console.WriteLine($"List has {list.Count} elements.");
            Console.Write("List contents:");
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write($" {list[i]}");
            }
            Console.WriteLine();
        }
        static void Main()
        {
            var myLinkedList = new MyLinkedList<string>();
            var simpleList = new List<string>();

            Console.WriteLine("=== Сравнение результатов тестов ===");

            string result1 = Test(myLinkedList);
            string result2 = Test(simpleList);

            bool equal = result1 == result2;
            Console.WriteLine($"Результаты равны: {equal}");

            if (!equal)
            {
                Console.WriteLine("\nРазличия в выводе:"); //тут всё норм, но у меня в Test ещё проверки на Clone, который pattern matching юзает и с List не работает.
                Console.WriteLine("MyLinkedList:");
                Console.WriteLine(result1);
                Console.WriteLine("\nList:");
                Console.WriteLine(result2);
            }
        }
    }
}
