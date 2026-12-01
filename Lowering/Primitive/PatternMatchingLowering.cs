using System.Runtime.CompilerServices;

namespace Lowering.Primitive;

public class PatternMatchingLowering
{
    public abstract record Shape;
    record Circle(double Radius) : Shape;
    record Rect(double W, double H) : Shape;
    
    public string Code1(Shape s) => s switch 
    {
        Circle { Radius: 0 } => "point",
        Circle c => $"circle {c.Radius}",
        Rect { W: var w, H: var h } when w == h => "square",
        Rect => "rectangle",
        _ => "unknown" 
    };
    public string Lowering1(Shape s)
    {
        if (s is Circle c) // type checking ONE TIME
        {
            if (c.Radius == 0) return "point";
            return $"circle {c.Radius}";
        }
        if (s is Rect r)
        {
            double w = r.W, h = r.H;
            if (w == h) return "square";
            return "rectangle";
        }
        return "unknown";
    }
    
    
    public string Code2(int score) => score switch
    {
        < 0 or > 100 => throw new ArgumentOutOfRangeException(nameof(score)),
        >= 90 => "A",
        >= 75 => "B",
        >= 60 => "C",
        _ => "F"
    };

    public string Lowering2(int score) // Builds a binary search tree because the intervals in a switch statement are non-overlapping.
    {
        if (score >= 75)
        {
            if (score <= 100)
            {
                if (score >= 90)
                {
                    return "A";
                }
                return "B";
            }
        }
        else if (score >= 0)
        {
            if (score >= 60)
            {
                return "C";
            }
            return "F";
        }
        
        throw new ArgumentOutOfRangeException("score");
    }
    
    public int Code3(string num) => num switch
    {
        "1" => 1,
        "2" => 2,
        "3" => 3, 
        "31" => 4,
        "123" => 1,
        "1234" => 2,
        "12345" => 3
    };

    public int Lowering3(string num)
    {
        uint num2 = HashCalcCode3.ComputeStringHash(num);
        if (num2 <= 923577301)
        {
            if (num2 != 873244444)
            {
                if (num2 != 906799682)
                {
                    if (num2 == 923577301 && num == "2")
                    {
                        return 2;
                    }
                }
                else if (num == "3")
                {
                    return 3;
                }
            }
            else if (num == "1")
            {
                return 1;
            }
        }
        else if (num2 <= 1916298011)
        {
            if (num2 != 1136836824)
            {
                if (num2 == 1916298011 && num == "123")
                {
                    return 1;
                }
            }
            else if (num == "12345")
            {
                return 3;
            }
        }
        else if (num2 != 2297451273u)
        {
            if (num2 == 4257489661u && num == "1234")
            {
                return 2;
            }
        }
        else if (num == "31")
        {
            return 4;
        }
        HashCalcCode3.ThrowSwitchExpressionException(num);
        int result = default(int);
        return result;
    }
    private class HashCalcCode3
    {
        public static uint ComputeStringHash(string s)
        {
            uint num = default(uint);
            if (s != null)
            {
                num = 2166136261u;
                int num2 = 0;
                while (num2 < s.Length)
                {
                    num = (s[num2] ^ num) * 16777619;
                    num2++;
                }
            }
            return num;
        }

        public static void ThrowSwitchExpressionException(object unmatchedValue)
        {
            throw new SwitchExpressionException(unmatchedValue);
        }
    }

    public int Code4(int[] data) => data switch
    {
        [] => 0,
        [var single] => single,
        [var first, .. var rest] => first + rest.Sum(),
    };
    
    private static int Lowering4(int[] data)
    {
        if (data != null)
        {
            int num = data.Length;
            if (num != 0)
            {
                if (num == 1)
                {
                    return data[0];
                }
                int num2 = data[0];
                int[] subArray = RuntimeHelpers.GetSubArray(data, new Range(new Index(1), new Index(0, true)));
                int num3 = num2;
                return num3 + Enumerable.Sum(subArray);
            }
            return 0;
        }
        SwitchExpressionExceptionCode4.ThrowSwitchExpressionException(data);
        int result = default(int);
        return result;
    }

    private class SwitchExpressionExceptionCode4
    {
        public static void ThrowSwitchExpressionException(object unmatchedValue)
        {
            throw new SwitchExpressionException(unmatchedValue);
        }
    }
}