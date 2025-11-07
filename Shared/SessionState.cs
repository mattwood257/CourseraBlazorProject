using EventEase.Models;

namespace EventEase.Shared
{
    public static class SessionState
    {
        public static RegistrationModel? RegisteredUser { get; set; }
        public static HashSet<string> AttendedEvents { get; set; } = new();
    }
}