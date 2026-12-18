import { NavLink } from 'react-router-dom';
import './SidebarItem.scss';

function SidebarItem({ to, icon, label }) {
  return (
    <NavLink
      to={to}
      className={({ isActive }) =>
        `sidebar-item ${isActive ? 'sidebar-item--active' : ''}`
      }
      title={label}
    >
      <span className="sidebar-item__icon">
        {icon}
      </span>

      <span className="sidebar-item__label">
        {label}
      </span>
    </NavLink>
  );
}

export default SidebarItem;
