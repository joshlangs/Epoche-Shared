namespace Epoche.Shared;

public sealed class PropertyComparer<T, TProperty> : IComparer<T> where T : class
{
    readonly bool Ascending;
    readonly Func<T, TProperty> GetProperty;
    readonly IComparer<TProperty> Comparer;
    readonly bool ObjectsEqualIfPropertiesEqual;

    public PropertyComparer(Func<T, TProperty> getProperty, bool ascending = true, IComparer<TProperty>? comparer = null, bool objectsEqualIfPropertiesEqual = false)
    {
        ArgumentNullException.ThrowIfNull(getProperty);
        GetProperty = getProperty;
        Ascending = ascending;
        Comparer = comparer ?? Comparer<TProperty>.Default;
        ObjectsEqualIfPropertiesEqual = objectsEqualIfPropertiesEqual;
    }

    public int Compare(T? x, T? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }
        if (x is null || y is null)
        {
            return x is null ? 1 : -1;
        }

        var px = GetProperty(x);
        var py = GetProperty(y);

        if (ReferenceEquals(px, py))
        {
            return ObjectsEqualIfPropertiesEqual ? 0 : CompareEqual(x, y);
        }
        if (px is null || py is null)
        {
            return px is null ? 1 : -1;
        }

        var cmp = Comparer.Compare(px, py);
        if (cmp == 0)
        {
            return ObjectsEqualIfPropertiesEqual ? 0 : CompareEqual(x, y);
        }
        if (Ascending)
        {
            return cmp > 0 ? 1 : -1;
        }
        return cmp > 0 ? -1 : 1;
    }

    int CompareEqual(T x, T y)
    {
        var cmp = 0;
        if (x is IComparable<T> c)
        {
            cmp = c.CompareTo(y);
        }
        else if (y is IComparable<T> c2)
        {
            cmp = c2.CompareTo(x);
            if (cmp > 0)
            {
                cmp = -1;
            }
            else if (cmp < 0)
            {
                cmp = 1;
            }
        }
        else
        {
            cmp = ObjectIdHelper.GetId(x).CompareTo(ObjectIdHelper.GetId(y));
        }
        if (cmp == 0)
        {
            return 0;
        }
        if (Ascending)
        {
            return cmp > 0 ? 1 : -1;
        }
        return cmp > 0 ? -1 : 1;
    }
}
