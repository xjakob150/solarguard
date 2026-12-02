export type BenchmarkPeriod = 'dan' | 'teden' | 'mesec' | 'leto';

export interface BenchmarkResult {
  period: BenchmarkPeriod;
  ownKwhPerKw: number;
  groupAvgKwhPerKw: number | null;
  comparableCount: number;
  warning: string | null;
}
