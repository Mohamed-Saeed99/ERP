import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PurchasesMainComponent } from './purchases-main.component';

describe('PurchasesMainComponent', () => {
  let component: PurchasesMainComponent;
  let fixture: ComponentFixture<PurchasesMainComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [PurchasesMainComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(PurchasesMainComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
