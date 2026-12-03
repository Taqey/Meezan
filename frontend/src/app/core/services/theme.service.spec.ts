import { TestBed } from '@angular/core/testing';
import { ThemeService } from './theme.service';

describe('ThemeService', () => {
  let service: ThemeService;

  beforeEach(() => {
    localStorage.removeItem('meezan_theme');
    document.documentElement.removeAttribute('data-theme');
    TestBed.configureTestingModule({});
    service = TestBed.inject(ThemeService);
  });

  afterEach(() => {
    localStorage.removeItem('meezan_theme');
    document.documentElement.removeAttribute('data-theme');
  });

  it('should be created and apply data-theme to documentElement', () => {
    expect(service).toBeTruthy();
    expect(document.documentElement.getAttribute('data-theme')).toBe(service.theme());
  });

  it('should toggle between light and dark and persist to localStorage', () => {
    service.setTheme('light');
    expect(document.documentElement.getAttribute('data-theme')).toBe('light');

    service.toggle();
    expect(service.theme()).toBe('dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    expect(localStorage.getItem('meezan_theme')).toBe('dark');
  });
});
