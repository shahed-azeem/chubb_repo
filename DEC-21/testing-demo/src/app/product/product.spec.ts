import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Discount } from '../discount';
import { Product } from './product';
import { describe, expect, it, vi } from 'vitest';

describe('Product', () => {
  let component: Product;
  let fixture: ComponentFixture<Product>;
  let mockDiscountService: {
    getDiscountPercentage: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    mockDiscountService = {
      getDiscountPercentage: vi.fn().mockReturnValue(10),
    };

    await TestBed.configureTestingModule({
      imports: [Product],
      providers: [
        {
          provide: Discount,
          useValue: mockDiscountService,
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(Product);
    component = fixture.componentInstance;
    await fixture.whenStable();
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('calculates a final price with a 10% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(10);

    fixture.nativeElement.querySelector('button').click();
    fixture.detectChanges();

    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
    expect(fixture.nativeElement.textContent).toContain('Final price: ₹1800');
  });

  it('calculates a final price with a 25% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(25);

    fixture.nativeElement.querySelector('button').click();
    fixture.detectChanges();

    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
    expect(fixture.nativeElement.textContent).toContain('Final price: ₹1500');
  });

  it('calculates a final price with a 0% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(0);

    fixture.nativeElement.querySelector('button').click();
    fixture.detectChanges();

    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
    expect(fixture.nativeElement.textContent).toContain('Final price: ₹2000');
  });

  it('calculates a final price with a 50% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(50);

    fixture.nativeElement.querySelector('button').click();
    fixture.detectChanges();

    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
    expect(fixture.nativeElement.textContent).toContain('Final price: ₹1000');
  });

  it('calculates a final price with a 100% discount', () => {
    mockDiscountService.getDiscountPercentage.mockReturnValue(100);

    fixture.nativeElement.querySelector('button').click();
    fixture.detectChanges();

    expect(mockDiscountService.getDiscountPercentage).toHaveBeenCalledWith();
    expect(fixture.nativeElement.textContent).toContain('Final price: ₹0');
  });
});
