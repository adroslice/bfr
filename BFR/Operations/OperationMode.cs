namespace BFR.Operations
{
    public class OperationMode
    {
        public int Index { get; }
        public string Name { get; }

        public OperationMode(int index, string name) =>
            (Index, Name) = (index, name);
    }
}
