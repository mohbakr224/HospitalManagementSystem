import { 
  createBrowserRouter,
  RouterProvider,
  Route,
  createRoutesFromElements
} from 'react-router-dom'

import Layout from './layouts/Layout'
import Home from './pages/Home'
import About from './pages/About'
import Alldoctors from './pages/Doctors'
import Contact from './pages/Contact';
import { useState } from 'react'
import Login from './pages/Login'
import Booking from './pages/Booking,'
import MyBooking from './pages/MyBooking';
import MyProfile from './pages/MyProfile';

export default function App() {
  const router = createBrowserRouter(
    createRoutesFromElements(
      <Route path="/" element={<Layout />}>
        <Route index element={<Home/>} />
        <Route path="about" element={<About />} />
        <Route path="alldoctors/:department?" element={<Alldoctors />} />
        <Route path="contact" element={<Contact />} />
        <Route path="login" element={<Login />} />
        <Route path="bookings" element={<Booking />} />
        <Route path="mybooking" element={<MyBooking />} />
        <Route path="profile" element={<MyProfile />} />
      </Route>
    )
  )

  return <RouterProvider router={router} />
}