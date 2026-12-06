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
| Method                                                                                    | Runtime   | Mean           | Error          | StdDev        | Gen0   | Gen1   | Allocated |
|------------------------------------------------------------------------------------------ |---------- |---------------:|---------------:|--------------:|-------:|-------:|----------:|
| &#39;MathEvaluator: Compile &quot;priceSync(x) * qty + taxSync(priceSync(x))&quot;&#39;                     | .NET 10.0 | 187,540.137 ns |  2,005.0364 ns | 1,193.1650 ns |      - |      - |    8000 B |
| &#39;MathEvaluator: CompileAsyncFunc &quot;price(x) * qty + tax(price(x))&quot;&#39;                        | .NET 10.0 | 955,320.996 ns |  8,482.7006 ns | 5,610.7812 ns |      - |      - |   30690 B |
| &#39;MathEvaluator.FastExpressionCompiler: CompileAsyncFunc &quot;price(x) * qty + tax(price(x))&quot;&#39; | .NET 10.0 |  21,928.907 ns |    350.7758 ns |   232.0164 ns | 0.3967 | 0.3662 |   15292 B |
| &#39;MathEvaluator: fn(variables), sync functions&#39;                                            | .NET 10.0 |       7.245 ns |      0.0528 ns |     0.0276 ns |      - |      - |         - |
| &#39;MathEvaluator: await fn(variables), completed async functions&#39;                           | .NET 10.0 |   1,819.307 ns |     20.5747 ns |    12.2437 ns | 0.0114 |      - |     464 B |
| &#39;MathEvaluator: await fn(variables), yielding async functions&#39;                            | .NET 10.0 |   3,352.928 ns |     55.0683 ns |    36.4243 ns | 0.0191 |      - |     829 B |
| &#39;MathEvaluator: Compile &quot;priceSync(x) * qty + taxSync(priceSync(x))&quot;&#39;                     | .NET 11.0 | 177,496.883 ns |  2,019.0919 ns | 1,201.5292 ns |      - |      - |    8024 B |
| &#39;MathEvaluator: CompileAsyncFunc &quot;price(x) * qty + tax(price(x))&quot;&#39;                        | .NET 11.0 | 962,275.254 ns | 10,125.3899 ns | 6,697.3185 ns |      - |      - |   30738 B |
| &#39;MathEvaluator.FastExpressionCompiler: CompileAsyncFunc &quot;price(x) * qty + tax(price(x))&quot;&#39; | .NET 11.0 |  22,154.707 ns |    469.6398 ns |   279.4751 ns | 0.3967 | 0.3662 |   15348 B |
| &#39;MathEvaluator: fn(variables), sync functions&#39;                                            | .NET 11.0 |       7.443 ns |      0.2061 ns |     0.1363 ns |      - |      - |         - |
| &#39;MathEvaluator: await fn(variables), completed async functions&#39;                           | .NET 11.0 |   2,011.679 ns |      9.6702 ns |     5.0577 ns | 0.0114 |      - |     440 B |
| &#39;MathEvaluator: await fn(variables), yielding async functions&#39;                            | .NET 11.0 |   2,971.580 ns |     35.9404 ns |    21.3875 ns | 0.0191 |      - |     825 B |
