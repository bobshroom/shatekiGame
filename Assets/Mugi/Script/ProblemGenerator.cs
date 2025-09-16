using UnityEngine;

public static class ProblemGenerator
{
    public enum Operation { Add, Sub, Mul, Div }

    [System.Serializable]
    public class DifficultyProfile
    {
        [Header("表示名")]
        public string displayName = "Custom";

        [Header("演算の重み")]
        public int weightAdd = 5;   // ＋
        public int weightSub = 4;   // -
        public int weightMul = 3;   // x
        public int weightDiv = 2;   // ÷

        [Header("桁数設定（各項 a,b の桁数範囲）")]
        [Min(1)] public int minDigits = 1;    // 1桁=1, 2桁=2...
        [Min(1)] public int maxDigits = 1;

        [Header("出題ルール")]
        public bool avoidNegativeSub = true;     // 引き算は負を避ける
        public bool forceDivisible = true;       // 割り算は必ず整数解に
        public bool includeZero = false;         // 0を含める（桁数1のときのみ有効にするなど好みで）
    }

    public struct Problem
    {
        public int a, b;
        public Operation op;
        public int answer;
        public string text;
    }

    public static Problem Generate(DifficultyProfile p)
    {
        // 1) 演算を重み付きで選ぶ
        Operation op = PickOperation(p);

        // 2) 桁数→値範囲へ
        int a = 0, b = 0, ans = 0;
        switch (op)
        {
            case Operation.Add:
                (a, b) = TwoOperands(p);
                ans = a + b;
                break;

            case Operation.Sub:
                (a, b) = TwoOperands(p);
                if (p.avoidNegativeSub && a < b) (a, b) = (b, a); // マイナス回避
                ans = a - b;
                break;

            case Operation.Mul:
                (a, b) = TwoOperands(p);
                ans = a * b;
                break;

            case Operation.Div:
                if (p.forceDivisible)
                {
                    // b*k ÷ b = k 形式で必ず割り切れる問題を作る
                    b = RandomInDigits(p);
                    // 0除算防止
                    while (b == 0) b = RandomInDigits(p);

                    int k = RandomInDigits(p);
                    // k==0 の場合の扱い（お好みで調整）
                    if (k == 0) k = 1;

                    a = b * k;
                    ans = k;
                }
                else
                {
                    (a, b) = TwoOperands(p);
                    while (b == 0) b = RandomInDigits(p);
                    // 整数でなくてもOK（答えは小数にしたくないなら forceDivisible を使う）
                    ans = a / b; // 使わないならここを変更
                }
                break;
        }

        string sym = op == Operation.Add ? "+" :
                     op == Operation.Sub ? "-" :
                     op == Operation.Mul ? "×" : "÷";

        return new Problem
        {
            a = a,
            b = b,
            op = op,
            answer = ans,
            text = $"{a} {sym} {b} = ?"
        };
    }

    private static Operation PickOperation(DifficultyProfile p)
    {
        int wAdd = Mathf.Max(0, p.weightAdd);
        int wSub = Mathf.Max(0, p.weightSub);
        int wMul = Mathf.Max(0, p.weightMul);
        int wDiv = Mathf.Max(0, p.weightDiv);
        int sum = wAdd + wSub + wMul + wDiv;
        if (sum == 0) return Operation.Add;

        int r = Random.Range(0, sum);
        if (r < wAdd) return Operation.Add; r -= wAdd;
        if (r < wSub) return Operation.Sub; r -= wSub;
        if (r < wMul) return Operation.Mul; r -= wMul;
        return Operation.Div;
    }

    private static (int, int) TwoOperands(DifficultyProfile p)
    {
        int a = RandomInDigits(p);
        int b = RandomInDigits(p);
        return (a, b);
    }

    private static int RandomInDigits(DifficultyProfile p)
    {
        int minD = Mathf.Min(p.minDigits, p.maxDigits);
        int maxD = Mathf.Max(p.minDigits, p.maxDigits);

        int digits = Random.Range(minD, maxD + 1);
        if (digits <= 1)
        {
            int min = p.includeZero ? 0 : 1;
            int max = 9;
            return Random.Range(min, max + 1);
        }

        int powMin = Pow10(digits - 1);
        int powMax = Pow10(digits) - 1;
        return Random.Range(powMin, powMax + 1);
    }

    private static int Pow10(int e)
    {
        int v = 1;
        for (int i = 0; i < e; i++) v *= 10;
        return v;
    }
}
