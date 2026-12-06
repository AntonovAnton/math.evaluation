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
| Method                                                                           | Runtime   | Mean          | Error         | StdDev       | Gen0   | Gen1   | Gen2   | Allocated |
|--------------------------------------------------------------------------------- |---------- |--------------:|--------------:|-------------:|-------:|-------:|-------:|----------:|
| &#39;MathEvaluator evaluation: sin(a) * arctan(4i)/(1 - 6i)&#39;                         | .NET 10.0 |     658.32 ns |      7.468 ns |     4.444 ns | 0.0191 | 0.0010 | 0.0010 |         - |
| &#39;MathEvaluator compilation: sin(a) * arctan(4i)/(1 - 6i)&#39;                        | .NET 10.0 | 417,021.50 ns | 10,186.501 ns | 6,061.823 ns |      - |      - |      - |    8904 B |
| &#39;MathEvaluator.FastExpressionCompiler compilation: sin(a) * arctan(4i)/(1 - 6i)&#39; | .NET 10.0 |   7,157.08 ns |    139.153 ns |    82.808 ns | 0.2213 | 0.2136 |      - |    8439 B |
| &#39;MathEvaluator invoke fn(a)&#39;                                                     | .NET 10.0 |      67.32 ns |      1.185 ns |     0.705 ns | 0.0008 |      - |      - |      32 B |
| &#39;MathEvaluator evaluation: sin(a) * arctan(4i)/(1 - 6i)&#39;                         | .NET 11.0 |     636.82 ns |     33.107 ns |    19.701 ns | 0.0162 |      - |      - |     608 B |
| &#39;MathEvaluator compilation: sin(a) * arctan(4i)/(1 - 6i)&#39;                        | .NET 11.0 | 837,955.54 ns |  9,380.561 ns | 4,906.215 ns |      - |      - |      - |    8928 B |
| &#39;MathEvaluator.FastExpressionCompiler compilation: sin(a) * arctan(4i)/(1 - 6i)&#39; | .NET 11.0 |   7,057.41 ns |    159.941 ns |   105.791 ns | 0.2289 | 0.2213 |      - |    8647 B |
| &#39;MathEvaluator invoke fn(a)&#39;                                                     | .NET 11.0 |      67.96 ns |      1.042 ns |     0.689 ns | 0.0008 |      - |      - |      32 B |
