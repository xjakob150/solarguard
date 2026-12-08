import { DecimalPipe } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { EMPTY, catchError, combineLatest, map, switchMap, tap } from 'rxjs';
import { BenchmarkService } from '../../services/benchmark-service';
import { BenchmarkPeriod, BenchmarkResult } from '../../services/dtos/benchmark';
import { BENCHMARK_PERIODS } from '../../shared/constants/benchmark-periods';

@Component({
  selector: 'app-benchmark-card',
  imports: [DecimalPipe],
  templateUrl: './benchmark-card.html',
})
export class BenchmarkCard {
  readonly installationId = input.required<string>();
  protected readonly periods = BENCHMARK_PERIODS;
  protected readonly period = signal<BenchmarkPeriod>('mesec');
  protected readonly failed = signal(false);
  private readonly loaded = signal<{ id: string; period: BenchmarkPeriod; data: BenchmarkResult } | null>(null);
  private readonly service = inject(BenchmarkService);

  protected readonly result = computed(() => {
    const loaded = this.loaded();

    return loaded && loaded.id === this.installationId() && loaded.period === this.period() ? loaded.data : null;
  });

  constructor() {
    combineLatest([toObservable(this.installationId), toObservable(this.period)])
      .pipe(
        tap(() => this.failed.set(false)),
        switchMap(([id, period]) => this.load(id, period)),
        takeUntilDestroyed(),
      )
      .subscribe((loaded) => {
        this.loaded.set(loaded);
        this.failed.set(false);
      });
  }

  private load(id: string, period: BenchmarkPeriod) {
    return this.service.get(id, period).pipe(
      map((data) => ({ id, period, data })),
      catchError(() => {
        this.failed.set(true);

        return EMPTY;
      }),
    );
  }
}
