import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { DecisionsHubComponent } from './decisions-hub.component';

describe('DecisionsHubComponent', () => {
  let fixture: ComponentFixture<DecisionsHubComponent>;
  let component: DecisionsHubComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DecisionsHubComponent],
      providers: [provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(DecisionsHubComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create and compute financing values', () => {
    expect(component).toBeTruthy();
    expect(component.monthlyInstallment).toBeGreaterThan(0);
    expect(component.totalInstallmentPaid).toBeGreaterThan(component.assetPrice);
  });

  it('should switch tabs and compute persona allocations summing to 100%', () => {
    component.setTab('realestate');
    expect(component.activeTab).toBe('realestate');
    expect(component.futurePropertyValue).toBeGreaterThan(component.propertyPrice);

    component.setTab('persona');
    const p = component.computedPersona;
    expect(p.cashPct + p.fundsPct + p.stocksPct).toBe(100);
  });
});
