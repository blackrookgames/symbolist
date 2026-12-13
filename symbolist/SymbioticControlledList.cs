using System;

namespace symbolist
{    
    /// <summary>Represents a controlled-modification list</summary>
    public abstract class SymbioticControlledList<T> : SymbioticControlledBaseList<T>
    {
        #region init

        /// <summary>Initializer for <see cref="SymbioticControlledList{T}"/></summary>
        public SymbioticControlledList() : base() { }

        /// <summary>Initializer for <see cref="SymbioticControlledList{T}"/></summary>
        /// <param name="capacity">List inital capacity</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="capacity"/> is negative
        /// </exception>
        public SymbioticControlledList(int capacity) : base(capacity) { }

        #endregion

        #region methods

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.EnsureCapacity(int)"/>
        public new int EnsureCapacity(int capacity) => base.EnsureCapacity(capacity);

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.TrimExcess()"/>
        public new void TrimExcess() => base.TrimExcess();

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.CanAdd(T)"/>
        public new bool CanAdd(T item) => base.CanAdd(item);

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.CanRemove(T)"/>
        public new bool CanRemove(T item) => base.CanRemove(item);

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.TryAdd(T)"/>
        public new bool TryAdd(T item) => base.TryAdd(item);

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.TryInsert(int, T)"/>
        public new bool TryInsert(int index, T item) => base.TryInsert(index, item);
        
        /// <inheritdoc cref="SymbioticBaseList{TList, T}.TryRemove(int)"/>
        public new bool TryRemove(int index) => base.TryRemove(index);

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.TryClear()"/>
        public new bool TryClear() => base.TryClear();

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.Add(T)"/>
        public new void Add(T item) => base.Add(item);

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.Insert(int, T)"/>
        public new void Insert(int index, T item) => base.Insert(index, item);
        
        /// <inheritdoc cref="SymbioticBaseList{TList, T}.Remove(int)"/>
        public new void Remove(int index) => base.Remove(index);

        /// <inheritdoc cref="SymbioticBaseList{TList, T}.Clear()"/>
        public new void Clear() => base.Clear();

        #endregion
    }
}