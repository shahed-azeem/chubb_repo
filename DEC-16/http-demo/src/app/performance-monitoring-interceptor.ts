import { HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { tap } from 'rxjs';

export const performanceInterceptor: HttpInterceptorFn = (req, next) => {
  const startTime = Date.now();

  return next(req).pipe(
    tap((event) => {
      if (event instanceof HttpResponse) {
        const elapsed = Date.now() - startTime;
        const path = req.url.replace(/^https?:\/\/[^/]+/, '');
        console.log(`${req.method} ${path} completed in ${elapsed} ms`);
      }
    })
  );
};