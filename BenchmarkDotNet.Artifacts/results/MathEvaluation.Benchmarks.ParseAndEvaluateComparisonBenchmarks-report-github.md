```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
11th Gen Intel Core i7-11800H 2.30GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31.77 GB Total, 13.54 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  Job-GVKUBM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  Job-IHFIKV : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
| Method                 | Runtime   | Mean           | Ratio    | Rank | Gen0   | Gen1   | Allocated | 
|----------------------- |---------- |---------------:|---------:|-----:|-------:|-------:|----------:|
| MathEvaluator          | .NET 10.0 |       736.4 ns |     1.00 |    1 | 0.0234 | 0.0010 |     896 B | 
| NTDLS.ExpressionParser | .NET 10.0 |     1,006.7 ns |     1.37 |    2 | 0.0313 |      - |    1208 B | 
| NCalc                  | .NET 10.0 |     2,339.3 ns |     3.18 |    3 | 0.0508 |      - |    2000 B | 
| xFunc                  | .NET 10.0 |     2,419.8 ns |     3.29 |    3 | 0.0508 |      - |    1960 B | 
| NoStringEvaluating     | .NET 10.0 |    19,094.5 ns |    25.94 |    4 | 0.0625 |      - |    3152 B | 
| CalcExpr.NET           | .NET 10.0 |   346,137.2 ns |   470.22 |    5 | 9.0000 |      - |  339250 B | 
| Jace                   | .NET 10.0 | 1,369,268.5 ns | 1,860.11 |    6 |      - |      - |   27836 B | 
| Flee                   | .NET 10.0 | 3,436,850.4 ns | 4,668.86 |    7 | 2.0000 |      - |  107630 B | 
|                        |           |                |          |      |        |        |           | 
| MathEvaluator          | .NET 11.0 |       702.1 ns |     1.00 |    1 | 0.0244 |      - |     920 B | 
| NTDLS.ExpressionParser | .NET 11.0 |       864.2 ns |     1.23 |    2 | 0.0313 |      - |    1208 B | 
| NCalc                  | .NET 11.0 |     2,274.7 ns |     3.24 |    3 | 0.0508 |      - |    2000 B | 
| xFunc                  | .NET 11.0 |     2,363.3 ns |     3.37 |    4 | 0.0508 |      - |    1960 B | 
| NoStringEvaluating     | .NET 11.0 |    18,508.0 ns |    26.36 |    5 | 0.0625 |      - |    3152 B | 
| CalcExpr.NET           | .NET 11.0 |   325,333.1 ns |   463.39 |    6 | 9.0000 |      - |  338146 B | 
| Jace                   | .NET 11.0 | 1,255,587.6 ns | 1,788.42 |    7 |      - |      - |   27740 B | 
| Flee                   | .NET 11.0 | 3,361,408.4 ns | 4,787.88 |    8 | 2.0000 |      - |  107731 B | 
