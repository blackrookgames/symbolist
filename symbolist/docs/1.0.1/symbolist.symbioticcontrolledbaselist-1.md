# SymbioticControlledBaseList&lt;T&gt;

Namespace: symbolist

Represents the base behavior for a controlled-modification list

```csharp
public abstract class SymbioticControlledBaseList<T> : IReadOnlyList`1, IReadOnlyCollection`1, IEnumerable`1, System.Collections.IEnumerable
```

#### Type Parameters

`T`<br>

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [SymbioticControlledBaseList&lt;T&gt;](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticcontrolledbaselist-1.md)<br>
Implements IReadOnlyList&lt;T&gt;, IReadOnlyCollection&lt;T&gt;, IEnumerable&lt;T&gt;, [IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerable)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [DefaultMemberAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.defaultmemberattribute)

## Properties

### **Capacity**

List capacity

```csharp
public int Capacity { get; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **AllowDuplicates**

Whether or not the list can contain duplicate entries for a single item

```csharp
public virtual bool AllowDuplicates { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Count**

Number of items in list

```csharp
public int Count { get; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

## Indexers

### **this[Int32]**

```csharp
public T this[int index] { get; }
```

#### Parameters

`index` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

#### Property Value

T<br>

## Constructors

### **SymbioticControlledBaseList()**

Initializer for [SymbioticControlledBaseList&lt;T&gt;](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticcontrolledbaselist-1.md)

```csharp
public SymbioticControlledBaseList()
```

### **SymbioticControlledBaseList(Int32)**

Initializer for [SymbioticControlledBaseList&lt;T&gt;](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticcontrolledbaselist-1.md)

```csharp
public SymbioticControlledBaseList(int capacity)
```

#### Parameters

`capacity` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
List inital capacity

#### Exceptions

[ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception)<br>
`capacity` is negative

## Methods

### **EnsureCapacity(Int32)**

Expands the list capacity to ensure it is at least the specified minimum

```csharp
protected int EnsureCapacity(int capacity)
```

#### Parameters

`capacity` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
Minimum list capacity

#### Returns

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
New list capacity

#### Exceptions

[ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception)<br>
`capacity` is negative

### **TrimExcess()**

Shrinks the list capacity to the actual number of items in the list

```csharp
protected void TrimExcess()
```

### **CanAdd(T)**

Checks whether or not the specified item can be added to the list

```csharp
protected bool CanAdd(T item)
```

#### Parameters

`item` T<br>
Item to add

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not the specified item can be added to the list

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

### **CanRemove(T)**

Checks whether or not the specified item can be removed from the list

```csharp
protected bool CanRemove(T item)
```

#### Parameters

`item` T<br>
Item to remove

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not the specified item can be removed from the list

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

### **TryAdd(T)**

Attempts to add the specified item to the list

```csharp
protected bool TryAdd(T item)
```

#### Parameters

`item` T<br>
Item to add

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not successful

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

### **TryInsert(Int32, T)**

Attempts to insert the specified item into the list

```csharp
protected bool TryInsert(int index, T item)
```

#### Parameters

`index` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
Index to insert item

`item` T<br>
Item to insert

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not successful

#### Exceptions

[ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception)<br>
`index` is out of range

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

### **TryRemove(Int32)**

Attempts to remove the item at the specified index from the list

```csharp
protected bool TryRemove(int index)
```

#### Parameters

`index` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
Index of item

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not successful

#### Exceptions

[ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception)<br>
`index` is out of range

### **TryClear()**

Attempts to remove all items from the list

```csharp
protected bool TryClear()
```

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not all items were removed from the list

### **Add(T)**

Adds the specified item to the list

```csharp
protected void Add(T item)
```

#### Parameters

`item` T<br>
Item to add

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

[SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)<br>
`item` could not be added to list

### **Insert(Int32, T)**

Inserts the specified item into the list

```csharp
protected void Insert(int index, T item)
```

#### Parameters

`index` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
Index to insert item

`item` T<br>
Item to insert

#### Exceptions

[ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception)<br>
`index` is out of range

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

[SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)<br>
`item` could not be added to list

### **Remove(Int32)**

Removes the item at the specified index from the list

```csharp
protected void Remove(int index)
```

#### Parameters

`index` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>
Index of item to remove

#### Exceptions

[ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception)<br>
`index` is null

[SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)<br>
Item at `index` could not be removed from list

### **Clear()**

Removes all items from the list

```csharp
protected void Clear()
```

#### Exceptions

[SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)<br>
One or more items could not be removed from the list

### **CanBeAdded(T)**

Implementer-defined checks on whether or not the specified item can be added to the list

```csharp
protected virtual bool CanBeAdded(T item)
```

#### Parameters

`item` T<br>
Item to add

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not the specified item can be added to the list

### **CanBeRemoved(T)**

Implementer-defined checks on whether or not the specified item can be removed from the list

```csharp
protected virtual bool CanBeRemoved(T item)
```

#### Parameters

`item` T<br>
Item to remove

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not the specified item can be removed to the list

### **PreAdd(T)**

Called before the specified item is added to the list

```csharp
protected virtual void PreAdd(T item)
```

#### Parameters

`item` T<br>
Item to add

### **PostAdd(T)**

Called after the specified item is added to the list

```csharp
protected virtual void PostAdd(T item)
```

#### Parameters

`item` T<br>
Added item

### **PreRemove(T)**

Called before the specified item is removed from the list

```csharp
protected virtual void PreRemove(T item)
```

#### Parameters

`item` T<br>
Item to remove

### **PostRemove(T)**

Called after the specified item is removed from the list

```csharp
protected virtual void PostRemove(T item)
```

#### Parameters

`item` T<br>
Removed item

### **GetEnumerator()**

Gets an enumerator thru the list items

```csharp
public IEnumerator<T> GetEnumerator()
```

#### Returns

IEnumerator&lt;T&gt;<br>
Enumerator thru the list items
