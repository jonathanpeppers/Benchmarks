
using System.Collections.Concurrent;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Benchmarks;

/*
BenchmarkDotNet v0.15.2, Windows 11 (10.0.26100.4946/24H2/2024Update/HudsonValley)
Intel Core i9-14900KF 3.20GHz, 1 CPU, 32 logical and 24 physical cores
.NET SDK 10.0.100-preview.7.25380.108
  [Host]     : .NET 9.0.8 (9.0.825.36511), X64 RyuJIT AVX2
  Job-HFWDAV : .NET 10.0.0 (10.0.25.38108), X64 RyuJIT AVX2
  Job-NFJGQR : .NET 9.0.8 (9.0.825.36511), X64 RyuJIT AVX2


| Method                 | Runtime   | Mean       | Error    | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------------------- |---------- |-----------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| Type_GetType_Self      | .NET 10.0 | 1,299.3 ns | 25.89 ns | 24.22 ns |  0.88 |    0.02 | 0.0248 |     472 B |        1.02 |
| Type_GetType_Self      | .NET 9.0  | 1,468.7 ns | 19.38 ns | 25.87 ns |  1.00 |    0.02 | 0.0229 |     464 B |        1.00 |
|                        |           |            |          |          |       |         |        |           |             |
| Type_GetType_Guid      | .NET 10.0 |   503.4 ns |  9.10 ns |  7.11 ns |  0.83 |    0.02 | 0.0181 |     352 B |        1.02 |
| Type_GetType_Guid      | .NET 9.0  |   608.5 ns |  9.83 ns |  8.21 ns |  1.00 |    0.02 | 0.0181 |     344 B |        1.00 |
|                        |           |            |          |          |       |         |        |           |             |
| Type_GetType_WebClient | .NET 10.0 |   499.9 ns |  5.59 ns |  4.36 ns |  0.79 |    0.01 | 0.0191 |     360 B |        1.02 |
| Type_GetType_WebClient | .NET 9.0  |   633.2 ns |  8.84 ns |  8.27 ns |  1.00 |    0.02 | 0.0181 |     352 B |        1.00 |
*/

[Orderer (SummaryOrderPolicy.FastestToSlowest)]
[MemoryDiagnoser]
public class TypeGetType
{
    [Benchmark]
    public void Type_GetType_Self () =>
        Type.GetType ("Benchmarks.TypeGetType, Benchamarks");

    [Benchmark]
    public void Type_GetType_Guid () =>
        Type.GetType ("System.Guid, System.Private.CoreLib");

    [Benchmark]
    public void Type_GetType_WebClient () =>
        Type.GetType ("System.Net.WebClient, System.Net.WebClient");
}