namespace HTDA.Framework.FSM
{
    public interface IStateContext
    {
        bool Has(string key);
        T Get<T>(string key);
        bool TryGet<T>(string key, out T value);
        void Set<T>(string key, T value);
        bool Remove(string key);
        void Clear();
    }
}