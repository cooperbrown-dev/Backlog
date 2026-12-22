import { HttpInterceptorFn } from '@angular/common/http';

export const API_KEY_STORAGE_KEY = 'backlog-api-key';

export const apiKeyInterceptor: HttpInterceptorFn = (req, next) => {
  const apiKey = localStorage.getItem(API_KEY_STORAGE_KEY);
  return next(apiKey ? req.clone({ setHeaders: { 'X-API-Key': apiKey } }) : req);
};