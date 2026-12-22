import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const API_KEY_STORAGE_KEY = 'backlog-api-key';

export const apiKeyInterceptor: HttpInterceptorFn = (req, next) => {
  const apiKey = localStorage.getItem(API_KEY_STORAGE_KEY);
  if (!apiKey) {
    return next(req);
  }

  // Send the request with the API key attached.
  // If the API rejects the key (401), clear it and reload so the key box shows again.
  return next(req.clone({ setHeaders: { 'X-API-Key': apiKey } })).pipe(
    catchError((error: HttpErrorResponse) => {  
      if (error.status === 401) {
        localStorage.removeItem(API_KEY_STORAGE_KEY);
        location.reload();
      }
      return throwError(() => error);
    }),
  );
};