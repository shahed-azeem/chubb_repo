import { Directive, input } from '@angular/core';

@Directive({
  selector: '[appFontSize]',
  standalone: true,
  host: {
    '(mouseenter)': 'ishover=true',
    '(mouseleave)': 'ishover=false',
    '[style.fontSize]': "ishover ? appFontSize() : null",
  },
})
export class FontSizeDirective {
  ishover=false;
  appFontSize = input('24px');
}