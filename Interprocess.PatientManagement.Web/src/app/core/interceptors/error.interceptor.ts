import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { NotificationService } from '../services/notification.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const notification = inject(NotificationService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      switch (error.status) {
        case 401:
          notification.error('Sessão expirada. Faça login novamente.');
          auth.logout();
          break;
        case 403:
          notification.error('Acesso negado.');
          break;
        case 404:
          notification.error('Recurso não encontrado.');
          break;
        case 400:
          break;
        case 500:
          notification.error('Erro interno do servidor. Tente novamente.');
          break;
        default:
          notification.error('Erro de comunicação com o servidor.');
      }
      return throwError(() => error);
    })
  );
};
