import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Installation } from '../../services/dtos/installation';
import { InstallationService } from '../../services/installation-service';
import { ReportFormat, ReportService } from '../../services/report-service';
import { errorText } from '../../shared/http/error-text';

function toDateInput(date: Date): string {
  return date.toISOString().slice(0, 10);
}

const DAYS_BACK = 29;
const MS_PER_DAY = 24 * 60 * 60 * 1000;

@Component({
  selector: 'app-reports-view',
  imports: [FormsModule],
  templateUrl: './reports-view.html',
})
export class ReportsView implements OnInit {
  protected readonly installations = signal<Installation[]>([]);
  protected readonly ready = signal(false);
  protected readonly selectedId = signal('');
  protected readonly from = signal(toDateInput(new Date(Date.now() - DAYS_BACK * MS_PER_DAY)));
  protected readonly to = signal(toDateInput(new Date()));
  protected readonly error = signal('');
  protected readonly downloading = signal(false);
  private readonly installationService = inject(InstallationService);
  private readonly reportService = inject(ReportService);

  ngOnInit() {
    this.installationService.getAll().subscribe({
      next: (installations) => {
        this.installations.set(installations);
        if (installations.length > 0)
          this.selectedId.set(installations[0].id);

        this.ready.set(true);
      },
      error: (e) => this.error.set(errorText(e)),
    });
  }

  protected setSelectedId(value: string) {
    this.selectedId.set(value);
  }

  protected setFrom(value: string) {
    this.from.set(value);
  }

  protected setTo(value: string) {
    this.to.set(value);
  }

  protected download(format: ReportFormat) {
    this.error.set('');
    if (!this.selectedId()) {
      this.error.set('Izberite sistem.');

      return;
    }

    if (this.from() > this.to()) {
      this.error.set('Začetni datum mora biti pred končnim.');

      return;
    }

    this.downloading.set(true);
    this.reportService.download(this.selectedId(), this.from(), this.to(), format).subscribe({
      next: (blob) => {
        this.downloading.set(false);
        this.triggerDownload(blob, format);
      },
      error: (e) => {
        this.downloading.set(false);
        this.error.set(errorText(e));
      },
    });
  }

  private triggerDownload(blob: Blob, format: ReportFormat) {
    const installation = this.installations().find((i) => i.id === this.selectedId());
    const fileName = `porocilo_${installation?.name ?? 'sistem'}_${this.from()}_${this.to()}.${format}`;
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
  }
}
