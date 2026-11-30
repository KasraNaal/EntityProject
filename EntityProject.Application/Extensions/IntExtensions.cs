using EntityProject.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EntityProject.Application.Extensions;

public static class IntExtensions
{
    public static bool IsPositive(this int number)
    {
        return number > 0;
    }

    public static bool IsNegetiveOrZero(this int number)
    {
        return number <= 0;
    }
}
