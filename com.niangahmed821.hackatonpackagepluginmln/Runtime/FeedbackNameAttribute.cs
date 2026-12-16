using System;

namespace MLNFeedbacks
{
    // Nom et famille d'un feedback dans les cases du Feedback Player.
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class FeedbackNameAttribute : Attribute
    {
        public string Name { get; }
        public string Family { get; }

        public FeedbackNameAttribute(string name, string family = null)
        {
            Name = name;
            Family = family;
        }
    }
}
