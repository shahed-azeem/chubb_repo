import { TestBed } from '@angular/core/testing';
import { describe,it,expect,beforeEach } from 'vitest';
import { LibManage } from './lib-manage';

describe('LibManage', () => {
  let service: LibManage;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LibManage);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('Check intial book count',()=>{
    let result=service.getAvailableBooks();
    expect(result).toBe(50);
  })

  it('Add 10 books',()=>{
    let result=service.addBooks(10);
    expect(result).toBe(60);
  })

  it('Borrow 5 books',()=>{
    let result=service.borrowBoooks(5)
    expect(result).toBe(45)
  })

  it('Attempt to borrow 60',()=>{
    let result=service.borrowBoooks(60)
    expect(result).toBe('Reject;Count remains 50')
  })

  it('Borrow 10 and return 5',()=>{
    let result=service.borrowBoooks(10);
    result=service.returnBooks(5);
    expect(result).toBe(45);
  })

  it('Check Availability of 20 books',()=>{
    let result=service.isAvailable(20);
    expect(result).toBe(true);
  })

  it('Check Availability of 100 books',()=>{
    let result=service.isAvailable(100);
    expect(result).toBe(false);
  })

  it('Attempt to add negative value',()=>{
    let result=service.addBooks(-10);
    expect(result).toBe('Reject count remains 50')
  })
});
