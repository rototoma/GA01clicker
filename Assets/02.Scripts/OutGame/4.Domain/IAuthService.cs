public interface IAuthService
{
    // 로그인
    public AuthResult LogIn(Account account);

    // 회우ㅠㅓㄴ가입
    AuthResult Register(Account account);

    // 회원가입
    AuthResult LogOut(Account account);
}