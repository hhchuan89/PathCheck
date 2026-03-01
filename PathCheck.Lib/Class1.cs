using System;

namespace PathCheck.Lib
{
    public static class PathUtil
    {
        public static bool IsSameOrSubdirectory(string s1, string s2)
        {
            if (!CheckAndNormalize(s1, out string p1)) return false;
            if (!CheckAndNormalize(s2, out string p2)) return false;

            if (p1 == "/") return true;
            if (p2 == p1) return true;

            return p2.StartsWith(p1 + "/", StringComparison.Ordinal);
        }

        private static bool CheckAndNormalize(string path, out string normalized)
        {
            normalized = string.Empty;

            if (string.IsNullOrWhiteSpace(path))
                return false;

            if (!path.StartsWith("/", StringComparison.Ordinal))
                return false;

            var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            normalized = parts.Length == 0 ? "/" : "/" + string.Join("/", parts);
            return true;
        }

    }
}
