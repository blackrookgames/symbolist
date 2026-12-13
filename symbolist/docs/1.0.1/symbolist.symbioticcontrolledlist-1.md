# SymbioticControlledList&lt;T&gt;

Namespace: symbolist

Represents a controlled-modification list

```csharp
public abstract class SymbioticControlledList<T> : SymbioticControlledBaseList`1, IReadOnlyList`1, IReadOnlyCollection`1, IEnumerable`1, System.Collections.IEnumerable
```

#### Type Parameters

`T`<br>

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → SymbioticControlledBaseList&lt;T&gt; → [SymbioticControlledList&lt;T&gt;](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticcontrolledlist-1.md)<br>
Implements IReadOnlyList&lt;T&gt;, IReadOnlyCollection&lt;T&gt;, IEnumerable&lt;T&gt;, [IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ienumerable)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute), [DefaultMemberAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.defaultmemberattribute)

## Properties

### **Capacity**

```csharp
public int Capacity { get; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **AllowDuplicates**

```csharp
public virtual bool AllowDuplicates { get; }
```

#### Property Value

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

### **Count**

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

### **SymbioticControlledList()**

Initializer for [SymbioticControlledList&lt;T&gt;](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticcontrolledlist-1.md)

```csharp
public SymbioticControlledList()
```

### **SymbioticControlledList(Int32)**

Initializer for [SymbioticControlledList&lt;T&gt;](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticcontrolledlist-1.md)

```csharp
public SymbioticControlledList(int capacity)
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
public new int EnsureCapacity(int capacity)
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
public new void TrimExcess()
```

### **CanAdd(T)**

Checks whether or not the specified item can be added to the list

```csharp
public new bool CanAdd(T item)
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
public new bool CanRemove(T item)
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
public new bool TryAdd(T item)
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
public new bool TryInsert(int index, T item)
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

Attempts to remove the specified item from the list

```csharp
public new bool TryRemove(int index)
```

#### Parameters

`index` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not successful

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

### **TryClear()**

Attempts to remove all items from the list

```csharp
public new bool TryClear()
```

#### Returns

[Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>
Whether or not all items were removed from the list

### **Add(T)**

Adds the specified item to the list

```csharp
public new void Add(T item)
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
public new void Insert(int index, T item)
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

Removes the specified item from the list

```csharp
public new void Remove(int index)
```

#### Parameters

`index` [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

#### Exceptions

[ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception)<br>
`item` is null

[SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)<br>
`item` could not be removed from list

### **Clear()**

Removes all items from the list

```csharp
public new void Clear()
```

#### Exceptions

[SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)<br>
One or more items could not be removed from the list
