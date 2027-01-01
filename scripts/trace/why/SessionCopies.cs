using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace AccessiblePlatinum.Core;

/// <summary>
/// Copies the session with all it remembers, as far as the core's own objects go. The memory and the cartridge, which
/// are only read, are the same ones; what acts on the player or the game is the listener.
/// </summary>
internal sealed class SessionCopies : IEqualityComparer<object>
{
    private static readonly MethodInfo Clone = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic)!;

    // What the core holds in static fields is one for everybody, and it may look for it by being the same object, as
    // Category does among its own: a copy of it would be a category that isn't any.
    private static readonly List<object> Shared = typeof(SessionCopies).Assembly.GetTypes()
        .Where(type => !type.ContainsGenericParameters)
        .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
        .Where(field => field.IsInitOnly && !field.FieldType.IsValueType && field.DeclaringType != typeof(SessionCopies))
        .Select(field => field.GetValue(null)).Where(value => value is not null)
        .SelectMany(value => new[] { value }.Concat(((value as IDictionary)?.Values ?? value as ICollection)?.Cast<object>() ?? Enumerable.Empty<object>()))
        .Where(value => value is not null && !value.GetType().IsValueType).ToList();

    private readonly object _listener;
    private readonly Dictionary<object, object> _made;

    /// <param name="listener">What takes the place of the speech, the touch screen and the pad.</param>
    public SessionCopies(object listener)
    {
        _listener = listener;
        _made = new Dictionary<object, object>(this);
        foreach (var one in Shared)
        {
            _made[one] = one;
        }
    }

    public object? Of(object? original)
    {
        switch (original)
        {
            case null or string or Type or IMemory or IRom:
                return original;
            case ISpeech or ITouchScreen or IPad:
                return _listener;
        }

        var type = original.GetType();
        if (type.IsPrimitive || type.IsEnum || !IsCopied(type))
        {
            return original;
        }

        if (_made.TryGetValue(original, out var made))
        {
            return made;
        }

        if (original is Delegate call)
        {
            // Its target can lead back to it, but only through an object that is already in the list.
            return _made[original] = call.Target is null ? call : Delegate.CreateDelegate(type, Of(call.Target), call.Method);
        }

        var copy = Clone.Invoke(original, null)!;
        _made[original] = copy;
        if (copy is Array array)
        {
            if (!type.GetElementType()!.IsPrimitive)
            {
                for (var i = 0; i < array.Length; i++)
                {
                    array.SetValue(Of(array.GetValue(i)), i);
                }
            }

            return copy;
        }

        foreach (var field in Why.Fields(type).Where(field => !field.FieldType.IsPrimitive && field.FieldType != typeof(string)))
        {
            field.SetValue(copy, Of(field.GetValue(copy)));
        }

        return copy;
    }

    bool IEqualityComparer<object>.Equals(object one, object other) => ReferenceEquals(one, other);

    int IEqualityComparer<object>.GetHashCode(object one) => RuntimeHelpers.GetHashCode(one);

    private static bool IsCopied(Type type) =>
        type.Assembly == typeof(Why).Assembly || type.IsArray || typeof(Delegate).IsAssignableFrom(type)
        || (type.FullName!.StartsWith("System.Collections.") && !type.Name.Contains("Comparer"))
        || type.FullName.StartsWith("System.ValueTuple");
}
