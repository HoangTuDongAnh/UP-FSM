namespace HTDA.Framework.FSM
{
    public readonly struct StateChanged
    {
        public readonly int From;
        public readonly int To;

        public StateChanged(int from, int to)
        {
            From = from;
            To = to;
        }
    }
}