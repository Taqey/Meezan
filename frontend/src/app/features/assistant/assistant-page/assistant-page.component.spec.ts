import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { AssistantPageComponent } from './assistant-page.component';

describe('AssistantPageComponent', () => {
  let fixture: ComponentFixture<AssistantPageComponent>;
  let component: AssistantPageComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AssistantPageComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(AssistantPageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create and compute default journey values', () => {
    expect(component).toBeTruthy();
    expect(component.healthResult.Y).toBeGreaterThan(0);
    expect(component.invResult.skipped).toBeFalse();
  });

  it('should switch to dashboard on preset and support hands_off vs self_directed', () => {
    component.applyPreset(0);
    expect(component.step).toBe('dash');
    expect(component.inv.experienceMode).toBe('hands_off');

    component.setExperienceMode('self_directed');
    expect(component.fundMatches.length).toBe(0);
  });
});
