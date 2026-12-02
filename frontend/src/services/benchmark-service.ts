import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { BenchmarkPeriod, BenchmarkResult } from './dtos/benchmark';

@Injectable({ providedIn: 'root' })
export class BenchmarkService {
  private readonly http = inject(HttpClient);

  get(installationId: string, period: BenchmarkPeriod): Observable<BenchmarkResult> {
    return this.http.get<BenchmarkResult>(`/api/installations/${installationId}/benchmark`, { params: { period } });
  }
}
