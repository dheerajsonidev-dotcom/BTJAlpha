import { HttpInterceptorFn } from '@angular/common/http';

export const tokenInterceptor: HttpInterceptorFn = (req, next) => {
  // 1. Get token (Make sure Key matches AuthService: 'token')
  const token = localStorage.getItem('token');

  // 2. Clone request
  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
    return next(cloned);
  }

  // 3. Pass through if no token
  return next(req);
};
