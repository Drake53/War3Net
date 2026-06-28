namespace War3Net.CodeAnalysis.Jass.Tests.Diagnostics
{
    public partial class JassSemanticDiagnosticsTests
    {
        [TestMethod]
        [DynamicData(nameof(GetIncompatibleOperandTypesTests), DynamicDataSourceType.Method)]
        public void TestIncompatibleOperandTypesDiagnostic(string markedCode, bool hasCascadingErrors = false)
        {
            DiagnosticAssert.ReportsDiagnostic(
                JassSemanticDiagnostics.IncompatibleOperandTypes.Id,
                markedCode,
                hasCascadingErrors);
        }

        private static IEnumerable<object?[]> GetIncompatibleOperandTypesTests()
        {
            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local integer x = [|""hello"" + 5|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean x = [|true - false|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local string x = [|""a"" * ""b""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local string x = [|""hello"" / 2|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean x = [|""hello"" < 5|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean x = [|1 and 2|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean x = [|""a"" or ""b""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function DoNothing takes nothing returns nothing
endfunction

function main takes nothing returns nothing
    local integer x = [|DoNothing() + 5|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|""abc"" < ""def""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|""abc"" > ""def""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|""abc"" <= ""def""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|""abc"" >= ""def""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|5 == ""hello""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|true == 5|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|""hello"" != false|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|3.14 > ""hello""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local boolean b = [|true < ""hello""|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local integer x = [|true + 1|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local integer x = [|5 - false|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local integer x = [|true * 2|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local integer x = [|10 / true|]
endfunction",
            };

            yield return new object[]
            {
                @"
function main takes nothing returns nothing
    local integer x = [|true + false|]
endfunction",
            };

            yield return new object[]
            {
                @"
type widget extends handle
type unit extends widget
type timer extends handle

function main takes nothing returns nothing
    local integer i
    local real r
    local string s
    local boolean b
    local widget w
    local unit u
    local timer t
    local code c

    set b = i == i
    set b = i == r
    set b = [|i == s|]
    set b = [|i == b|]
    set b = [|i == w|]
    set b = [|i == u|]
    set b = [|i == t|]
    set b = [|i == c|]
    set b = i == null

    set b = r == i
    set b = r == r
    set b = [|r == s|]
    set b = [|r == b|]
    set b = [|r == w|]
    set b = [|r == u|]
    set b = [|r == t|]
    set b = [|r == c|]
    set b = r == null

    set b = [|s == i|]
    set b = [|s == r|]
    set b = s == s
    set b = [|s == b|]
    set b = [|s == w|]
    set b = [|s == u|]
    set b = [|s == t|]
    set b = [|s == c|]
    set b = s == null

    set b = [|b == i|]
    set b = [|b == r|]
    set b = [|b == s|]
    set b = b == b
    set b = [|b == w|]
    set b = [|b == u|]
    set b = [|b == t|]
    set b = [|b == c|]
    set b = b == null

    set b = [|w == i|]
    set b = [|w == r|]
    set b = [|w == s|]
    set b = [|w == b|]
    set b = w == w
    set b = w == u
    set b = w == t
    set b = [|w == c|]
    set b = w == null

    set b = [|u == i|]
    set b = [|u == r|]
    set b = [|u == s|]
    set b = [|u == b|]
    set b = u == w
    set b = u == u
    set b = u == t
    set b = [|u == c|]
    set b = u == null

    set b = [|t == i|]
    set b = [|t == r|]
    set b = [|t == s|]
    set b = [|t == b|]
    set b = t == w
    set b = t == u
    set b = t == t
    set b = [|t == c|]
    set b = t == null

    set b = [|c == i|]
    set b = [|c == r|]
    set b = [|c == s|]
    set b = [|c == b|]
    set b = [|c == w|]
    set b = [|c == u|]
    set b = [|c == t|]
    set b = c == c
    set b = c == null

    set b = null == i
    set b = null == r
    set b = null == s
    set b = null == b
    set b = null == w
    set b = null == u
    set b = null == t
    set b = null == c
    set b = null == null
endfunction",
            };
        }
    }
}