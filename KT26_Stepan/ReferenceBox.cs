public class ReferenceBox<T> where T : class
{
    private T? _item;

    public bool IsEmpty => _item is null;

    public void Set(T item)
    {
        _item = item;
    }

    public T? Get()
    {
        return _item;
    }
}
