using System;

namespace BFR.Operations.Attributes
{
    class DisplayNameAttribute : Attribute
    {
        public string DisplayName { get; }

        public DisplayNameAttribute(string displayName) =>
            DisplayName = displayName;
    }
}
