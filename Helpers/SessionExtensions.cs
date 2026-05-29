using MicroLearnEnglishLMS.Constants;

namespace MicroLearnEnglishLMS.Helpers;

public static class SessionExtensions
{
    public static void SetUser(this ISession session, int userId, string username, string role)
    {
        session.SetInt32(SessionKeys.UserId, userId);
        session.SetString(SessionKeys.Username, username);
        session.SetString(SessionKeys.Role, role);
    }

    public static void ClearUser(this ISession session)
    {
        session.Remove(SessionKeys.UserId);
        session.Remove(SessionKeys.Username);
        session.Remove(SessionKeys.Role);
    }

    public static int? GetUserId(this ISession session) =>
        session.GetInt32(SessionKeys.UserId);

    public static string? GetUsername(this ISession session) =>
        session.GetString(SessionKeys.Username);

    public static string? GetRole(this ISession session) =>
        session.GetString(SessionKeys.Role);

    public static bool IsLoggedIn(this ISession session) =>
        session.GetUserId().HasValue;

    public static bool IsAdmin(this ISession session) =>
        session.GetRole() == Roles.Admin;
}
