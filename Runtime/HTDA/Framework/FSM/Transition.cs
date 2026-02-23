using System;

namespace HTDA.Framework.FSM
{
    public readonly struct Transition
    {
        /// <summary>
        /// Use this as From to mean "Any State".
        /// </summary>
        public const int AnyState = int.MinValue;

        public readonly int From;
        public readonly int To;

        /// <summary>
        /// Higher value = higher priority.
        /// </summary>
        public readonly int Priority;

        public readonly Func<IStateContext, bool> Condition;

        public Transition(int from, int to, Func<IStateContext, bool> condition, int priority = 0)
        {
            From = from;
            To = to;
            Condition = condition ?? throw new ArgumentNullException(nameof(condition));
            Priority = priority;
        }
    }
}