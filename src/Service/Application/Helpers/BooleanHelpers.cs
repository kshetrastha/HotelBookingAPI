namespace Application.Helpers;

public static class BooleanHelpers
{
    public static string ToyesNo(this bool value)
    {
        return value ? "Yes" : "No";
    }
}
