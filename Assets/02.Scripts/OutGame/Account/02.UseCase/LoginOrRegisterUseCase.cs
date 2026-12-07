public class LogInOrRegisterUseCase
{
    public AuthResult Execute(string email, string password)
    {
        // 두 글자로 Account를 만든다(규칙을 어기면 Account가 예외를 던진다).
        Account account = new Account(email, password);

        // 먼저 가입을 해 본다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        AuthResult result = AccountManager.Instance.Register(account);

        // 이미 가입된 이메일이면 같은 Account로 로그인한다.
        if (!result.IsSuccess && result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = AccountManager.Instance.LogIn(account);
        }

        // 결과를 그대로 돌려준다.
        return result;
    }
}