Console.WriteLine("Hello, World!");
// think of thread safety as well

namespace LRUCache {
    public class ListNode {
        public string Key { get; private set; }
        public string Value { get; set; }
        public ListNode Prev;
        public ListNode Next;

        public ListNode(string key, string value) {
            this.Key = key;
            this.Value = value;
        }
    }

    class LRUCache {
        private int capacity;
        private Dictionary<string, ListNode> cache;
        private ListNode head;
        private ListNode tail;

        public LRUCache(int capacity) {
            this.capacity = capacity;
            this.cache = new Dictionary<string, ListNode>();
            this.head = new ListNode($"{int.MinValue}", "-1");
            this.tail = new ListNode($"{int.MaxValue}", "-1");
            head.Next = tail;
            tail.Prev = head;
        }

        public string Get(string key) {
            if (cache.ContainsKey(key)) {
                ListNode node = cache[key];
                Remove(node);
                AddToFront(node);
                return node.Value;
            }
            return "-1"; // or throw an exception
        }

        public void Put(string key, string value) {
            if (cache.ContainsKey(key)) {
                ListNode node = cache[key];
                node.Value = value;
                Remove(node);
                AddToFront(node);
            } else {
                if (cache.Count >= capacity) {
                    Remove(tail.Prev);
                    cache.Remove(tail.Prev.Key);
                }
                ListNode newNode = new ListNode(key, value);
                AddToFront(newNode);
                cache[key] = newNode;
            }
        }

        private void Remove(ListNode node) {
            node.Prev.Next = node.Next;
            node.Next.Prev = node.Prev;
        }

        private void AddToFront(ListNode node) {
            node.Next = head.Next;
            node.Prev = head;
            head.Next.Prev = node;
            head.Next = node;
        }
    }


    public static class Program {
        public static void Main(string[] args) {

        }
    }

}
