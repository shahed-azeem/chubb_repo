import { Component, input, output } from '@angular/core';
import { SubjectMarks } from '../app';

@Component({
  selector: 'app-marks-update',
  templateUrl: './marks-update.html',
  styleUrl: './marks-update.css',
})
export class MarksUpdate {
  math = input.required<number>();
  science = input.required<number>();
  english = input.required<number>();

  marksChanged = output<SubjectMarks>();
  resetClicked = output<void>();

  changeMark(subject: keyof SubjectMarks, delta: number) {
    const current: SubjectMarks = {
      math: this.math(),
      science: this.science(),
      english: this.english(),
    };

    const nextValue = Math.min(100, Math.max(0, current[subject] + delta));
    current[subject] = nextValue;
    this.marksChanged.emit(current);
  }

  resetMarks() {
    this.resetClicked.emit();
  }
}