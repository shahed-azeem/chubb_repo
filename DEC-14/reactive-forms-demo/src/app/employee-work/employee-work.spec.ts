import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EmployeeWork } from './employee-work';

describe('EmployeeWork', () => {
  let component: EmployeeWork;
  let fixture: ComponentFixture<EmployeeWork>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmployeeWork],
    }).compileComponents();

    fixture = TestBed.createComponent(EmployeeWork);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
