# mahmoudnasef178-C2-Shipments-and-Exams-Assignment

Assignment repo for assignment/1-21 ([C2] Shipments and Exams Assignment)

## Task 19: Benchmark

This task compares three ways to build shipment list text using BenchmarkDotNet:

- **StringConcat:** Builds the text using normal string concatenation.
- **Builder:** Uses `StringBuilder`.
- **BuilderWithCapacity:** Uses `StringBuilder` with an initial capacity.

### Benchmark Results

The following table shows the complete BenchmarkDotNet results:

| Method              | LineCount |            Mean |         Error |        StdDev | Ratio | RatioSD |       Gen0 |       Gen1 |       Gen2 |    Allocated | Alloc Ratio |
|---------------------|----------:|----------------:|--------------:|--------------:|------:|--------:|-----------:|-----------:|-----------:|-------------:|------------:|
| StringConcat        |        10 |        866.5 ns |      12.99 ns |      17.77 ns |  1.00 |    0.03 |     2.9440 |          0 |          0 |     12.02 KB |        1.00 |
| Builder             |        10 |        354.5 ns |       6.83 ns |       7.01 ns |  0.41 |    0.01 |     0.8416 |          0 |          0 |      3.44 KB |        0.29 |
| BuilderWithCapacity |        10 |        188.9 ns |       3.76 ns |       4.47 ns |  0.22 |    0.01 |     0.5968 |          0 |          0 |      2.44 KB |        0.20 |
| StringConcat        |       100 |     82,460.0 ns |   1,186.14 ns |   1,109.52 ns |  1.00 |    0.02 |   287.9639 |          0 |          0 |    1176.4 KB |        1.00 |
| Builder             |       100 |      2,237.0 ns |      36.80 ns |      30.73 ns |  0.03 |    0.00 |     6.5765 |          0 |          0 |     26.88 KB |        0.02 |
| BuilderWithCapacity |       100 |      2,036.0 ns |      25.76 ns |      22.83 ns |  0.02 |    0.00 |     5.7602 |          0 |          0 |     23.53 KB |        0.02 |
| StringConcat        |      1000 | 13,810,770.2 ns | 276,093.91 ns | 295,417.40 ns | 1.000 |    0.03 | 32593.7500 | 20500.0000 | 18687.5000 | 117240.34 KB |       1.000 |
| Builder             |      1000 |    104,520.1 ns |   1,782.91 ns |   1,667.74 ns | 0.008 |    0.00 |    36.9873 |    36.9873 |    36.9873 |    241.11 KB |       0.002 |
| BuilderWithCapacity |      1000 |    105,447.2 ns |   2,020.44 ns |   1,889.92 ns | 0.008 |    0.00 |    73.9746 |    73.9746 |    73.9746 |    234.49 KB |       0.002 |

### Ranking: 10 Lines

| Rank | Way                 |     Time |   Memory |   Gen0 | Gen1 | Gen2 |
|-----:|---------------------|---------:|---------:|-------:|-----:|-----:|
|    1 | BuilderWithCapacity | 188.9 ns |  2.44 KB | 0.5968 |    0 |    0 |
|    2 | Builder             | 354.5 ns |  3.44 KB | 0.8416 |    0 |    0 |
|    3 | StringConcat        | 866.5 ns | 12.02 KB | 2.9440 |    0 |    0 |

### Ranking: 100 Lines

| Rank | Way                 |      Time |    Memory |     Gen0 | Gen1 | Gen2 |
|-----:|---------------------|----------:|----------:|---------:|-----:|-----:|
|    1 | BuilderWithCapacity |  2,036 ns |  23.53 KB |   5.7602 |    0 |    0 |
|    2 | Builder             |  2,237 ns |  26.88 KB |   6.5765 |    0 |    0 |
|    3 | StringConcat        | 82,460 ns | 1176.4 KB | 287.9639 |    0 |    0 |

### Ranking: 1000 Lines

| Rank | Way                 |            Time |       Memory |       Gen0 |       Gen1 |       Gen2 |
|-----:|---------------------|----------------:|-------------:|-----------:|-----------:|-----------:|
|    1 | Builder             |    104,520.1 ns |    241.11 KB |    36.9873 |    36.9873 |    36.9873 |
|    2 | BuilderWithCapacity |    105,447.2 ns |    234.49 KB |    73.9746 |    73.9746 |    73.9746 |
|    3 | StringConcat        | 13,810,770.2 ns | 117240.34 KB | 32593.7500 | 20500.0000 | 18687.5000 |

### Winners

| Lines | Fastest             | Least memory        | Least GC            |
|------:|---------------------|---------------------|---------------------|
|    10 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
|   100 | BuilderWithCapacity | BuilderWithCapacity | BuilderWithCapacity |
|  1000 | Builder             | BuilderWithCapacity | Builder             |

### Questions and Answers

**1. With 1000 lines, which way is fastest, and how many times faster than A?**

Builder is the fastest, with an average time of 104,520.1 ns, compared to 13,810,770.2 ns for StringConcat.

Builder is approximately **132 times faster** than StringConcat.

**2. Which way uses the most memory and gives GC the most work? Why?**

StringConcat uses the most memory and creates the most garbage collection work.

This happens because strings are immutable in C#. Every concatenation creates a new string and copies the previous
content, causing many allocations.

**3. What is the difference between B and C? Why?**

Both methods use StringBuilder, but BuilderWithCapacity sets the expected capacity at the beginning.

This reduces the need for resizing and uses slightly less memory. In the 1000-line test, Builder was slightly faster,
while BuilderWithCapacity allocated less memory.

**4. Which way will you use in Task 09?**

I would use StringBuilder because it performs much better than normal string concatenation when building large text and
significantly reduces memory allocations.