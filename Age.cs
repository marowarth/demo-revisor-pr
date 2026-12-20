public class Age
{
    public bool ValidateAge(int age)
    {
        return age >= 18;
    }
    public bool ValidateChildAge(int age)
    {
        return age >= 2 && age <= 13;
    }
}
