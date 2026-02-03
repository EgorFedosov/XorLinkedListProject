using System.Collections;

namespace XorLinkedListProject;

public class XorLinkedList : IEnumerable<uint>
{
    public const uint NotFound = uint.MaxValue;
    public const uint ElementSize = 2;
    public const uint InitialCapacity = 7;
    public const uint MaxCapacity = (1U << 26) - 1;

    public uint Size;
    public uint Capacity;
    public uint[] Buffer;

    public uint Length => Size;
    public uint First { get; private set; } = NotFound;
    public uint Last { get; private set; } = NotFound;
    public bool Empty => Size == 0;

    public XorLinkedList()
    {
        Capacity = InitialCapacity;
        Buffer = new uint[Capacity * ElementSize];
        Size = 0;
    }

    private void EnsureCapacity()
    {
        if (Size < Capacity) return;
        if (Capacity >= MaxCapacity)
            throw new InvalidOperationException("Capacity exceeded");
        var newCapacity = Capacity * 2;
        if (newCapacity > MaxCapacity) newCapacity = MaxCapacity;
        Array.Resize(ref Buffer, (int)(newCapacity * ElementSize));
        Capacity = newCapacity;
    }

    public uint Allocate(uint value, uint prev, uint next)
    {
        EnsureCapacity();
        var address = Size * ElementSize;
        Buffer[address] = value;
        Buffer[address + 1] = prev ^ next;
        Size++;
        return address;
    }

    public uint Append(uint value)
    {
        if (Empty)
        {
            var addr = Allocate(value, NotFound, NotFound);
            First = addr;
            Last = addr;
            return addr;
        }
        var oldLast = Last;
        var newAddr = Allocate(value, oldLast, NotFound);
        Buffer[oldLast + 1] ^= NotFound ^ newAddr;
        Last = newAddr;
        return newAddr;
    }

    public uint Prepend(uint value)
    {
        if (Empty) return Append(value);
        var oldFirst = First;
        var newAddr = Allocate(value, NotFound, oldFirst);
        Buffer[oldFirst + 1] ^= NotFound ^ newAddr;
        First = newAddr;
        return newAddr;
    }

    public void CheckAddress(uint address)
    {
        if (address == NotFound) return;
        if (Size == 0 || address >= Size * ElementSize || address % ElementSize != 0)
            throw new ArgumentException($"Invalid address: {address}");
    }

    public uint Get(uint address)
    {
        CheckAddress(address);
        return address == NotFound
            ? throw new ArgumentException("Invalid address")
            : Buffer[address];
    }

    public uint InsertBetween(uint value, uint a, uint b)
    {
        switch (a)
        {
            case NotFound when b == NotFound:
                return Append(value);
            case NotFound:
                return Prepend(value);
        }

        if (b == NotFound) return Append(value);
        CheckAddress(a);
        CheckAddress(b);
        var c = Allocate(value, a, b);
        Buffer[a + 1] ^= b ^ c;
        Buffer[b + 1] ^= a ^ c;
        return c;
    }

    public uint AddressOf(uint value)
    {
        var curr = First;
        var prev = NotFound;
        while (curr != NotFound)
        {
            if (Buffer[curr] == value) return curr;
            var next = Buffer[curr + 1] ^ prev;
            prev = curr;
            curr = next;
        }

        return NotFound;
    }

    public XorLinkedList Reverse()
    {
        (First, Last) = (Last, First);
        return this;
    }

    public IEnumerator<uint> GetEnumerator()
    {
        var curr = First;
        var prev = NotFound;
        while (curr != NotFound)
        {
            yield return Buffer[curr];
            var next = Buffer[curr + 1] ^ prev;
            prev = curr;
            curr = next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}