using System;

namespace BFR.Operations.Attributes
{
    class DescriptionAttribute : Attribute
    {
        public string Description { get; }

        public DescriptionAttribute(string description) =>
            Description = description;
    }
}
