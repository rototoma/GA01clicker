public interface IAuthService
{
    // 로그인
    AuthResult LogIn(Account account);

    // 회우ㅠㅓㄴ가입
    AuthResult Register(Account account);

    // 로그아웃
    AuthResult LogOut(Account account);
}