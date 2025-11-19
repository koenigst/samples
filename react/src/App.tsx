import { createBrowserRouter, Link, Outlet, RouterProvider } from 'react-router'
import './App.css'
import Overview from './pokemon/Overview'
import Profile from './user/Profile'
import Details from './pokemon/Details';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { UserContext, useUserContext } from './user/User';
import { useState } from 'react';
import { PokemonCounterContext, usePokemonCounter, usePokemonCounterReducer } from './pokemon/Counter';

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
  const [pokemonIds, dispatchPokemonCounter] = usePokemonCounter();

  return (
    <>
      <header>
        <nav>
          <Link to="/">Home</Link>
          <Link to="/profile">Profile</Link>
          <span>{name}</span>
          <span>{pokemonIds.length} pokemon seen</span>
          <button type="button" onClick={() => dispatchPokemonCounter({ type: 'reset', })}>reset</button>
        </nav>
      </header>
      <main>
        <Outlet />
      </main>
    </>
  );
}

export default function App() {
  const userState = useState('Anonymous');
  const pokemonCounterReducer = usePokemonCounterReducer();

  return (
    <QueryClientProvider client={query}>
      <UserContext value={userState}>
        <PokemonCounterContext value={pokemonCounterReducer}>
          <RouterProvider router={router} />
        </PokemonCounterContext>
      </UserContext>
    </QueryClientProvider>
  );
};
