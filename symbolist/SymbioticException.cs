using System;

namespace symbolist
{
    /// <summary>Thrown when a symbiotic-list-related error occurs</summary>
    public class SymbioticException : Exception
    {
        #region init

        /// <summary>Initializer for <see cref="SymbioticException"/></summary>
        public SymbioticException() : base("A symbiotic-list-related error has occurred.")
        { }

        /// <summary>Initializer for <see cref="SymbioticException"/></summary>
        /// <param name="message">Exception message</param>
        public SymbioticException(string? message) : base(message)
        { }

        /// <summary>Initializer for <see cref="SymbioticException"/></summary>
        /// <param name="message">Exception message</param>
        /// <param name="inner">Inner exception</param>
        public SymbioticException(string? message, Exception? inner) :
            base(message, inner)
        { }

        #endregion
    }
}