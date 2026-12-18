import { Outlet } from 'react-router-dom';
import './AuthLayout.scss';

function AuthLayout() {
  return (
    <div className="auth-layout">
      <Outlet />
    </div>
  );
}

export default AuthLayout;
