import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { AuthService } from './auth.service';
import { StorageService } from './storage.service';
import { environment } from '../../../environments/environment';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;
  let storageSpy: Record<string, ReturnType<typeof vi.fn>>;

  beforeEach(() => {
    storageSpy = {
      setToken: vi.fn(),
      setUser: vi.fn(),
      getUser: vi.fn().mockReturnValue(null),
      clear: vi.fn()
    };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([{ path: 'auth/login', component: class {} }]),
        { provide: StorageService, useValue: storageSpy }
      ]
    });

    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('isAuthenticated should return false when no user', () => {
    expect(service.isAuthenticated()).toBe(false);
  });

  it('login should store token and user on success', () => {
    const mockResponse = {
      success: true,
      data: { token: 'jwt-token', expiresAt: '2099-01-01T00:00:00Z', name: 'Admin', email: 'admin@test.com' },
      message: null, errors: null
    };

    service.login({ email: 'admin@test.com', password: 'Admin@123' }).subscribe(res => {
      expect(res.success).toBe(true);
    });

    const req = http.expectOne(`${environment.apiUrl}/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse);

    expect(storageSpy['setToken']).toHaveBeenCalledWith('jwt-token');
    expect(storageSpy['setUser']).toHaveBeenCalled();
  });

  it('isAuthenticated should return true after successful login', () => {
    const mockResponse = {
      success: true,
      data: { token: 'jwt-token', expiresAt: '2099-01-01T00:00:00Z', name: 'Admin', email: 'admin@test.com' },
      message: null, errors: null
    };

    service.login({ email: 'admin@test.com', password: 'Admin@123' }).subscribe();
    http.expectOne(`${environment.apiUrl}/auth/login`).flush(mockResponse);

    expect(service.isAuthenticated()).toBe(true);
  });

  it('logout should clear storage', () => {
    service.logout();
    expect(storageSpy['clear']).toHaveBeenCalled();
  });
});
