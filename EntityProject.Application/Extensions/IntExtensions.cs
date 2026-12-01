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
