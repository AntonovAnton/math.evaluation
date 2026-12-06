```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
11th Gen Intel Core i7-11800H 2.30GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31.77 GB Total, 13.54 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  Job-WNYEYB : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  Job-ZJTCNP : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

IterationCount=10  WarmupCount=3  

```
| Method                                                            | Runtime   | Mean       | Error     | StdDev    | Gen0   | Gen1   | Allocated |
|------------------------------------------------------------------ |---------- |-----------:|----------:|----------:|-------:|-------:|----------:|
| &#39;MathEvaluator: &quot;A or not B and (C or B)&quot;&#39;                        | .NET 10.0 | 124.628 μs | 1.6453 μs | 1.0883 μs | 0.2441 |      - |  12.56 KB |
| &#39;MathEvaluator.FastExpressionCompiler: &quot;A or not B and (C or B)&quot;&#39; | .NET 10.0 |   7.031 μs | 0.0504 μs | 0.0300 μs | 0.1755 | 0.1678 |   6.46 KB |
| &#39;MathEvaluator: &quot;Sin(a) + Cos(b)&quot;&#39;                                | .NET 10.0 | 135.299 μs | 4.7432 μs | 3.1373 μs |      - |      - |   6.99 KB |
| &#39;MathEvaluator.FastExpressionCompiler: &quot;Sin(a) + Cos(b)&quot;&#39;         | .NET 10.0 |   3.761 μs | 0.0438 μs | 0.0261 μs | 0.0877 | 0.0839 |   3.19 KB |
| &#39;MathEvaluator: &quot;A or not B and (C or B)&quot;&#39;                        | .NET 11.0 | 121.582 μs | 1.7861 μs | 0.9341 μs | 0.2441 | 0.1221 |  12.59 KB |
| &#39;MathEvaluator.FastExpressionCompiler: &quot;A or not B and (C or B)&quot;&#39; | .NET 11.0 |   7.123 μs | 0.1658 μs | 0.1097 μs | 0.1755 | 0.1678 |   6.49 KB |
| &#39;MathEvaluator: &quot;Sin(a) + Cos(b)&quot;&#39;                                | .NET 11.0 | 124.872 μs | 1.2729 μs | 0.7575 μs |      - |      - |   7.02 KB |
| &#39;MathEvaluator.FastExpressionCompiler: &quot;Sin(a) + Cos(b)&quot;&#39;         | .NET 11.0 |   3.648 μs | 0.1688 μs | 0.1004 μs | 0.0877 | 0.0839 |   3.22 KB |
