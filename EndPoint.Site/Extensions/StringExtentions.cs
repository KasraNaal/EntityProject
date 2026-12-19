using System;

namespace EndPoint.Site.Extensions;

public static class StringExtentions
{
    public static string Format(this String str, params object[] args)
    {
        return String.Format(str, args);
    }
}