public class ReferenceCache<T> where T : class
{
    private T? _value;

    public void Set(T value)
    {
        _value = value;
    }

    public bool TryGet(out T? value)
    {
        if (_value is null)
        {
            value = null;
            return false;
        }

        value = _value;
        return true;
    }
}
