import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OfComponent } from './of-component';

describe('OfComponent', () => {
  let component: OfComponent;
  let fixture: ComponentFixture<OfComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OfComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(OfComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
