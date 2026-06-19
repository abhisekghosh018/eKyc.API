namespace eKyc.API.CustomException
{
    public class UserAlreadyExistsException : Exception
    {
        public UserAlreadyExistsException(string email) : base($"A user with the email '{email}' already exists.") { }
    }
}
