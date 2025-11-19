import { createBrowserRouter, Link, Outlet, RouterProvider } from 'react-router'
import './App.css'
import Overview from './pokemon/Overview'
import Profile from './user/Profile'
import Details from './pokemon/Details';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { UserContext, useUserContext } from './user/User';
import { useState } from 'react';

const query = new QueryClient();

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
  const [name] = useUserContext();

  return (
    <>
      <header>
        <nav>
          <Link to="/">Home</Link>
          <Link to="/profile">Profile</Link>
        </nav>
        <span>{name}</span>
      </header>
      <main>
        <Outlet />
      </main>
    </>
  );
}

export default function App() {
  const userState = useState('Anonymous');

  return (
    <QueryClientProvider client={query}>
      <UserContext value={userState}>
        <RouterProvider router={router} />
      </UserContext>
    </QueryClientProvider>
  );
};
