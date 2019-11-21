using System;

namespace BFR.Operations
{
    class OperationModeAttribute : Attribute
    {
        public string DisplayName { get; }
        public string Description { get; }

        public OperationModeAttribute(string displayName, string description) =>
            (DisplayName, Description) = (displayName, description);
    }
}
