import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FinanceApprovalsComponent } from './finance-approvals.component';

describe('FinanceApprovalsComponent', () => {
  let component: FinanceApprovalsComponent;
  let fixture: ComponentFixture<FinanceApprovalsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FinanceApprovalsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(FinanceApprovalsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
