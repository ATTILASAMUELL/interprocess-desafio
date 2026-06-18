import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { LoginComponent } from './login.component';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { of, throwError } from 'rxjs';

describe('LoginComponent', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let authSpy: { login: ReturnType<typeof vi.fn> };
  let notificationSpy: { error: ReturnType<typeof vi.fn>; success: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    authSpy = { login: vi.fn() };
    notificationSpy = { error: vi.fn(), success: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        provideRouter([{ path: 'patients', component: class {} }]),
        { provide: AuthService, useValue: authSpy },
        { provide: NotificationService, useValue: notificationSpy }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => expect(component).toBeTruthy());

  it('should render login form fields', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('input[type="email"]')).toBeTruthy();
  });

  it('should not submit when form is invalid', () => {
    (component as unknown as { onSubmit: () => void }).onSubmit();
    expect(authSpy.login).not.toHaveBeenCalled();
  });

  it('should call auth.login with credentials on valid submit', () => {
    const mockResponse = {
      success: true,
      data: { token: 'tk', expiresAt: '2099-01-01T00:00:00Z', name: 'Admin', email: 'admin@test.com' },
      message: null, errors: null
    };
    authSpy.login.mockReturnValue(of(mockResponse));

    (component as unknown as { form: { setValue: (v: object) => void } })
      .form.setValue({ email: 'admin@test.com', password: 'Admin@123' });
    (component as unknown as { onSubmit: () => void }).onSubmit();

    expect(authSpy.login).toHaveBeenCalledWith({ email: 'admin@test.com', password: 'Admin@123' });
  });

  it('should show error notification on login failure', () => {
    authSpy.login.mockReturnValue(throwError(() => new Error('Unauthorized')));

    (component as unknown as { form: { setValue: (v: object) => void } })
      .form.setValue({ email: 'wrong@test.com', password: 'wrong' });
    (component as unknown as { onSubmit: () => void }).onSubmit();

    expect(notificationSpy.error).toHaveBeenCalled();
  });
});
