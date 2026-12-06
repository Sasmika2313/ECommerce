
import { TestBed } from '@angular/core/testing';
import { Home } from './home';
import { vi } from 'vitest';

describe('Home', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(Home);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should display welcome message', () => {
    const fixture = TestBed.createComponent(Home);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Welcome to E-Commerce!');
  });

  it('should display product name', () => {
    const fixture = TestBed.createComponent(Home);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Laptop');
  });

  it('should show product selection alert', () => {
    const fixture = TestBed.createComponent(Home);
    const alertSpy = vi.spyOn(window, 'alert');

    fixture.componentInstance.onProductSelected('Laptop');

    expect(alertSpy).toHaveBeenCalledWith('Laptop selected!');
    alertSpy.mockRestore();
  });
});
