import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { ScoreService } from '../score';

@Component({
  selector: 'app-cricket-score',
  standalone: true,
  imports: [CommonModule],
  providers: [ScoreService], // Registers the @Service() class for this component
  templateUrl: './cricket-score.html',
  styleUrls: ['./cricket-score.css']
})
export class CricketScore implements OnInit, OnDestroy {
  totalRuns: number = 0;
  sub1Score: number | null = null;
  sub2Score: number | null = null;

  sub1Subscription: Subscription | null = null;
  sub2Subscription: Subscription | null = null;

  constructor(private scoreService: ScoreService) {}

  ngOnInit() {
    this.scoreService.score$.subscribe((score) => {
      this.totalRuns = score;
    });
  }

  onAddRuns(runs: number) {
    this.scoreService.addRuns(runs);
  }

  onReset() {
    this.scoreService.resetScore();
  }

  subscribeOne() {
    if (!this.sub1Subscription) {
      this.sub1Subscription = this.scoreService.score$.subscribe((score) => {
        this.sub1Score = score;
      });
    }
  }

  subscribeTwo() {
    if (!this.sub2Subscription) {
      this.sub2Subscription = this.scoreService.score$.subscribe((score) => {
        this.sub2Score = score;
      });
    }
  }

  ngOnDestroy() {
    if (this.sub1Subscription) this.sub1Subscription.unsubscribe();
    if (this.sub2Subscription) this.sub2Subscription.unsubscribe();
  }
}