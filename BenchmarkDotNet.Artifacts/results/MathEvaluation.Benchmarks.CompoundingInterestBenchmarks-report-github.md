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
| Method                                                       | Runtime   | Mean         | Error        | StdDev       | Gen0   | Gen1   | Gen2   | Allocated |
|------------------------------------------------------------- |---------- |-------------:|-------------:|-------------:|-------:|-------:|-------:|----------:|
| &#39;MathEvaluator evaluation&#39;                                   | .NET 10.0 |    803.69 ns |    17.031 ns |    10.135 ns | 0.0410 | 0.0019 | 0.0019 |    1456 B |
| &#39;MathEvaluator compilation&#39;                                  | .NET 10.0 | 93,109.74 ns |   922.485 ns |   482.477 ns | 0.2441 | 0.1221 |      - |    7509 B |
| &#39;MathEvaluator.FastExpressionCompiler compilation&#39;           | .NET 10.0 |  5,447.48 ns |    73.107 ns |    43.505 ns | 0.1602 | 0.1526 |      - |    5952 B |
| &#39;MathEvaluator invoke fn(P, r, n, d)&#39;                        | .NET 10.0 |     23.30 ns |     0.349 ns |     0.231 ns | 0.0013 | 0.0001 | 0.0001 |         - |
| &#39;MathEvaluator.FastExpressionCompiler invoke fn(P, r, n, d)&#39; | .NET 10.0 |     24.35 ns |     0.367 ns |     0.192 ns | 0.0014 | 0.0001 | 0.0001 |     133 B |
| &#39;MathEvaluator evaluation&#39;                                   | .NET 11.0 |    820.86 ns |    44.063 ns |    26.221 ns | 0.0410 | 0.0019 | 0.0019 |    1480 B |
| &#39;MathEvaluator compilation&#39;                                  | .NET 11.0 | 88,913.36 ns | 1,784.614 ns | 1,180.412 ns | 0.2441 | 0.1221 |      - |    7649 B |
| &#39;MathEvaluator.FastExpressionCompiler compilation&#39;           | .NET 11.0 |  5,504.18 ns |   127.154 ns |    75.667 ns | 0.1602 | 0.1526 |      - |    5960 B |
| &#39;MathEvaluator invoke fn(P, r, n, d)&#39;                        | .NET 11.0 |     25.56 ns |     0.786 ns |     0.468 ns | 0.0010 |      - |      - |      40 B |
| &#39;MathEvaluator.FastExpressionCompiler invoke fn(P, r, n, d)&#39; | .NET 11.0 |     25.19 ns |     0.900 ns |     0.535 ns | 0.0010 |      - |      - |      40 B |
