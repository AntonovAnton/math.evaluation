```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
11th Gen Intel Core i7-11800H 2.30GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31.77 GB Total, 13.54 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  Job-GVKUBM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  Job-IHFIKV : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Alloc Ratio=NA  

```
| Method                               | Runtime   | Mean       | Ratio  | Rank | Gen0   | Gen1   | Gen2   | Allocated | 
|------------------------------------- |---------- |-----------:|-------:|-----:|-------:|-------:|-------:|----------:|
| MathEvaluator                        | .NET 10.0 |   1.808 ns |   1.00 |    1 |      - |      - |      - |         - | 
| NCalc.LambdaCompilation              | .NET 10.0 |   1.809 ns |   1.00 |    1 |      - |      - |      - |         - | 
| MathEvaluator.FastExpressionCompiler | .NET 10.0 |   1.826 ns |   1.01 |    1 |      - |      - |      - |         - | 
| NTDLS.ExpressionParser               | .NET 10.0 |  57.155 ns |  31.61 |    2 |      - |      - |      - |         - | 
| Flee                                 | .NET 10.0 |  90.181 ns |  49.88 |    3 |      - |      - |      - |         - | 
| NoStringEvaluating                   | .NET 10.0 | 142.089 ns |  78.58 |    4 |      - |      - |      - |         - | 
| Jace                                 | .NET 10.0 | 198.359 ns | 109.70 |    5 | 0.0339 |      - |      - |     624 B | 
| xFunc                                | .NET 10.0 | 202.031 ns | 111.73 |    5 | 0.0093 | 0.0005 | 0.0005 |    1056 B | 
| CalcExpr.NET                         | .NET 10.0 | 354.506 ns | 196.06 |    6 | 0.0190 |      - |      - |     720 B | 
| NCalc                                | .NET 10.0 | 436.743 ns | 241.54 |    7 | 0.0078 |      - |      - |     296 B | 
|                                      |           |            |        |      |        |        |        |           | 
| MathEvaluator                        | .NET 11.0 |   1.806 ns |   1.00 |    1 |      - |      - |      - |         - | 
| MathEvaluator.FastExpressionCompiler | .NET 11.0 |   1.810 ns |   1.00 |    1 |      - |      - |      - |         - | 
| NCalc.LambdaCompilation              | .NET 11.0 |   1.813 ns |   1.00 |    1 |      - |      - |      - |         - | 
| NTDLS.ExpressionParser               | .NET 11.0 |  54.062 ns |  29.94 |    2 |      - |      - |      - |         - | 
| Flee                                 | .NET 11.0 |  91.243 ns |  50.53 |    3 |      - |      - |      - |         - | 
| NoStringEvaluating                   | .NET 11.0 | 143.313 ns |  79.37 |    4 |      - |      - |      - |         - | 
| Jace                                 | .NET 11.0 | 185.562 ns | 102.77 |    5 | 0.0332 | 0.0002 | 0.0002 |     624 B | 
| xFunc                                | .NET 11.0 | 194.190 ns | 107.55 |    5 | 0.0107 | 0.0005 | 0.0005 |     288 B | 
| CalcExpr.NET                         | .NET 11.0 | 339.387 ns | 187.97 |    6 | 0.0200 | 0.0010 | 0.0010 |     720 B | 
| NCalc                                | .NET 11.0 | 424.997 ns | 235.38 |    7 | 0.0078 |      - |      - |     296 B | 
