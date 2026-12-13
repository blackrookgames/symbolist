using System;
using System.Collections;
using System.Collections.Generic;

namespace symbolist
{    
    /// <summary>Represents the base behavior for a controlled-modification list</summary>
    public abstract class SymbioticControlledBaseList<T> : IReadOnlyList<T>
    {
        #region init

        /// <summary>Initializer for <see cref="SymbioticControlledBaseList{T}"/></summary>
        public SymbioticControlledBaseList()
        {
            f_Items = [];
        }

        /// <summary>Initializer for <see cref="SymbioticControlledBaseList{T}"/></summary>
        /// <param name="capacity">List inital capacity</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="capacity"/> is negative
        /// </exception>
        public SymbioticControlledBaseList(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative");
            f_Items = new(capacity);
        }

        #endregion

        #region fields

        private readonly List<T> f_Items;

        #endregion

        #region properties

        /// <summary>List capacity</summary>
        public int Capacity => f_Items.Capacity;

        #endregion

        #region protected methods

        /// <summary>Expands the list capacity to ensure it is at least the specified minimum</summary>
        /// <param name="capacity">Minimum list capacity</param>
        /// <returns>New list capacity</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="capacity"/> is negative
        /// </exception>
        protected int EnsureCapacity(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative");
            return f_Items.EnsureCapacity(capacity);
        }

        /// <summary>Shrinks the list capacity to the actual number of items in the list</summary>
        protected void TrimExcess()
        {
            f_Items.TrimExcess();
        }

        /// <summary>Checks whether or not the specified item can be added to the list</summary>
        /// <param name="item">Item to add</param>
        /// <returns>Whether or not the specified item can be added to the list</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="item"/> is null
        /// </exception>
        protected bool CanAdd(T item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return (AllowDuplicates || (!f_Items.Contains(item))) && CanBeAdded(item);
        }

        /// <summary>Checks whether or not the specified item can be removed from the list</summary>
        /// <param name="item">Item to remove</param>
        /// <returns>Whether or not the specified item can be removed from the list</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="item"/> is null
        /// </exception>
        protected bool CanRemove(T item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return f_Items.Contains(item) && CanBeRemoved(item);
        }

        /// <summary>Attempts to add the specified item to the list</summary>
        /// <param name="item">Item to add</param>
        /// <returns>Whether or not successful</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="item"/> is null
        /// </exception>
        protected bool TryAdd(T item)
        {
            try
            {
                if (CanAdd(item))
                {
                    PreAdd(item);
                    f_Items.Add(item);
                    PostAdd(item);
                    return true;
                }
                return false;
            }
            catch when (item is null)
            { throw new ArgumentNullException(nameof(item)); }
        }

        /// <summary>Attempts to insert the specified item into the list</summary>
        /// <param name="index">Index to insert item</param>
        /// <param name="item">Item to insert</param>
        /// <returns>Whether or not successful</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> is out of range
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="item"/> is null
        /// </exception>
        protected bool TryInsert(int index, T item)
        {
            if (index < 0 || index > f_Items.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            try
            {
                if (CanAdd(item))
                {
                    PreAdd(item);
                    f_Items.Insert(index, item);
                    PostAdd(item);
                    return true;
                }
                return false;
            }
            catch when (item is null)
            { throw new ArgumentNullException(nameof(item)); }
        }
         
        /// <summary>Attempts to remove the item at the specified index from the list</summary>
        /// <param name="index">Index of item</param>
        /// <returns>Whether or not successful</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> is out of range
        /// </exception>
        protected bool TryRemove(int index)
        {
            try
            {
                var item = f_Items[index];
                if (CanRemove(item))
                {
                    PreRemove(item);
                    f_Items.RemoveAt(index);
                    PostRemove(item);
                    return true;
                }
                return false;
            }
            catch when (index < 0 || index >= f_Items.Count)
            { throw new ArgumentOutOfRangeException(nameof(index)); }
        }

        /// <summary>Attempts to remove all items from the list</summary>
        /// <returns>Whether or not all items were removed from the list</returns>
        protected bool TryClear()
        {
            for (int i = f_Items.Count - 1; i >= 0; --i)
                TryRemove(i);
            return f_Items.Count == 0;
        }

        /// <summary>Adds the specified item to the list</summary>
        /// <param name="item">Item to add</param>
        /// <returns>Whether or not successful</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="item"/> is null
        /// </exception>
        /// <exception cref="SymbioticException">
        ///     <paramref name="item"/> could not be added to list
        /// </exception>
        protected void Add(T item)
        {
            try
            {
                if (TryAdd(item)) return;
                throw new SymbioticException("Item could not be added to the list.");
            }
            catch when (item is null)
            { throw new ArgumentNullException(nameof(item)); }
        }

        /// <summary>Inserts the specified item into the list</summary>
        /// <param name="index">Index to insert item</param>
        /// <param name="item">Item to insert</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> is out of range
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="item"/> is null
        /// </exception>
        /// <exception cref="SymbioticException">
        ///     <paramref name="item"/> could not be added to list
        /// </exception>
        protected void Insert(int index, T item)
        {
            try
            {
                if (TryInsert(index, item)) return;
                throw new SymbioticException("Item could not be added to the list.");
            }
            catch when (index < 0 || index > f_Items.Count)
            { throw new ArgumentOutOfRangeException(nameof(index)); }
            catch when (item is null)
            { throw new ArgumentNullException(nameof(item)); }
        }

        /// <summary>Removes the item at the specified index from the list</summary>
        /// <param name="index">Index of item to remove</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> is null
        /// </exception>
        /// <exception cref="SymbioticException">
        ///     Item at <paramref name="index"/> could not be removed from list
        /// </exception>
        protected void Remove(int index)
        {
            try
            {
                if (TryRemove(index)) return;
                throw new SymbioticException("Item could not be removed from the list.");
            }
            catch when (index < 0 || index >= f_Items.Count)
            { throw new ArgumentOutOfRangeException(nameof(index)); }
        }

        /// <summary>Removes all items from the list</summary>
        /// <exception cref="SymbioticException">
        ///     One or more items could not be removed from the list
        /// </exception>
        protected void Clear()
        {
            if (TryClear()) return;
            throw new SymbioticException("One or more items could not be removed from the list.");
        }

        #endregion

        #region virtual

        /// <summary>Whether or not the list can contain duplicate entries for a single item</summary>
        public virtual bool AllowDuplicates => true;

        /// <summary>Implementer-defined checks on whether or not the specified item can be added to the list</summary>
        /// <param name="item">Item to add</param>
        /// <returns>Whether or not the specified item can be added to the list</returns>
        protected virtual bool CanBeAdded(T item) => true;

        /// <summary>Implementer-defined checks on whether or not the specified item can be removed from the list</summary>
        /// <param name="item">Item to remove</param>
        /// <returns>Whether or not the specified item can be removed to the list</returns>
        protected virtual bool CanBeRemoved(T item) => true;

        /// <summary>Called before the specified item is added to the list</summary>
        /// <param name="item">Item to add</param>
        protected virtual void PreAdd(T item) { }

        /// <summary>Called after the specified item is added to the list</summary>
        /// <param name="item">Added item</param>
        protected virtual void PostAdd(T item) { }

        /// <summary>Called before the specified item is removed from the list</summary>
        /// <param name="item">Item to remove</param>
        protected virtual void PreRemove(T item) { }

        /// <summary>Called after the specified item is removed from the list</summary>
        /// <param name="item">Removed item</param>
        protected virtual void PostRemove(T item) { }

        #endregion

        #region IReadOnlyList

        /// <summary>Number of items in list</summary>
        public int Count => f_Items.Count;

        /// <summary>Gets the item at the specified index</summary>
        /// <param name="index">Index of item</param>
        /// <returns>Item at the specified index</returns>
        /// <exception cref="IndexOutOfRangeException">
        ///     <paramref name="index"/> is out of range
        /// </exception>
        public T this[int index]
        {
            get
            {
                try
                { return f_Items[index]; }
                catch when (index < 0 || index >= f_Items.Count)
                { throw new IndexOutOfRangeException(); }
            }
        }

        /// <summary>Gets an enumerator thru the list items</summary>
        /// <returns>Enumerator thru the list items</returns>
        public IEnumerator<T> GetEnumerator() => f_Items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => f_Items.GetEnumerator();

        #endregion
    }
}