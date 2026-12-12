import { Component, computed, signal } from '@angular/core';
import { MarksUpdate } from './marks-update/marks-update';

export interface SubjectMarks {
  math: number;
  science: number;
  english: number;
}

@Component({
  selector: 'app-root',
  imports: [MarksUpdate],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  studentName = signal('Arjun Kumar');
  math = signal(75);
  science = signal(80);
  english = signal(85);

  totalMarks = computed(() => this.math() + this.science() + this.english());
  percentage = computed(() => ((this.totalMarks() / 300) * 100).toFixed(2));
  result = computed(() => (Number(this.percentage()) >= 40 ? 'PASS' : 'FAIL'));

  onMarksChanged(updated: SubjectMarks) {
    this.math.set(updated.math);
    this.science.set(updated.science);
    this.english.set(updated.english);
  }

  onResetMarks() {
    this.math.set(75);
    this.science.set(80);
    this.english.set(85);
  }
}