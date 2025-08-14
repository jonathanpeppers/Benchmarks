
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


| Method                 | Runtime   | Mean     | Error   | StdDev  | Ratio | Gen0   | Allocated | Alloc Ratio |
|----------------------- |---------- |---------:|--------:|--------:|------:|-------:|----------:|------------:|
| Type_GetType_Self      | .NET 10.0 | 473.0 ns | 2.37 ns | 2.22 ns |  0.79 | 0.0186 |     352 B |        1.02 |
| Type_GetType_Self      | .NET 9.0  | 601.5 ns | 4.86 ns | 4.54 ns |  1.00 | 0.0181 |     344 B |        1.00 |
|                        |           |          |         |         |       |        |           |             |
| Type_GetType_Guid      | .NET 10.0 | 518.8 ns | 5.11 ns | 4.78 ns |  0.83 | 0.0181 |     352 B |        1.02 |
| Type_GetType_Guid      | .NET 9.0  | 623.2 ns | 4.43 ns | 4.15 ns |  1.00 | 0.0181 |     344 B |        1.00 |
|                        |           |          |         |         |       |        |           |             |
| Type_GetType_WebClient | .NET 10.0 | 509.2 ns | 7.77 ns | 7.27 ns |  0.81 | 0.0191 |     360 B |        1.02 |
| Type_GetType_WebClient | .NET 9.0  | 625.6 ns | 3.68 ns | 3.44 ns |  1.00 | 0.0181 |     352 B |        1.00 |
*/

[Orderer (SummaryOrderPolicy.FastestToSlowest)]
[MemoryDiagnoser]
public class TypeGetType
{
    [Benchmark]
    public void Type_GetType_Self () =>
        Type.GetType ("Benchmarks.TypeGetType, Benchmarks");

    [Benchmark]
    public void Type_GetType_Guid () =>
        Type.GetType ("System.Guid, System.Private.CoreLib");

    [Benchmark]
    public void Type_GetType_WebClient () =>
        Type.GetType ("System.Net.WebClient, System.Net.WebClient");
}