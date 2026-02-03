using XorLinkedListProject;

namespace XorLinkedListTests;

public static class Extensions
{
    extension(uint count)
    {
        public void Times(Action action) {
            for (uint i = 0; i < count; i++) action();
        }

        public void Times(Action<uint> action) {
            for (uint i = 0; i < count; i++) action(i);
        }
    }
}

[TestClass]
public class XorLinkedListTests
{
    [TestMethod(DisplayName = "an empty list has size equal to 0")]
    public void Length_EmptyList_ReturnsZero()
    {
        Assert.AreEqual(0U, new XorLinkedList().Length);
    }

    [TestMethod(DisplayName = "an empty list has no first element")]
    public void First_EmptyList_ReturnsNotFound()
    {
        Assert.AreEqual(XorLinkedList.NotFound, new XorLinkedList().First);
    }

    [TestMethod(DisplayName = "an empty list has no last element")]
    public void Last_EmptyList_ReturnsNotFound()
    {
        Assert.AreEqual(XorLinkedList.NotFound, new XorLinkedList().Last);
    }

    [TestMethod(DisplayName = "Empty returns true if the list is empty")]
    public void Empty_EmptyList_ReturnsTrue()
    {
        Assert.IsTrue(new XorLinkedList().Empty);
    }

    [TestMethod(DisplayName = "Last returns the last element address")]
    public void Last_ReturnsLastElementAddress()
    {
        var list = new XorLinkedList();
        list.Append(0);
        list.Append(1);
        list.Append(2);
        Assert.AreEqual(XorLinkedList.ElementSize * 2U, list.Last);
    }

    [TestMethod(DisplayName = "First returns the first element address")]
    public void First_ReturnsFirstElementAddress()
    {
        var list = new XorLinkedList();
        list.Prepend(0);
        list.Prepend(1);
        list.Prepend(2);
        Assert.AreEqual(XorLinkedList.ElementSize * 2U, list.First);
    }

    [TestMethod(DisplayName = "EnsureCapacity() doesn't change the capacity until it's necessary")]
    public void EnsureCapacity_ListDoesNotGrowIfUnnecessary()
    {
        var list = new XorLinkedList();
        Assert.AreEqual(0U, list.Size);
        Assert.AreEqual(XorLinkedList.InitialCapacity, list.Capacity);
        XorLinkedList.InitialCapacity.Times(() => list.Allocate(0U, XorLinkedList.NotFound, XorLinkedList.NotFound));
        Assert.AreEqual(XorLinkedList.InitialCapacity, list.Size);
        Assert.AreEqual(XorLinkedList.InitialCapacity, list.Capacity);
    }

    [TestMethod(DisplayName = "EnsureCapacity() doubles the capacity for the sake of 𝛩(1)")]
    public void EnsureCapacity_DoublesCapacity()
    {
        var list = new XorLinkedList();
        (XorLinkedList.InitialCapacity + 1U).Times(() => list.Allocate(0U, XorLinkedList.NotFound, XorLinkedList.NotFound));
        Assert.AreNotEqual(list.Capacity, XorLinkedList.InitialCapacity);
        Assert.AreEqual(2U, list.Capacity / XorLinkedList.InitialCapacity);
        (XorLinkedList.InitialCapacity + 1U).Times(() => list.Allocate(0U, XorLinkedList.NotFound, XorLinkedList.NotFound));
        Assert.AreEqual(4U, list.Capacity / XorLinkedList.InitialCapacity);
    }

    [TestMethod(DisplayName = "internal buffer has the proper size in bytes")]
    public void Buffer_HasProperSize()
    {
        uint multiplier = sizeof(uint) * XorLinkedList.ElementSize;
        var list = new XorLinkedList();
        Assert.AreEqual(XorLinkedList.InitialCapacity * multiplier, (uint)Buffer.ByteLength(list.Buffer));
        XorLinkedList.InitialCapacity.Times(() => list.Allocate(0U, XorLinkedList.NotFound, XorLinkedList.NotFound));
        Assert.AreEqual(list.Capacity * multiplier, (uint)Buffer.ByteLength(list.Buffer));
    }

    [TestMethod(DisplayName = "Allocate() increases the list size")]
    public void Allocate_IncreasesListSize()
    {
        var list = new XorLinkedList();
        list.Allocate(0U, XorLinkedList.NotFound, XorLinkedList.NotFound);
        Assert.AreEqual(1U, list.Size);
        list.Allocate(1U, XorLinkedList.NotFound, XorLinkedList.NotFound);
        Assert.AreEqual(2U, list.Size);
    }    

    [TestMethod(DisplayName = "Allocate() stores the value in the internal buffer")]
    public void Allocate_StoresValue()
    {
        var list = new XorLinkedList();
        Assert.DoesNotContain(42U, list.Buffer);
        list.Allocate(42U, XorLinkedList.NotFound, XorLinkedList.NotFound);
        Assert.Contains(42U, list.Buffer);
    }  

    [TestMethod(DisplayName = "Empty returns false if the list is not empty")]
    public void Empty_NonEmptyList_ReturnsFalse()
    {
        var list = new XorLinkedList();
        list.Append(42U);
        Assert.IsFalse(list.Empty);
    }

    [TestMethod(DisplayName = "Append() increases the list size")]
    public void Append_IncreasesSize()
    {
        var list = new XorLinkedList();
        list.Append(0U);
        Assert.HasCount(1, list);
        list.Append(1U);
        Assert.HasCount(2, list);
    }

    private static readonly uint[] actual = new[]{ 42U };

    [TestMethod(DisplayName = "Append(value) stores the value")]
    public void Append_StoresValue()
    {
        var list = new XorLinkedList();
        CollectionAssert.AreEqual(new uint[0], Enumerable.ToArray(list));
        list.Append(42U);
        CollectionAssert.AreEqual(actual, Enumerable.ToArray(list));
    }

    [TestMethod(DisplayName = "list can store 32 unsigned integers")]
    public void Append_AcceptsUintValues()
    {
        var list = new XorLinkedList();
        list.Append(0xFFFF_FFFFU);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0xFFFF_FFFFU });
        list.Append(0U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0xFFFF_FFFFU, 0U });
        list.Append(1U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0xFFFF_FFFFU, 0U, 1U });
        list.Append(unchecked((uint)-1));
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0xFFFF_FFFFU, 0U, 1U, 0xFFFF_FFFFU });
    }

    [TestMethod(DisplayName = "Append(value) preserves the order")]
    public void Append_PreservesOrder()
    {
        var list = new XorLinkedList();
        list.Append(0U);
        list.Append(1U);
        list.Append(2U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U });
    }

    [TestMethod(DisplayName = "Append(value) can store multiple copies of the same value")]
    public void Append_StoresMultipleCopies()
    {
        var list = new XorLinkedList();
        list.Append(0U);
        list.Append(1U);
        list.Append(0U);
        list.Append(0U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 0U, 0U });
    }

    [TestMethod(DisplayName = "Append(value) returns different non-empty references")]
    public void Append_ReturnsDifferentReferences()
    {
        var list = new XorLinkedList();
        var r1 = list.Append(0U);
        var r2 = list.Append(0U);
        Assert.AreNotEqual(r1, r2);
        Assert.AreNotEqual(r1, XorLinkedList.NotFound);
        Assert.AreNotEqual(r2, XorLinkedList.NotFound);
    }

    [TestMethod(DisplayName = "Append(value) can overflow the list")]
    public void Append_CanOverflow()
    {
        var list = new XorLinkedList();
        XorLinkedList.MaxCapacity.Times(() => list.Append(0U));
        Assert.AreEqual(list.Length, XorLinkedList.MaxCapacity);
        Assert.Throws<InvalidOperationException>(() => list.Append(0U));
    }

    [TestMethod(DisplayName = "Prepend(value) stores the value")]
    public void Prepend_StoresValue()
    {
        var list = new XorLinkedList();
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[0]);
        list.Prepend(42U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 42U });
    }

    [TestMethod(DisplayName = "Prepend(value) reverses the order")]
    public void Prepend_ReversesOrder()
    {
        var list = new XorLinkedList();
        list.Prepend(2U);
        list.Prepend(1U);
        list.Prepend(0U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U });
    }

    [TestMethod(DisplayName = "Prepend(value) can store multiple copies of the same value")]
    public void Prepend_StoresMultipleCopies()
    {
        var list = new XorLinkedList();
        list.Prepend(0U);
        list.Prepend(1U);
        list.Prepend(0U);
        list.Prepend(0U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 0U, 1U, 0U });
    }

    [TestMethod(DisplayName = "calls on an empty list give the same results for Prepend(value) and Append(value)")]
    public void AppendAndPrepend_EmptyList_GetsSameResults()
    {
        XorLinkedList list1 = new XorLinkedList(), list2 = new XorLinkedList();
        list1.Prepend(42U);
        list2.Append(42U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list1), Enumerable.ToArray(list2));
    }

    [TestMethod(DisplayName = "modifications by Prepend(value) and Append(value) work properly")]
    public void AppendAndPrepend_WorkProperly()
    {
        var list = new XorLinkedList();
        list.Prepend(1U);
        list.Append(2U);
        list.Prepend(0U);
        list.Append(3U);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U, 3U });
    }

    [TestMethod(DisplayName = "Prepend(value) returns different non-empty references")]
    public void Prepend_ReturnsDifferentReferences()
    {
        var list = new XorLinkedList();
        var r1 = list.Prepend(0U);
        var r2 = list.Prepend(0U);
        Assert.AreNotEqual(r1, r2);
        Assert.AreNotEqual(r1, XorLinkedList.NotFound);
        Assert.AreNotEqual(r2, XorLinkedList.NotFound);
    }

    [TestMethod(DisplayName = "Prepend(value) and Append(value) return different non-empty references")]
    public void AppendAndPrepend_ReturnsDifferentReferences()
    {
        var list = new XorLinkedList();
        var r1 = list.Append(0U);
        var r2 = list.Prepend(0U);
        Assert.AreNotEqual(r1, r2);
        Assert.AreNotEqual(r1, XorLinkedList.NotFound);
        Assert.AreNotEqual(r2, XorLinkedList.NotFound);
    }

    [TestMethod(DisplayName = "Prepend(value) can overflow the list")]
    public void Prepend_CanOverflow()
    {
        var list = new XorLinkedList();
        XorLinkedList.MaxCapacity.Times(() => list.Prepend(0U));
        Assert.AreEqual(list.Length, XorLinkedList.MaxCapacity);
        Assert.Throws<InvalidOperationException>(() => list.Prepend(0U));
    }

    [TestMethod(DisplayName = "CheckAddress(address) accepts NotFound")]
    public void CheckAddress_AcceptsNotFound()
    {
        new XorLinkedList().CheckAddress(XorLinkedList.NotFound);
    }    

    [TestMethod(DisplayName = "CheckAddress(0) fails for an empty list")]
    public void CheckAddress_EmptyList_ThrowsFor0()
    {
        Assert.Throws<ArgumentException>(() => new XorLinkedList().CheckAddress(0));
    } 

    [TestMethod(DisplayName = "CheckAddress(0) doesn't fail for a one-element list")]
    public void CheckAddress_OneElementList_DoesNotThrowFor0()
    {
        var list = new XorLinkedList();
        list.Append(0U);
        list.CheckAddress(0U);
    } 

    [TestMethod(DisplayName = "CheckAddress(2) fails for a one-element list")]
    public void CheckAddress_OneElementList_ThrowsFor2()
    {
        var list = new XorLinkedList();
        list.Append(0U);
        Assert.Throws<ArgumentException>(() => list.CheckAddress(XorLinkedList.ElementSize));
    }

    [TestMethod(DisplayName = "CheckAddress(address) fails for invalid addresses")]
    public void CheckAddress_OneElementList_ThrowsForInvalidAddress()
    {
        var list = new XorLinkedList();
        list.Append(0U);
        Assert.Throws<ArgumentException>(() => list.CheckAddress(1));
        Assert.Throws<ArgumentException>(() => list.CheckAddress(42));
    }

    [TestMethod(DisplayName = "Append(value) returns proper addresses")]
    public void Append_ReturnsProperAddresses()
    {
        var list = new XorLinkedList();
        var ref0 = list.Append(37);
        var ref1 = list.Append(42);
        Assert.AreEqual(ref0, 0U);
        Assert.AreEqual(ref1, XorLinkedList.ElementSize);
    }

    [TestMethod(DisplayName = "Prepend(value) returns proper addresses")]
    public void Prepend_ReturnsProperAddresses()
    {
        var list = new XorLinkedList();
        var ref0 = list.Prepend(37);
        var ref1 = list.Prepend(42);
        Assert.AreEqual(ref0, 0U);
        Assert.AreEqual(ref1, XorLinkedList.ElementSize);
    }

    [TestMethod(DisplayName = "Get(address) reads values")]
    public void Get_ReturnsValues()
    {
        var list = new XorLinkedList();
        Assert.AreEqual(list.Get(list.Prepend(37)), 37U);
        Assert.AreEqual(list.Get(list.Append(42)), 42U);
    }  

    [TestMethod(DisplayName = "it's possible to insert an element into an empty list")]
    public void InsertBetween_EmptyList_Works()
    {
        var list = new XorLinkedList();
        list.InsertBetween(0U, XorLinkedList.NotFound, XorLinkedList.NotFound);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U });
    }    

    [TestMethod(DisplayName = "insertion before the first element prepends an element")]
    public void InsertBetween_NonEmptyList_Prepends()
    {
        var list = new XorLinkedList();
        var r = list.InsertBetween(0U, XorLinkedList.NotFound, list.Prepend(1U));
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U });
        Assert.AreEqual(r, XorLinkedList.ElementSize);
    }

    [TestMethod(DisplayName = "insertion after the last element appends an element")]
    public void InsertBetween_NonEmptyList_Appends()
    {
        var list = new XorLinkedList();
        var r = list.InsertBetween(1U, list.Append(0U), XorLinkedList.NotFound);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U });
        Assert.AreEqual(r, XorLinkedList.ElementSize);
    } 

    [TestMethod(DisplayName = "InsertBetween(value, a, b) inserts in the proper place")]
    public void InsertBetween_DirectOrder_InsertsInProperPlace()
    {
        var list = new XorLinkedList();
        var a = list.Append(0U);
        var b = list.Append(2U);
        var r = list.InsertBetween(1U, a, b);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U });
    } 

    [TestMethod(DisplayName = "InsertBetween(value, a, b) inserts in the proper place in reverse scenario")]
    public void InsertBetween_ReverseOrder_InsertsInProperPlace()
    {
        var list = new XorLinkedList();
        var a = list.Append(2U);
        var b = list.Prepend(0U);
        var r = list.InsertBetween(1U, b, a);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U });
    } 

    [TestMethod(DisplayName = "InsertBetween(value, a, b) calls can be chained")]
    public void InsertBetween_CanBeChained()
    {
        var list = new XorLinkedList();
        list.InsertBetween(0U, XorLinkedList.NotFound, list.InsertBetween(2U, list.InsertBetween(1, XorLinkedList.NotFound, XorLinkedList.NotFound), XorLinkedList.NotFound));
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U });
    } 

    [TestMethod(DisplayName = "InsertBetween(value, a, b) works in complex scenarios")]
    public void InsertBetween_WorksInComplexScenarios()
    {
        var list = new XorLinkedList();
        var r2 = list.InsertBetween(2, XorLinkedList.NotFound, XorLinkedList.NotFound);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 2U });
        var r0 = list.InsertBetween(0, XorLinkedList.NotFound, r2);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 2U });
        var r4 = list.InsertBetween(4, r2, XorLinkedList.NotFound);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 2U, 4U });
        var r1 = list.InsertBetween(1, r0, r2);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U, 4U });
        var r3 = list.InsertBetween(3, r2, r4);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U, 3U, 4U });
    }

    [TestMethod(DisplayName = "InsertBetween(value, a, b) takes the order of addresses into account")]
    public void InsertBetween_TakesOrderIntoAccount()
    {
        XorLinkedList list1 = new XorLinkedList(), list2 = new XorLinkedList();
        list1.InsertBetween(1U, list1.Append(0U), list1.Append(2U));
        list2.InsertBetween(1U, list2.Append(2U), list2.Append(0U));
        CollectionAssert.AreEqual(Enumerable.ToArray(list1), new uint[]{ 0U, 1U, 2U });
        CollectionAssert.AreNotEqual(Enumerable.ToArray(list2), new uint[]{ 0U, 1U, 2U });
    }

    [TestMethod(DisplayName = "InsertBetween, Append and Prepend can work together in complex scenarios")]
    public void InsertBetweenAndAppendAndPrepend_WorkTogether()
    {
        var list = new XorLinkedList();
        var r2 = list.InsertBetween(2U, XorLinkedList.NotFound, XorLinkedList.NotFound);
        var r0 = list.Prepend(0U);
        var r4 = list.Append(4U);
        var r1 = list.InsertBetween(1U, r0, r2);
        var r3 = list.InsertBetween(3U, r2, r4);
        CollectionAssert.AreEqual(Enumerable.ToArray(list), new uint[]{ 0U, 1U, 2U, 3U, 4U });
    }

    [TestMethod(DisplayName = "InsertBetween works in a complex scenario")]
    public void InsertBetween_WorksInComplexScenario()
    {
        var list = new XorLinkedList();
        10U.Times((i) => list.Prepend(1000U - i));
        var a = list.Last;
        var b = list.Append(90000U);
        10U.Times((i) => list.Append(100000 + i));
        20U.Times((i) => { 
            a = list.InsertBetween(i + 10000U, a, b);
            b = list.InsertBetween(50000U - i, a, b);
        });
        Assert.AreEqual(list.Size, 10U + 10U + 1U + 20U * 2U);
        var result = Enumerable.ToArray(list);
        ((uint)result.Length - 1U).Times((i) => Assert.IsTrue(result[i] < result[i + 1]));
    }

    [TestMethod(DisplayName = "AddressOf(value) returns NotFound for an empty list")]
    public void AddressOf_EmptyList_ReturnsNotFound()
    {
        var list = new XorLinkedList();
        Assert.AreEqual(list.AddressOf(0U), XorLinkedList.NotFound);
    }

    [TestMethod(DisplayName = "AddressOf(value) can find the first element")]
    public void AddressOf_FindsFirstElement()
    {
        var list = new XorLinkedList();
        list.Append(0U); list.Append(1U); list.Append(2U); list.Append(3U);
        Assert.AreEqual(list.AddressOf(0U), 0U);
    }

    [TestMethod(DisplayName = "AddressOf(value) can find the last element")]
    public void AddressOf_FindsLastElement()
    {
        var list = new XorLinkedList();
        list.Append(0U); list.Append(1U);
        Assert.AreEqual(list.AddressOf(1U), XorLinkedList.ElementSize);
    }

    [TestMethod(DisplayName = "AddressOf(value) can find all the elements")]
    public void AddressOf_FindsAllElements()
    {
        var list = new XorLinkedList();
        10U.Times((i) => list.Append(i));
        10U.Times((i) => Assert.AreEqual(list.AddressOf(i), i * XorLinkedList.ElementSize));
    }

    [TestMethod(DisplayName = "AddressOf(value) doesn't find an element not in the list")]
    public void AddressOf_DoesNotFindAbsentElement()
    {
        var list = new XorLinkedList();
        10U.Times((i) => { if (i != 5U) list.Append(i); } );
        Assert.AreEqual(list.AddressOf(5), XorLinkedList.NotFound);
    }

    [TestMethod(DisplayName = "Reverse() works on an empty list")]
    public void Reverse_EmptyList_Works()
    {
        CollectionAssert.AreEqual(Enumerable.ToArray(new XorLinkedList().Reverse()), new uint[0]);
    }

    [TestMethod(DisplayName = "two Reverse() cancel out")]
    public void Reverse_CancelsItself()
    {
        var list = new XorLinkedList();
        list.Append(1);
        list.Prepend(0);
        list.Append(2);
        CollectionAssert.AreEqual(list.Reverse().Reverse().ToArray(), list.ToArray());
    }

    [TestMethod(DisplayName = "Reverse() works on short lists")]
    public void Reverse_ShortList_Works()
    {
        var list1 = new XorLinkedList();
        list1.Append(0U);
        list1.Reverse();
        CollectionAssert.AreEqual(Enumerable.ToArray(list1), new uint[]{ 0U });
        var list2 = new XorLinkedList();
        list2.Prepend(1U);
        list2.Prepend(0U);
        list2.Reverse();
        CollectionAssert.AreEqual(Enumerable.ToArray(list2), new uint[]{ 1U, 0U });
    }

    [TestMethod(DisplayName = "Append(value) calls can be exchanged with Prepend(value) calls followed by Reverse()")]
    public void AppendAndPrepend_CanBeExchangedFollowedByReverse()
    {
        XorLinkedList list1 = new XorLinkedList(), list2 = new XorLinkedList();
        10U.Times((i) => {
            if (i % 2 == 0) {
                list1.Append(i);
                list2.Prepend(i);
            } else {
                list2.Append(i);
                list1.Prepend(i);
            }
        });
        CollectionAssert.AreEqual(Enumerable.ToArray(list1), Enumerable.ToArray(list2.Reverse()));
    }
    
    [TestMethod(DisplayName = "Reverse() works in complex scenarios")]
    public void Reverse_WorksInComplexScenarios()
    {
        var list = new XorLinkedList();       
        var r2 = list.InsertBetween(2, XorLinkedList.NotFound, XorLinkedList.NotFound);
        var r0 = list.Prepend(0);
        var r4 = list.Append(4);
        var r1 = list.InsertBetween(1, r0, r2);
        var r3 = list.InsertBetween(3, r2, r4);
        CollectionAssert.AreEqual(Enumerable.ToArray(list.Reverse()), new uint[]{ 4U, 3U, 2U, 1U, 0U });
    }

    [TestMethod(DisplayName = "Reverse() is fast")]
    [Timeout(10)]
    public void Reverse_IsFast()
    {
        var list = new XorLinkedList(); 
        1000U.Times((i) => list.Append(i));      
        5000U.Times(() => list.Reverse().Reverse()); 
    }   

    [TestMethod(DisplayName = "Prepend(value) is fast")]
    [Timeout(10)]
    public void Prepend_IsFast()
    {
        var list = new XorLinkedList(); 
        5000U.Times((i) => list.Prepend(i)); 
    } 

    [TestMethod(DisplayName = "Append(value) is fast")]
    [Timeout(10)]
    public void Append_IsFast()
    {
        var list = new XorLinkedList(); 
        5000U.Times((i) => list.Append(i)); 
    } 

    [TestMethod(DisplayName = "InsertBetween(value, a, b) is fast")]
    [Timeout(10)]
    public void InsertBetween_IsFast()
    {
        var list = new XorLinkedList(); 
        1000U.Times((i) => list.Prepend(1000U - i));
        var a = list.Last;
        var b = list.Append(90000U);
        1000U.Times((i) => list.Append(100000U + i));
        2500U.Times((i) => {
            a = list.InsertBetween(i + 10000U, a, b);
            b = list.InsertBetween(50000U - i, a, b);
        });
        Assert.AreEqual(list.Length, 1000U + 1000U + 1U + 2500U * 2U);
    } 

    [TestMethod(DisplayName = "internal buffer size is limited by 2*capacity")]
    public void InternalBufferSizeIsLimited()
    {
        var list = new XorLinkedList();
        Assert.IsTrue(XorLinkedList.InitialCapacity <= 15U);
        Assert.AreEqual(XorLinkedList.ElementSize, 2U);
        10000U.Times((i) => {
            list.Append(i);
            var limit = 2 * XorLinkedList.ElementSize * sizeof(uint) * (i + 1);
            if (i > XorLinkedList.InitialCapacity)
                Assert.IsTrue(Buffer.ByteLength(list.Buffer) <= limit);
        });
    }
}