import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { BenchmarkResult } from '../../services/dtos/benchmark';
import { BenchmarkCard } from './benchmark-card';

const result = (overrides: Partial<BenchmarkResult> = {}): BenchmarkResult => ({
  period: 'mesec',
  ownKwhPerKw: 120.5,
  groupAvgKwhPerKw: 110.2,
  comparableCount: 5,
  warning: null,
  ...overrides,
});

describe('BenchmarkCard', () => {
  const setup = async (id = 'a') => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(BenchmarkCard);
    fixture.componentRef.setInput('installationId', id);
    fixture.detectChanges();
    TestBed.tick();

    return { http, fixture, el: fixture.nativeElement as HTMLElement };
  };

  const show = async (fixture: { whenStable(): Promise<unknown>; detectChanges(): void }) => {
    await fixture.whenStable();
    fixture.detectChanges();
  };

  it('shows the own value and the group average', async () => {
    const { http, fixture, el } = await setup();

    const req = http.expectOne((r) => r.url === '/api/installations/a/benchmark');
    expect(req.request.params.get('period')).toBe('mesec');
    req.flush(result());
    await show(fixture);

    expect(el.textContent).toContain('120.50 kWh/kW');
    expect(el.textContent).toContain('110.20 kWh/kW');
    expect(el.textContent).toContain('5');
  });

  it('shows the warning instead of amounts when there are too few comparable systems', async () => {
    const { http, fixture, el } = await setup();

    http.expectOne('/api/installations/a/benchmark?period=mesec').flush(result({ groupAvgKwhPerKw: null, comparableCount: 1, warning: 'Premalo primerljivih sistemov za zanesljivo primerjavo.' }));
    await show(fixture);

    expect(el.textContent).toContain('Premalo primerljivih sistemov');
    expect(el.textContent).not.toContain('kWh/kW');
  });

  it('reloads when the period changes', async () => {
    const { http, fixture, el } = await setup();
    http.expectOne('/api/installations/a/benchmark?period=mesec').flush(result());
    await show(fixture);

    [...el.querySelectorAll('button')].find((b) => b.textContent!.trim() === 'Leto')!.click();
    fixture.detectChanges();
    TestBed.tick();

    http.expectOne('/api/installations/a/benchmark?period=leto').flush(result({ period: 'leto', ownKwhPerKw: 900 }));
    await show(fixture);

    expect(el.textContent).toContain('900.00 kWh/kW');
  });

  it('says so when the load fails', async () => {
    const { http, fixture, el } = await setup();

    http.expectOne('/api/installations/a/benchmark?period=mesec').flush('x', { status: 500, statusText: 'Server Error' });
    await show(fixture);

    expect(el.textContent).toContain('Primerjave ni mogoče naložiti.');
  });
});
