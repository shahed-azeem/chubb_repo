import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PubSub } from './pub-sub';

describe('PubSub', () => {
  let component: PubSub;
  let fixture: ComponentFixture<PubSub>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PubSub],
    }).compileComponents();

    fixture = TestBed.createComponent(PubSub);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
