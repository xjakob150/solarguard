import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export type ReportFormat = 'pdf' | 'csv';

@Injectable({ providedIn: 'root' })
export class ReportService {
  private readonly http = inject(HttpClient);

  download(installationId: string, from: string, to: string, format: ReportFormat): Observable<Blob> {
    return this.http.get(`/api/installations/${installationId}/report`, {
      params: { from, to, format },
      responseType: 'blob',
    });
  }
}
