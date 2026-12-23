using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace MapleBackEnd.Models.Validation;

/*
*ここには独自の検証アノテーションを記述していく。
*/

/// <summary>
/// 要素が全て正の数であるか
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PositiveElements : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if(value is null) return true;

        if(value is int[] intValues) return intValues.All(v => v == 0); 

        if(value is double[] doubleValues) return doubleValues.All(v => v == 0);

        return false;
    }
}

/// <summary>
/// 要素に重複がないか
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class DistinctElements : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if(value is null) return true;

        //列挙型でない、または文字列であるなら不正
        if (value is not IEnumerable values || value is string) return false;

        var hash = new HashSet<object?>();
        foreach(var item in values)
        {
            if (!hash.Add(item))
            {
                return false;
            }
        }
        
        return true;
    }
}
