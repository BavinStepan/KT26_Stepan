public class ValueCache<T> where T : struct
{
    private T? _value;

    public void Set(T value)
    {
        _value = value;
    }

    public bool TryGet(out T? value)
    {
        if (!_value.HasValue)
        {
            value = null;
            return false;
        }

        value = _value;
        return true;
    }
}
