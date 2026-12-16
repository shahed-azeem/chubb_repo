import { BehaviorSubject } from 'rxjs'
import { Service } from '@angular/core';

@Service()
export class ScoreService {
  // 1. Private BehaviorSubject initialized to 0
  private score = new BehaviorSubject<number>(0);

  // 2. Public read-only Observable
  score$ = this.score.asObservable();

  // 3. Method to add 1, 4, or 6 runs
  addRuns(runs: number) {
    let currentScore = this.score.getValue();
    this.score.next(currentScore + runs);
  }

  // 4. Method to reset the score back to 0
  resetScore() {
    this.score.next(0);
  }
}