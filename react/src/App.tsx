import { createBrowserRouter, Link, Outlet, RouterProvider } from 'react-router'
import './App.css'
import Overview from './pokemon/Overview'
import Profile from './user/Profile'
import Details from './pokemon/Details';

const router = createBrowserRouter([
  {
    path: '/', element: <Layout />, children: [
      { path: '', element: <Overview />, },
      { path: '/profile', element: <Profile />, },
      { path: '/pokemon/:id', element: <Details />, },
    ],
  },
]);

function Layout() {
  return (
    <>
      <header>
        <nav>
          <Link to="/">Home</Link>
          <Link to="/profile">Profile</Link>
        </nav>
      </header>
      <main>
        <Outlet />
      </main>
    </>
  );
}

export default function App() {
  return (
    <RouterProvider router={router} />
  );
};
