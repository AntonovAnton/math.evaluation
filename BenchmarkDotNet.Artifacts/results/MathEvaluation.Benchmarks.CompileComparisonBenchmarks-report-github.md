```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
11th Gen Intel Core i7-11800H 2.30GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31.77 GB Total, 13.54 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  Job-GVKUBM : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  Job-IHFIKV : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4


```
| Method                               | Runtime   | FirstCall | Mean         | Ratio | Rank | Gen0   | Gen1   | Allocated | 
|------------------------------------- |---------- |---------- |-------------:|------:|-----:|-------:|-------:|----------:|
| MathEvaluator.FastExpressionCompiler | .NET 10.0 | False     |     5.386 μs |  0.05 |    1 | 0.1068 | 0.0992 |    4.1 KB | 
| NCalc.LambdaCompilation              | .NET 10.0 | False     |     6.635 μs |  0.06 |    2 | 0.0992 | 0.0916 |   3.92 KB | 
| Flee                                 | .NET 10.0 | False     |    73.904 μs |  0.64 |    3 | 2.8076 | 0.4883 | 105.04 KB | 
| MathEvaluator                        | .NET 10.0 | False     |   115.201 μs |  1.00 |    4 | 0.1221 |      - |   8.43 KB | 
| Jace                                 | .NET 10.0 | False     | 1,352.126 μs | 11.74 |    5 |      - |      - |  26.35 KB | 
|                                      |           |           |              |       |      |        |        |           | 
| MathEvaluator.FastExpressionCompiler | .NET 10.0 | True      |   109.420 μs |  0.95 |    1 |      - |      - |   4.08 KB | 
| NCalc.LambdaCompilation              | .NET 10.0 | True      |   113.506 μs |  0.99 |    2 |      - |      - |    3.9 KB | 
| MathEvaluator                        | .NET 10.0 | True      |   114.800 μs |  1.00 |    2 | 0.1221 |      - |   8.43 KB | 
| Jace                                 | .NET 10.0 | True      | 1,360.282 μs | 11.85 |    3 |      - |      - |  27.17 KB | 
| Flee                                 | .NET 10.0 | True      | 3,344.160 μs | 29.13 |    4 |      - |      - | 105.07 KB | 
|                                      |           |           |              |       |      |        |        |           | 
| MathEvaluator.FastExpressionCompiler | .NET 11.0 | False     |     5.199 μs |  0.05 |    1 | 0.1144 | 0.1068 |   4.13 KB | 
| NCalc.LambdaCompilation              | .NET 11.0 | False     |     6.756 μs |  0.06 |    2 | 0.1068 | 0.0992 |   3.93 KB | 
| Flee                                 | .NET 11.0 | False     |    71.851 μs |  0.67 |    3 | 2.9297 | 0.4883 | 105.15 KB | 
| MathEvaluator                        | .NET 11.0 | False     |   107.608 μs |  1.00 |    4 | 0.1221 |      - |   8.45 KB | 
| Jace                                 | .NET 11.0 | False     | 1,251.979 μs | 11.63 |    5 |      - |      - |  26.31 KB | 
|                                      |           |           |              |       |      |        |        |           | 
| MathEvaluator.FastExpressionCompiler | .NET 11.0 | True      |   102.643 μs |  0.96 |    1 |      - |      - |   4.11 KB | 
| NCalc.LambdaCompilation              | .NET 11.0 | True      |   106.168 μs |  0.99 |    2 |      - |      - |   3.91 KB | 
| MathEvaluator                        | .NET 11.0 | True      |   107.350 μs |  1.00 |    2 | 0.1221 |      - |   8.45 KB | 
| Jace                                 | .NET 11.0 | True      | 1,253.479 μs | 11.68 |    3 |      - |      - |  27.13 KB | 
| Flee                                 | .NET 11.0 | True      | 3,345.003 μs | 31.16 |    4 |      - |      - | 105.17 KB | 
