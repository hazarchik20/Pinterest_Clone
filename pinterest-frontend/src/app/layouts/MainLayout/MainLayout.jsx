import { Outlet } from 'react-router-dom';
import './MainLayout.scss';

function MainLayout() {
  return (
    <div className="main-layout">
      <aside className="main-layout__sidebar">
        {/* Тут буде Sidebar */}
      </aside>

      <div className="main-layout__content">
        {/* Тут буде Header */}
        <Outlet />
      </div>
    </div>
  );
}

export default MainLayout;
