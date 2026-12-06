```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10075)
11th Gen Intel Core i7-11800H 2.30GHz, 1 CPU, 16 logical and 8 physical cores
Memory: 31.77 GB Total, 13.54 GB Available
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  Job-WNYEYB : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  Job-ZJTCNP : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  Job-KJBBEV : .NET 10.0.15, X64 NativeAOT x86-64-v4

IterationCount=10  WarmupCount=3  

```
| Method                                                       | Runtime        | Mean       | Error    | StdDev   | Gen0   | Gen1   | Gen2   | Allocated |
|------------------------------------------------------------- |--------------- |-----------:|---------:|---------:|-------:|-------:|-------:|----------:|
| &#39;MathEvaluator: &quot;Sin(pi/6) + Cos(pi/3)&quot;&#39;                     | .NET 10.0      |   370.8 ns |  4.76 ns |  2.84 ns | 0.0029 |      - |      - |     112 B |
| &#39;MathEvaluator: &quot;Sin(a) + Cos(b)&quot;&#39;                           | .NET 10.0      |   380.7 ns | 11.18 ns |  7.39 ns | 0.0205 | 0.0010 | 0.0010 |     736 B |
| &#39;MathEvaluator: &quot;A or not B and (C or B)&quot;&#39;                   | .NET 10.0      |   467.4 ns | 18.07 ns | 11.95 ns | 0.0257 | 0.0019 | 0.0019 |     896 B |
| &#39;MathEvaluator: &quot;A != B &amp;&amp; !C ^ -2.9 &gt;= -12.9 + 0.1 / 0.01&quot;&#39; | .NET 10.0      |   850.1 ns |  8.94 ns |  5.91 ns | 0.0324 |      - |      - |     896 B |
| &#39;MathEvaluator: &quot;Sin(pi/6) + Cos(pi/3)&quot;&#39;                     | .NET 11.0      |   361.4 ns |  3.60 ns |  2.14 ns | 0.0033 |      - |      - |     136 B |
| &#39;MathEvaluator: &quot;Sin(a) + Cos(b)&quot;&#39;                           | .NET 11.0      |   376.6 ns |  3.53 ns |  2.10 ns | 0.0248 | 0.0010 | 0.0010 |     760 B |
| &#39;MathEvaluator: &quot;A or not B and (C or B)&quot;&#39;                   | .NET 11.0      |   489.6 ns | 25.73 ns | 17.02 ns | 0.0253 | 0.0010 | 0.0010 |     920 B |
| &#39;MathEvaluator: &quot;A != B &amp;&amp; !C ^ -2.9 &gt;= -12.9 + 0.1 / 0.01&quot;&#39; | .NET 11.0      |   860.3 ns | 21.77 ns | 14.40 ns | 0.0286 | 0.0019 | 0.0019 |     920 B |
| &#39;MathEvaluator: &quot;Sin(pi/6) + Cos(pi/3)&quot;&#39;                     | NativeAOT 10.0 |   442.8 ns |  5.91 ns |  3.91 ns | 0.0029 |      - |      - |     112 B |
| &#39;MathEvaluator: &quot;Sin(a) + Cos(b)&quot;&#39;                           | NativeAOT 10.0 |   503.9 ns | 12.28 ns |  8.12 ns | 0.0191 |      - |      - |     736 B |
| &#39;MathEvaluator: &quot;A or not B and (C or B)&quot;&#39;                   | NativeAOT 10.0 |   653.9 ns |  7.26 ns |  4.80 ns | 0.0238 |      - |      - |     896 B |
| &#39;MathEvaluator: &quot;A != B &amp;&amp; !C ^ -2.9 &gt;= -12.9 + 0.1 / 0.01&quot;&#39; | NativeAOT 10.0 | 1,084.8 ns | 19.14 ns | 12.66 ns | 0.0229 |      - |      - |     896 B |
