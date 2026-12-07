public class LinkedList {
    private Node _head;
    private int _length;

    public LinkedList() {
        _head = null;
        _length = 0;
    }

    public int Get(int index) {
        if (index < 0 || index >= _length)
            return -1;
        if (index == 0)
            return _head.Value;
        var temp = _head.Next;
        for (int i = 1; i < index; i++) {
            temp = temp.Next;
        }
        return temp.Value;
    }

    public void InsertHead(int val) {
        var newNode = new Node(val);
        newNode.Next = _head;
        _head = newNode;
        _length++;
    }

    public void InsertTail(int val) {
        if (_head == null) {
            _head = new Node(val);
        } else {
            var current = _head;
            while (current.Next != null) {
                current = current.Next;
            }
            current.Next = new Node(val);
        }

        _length++;
    }

    public bool Remove(int index) {
        if (index < 0 || index >= _length)
            return false;
        if (index == 0) {
            _head = _head.Next;
        } else {
            var current = _head;
            for (int i = 0; i < index - 1; i++) {
                current = current.Next;
            }
            current.Next = current.Next.Next;
        }
        _length--;
        return true;
        
    }
    public List<int> GetValues() {
        var res = new List<int>();
        var current = _head;
        while (current != null) {
            res.Add(current.Value);
            current = current.Next;
        }
        return res;
    }

    private class Node {
        public Node Next;
        public int Value;

        public Node(int value) {
            Value = value;
            Next = null;
        }
    }
}