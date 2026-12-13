# SymbioticException

Namespace: symbolist

Thrown when a symbiotic-list-related error occurs

```csharp
public class SymbioticException : System.Exception, System.Runtime.Serialization.ISerializable
```

Inheritance [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception) → [SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)<br>
Implements [ISerializable](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.serialization.iserializable)<br>
Attributes [NullableContextAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullablecontextattribute), [NullableAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.nullableattribute)

## Properties

### **TargetSite**

```csharp
public MethodBase? TargetSite { get; }
```

#### Property Value

[MethodBase](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.methodbase)<br>

### **Message**

```csharp
public virtual string Message { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **Data**

```csharp
public virtual IDictionary Data { get; }
```

#### Property Value

[IDictionary](https://learn.microsoft.com/en-us/dotnet/api/system.collections.idictionary)<br>

### **InnerException**

```csharp
public Exception? InnerException { get; }
```

#### Property Value

[Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception)<br>

### **HelpLink**

```csharp
public virtual string? HelpLink { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **Source**

```csharp
public virtual string? Source { get; set; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

### **HResult**

```csharp
public int HResult { get; set; }
```

#### Property Value

[Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

### **StackTrace**

```csharp
public virtual string? StackTrace { get; }
```

#### Property Value

[String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

## Constructors

### **SymbioticException()**

Initializer for [SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)

```csharp
public SymbioticException()
```

### **SymbioticException(String)**

Initializer for [SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)

```csharp
public SymbioticException(string? message)
```

#### Parameters

`message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)?<br>
Exception message

### **SymbioticException(String, Exception)**

Initializer for [SymbioticException](https://github.com/blackrookgames/symbolist/tree/main/symbolist/docs/1.0.1/symbolist.symbioticexception.md)

```csharp
public SymbioticException(string? message, Exception? inner)
```

#### Parameters

`message` [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)?<br>
Exception message

`inner` [Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception)?<br>
Inner exception

## Events

### **SerializeObjectState**

#### Caution

BinaryFormatter serialization is obsolete and should not be used. See https://aka.ms/binaryformatter for more information.

---

```csharp
protected event EventHandler<SafeSerializationEventArgs>? SerializeObjectState;
```
