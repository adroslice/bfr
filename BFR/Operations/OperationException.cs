using System;

namespace BFR.Operations
{
    public class OperationException : Exception
    {
        public OperationException(string message) :
            base(message)
        { }
    }
}
