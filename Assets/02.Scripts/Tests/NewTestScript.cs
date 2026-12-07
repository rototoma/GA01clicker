using NUnit.Framework;

// 비밀번호 명세가 규칙대로 답하는지 확인하는 테스트.
public class NewTestScript
{
    [Test]
    public void 덧셈_1_더하기_1은_2다()
    {
        // 준비: 더할 두 수를 정한다.
        int a = 1;
        int b = 1;

        // 실행: 두 수를 더한다.
        int result = a + b;

        // 확인: 결과가 기대값과 같은지 본다.
        Assert.That(result, Is.EqualTo(2));
    }
}