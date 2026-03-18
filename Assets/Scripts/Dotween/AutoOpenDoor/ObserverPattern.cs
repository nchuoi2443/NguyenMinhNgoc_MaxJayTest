using System;
using System.Collections.Generic;

public interface IObserver<T>
{
    void OnNotify(T data);
}

public static class Subject<T>
{
    private static List<IObserver<T>> observers = new List<IObserver<T>>();

    public static void Subscribe(IObserver<T> observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
    }

    public static void Unsubscribe(IObserver<T> observer)
    {
        if (observers.Contains(observer))
            observers.Remove(observer);
    }

    public static void Notify(T data)
    {
        for (int i = 0; i < observers.Count; i++)
        {
            observers[i].OnNotify(data);
        }
    }

    public static void Clear()
    {
        observers.Clear();
    }
}