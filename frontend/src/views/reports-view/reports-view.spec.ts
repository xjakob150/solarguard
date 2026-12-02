import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ReportsView } from './reports-view';

const installation = (id: string, name: string) => ({ id, name, address: 'Cesta 1', ratedPowerKw: 5, latitude: 0, longitude: 0, installationDate: '2026-01-01', electricityPrice: null });

describe('ReportsView', () => {
  const setup = async (installations = [installation('a', 'Hiša Novak'), installation('b', 'Kmetija Kovač')]) => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(ReportsView);
    fixture.detectChanges();
    http.expectOne('/api/installations').flush(installations);
    await fixture.whenStable();
    fixture.detectChanges();

    return { fixture, http, el: fixture.nativeElement as HTMLElement };
  };

  it('loads systems and selects the first one by default', async () => {
    const { fixture } = await setup();

    expect(fixture.componentInstance['selectedId']()).toBe('a');
    expect(fixture.componentInstance['installations']().length).toBe(2);
  });

  it('shows an error and does not call the API when the date range is invalid', async () => {
    const { fixture, http } = await setup();
    fixture.componentInstance['setFrom']('2026-06-10');
    fixture.componentInstance['setTo']('2026-06-01');

    fixture.componentInstance['download']('csv');

    http.expectNone((req) => req.url.includes('/report'));
    expect(fixture.componentInstance['error']()).toContain('pred končnim');
  });

  it('downloads the report and triggers a file save', async () => {
    const createObjectURL = vi.spyOn(URL, 'createObjectURL').mockReturnValue('blob:mock');
    const revokeObjectURL = vi.spyOn(URL, 'revokeObjectURL').mockImplementation(() => undefined);
    const click = vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => undefined);
    const { fixture, http } = await setup();

    fixture.componentInstance['download']('pdf');

    const req = http.expectOne((r) => r.url === '/api/installations/a/report');
    expect(req.request.params.get('format')).toBe('pdf');
    req.flush(new Blob(['x']));

    expect(createObjectURL).toHaveBeenCalled();
    expect(click).toHaveBeenCalled();
    expect(revokeObjectURL).toHaveBeenCalled();
    expect(fixture.componentInstance['downloading']()).toBe(false);
  });

  it('shows an error when no systems exist', async () => {
    const { fixture } = await setup([]);

    fixture.componentInstance['download']('csv');

    expect(fixture.componentInstance['error']()).toBe('Izberite sistem.');
  });
});
