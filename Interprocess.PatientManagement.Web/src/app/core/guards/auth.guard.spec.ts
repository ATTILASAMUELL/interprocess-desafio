import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { authGuard } from './auth.guard';
import { AuthService } from '../services/auth.service';

describe('authGuard', () => {
  let authService: Record<string, ReturnType<typeof vi.fn>>;

  beforeEach(() => {
    authService = {
      isAuthenticated: vi.fn(),
      isTokenExpired: vi.fn(),
      logout: vi.fn()
    };

    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: 'auth/login', component: class {} }]),
        { provide: AuthService, useValue: authService }
      ]
    });
  });

  it('should allow access when authenticated and token not expired', () => {
    authService['isAuthenticated'].mockReturnValue(true);
    authService['isTokenExpired'].mockReturnValue(false);

    TestBed.runInInjectionContext(() => {
      const result = authGuard({} as never, {} as never);
      expect(result).toBe(true);
    });
  });

  it('should redirect when not authenticated', () => {
    authService['isAuthenticated'].mockReturnValue(false);
    authService['isTokenExpired'].mockReturnValue(true);

    TestBed.runInInjectionContext(() => {
      const result = authGuard({} as never, {} as never);
      expect(result).not.toBe(true);
    });
  });

  it('should redirect when token is expired', () => {
    authService['isAuthenticated'].mockReturnValue(true);
    authService['isTokenExpired'].mockReturnValue(true);

    TestBed.runInInjectionContext(() => {
      const result = authGuard({} as never, {} as never);
      expect(result).not.toBe(true);
    });
  });
});
