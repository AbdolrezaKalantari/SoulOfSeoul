using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.Common
{
    public static class ContactMessageSubjectExtensions
    {
        public static string ToPersian(this ContactMessageSubject subject) => subject switch
        {
            ContactMessageSubject.support => "پشتیبانی",
            ContactMessageSubject.Licensing => "لایسنس",
            ContactMessageSubject.Collaboration => "همکاری",
            ContactMessageSubject.Other => "سایر موارد",
            _ => "-"
        };
    }
}
