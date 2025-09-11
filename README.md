# ArraySumModifiersTask

A C# console application designed to explore and compare the performance of different parameter modifiers (`ref`, `out`, `in`, `params`) when summing large arrays, with timing measurements using `Stopwatch`.

## How to Run
1. Clone the repository: `git clone https://github.com/AwaIIenceCode/ArraySumModifiersTask.git`
2. Open in Visual Studio or Rider.
3. Build and run the project.
4. Observe the console output showing cycle times, total time, average execution time, and final sums for each method.

## Features
- Generates a random array of 10,000,000 integers (range: -1 to 100).
- Implements four methods to sum the array:
  - `SumRef` using `ref` to modify the array.
  - `SumOut` using `out` to return the sum.
  - `SumIn` using `in` for read-only optimization.
  - `SumParams` using `params` for variable arguments.
- Measures execution time for 5 cycles per method with `Stopwatch`.
- Displays detailed performance metrics and final sums.

## About
This project is a learning exercise to understand C# parameter modifiers, their impact on performance, and how to benchmark code. The array size (10M elements) is chosen to test performance on a system with sufficient RAM (e.g., 16GB).

## Future Work
- Add memory usage profiling.
- Implement unit tests for edge cases.
- Extend with larger datasets or different data types (e.g., `struct`).
- Include a comparison chart of execution times.

## Notes
- Requires a 64-bit system to handle the 10M integer array (approximately 40MB).
- Test with smaller arrays (e.g., 100,000) if memory issues arise.
