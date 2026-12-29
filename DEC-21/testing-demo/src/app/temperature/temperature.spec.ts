import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Temperature } from './temperature';

describe('Temperature', () => {
  let component: Temperature;
  let fixture: ComponentFixture<Temperature>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Temperature],
    }).compileComponents();

    fixture = TestBed.createComponent(Temperature);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('check intial temperature',()=>{
    expect(component.temp()).toBe(24);
  });

  it('Call increase()',()=>{
    expect(component.increase()).toBe(25);
  })

  it('Call decrease()',()=>{
    expect(component.decrease()).toBe(23);
  });

  it('increase twice ans reset',()=>{
    component.increase();
    component.increase();
    expect(component.reset()).toBe(24);
  });

  it('increase when temperature is 30',()=>{
    component.setTemp(30);
    expect(component.increase()).toBe('Remains 30')
  });

  it('deccrease when temperature is 30',()=>{
    component.setTemp(16);
    expect(component.decrease()).toBe('Remains 16')
  });

  
});
