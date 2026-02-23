using System.Collections.Generic;

namespace HTDA.Framework.FSM
{
    public sealed class StateContext : IStateContext
    {
        private readonly Dictionary<string, object> _data;

        public StateContext(int capacity = 16)
        {
            _data = new Dictionary<string, object>(capacity);
        }

        public bool Has(string key) => key != null && _data.ContainsKey(key);

        public T Get<T>(string key)
        {
            return (T)_data[key];
        }

        public bool TryGet<T>(string key, out T value)
        {
            if (key != null && _data.TryGetValue(key, out var obj) && obj is T t)
            {
                value = t;
                return true;
            }

            value = default;
            return false;
        }

        public void Set<T>(string key, T value)
        {
            if (key == null) return;
            _data[key] = value;
        }

        public bool Remove(string key)
        {
            if (key == null) return false;
            return _data.Remove(key);
        }

        public void Clear() => _data.Clear();
    }
}